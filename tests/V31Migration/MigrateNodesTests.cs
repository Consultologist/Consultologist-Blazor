using System.Text.Json;
using System.Text.Json.Nodes;
using Consultologist.Api.Jobs;
using Consultologist.Api.Tests.ByteEquivalence;
using Consultologist.Api.Tests.V31Resolve;
using Consultologist.Api.Tests.V31Source;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Consultologist.PackageFormat.V31.Harness;
using Consultologist.PackageFormat.V31.Migration;
using Consultologist.PackageFormat.V31.Run;
using Equivalence = Consultologist.PackageFormat.V31.Harness.ByteEquivalence;

namespace Consultologist.Api.Tests.V31Migration;

/// <summary>
/// #1507 (specVersion 31, area 10; part 10 § 1.2 the node rows; part 02 §§ 1, 11; part 05 § 1.2): the nodes pass's leaves.
/// A node's kind follows the member it has; its format is the plain format of the same shape; an agent node's prompt
/// members are written with 30's values or 30's defaults; a <c>terms_subset</c> node gets no file and is read at
/// <c>check.&lt;id&gt;</c>; every condition and <c>let</c> is converted, the ones the converter refuses kept as 30 wrote
/// them with one hand edit; each <c>blank</c> conversion and each <c>size</c> of a list that can be null is said; every
/// node file has its shape.
/// </summary>
public partial class MigrateNodesTests
{
    internal static Migration31Result Migrated(string package)
    {
        var result = MigrationFixture.Migrate(package);
        Assert.True(result.Succeeded, string.Join("\n", result.Refusals));
        return result;
    }

    /// <summary><paramref name="package"/> with its manifest reshaped and its files changed, migrated with its options.</summary>
    internal static Migration31Result Migrated(string package, Action<JsonObject> reshape, Action<Dictionary<string, string>>? change = null)
    {
        var (json, files) = Reshaped(package, reshape, change);
        var result = WorkflowPackageMigration30To31.Migrate(json, files, MigrationFixture.Options(package));
        Assert.True(result.Succeeded, string.Join("\n", result.Refusals));
        return result;
    }

    /// <summary><paramref name="package"/>'s 30 manifest, reshaped, and its files, changed.</summary>
    private static (string Json, Dictionary<string, string> Files) Reshaped(string package, Action<JsonObject> reshape, Action<Dictionary<string, string>>? change)
    {
        var (json, read) = ByteEquivalenceFixtures.ReadPackage(package);
        var root = JsonNode.Parse(json)!.AsObject();
        var files = new Dictionary<string, string>(read, StringComparer.Ordinal);
        reshape(root);
        change?.Invoke(files);
        return (root.ToJsonString(), files);
    }

    /// <summary>The 30 node <paramref name="id"/> of <paramref name="root"/>.</summary>
    internal static JsonObject Node(JsonObject root, string id) =>
        root["nodes"]!.AsArray().OfType<JsonObject>().Single(n => (string?)n["id"] == id);

    internal static (JsonObject Header, string Body) Md(Migration31Result result, string path)
    {
        Assert.True(result.Files.ContainsKey(path), $"{path} was not written.");
        var split = FrontMatter.Split(result.Files[path]);
        Assert.NotNull(split);
        return (JsonNode.Parse(split!.Header)!.AsObject(), split.Body);
    }

    internal static JsonObject Json(Migration31Result result, string path)
    {
        Assert.True(result.Files.ContainsKey(path), $"{path} was not written.");
        return JsonNode.Parse(result.Files[path])!.AsObject();
    }

    internal static string Compact(string json) => JsonNode.Parse(json)!.ToJsonString();

    [Theory]
    [InlineData("example-two-documents", "nodes/extract_patient_concepts.md", "concept_list")] // attested
    [InlineData("example-nested-note", "nodes/plan.md", "section_plan")]                       // custom
    [InlineData("example-classifier-scope", "nodes/scope.md", "scope_answer")]                 // a classifier's answers (R12)
    public void AFormatOfAnAttestedOrCustomProducer_IsAnAgentNode(string package, string path, string format)
    {
        var (header, _) = Md(Migrated(package), path);

        Assert.Equal("agent", (string?)header["kind"]);
        Assert.Equal("generated", (string?)header["producer"]);
        Assert.Equal(format, (string?)header["format"]);
        Assert.Equal(
            ["kind", "producer", "label", "description", "format", "reproducible", "modelDerived", "runDependent", "profileCarrying",
             "if", "onInvalid", "failIfEmpty", "parts", "ordered"],
            header.Select(m => m.Key));
    }

    /// <summary>
    /// #1508 (item 7, ruled 2026-11-26; A10-064): 30's engine appended its answer line to a classifier's rendered prompt
    /// (<c>ClassificationOutputContract.Trailer</c>); 31 sends the answers' format's instruction after the prompt, so the
    /// migration drops 30's line and the body ends with the last line of 30's prompt.
    /// </summary>
    [Fact]
    public void AClassifiersPrompt_HasNo30AnswerLine()
    {
        var result = Migrated("example-classifier-scope");

        var (_, body) = Md(result, "nodes/scope.md");
        Assert.DoesNotContain("Answer with exactly one of", body, StringComparison.Ordinal);
        Assert.EndsWith("{{ input.consult_draft.content }}\n", body, StringComparison.Ordinal);
        const string notice = "Node 'scope' declared with at 30, which 31 has no member for; its values are the enum of its answer format, which 31 sends after its prompt.";
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-064", notice, ""));

        // Only a classifier's: a prose node's prompt is 30's text.
        Assert.DoesNotContain("Answer with exactly one of", Md(result, "nodes/plan_sections/plan_section.md").Body, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRenderedFormat_IsARenderedNode_OfATextFormat_ItsTemplateKept()
    {
        var (_, files) = ByteEquivalenceFixtures.ReadPackage("example-v12-constructs");
        var (header, body) = Md(Migrated("example-v12-constructs"), "nodes/patient_header.md");

        Assert.Equal(Compact("""
            { "kind": "rendered", "producer": "computed", "label": "Patient header", "description": null, "format": "plaintext",
              "reproducible": true, "modelDerived": false, "runDependent": false, "profileCarrying": false, "if": null }
            """), header.ToJsonString());
        // The templates pass rewrites its reads (a date input is read as its value, in 30's form); the rest is 30's template.
        Assert.Equal(files["prompts/patient_header.md"].Replace("{{ input.seen_on }}", "{{ input.seen_on.value | date.to_string \"%d %b %Y\" }}", StringComparison.Ordinal), body);
    }

    [Fact]
    public void ALet_IsAComputedNode_ItsExpressionConverted_ItsBodyEmpty()
    {
        var (header, body) = Md(Migrated("example-nested-note"), "nodes/section_count.md");

        Assert.Equal(Compact("""
            { "kind": "computed", "producer": "computed", "label": "Counting the sections", "description": null, "format": "number",
              "reproducible": true, "modelDerived": true, "runDependent": false, "profileCarrying": false, "if": null,
              "expression": { "size": [ { "var": "node.plan.value.sections" } ] } }
            """), header.ToJsonString());
        Assert.Equal("", body);
    }

    [Theory]
    [InlineData("text", "\"Planned sections\"", "plaintext")]
    [InlineData("number", "(node.plan.value.sections | array.size) + 1", "number")]
    [InlineData("boolean", "(node.plan.value.sections | array.size) > 1", "boolean")]
    [InlineData("verdict", "{ verdict: \"good\", feedback: \"none\" }", "verdict")]
    public void ALetsFormat_ComesFromItsType(string type, string let, string format)
    {
        var result = Migrated("example-nested-note", root =>
        {
            root["nodes"]!.AsArray().Add(new JsonObject
            {
                ["id"] = "tally", ["label"] = "A tally", ["let"] = let, ["type"] = type, ["onInvalid"] = "fail",
            });
        }, files => files["prompts/draft_summary.md"] += type == "text" ? "\n{{ node.tally.content }}\n" : "\n{{ node.tally.value }}\n");

        var (header, _) = Md(result, "nodes/tally.md");
        Assert.Equal("computed", (string?)header["kind"]);
        Assert.Equal(format, (string?)header["format"]);
        // Converted, not left as 30's text (D3's hand-edit form, a JSON string holding the let as written); a text let's
        // logic is a JSON string too, without 30's quotes.
        Assert.NotEqual(JsonValue.Create(let).ToJsonString(), header["expression"]!.ToJsonString());
        Assert.DoesNotContain(result.HandEdits, e => !MigratedPackagesTests.PastTheInstanceLimit(e)); // #1508 (R11): nested-note's one edit, the instances limit
    }

    [Theory]
    [InlineData("prose", "plaintext")]
    [InlineData("agent_plaintext", "plaintext")]
    [InlineData("agent_markdown_block", "markdown_block")]
    [InlineData("agent_markdown_inline", "markdown_inline")]
    [InlineData("classification", "classification")]
    [InlineData("concept_list", "concept_list")]
    [InlineData("section_plan", "section_plan")]
    public void AnAgentsFormat_IsThePlainFormatOfTheSameShape(string at30, string at31) =>
        Assert.Equal(at31, PackageFormat.V31.Migration.Migrate.AgentFormat(at30));

    /// <summary>
    /// R9 (#1507, 2026-11-22T16:26Z, item 2) and D20 (accepted 2026-11-22T21:38Z): a 30 prose value a deliverable composes
    /// is <c>markdown_block</c>, followed from each source through the flows' <c>ret</c>s to every leaf. In
    /// <c>composer-sources</c>: a scalar source (<c>opening</c>, <c>closing</c>); a leaf inside a <c>for</c> and its
    /// <c>if</c> (<c>topic_loop</c>), a <c>for</c> inside a <c>for</c> (<c>section_loop</c>), a <c>while</c>
    /// (<c>refine</c>, whose leaf the judge's prompt also reads), an <c>if</c> (<c>plan_gate</c>) and a <c>case</c>'s
    /// branches (<c>tone_case</c>). Each flow's format follows its leaves. An agent node with no format would be prose too
    /// (<see cref="Migrate.AgentFormat"/>), but 30 refuses one since specVersion 26, so no package reaches the migration
    /// with it: that refusal is pinned here.
    /// </summary>
    [Fact]
    public void ProseADeliverableComposes_IsMarkdownBlock()
    {
        var result = Migrated("composer-sources");

        foreach (var leaf in new[]
        {
            "nodes/opening.md", "nodes/closing.md", "nodes/topic_loop/topic_gate/draft_topic.md",
            "nodes/section_loop/point_loop/draft_point.md", "nodes/refine/draft_summary.md", "nodes/plan_gate/draft_plan.md",
            "nodes/tone_case/formal_line.md", "nodes/tone_case/plain_line.md",
        })
        {
            Assert.True("markdown_block" == (string?)Md(result, leaf).Header["format"], $"{leaf} is not markdown_block.");
        }

        const string list = """{"type":"array","items":{"$ref":"markdown_block"}}""";
        Assert.Equal(list, Json(result, "nodes/topic_loop/index.json")["format"]!.ToJsonString());
        Assert.Equal("markdown_block", (string?)Json(result, "nodes/topic_loop/topic_gate/index.json")["format"]);
        Assert.Equal(list, Json(result, "nodes/section_loop/point_loop/index.json")["format"]!.ToJsonString());
        Assert.Equal("markdown_block", (string?)Json(result, "nodes/refine/index.json")["format"]);
        Assert.Equal("markdown_block", (string?)Json(result, "nodes/plan_gate/index.json")["format"]);
        Assert.Equal("markdown_block", (string?)Json(result, "nodes/tone_case/index.json")["format"]);
        Assert.Equal("markdown_block", PackageFormat.V31.Migration.Migrate.AgentFormat(null, composed: true));
        // The package's two hand edits are 30 constructs a format does not touch.
        Assert.All(result.HandEdits, e => Assert.Matches("^Hand edit needed in nodes/(topic_tally.md, expression|refine/draft_summary.md, body): ", e));

        var (json, files) = ByteEquivalenceFixtures.ReadPackage("composer-sources");
        var root = JsonNode.Parse(json)!.AsObject();
        Node(root, "closing").Remove("format");
        var refused = WorkflowPackageMigration30To31.Migrate(root.ToJsonString(), files, MigrationFixture.Options("composer-sources"));
        Assert.False(refused.Succeeded);
        Assert.Contains("At specVersion 30: Node 'closing' must declare a format at specVersion 26.", refused.Refusals);
    }

    /// <summary>
    /// <paramref name="package"/>'s options with a 30 catalogue that also has <c>agent_plaintext</c> (prose's entry under that
    /// name): 30's catalogue here has none.
    /// </summary>
    internal static Migration31Options WithAgentPlaintext(string package) => MigrationFixture.Options(package) with
    {
        Formats30 = TestFormats.Catalog with
        {
            Formats = new Dictionary<string, WorkflowFormatCatalogFormat>(TestFormats.Catalog.Formats, StringComparer.Ordinal)
            {
                ["agent_plaintext"] = TestFormats.Catalog.Formats["prose"],
            },
        },
    };

    /// <summary>R9: prose that only prompts read stays <c>plaintext</c> (<c>example-two-documents</c>' section drafts, in the loop's body but not its <c>ret</c>, read by the next prompt).</summary>
    [Fact]
    public void ProseOnlyPromptsRead_StaysPlaintext()
    {
        var result = Migrated("example-two-documents");

        Assert.Equal("plaintext", (string?)Md(result, "nodes/standards/standard_section_draft.md").Header["format"]);
        Assert.Equal("plaintext", (string?)Md(result, "nodes/standards/patient_section_draft.md").Header["format"]);
        Assert.Equal("markdown_block", (string?)Md(result, "nodes/standards/section_instructions.md").Header["format"]); // the loop's ret
        Assert.Equal("markdown_block", (string?)Md(result, "nodes/draft_patient_letter.md").Header["format"]);           // a source
    }

    /// <summary>
    /// D20: only 30's prose (and an agent node with no format) changes. <c>agent_plaintext</c> was declared plain text by its
    /// author, a <c>rendered</c> node and a <c>let</c> of <c>text</c> are 30's text: each stays <c>plaintext</c> though a
    /// deliverable composes it (and is escaped there, part 06 § 6.4). 30's catalogue here has no <c>agent_plaintext</c>, so
    /// the test gives it one, <c>prose</c>'s entry under that name.
    /// </summary>
    [Fact]
    public void AgentPlaintext_ARenderedNode_AndATextLet_StayPlaintext_EvenWhenComposed()
    {
        var (json, files) = ByteEquivalenceFixtures.ReadPackage("composer-sources");
        var root = JsonNode.Parse(json)!.AsObject();
        Node(root, "opening")["format"] = "agent_plaintext";
        var sources = WorkflowPackageMigration30To31.Migrate(root.ToJsonString(), files, WithAgentPlaintext("composer-sources"));
        Assert.True(sources.Succeeded, string.Join("\n", sources.Refusals));
        Assert.Equal("plaintext", (string?)Md(sources, "nodes/opening.md").Header["format"]);       // deliverable single
        Assert.Equal("markdown_block", (string?)Md(sources, "nodes/closing.md").Header["format"]);  // its prose neighbour in pair
        Assert.Equal("plaintext", (string?)Md(sources, "nodes/topic_tally.md").Header["format"]);   // deliverable tally, a let of text

        var constructs = Migrated("example-v12-constructs");
        Assert.Equal("plaintext", (string?)Md(constructs, "nodes/patient_header.md").Header["format"]);                    // consult, a source
        Assert.Equal("plaintext", (string?)Md(constructs, "nodes/standards_letter_body/letter_body.md").Header["format"]); // ack_letter, through a for
        Assert.Equal("markdown_block", (string?)Md(constructs, "nodes/standards_section_instructions/section_instructions.md").Header["format"]);
    }

    [Fact]
    public void FailIfEmpty_Keeps30sSentence_OrIsNull()
    {
        var result = Migrated("example-two-documents");

        Assert.Equal("No valid disease or problem concept was identified.", (string?)Md(result, "nodes/identify_problem.md").Header["failIfEmpty"]);
        var (none, _) = Md(result, "nodes/draft_patient_letter.md");
        Assert.True(none.ContainsKey("failIfEmpty"));
        Assert.Null(none["failIfEmpty"]);
    }

    /// <summary>
    /// #1508 (comment 5, item 3): <c>flag</c>, which kept a reply that did not fit, is <c>retry</c> at 31: one more attempt
    /// with the validation error, then the node fails. A10-013 is still said (#1447's notification lists it).
    /// </summary>
    [Fact]
    public void OnInvalidFlag_BecomesRetry()
    {
        var result = Migrated("example-nested-note", root =>
        {
            Node(root, "judge")["onInvalid"] = "flag";
            Node(root, "outline")["onInvalid"] = "retry";
        });

        Assert.Equal("fail", (string?)Md(result, "nodes/plan.md").Header["onInvalid"]);                      // kept
        Assert.Equal("fail", (string?)Md(result, "nodes/sections/paragraphs/draft_paragraph.md").Header["onInvalid"]); // none: 30's default
        Assert.Equal("retry", (string?)Md(result, "nodes/sections/outline.md").Header["onInvalid"]);             // kept
        Assert.Equal("retry", (string?)Md(result, "nodes/refine/judge.md").Header["onInvalid"]);              // flag

        const string notice = "Node 'judge' kept a reply that did not fit its format (onInvalid: flag); 31 makes one more attempt with the validation error, then the node fails.";
        Assert.Equal([notice], result.Notices.Where(n => n.StartsWith("Node 'judge'", StringComparison.Ordinal)));
        Assert.DoesNotContain(result.HandEdits, e => !MigratedPackagesTests.PastTheInstanceLimit(e)); // #1508 (R11): nested-note's one edit, the instances limit
        V31Contract.AssertSentence(new SourceRefusal("A10-013", notice, ""));
    }

    [Fact]
    public void AnAgentsPartsAndOrdered_AreWritten_ForTheTemplatesPass()
    {
        var (header, _) = Md(Migrated("example-macros"), "nodes/summary.md");

        Assert.True(header.ContainsKey("parts"));
        Assert.Null(header["parts"]);
        Assert.False(header["ordered"]!.GetValue<bool>());
    }

    [Fact]
    public void AClassifiersWith_IsTheEnumOfItsFormat_WithANotice()
    {
        // D16: 31 has no with; its values are the enum of the answer format (item 7), and A10-064 says so, not A10-030.
        var result = Migrated("example-classifier-scope");

        var (header, _) = Md(result, "nodes/scope.md");
        Assert.False(header.ContainsKey("with"));
        const string notice = "Node 'scope' declared with at 30, which 31 has no member for; its values are the enum of its answer format, which 31 sends after its prompt.";
        Assert.Contains(notice, result.Notices);
        Assert.DoesNotContain(result.Notices, n => n.StartsWith("Node 'scope' declared with at 30", StringComparison.Ordinal) && n.EndsWith("it was dropped.", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-064", notice, ""));
    }

    /// <summary>
    /// #1508 (R12, comment 5, item 1; part 10 § 1.2): a 30 classifier's format at 31 is a package format of its answers,
    /// <c>&lt;id&gt;_answer</c>: <c>classification</c>'s shape with <c>value</c> an enum of its <c>with</c> values in
    /// written order, every property required, <c>$schema</c> as every migrated format has; listed after the folders'.
    /// </summary>
    [Fact]
    public void AClassifiersFormat_IsTheEnumOfItsValues()
    {
        var result = Migrated("example-classifier-scope");

        Assert.Equal("scope_answer", (string?)Md(result, "nodes/scope.md").Header["format"]);
        Assert.Equal(Compact("""
            { "$schema": "urn:consultologist:spec:31:dialect", "type": "object", "additionalProperties": false,
              "required": ["value"],
              "properties": { "value": { "type": "string", "enum": ["in_scope", "out_of_scope", "needs_information"] } } }
            """), Json(result, "formats/scope_answer.json").ToJsonString());
        Assert.Equal(Compact("""{ "description": null, "items": ["letter_item", "plan_sections_item", "scope_answer"] }"""),
            Json(result, "formats/index.json").ToJsonString());

        // 30's answer line is dropped (A10-064), and the migrated package publishes with the reads kept at .value.value.
        Assert.DoesNotContain("Answer with exactly one of", Md(result, "nodes/scope.md").Body, StringComparison.Ordinal);
        Assert.Contains("node.scope.value.value", Md(result, "nodes/letter_decline_letter/decline_letter.md").Body, StringComparison.Ordinal);
        var (refusals, compiled) = CompiledPackage.Publish(MigratedPackagesTests.Upload(result), V31Contract.PublishedTypes(), V31Resolve.CompiledGoldenTests.Fixed);
        Assert.True(compiled != null, string.Join("\n", refusals.Select(r => r.Sentence)));
    }

    [Fact]
    public void TwoClassifiersOfTheSameValues_GetAFormatEach()
    {
        var result = Migrated("example-classifier-scope", root =>
        {
            var urgency = Node(root, "scope").DeepClone().AsObject();
            urgency["id"] = "scope_again";
            urgency["label"] = "Is the referral in scope, asked again?";
            root["nodes"]!.AsArray().Add(urgency);
        }, files => files["prompts/scope_again.md"] = files["prompts/scope.md"]);

        Assert.Equal("scope_answer", (string?)Md(result, "nodes/scope.md").Header["format"]);
        Assert.Equal("scope_again_answer", (string?)Md(result, "nodes/scope_again.md").Header["format"]);
        Assert.Equal(Json(result, "formats/scope_answer.json").ToJsonString(), Json(result, "formats/scope_again_answer.json").ToJsonString());
    }

    [Fact]
    public void AnAnswerFormatThatWouldCollide_TakesANumericSuffix()
    {
        var (json, files) = ByteEquivalenceFixtures.ReadPackage("example-problem-list");
        var root = JsonNode.Parse(json)!.AsObject();
        root["formats"]!.AsArray().Add(new JsonObject { ["id"] = "follow_up_answer", ["file"] = "formats/follow_up_answer.json" });
        files = new Dictionary<string, string>(files, StringComparer.Ordinal) { ["formats/follow_up_answer.json"] = files["formats/problem_list.json"] };

        var result = WorkflowPackageMigration30To31.Migrate(root.ToJsonString(), files, MigrationFixture.Options("example-problem-list"));

        Assert.True(result.Succeeded, string.Join("\n", result.Refusals));
        Assert.Equal("follow_up_answer_2", (string?)Md(result, "nodes/follow_up.md").Header["format"]);
        Assert.Equal(Compact("""{ "description": null, "items": ["problem_list", "follow_up_answer", "sections_item", "follow_up_answer_2"] }"""),
            Json(result, "formats/index.json").ToJsonString());
    }

    [Fact]
    public void ALongClassifiersAnswerFormat_IsCutTo64_AndSaid()
    {
        var id = "scope_" + new string('s', 54);
        var result = Migrated("example-classifier-scope", root =>
        {
            Node(root, "scope")["id"] = id;
            foreach (var deliverable in root["deliverables"]!.AsArray().OfType<JsonObject>())
                deliverable["if"] = ((string)deliverable["if"]!).Replace("node.scope.", $"node.{id}.", StringComparison.Ordinal);
        }, files =>
        {
            files[$"prompts/{id}.md"] = files["prompts/scope.md"];
            foreach (var path in files.Keys.ToList())
                files[path] = files[path].Replace("node.scope.", $"node.{id}.", StringComparison.Ordinal);
        });

        var format = id[..57] + "_answer";
        Assert.Equal(format, (string?)Md(result, $"nodes/{id}.md").Header["format"]);
        var notice = $"Renamed format '{id}_answer' to '{format}': an id is at most 64 characters at 31.";
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-034", notice, ""));
    }

    /// <summary>
    /// A <c>with</c> with no values gives no answer format: the node keeps <c>classification</c>, and A10-030 says
    /// <c>with</c> was dropped, as before. 30 refuses a classifier with none, so the 30 model is changed after it is read.
    /// </summary>
    [Fact]
    public void AWithOfNoValues_KeepsTodaysNotice()
    {
        var (json, files) = ByteEquivalenceFixtures.ReadPackage("example-classifier-scope");
        var (m, refusals) = PackageFormat.V31.Migration.Migrated.Read(json, files, MigrationFixture.Options("example-classifier-scope"));
        Assert.Empty(refusals);
        m!.Manifest30.Nodes!.Single(n => n.Id == "scope").With!["values"] = new JsonArray();

        PackageFormat.V31.Migration.Migrate.Layout(m);
        PackageFormat.V31.Migration.Migrate.Inputs(m);
        PackageFormat.V31.Migration.Migrate.Nodes(m);

        Assert.Equal("\"classification\"", m.NodeReads["scope"].Format.ToJsonString());
        Assert.False(m.NodeReads["scope"].Classifier);
        Assert.DoesNotContain(m.Sources.Keys, k => k.EndsWith("_answer.json", StringComparison.Ordinal));
        var result = m.Result([]);
        Assert.Contains("Node 'scope' declared with at 30, which 31 has no member for; it was dropped.", result.Notices);
    }

    /// <summary>
    /// R12 (comment 5, item 1: "an answer outside the set is refused, as at 30"): a pinned reply outside the classifier's
    /// values does not fit its format, so the node takes its <c>onInvalid</c> outcome (here <c>fail</c>), never a silent
    /// no-match of every gate.
    /// </summary>
    [Fact]
    public async Task AnAnswerOutsideTheSet_IsInvalid()
    {
        const string package = "example-classifier-scope";
        var plan = EquivalenceFixture.Plan(package);
        var request = PackageFormat.V31.Harness.ByteEquivalence.RequestFor(
            EquivalenceFixture.Scenario(package, "default"), EquivalenceFixture.Capture(package, "default"), EquivalenceFixture.Migrated(package), plan);
        var outputs = new Dictionary<string, JsonNode?>(request.Outputs, StringComparer.Ordinal) { ["node.scope"] = JsonNode.Parse("""{ "value": "other" }""") };

        var run = await PackageFormat.V31.Harness.OfflineRun.RunAsync(plan, request with { Outputs = outputs, GenerateMissing = false });

        var fault = Assert.Single(run.InvalidOutputs);
        Assert.Equal("node.scope", fault.Key);
        Assert.Contains("enum", fault.Error, StringComparison.Ordinal);
        Assert.Equal(PackageFormat.V31.Run.RowState.Failed, run.Rows.Single(r => r.Key == "node.scope").State);
        Assert.DoesNotContain(run.Deliverables, d => d.State == PackageFormat.V31.Run.DeliverableState.Released);
    }

    /// <summary>
    /// #1507 (Task 15 fix round 1; Task 12's invariant): a classifier's values are written into its prompt as plain text,
    /// which the dialect never reads as template, because 30 holds every value to snake_case: a value holding <c>{{</c> or a
    /// line ending never reaches the pass, the package being refused at 30 (A10-017), so nothing is written.
    /// </summary>
    [Theory]
    [InlineData("in_{{ scope }}")]
    [InlineData("in\nscope")]
    public void AClassifiersValues_ThatAreNotText_NeverReachThePrompt(string value)
    {
        var (json, files) = ByteEquivalenceFixtures.ReadPackage("example-classifier-scope");
        var root = JsonNode.Parse(json)!.AsObject();
        Node(root, "scope")["with"]!["values"] = new JsonArray(value, "in_scope", "out_of_scope", "needs_information");

        var result = WorkflowPackageMigration30To31.Migrate(root.ToJsonString(), files, MigrationFixture.Options("example-classifier-scope"));

        Assert.False(result.Succeeded);
        var refusal = Assert.Single(result.Refusals, r => r.Contains("must be snake_case", StringComparison.Ordinal));
        Assert.StartsWith("At specVersion 30: ", refusal, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Files.Keys, k => k.StartsWith("nodes/", StringComparison.Ordinal));
    }

    [Fact]
    public void AMemberANonAgentNodeHasNoPlaceFor_IsDroppedWithANotice()
    {
        // D16: a let's onInvalid (a computed node has none) and a rendered node's failIfEmpty are dropped, each said.
        var let = Migrated("example-nested-note");
        Assert.False(Md(let, "nodes/section_count.md").Header.ContainsKey("onInvalid"));
        const string notice = "Node 'section_count' declared onInvalid at 30, which 31 has no member for; it was dropped.";
        Assert.Contains(notice, let.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-030", notice, ""));

        var (json, files) = ByteEquivalenceFixtures.ReadPackage("example-v12-constructs");
        var root = JsonNode.Parse(json)!.AsObject();
        Node(root, "patient_header")["failIfEmpty"] = "The header came back empty.";
        var rendered = WorkflowPackageMigration30To31.Migrate(root.ToJsonString(), files, MigrationFixture.Options("example-v12-constructs"));
        // 30 refuses failIfEmpty on a rendered node (no reply to judge), and on a let, so no failIfEmpty reaches 31 to drop;
        // the pass still drops one and says so (A10-030) should a package carry it.
        Assert.False(rendered.Succeeded);
        Assert.Contains(rendered.Refusals, r => r.Contains("patient_header", StringComparison.Ordinal) && r.Contains("failIfEmpty", StringComparison.Ordinal));

        // An agent's onInvalid and failIfEmpty are kept, and not said.
        Assert.DoesNotContain(Migrated("example-two-documents").Notices, n => n.Contains("declared onInvalid", StringComparison.Ordinal) || n.Contains("declared failIfEmpty", StringComparison.Ordinal));
    }

    [Fact]
    public void ATermsSubsetNode_GetsNoFile_AndIsReadAtCheck()
    {
        var result = Migrated("example-v12-constructs");

        Assert.DoesNotContain(result.Files.Keys, k => k.StartsWith("nodes/", StringComparison.Ordinal) && k.Contains("coverage", StringComparison.Ordinal));
        Assert.DoesNotContain("note_coverage", Json(result, "nodes/index.json")["items"]!.AsArray().Select(i => (string?)i));
        Assert.Equal("check.note_coverage", result.Keys["note_coverage"]);
        Assert.Equal("check.letter_coverage", result.Keys["letter_coverage"]);
    }

    [Fact]
    public void EveryNode_IsKeyedByItsRootedKey()
    {
        var keys = Migrated("example-conditional-sections").Keys;

        Assert.Equal("node.coverage", keys["coverage"]);
        Assert.Equal("node.sections_draft", keys["sections_draft"]);
        Assert.Equal("node.sections_draft.route", keys["route"]);
        Assert.Equal("node.sections_draft.route.narrative_draft", keys["narrative_draft"]);
        Assert.Equal("node.patient_summaries.narrative_only.patient_summary", keys["patient_summary"]);
    }

    [Fact]
    public void TheScope_KnowsEveryNodesRead_AndEachLoopsItem()
    {
        var (json, files) = ByteEquivalenceFixtures.ReadPackage("example-v12-constructs");
        var m = Read(json, files, "example-v12-constructs");

        Assert.Equal("node.tone", m.NodeReads["tone"].Path);
        Assert.Equal("\"tone_answer\"", m.NodeReads["tone"].Format.ToJsonString());
        Assert.True(m.NodeReads["tone"].Classifier);
        Assert.True(m.NodeReads["tone"].AlwaysValued);
        Assert.Equal("check.note_coverage", m.NodeReads["note_coverage"].Path);
        Assert.Equal("\"check_result\"", m.NodeReads["note_coverage"].Format.ToJsonString());

        // A body node reads the folder's item; a top-level node no item.
        var inLoop = m.Scope("letter_body");
        Assert.True(inLoop.ItemIsFolderItem);
        Assert.Equal("\"standards_item\"", inLoop.Item!.ToJsonString());
        Assert.Null(m.Scope("tone").Item);

        // An array input's element, and a node list's: the loop's item.value.
        var (sectionsJson, sectionsFiles) = ByteEquivalenceFixtures.ReadPackage("example-conditional-sections");
        var sections = Read(sectionsJson, sectionsFiles, "example-conditional-sections");
        Assert.Equal("object", (string?)sections.Scope("route").Item!["type"]);
        Assert.Contains("kind", sections.Scope("route").Item!["properties"]!.AsObject().Select(p => p.Key));
        Assert.False(sections.NodeReads["route"].AlwaysValued);   // it gained an empty branch
        Assert.True(sections.NodeReads["sections_draft"].AlwaysValued);
        Assert.False(sections.NodeReads["narrative_only"].AlwaysValued);

        var (nestedJson, nestedFiles) = ByteEquivalenceFixtures.ReadPackage("example-nested-note");
        var nested = Read(nestedJson, nestedFiles, "example-nested-note");
        Assert.Equal("node.outline", nested.NodeReads["outline"].Path);
        Assert.Contains("point", nested.Scope("draft_paragraph").Item!["properties"]!.AsObject().Select(p => p.Key));
        Assert.True(nested.Scope("refine").InWhile);
        Assert.True(nested.Scope("judge").InWhile);
        Assert.False(nested.Scope("plan").InWhile);
    }

    private static Migrated Read(string json, Dictionary<string, string> files, string package)
    {
        var (m, refusals) = PackageFormat.V31.Migration.Migrated.Read(json, files, MigrationFixture.Options(package));
        Assert.Empty(refusals);
        PackageFormat.V31.Migration.Migrate.Layout(m!);
        PackageFormat.V31.Migration.Migrate.Inputs(m!);
        PackageFormat.V31.Migration.Migrate.Nodes(m!);
        return m!;
    }

    [Fact]
    public void AConditionTheConverterRefuses_IsAHandEdit()
    {
        var result = Migrated("composer-sources");

        var (header, _) = Md(result, "nodes/topic_tally.md");
        const string text = "\"Topic section length: \" | string.append (node.topic_loop.content | string.size)";
        Assert.Equal(JsonValue.Create(text)!.ToJsonString(), header["expression"]!.ToJsonString());
        var edit = Assert.Single(result.HandEdits, e => e.Contains("nodes/topic_tally.md", StringComparison.Ordinal));
        Assert.Equal(
            $"Hand edit needed in nodes/topic_tally.md, expression: The condition '{text}' uses string.append, which has no JSON Logic form at 31: rewrite it by hand. The condition '{text}' uses string.size, which has no JSON Logic form at 31: rewrite it by hand.",
            edit);
        Assert.Contains(edit, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("S10-002", edit, "nodes/topic_tally.md"));
    }

    [Fact]
    public void AFlowConditionTheConverterRefuses_StaysAString_WithOneHandEdit()
    {
        var result = Migrated("composer-sources", root => Node(root, "plan_gate")["if"] = "input.include_plan == true && profile.name == \"x\"");

        var header = Json(result, "nodes/plan_gate/index.json");
        Assert.Equal(JsonValue.Create("input.include_plan == true && profile.name == \"x\"")!.ToJsonString(), header["if"]!.ToJsonString());
        var edit = Assert.Single(result.HandEdits, e => e.Contains("plan_gate", StringComparison.Ordinal));
        Assert.StartsWith("Hand edit needed in nodes/plan_gate/index.json, if: ", edit, StringComparison.Ordinal);
        V31Contract.AssertSentence(new SourceRefusal("S10-002", edit, "nodes/plan_gate/index.json"));
    }

    [Fact]
    public void ANotOnText_IsListed()
    {
        // 30 refuses ! on a text read, but not on a pipe it cannot type; at 31 the pipe is trim, a text.
        var result = Migrated("composer-sources", root => Node(root, "plan_gate")["if"] = "!(input.consult_draft | string.strip)");

        Assert.Equal(Compact("""{ "blank": [ { "trim": [ { "var": "input.consult_draft.content" } ] } ] }"""),
            Json(result, "nodes/plan_gate/index.json")["if"]!.ToJsonString());
        const string notice = "nodes/plan_gate/index.json, if: '!(input.consult_draft | string.strip)' became blank(trim(input.consult_draft.content)); it now also holds for empty and white-space-only text.";
        Assert.Equal([notice], result.Report.BlankConversions);
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-008", notice, ""));
    }

    [Theory]
    [InlineData("(node.plan_gate.content | string.strip) == \"\"", """{"blank":[{"var":"node.plan_gate.content"}]}""",
        "deliverables/single.md, if: 'trim(node.plan_gate.content) = \"\"' became blank(node.plan_gate.content); it now also holds when node.plan_gate.content is null.")]
    [InlineData("(node.plan_gate.content | string.strip) != \"\"", """{"!":[{"blank":[{"var":"node.plan_gate.content"}]}]}""",
        "deliverables/single.md, if: 'trim(node.plan_gate.content) ≠ \"\"' became not blank(node.plan_gate.content); it now no longer holds when node.plan_gate.content is null.")]
    [InlineData("(input.consult_draft | string.strip) == \"\"", """{"blank":[{"var":"input.consult_draft.content"}]}""", null)]
    public void ATrimComparedWithEmptyText_IsBlank_AndListedWhenItCanBeNull(string condition, string logic, string? notice)
    {
        // Part 05 § 7: a trimmed text compared with "" is blank. A node that did not run (plan_gate, an if whose test
        // failed) is null at 31, which blank holds, where 30 compared it as not empty: an expected difference (#1508), said (A10-050)
        // and listed beside A10-008. A text input not given read "" at 30, so its form answers as before, unsaid.
        var result = Migrated("composer-sources", root =>
            root["deliverables"]!.AsArray().OfType<JsonObject>().Single(d => (string?)d["id"] == "single")["if"] = condition);

        Assert.Equal(logic, Md(result, "deliverables/single.md").Header["if"]!.ToJsonString());
        Assert.DoesNotContain(result.HandEdits, e => e.Contains("deliverables/single.md", StringComparison.Ordinal));
        if (notice is null)
        {
            Assert.Empty(result.Report.BlankConversions);
            return;
        }

        Assert.Equal(notice, Assert.Single(result.Report.BlankConversions));
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-050", notice, ""));
    }

    [Fact]
    public void ATrimmedFieldOfAnInput_ComparedWithEmptyText_IsListed()
    {
        // Only a text input read whole read "" at 30 when not given. A field of an object input is null at 30 when it or
        // its object is absent (an unsupplied object input is an empty object), where 30's comparison is false and
        // blank(null) is true: said (A10-050), an expected difference (#1508).
        var result = Migrated("example-structured-intake", root =>
        {
            var patient = root["inputs"]!.AsArray().OfType<JsonObject>().Single(i => (string?)i["id"] == "patient");
            patient["fields"]!.AsArray().Add(new JsonObject { ["id"] = "name", ["label"] = "Name", ["type"] = "text" });
            root["deliverables"]!.AsArray().OfType<JsonObject>().Single(d => (string?)d["id"] == "note")["if"] = "(input.patient.name | string.strip) == \"\"";
        });

        Assert.Equal("""{"blank":[{"var":"input.patient.value.name"}]}""", Md(result, "deliverables/note.md").Header["if"]!.ToJsonString());
        const string notice = "deliverables/note.md, if: 'trim(input.patient.value.name) = \"\"' became blank(input.patient.value.name); it now also holds when input.patient.value.name is null.";
        Assert.Equal(notice, Assert.Single(result.Report.BlankConversions));
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-050", notice, ""));
    }

    [Fact]
    public void ASizeOfAListThatCanBeNull_IsSaid()
    {
        // The Task 4 ruling: an optional list input absent at 30 counted 0; 31's size(null) is null.
        var result = Migrated("composer-sources", root =>
        {
            root["inputs"]!.AsArray().OfType<JsonObject>().Single(i => (string?)i["id"] == "topics")["required"] = false;
            Node(root, "plan_gate")["if"] = "(input.topics | array.size) > 0";
        });

        const string notice = "nodes/plan_gate/index.json, if: size(input.topics.value) is null when input.topics.value is null, where 30 counted 0.";
        Assert.Contains(notice, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-027", notice, ""));

        // A list that always has a value is not said: section_count's plan always completes, and its sections are required.
        Assert.DoesNotContain(Migrated("example-nested-note").Notices, n => n.Contains("size(", StringComparison.Ordinal));
    }

    /// <summary>
    /// #1508 (comment 5, item 2): 30's <c>string.contains</c> on a list tested whether the list, written as text, held the
    /// text; 31's <c>in</c> on a list is membership, so the converter does not write it and the migration asks for a hand
    /// edit (S10-002, reason A10-073). On text it is still <c>in</c>, the needle first.
    /// </summary>
    [Fact]
    public void StringContainsOverAList_IsAHandEdit()
    {
        var list = Format("""{"type":"array","items":{"$ref":"markdown_block"}}""");
        var scope = new ConversionScope(
            new Dictionary<string, JsonNode>(StringComparer.Ordinal) { ["problems"] = list, ["reason"] = JsonValue.Create("markdown_block") },
            new Dictionary<string, ConversionRead>(StringComparer.Ordinal), null, false, false, MigrationFixture.Formats());

        var called = WorkflowConditionConverter.FromScriban("string.contains input.problems \"asthma\"", scope);
        var piped = WorkflowConditionConverter.FromScriban("input.problems | string.contains \"asthma\"", scope);
        var text = WorkflowConditionConverter.FromScriban("string.contains input.reason \"asthma\"", scope);

        Assert.Null(called.Logic);
        Assert.Equal(["A10-073"], called.NoticeIds);
        const string reason = "The condition 'string.contains input.problems \"asthma\"' uses string.contains on input.problems.value, a list, which 30 tested as a substring of the list written as text; rewrite it by hand.";
        Assert.Equal([reason], called.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-073", reason, ""));
        Assert.Null(piped.Logic);
        Assert.Equal(["A10-073"], piped.NoticeIds);
        Assert.Equal("""{"in":["asthma",{"var":"input.reason.content"}]}""", CanonicalJson.Write(text.Logic));

        // In a migration: the condition stays 30's text, with one hand edit whose reason is A10-073.
        const string condition = "string.contains input.topics \"asthma\"";
        var result = Migrated("composer-sources", root => Node(root, "plan_gate")["if"] = condition);
        Assert.Equal(JsonValue.Create(condition)!.ToJsonString(), Json(result, "nodes/plan_gate/index.json")["if"]!.ToJsonString());
        var edit = Assert.Single(result.HandEdits, e => e.Contains("plan_gate", StringComparison.Ordinal));
        Assert.Equal(
            $"Hand edit needed in nodes/plan_gate/index.json, if: The condition '{condition}' uses string.contains on input.topics.value, a list, which 30 tested as a substring of the list written as text; rewrite it by hand.",
            edit);
        V31Contract.AssertSentence(new SourceRefusal("S10-002", edit, "nodes/plan_gate/index.json"));

        static JsonNode Format(string json) => JsonNode.Parse(json)!;
    }

    /// <summary>
    /// #1508 (comment 5, item 2): in a migration, a size of a list that can be null is written with its null test, so it
    /// answers as 30 did, and A10-027 is still said; text compared with a literal becomes <c>in</c> on the input trimmed
    /// (#1508, 2026-11-26, item 6), said with A10-074, as is an item's text of an input's list
    /// (<c>composer-macros</c>' <c>section_close</c>).
    /// </summary>
    [Fact]
    public void ANullableSizeAndATextLiteral_AreWrittenAs30Meant_AndSaid()
    {
        var result = Migrated("composer-sources", root =>
        {
            root["inputs"]!.AsArray().OfType<JsonObject>().Single(i => (string?)i["id"] == "topics")["required"] = false;
            Node(root, "plan_gate")["if"] = "(input.topics | array.size) > 0 && input.consult_draft != \"none\"";
        });

        Assert.Equal(
            """{"and":[{"and":[{"!==":[{"var":"input.topics.value"},null]},{">":[{"size":[{"var":"input.topics.value"}]},0]}]},{"!":[{"in":[{"trim":[{"var":"input.consult_draft.content"}]},["none"]]}]}]}""",
            CanonicalJson.Write(Json(result, "nodes/plan_gate/index.json")["if"]));
        Assert.DoesNotContain(result.HandEdits, e => e.Contains("plan_gate", StringComparison.Ordinal));
        const string size = "nodes/plan_gate/index.json, if: size(input.topics.value) is null when input.topics.value is null, where 30 counted 0.";
        const string literal = "nodes/plan_gate/index.json, if: 'input.consult_draft.content ≠ \"none\"' became not (trim(input.consult_draft.content) in [\"none\"]); text is compared with a literal by in at 31, and an input's text is trimmed at both ends first, where 30 trimmed its end.";
        Assert.Contains(size, result.Notices);
        Assert.Contains(literal, result.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-027", size, ""));
        V31Contract.AssertSentence(new SourceRefusal("A10-074", literal, ""));

        // section_loop iterates input.sections, whose element's text 30 trimmed (per element, per field) as it trimmed
        // every input's.
        var macros = Migrated("composer-macros", _ => { });
        Assert.Equal("""{"!":[{"in":[{"trim":[{"var":"item.value.title"}]},["Plan"]]}]}""", CanonicalJson.Write(Md(macros, "macros/section_close.md").Header["if"]));
        const string item = "macros/section_close.md, if: 'item.value.title ≠ \"Plan\"' became not (trim(item.value.title) in [\"Plan\"]); text is compared with a literal by in at 31, and an input's text is trimmed at both ends first, where 30 trimmed its end.";
        Assert.Contains(item, macros.Notices);
        V31Contract.AssertSentence(new SourceRefusal("A10-074", item, ""));
    }

    /// <summary>
    /// #1508, 2026-11-26, item 6: an item of a node's list (model output, which 30 compared as it was) gets no trim (a
    /// fixture node's field is a string at 31, so it stays <c>!==</c>; the converter test pins a text field's case); an
    /// item of a list field of an outer loop's input item is an input's text, trimmed, as 30 trimmed it.
    /// </summary>
    [Fact]
    public void AnItemsText_IsTrimmedOnlyWhereTheListIsAnInputs()
    {
        // composer-sources' point_loop iterates node.outline.value.points, inside section_loop over node.plan.value.sections.
        var sources = Migrated("composer-sources", root =>
        {
            Node(root, "point_loop")["nodes"] = new JsonArray("point_gate");
            Node(root, "point_loop")["ret"] = "node.point_gate";
            root["nodes"]!.AsArray().Add(JsonNode.Parse("""{"id":"point_gate","label":"Points not on the plan","if":"item.value.heading != \"Plan\"","then":{"nodes":["draft_point"],"ret":"node.draft_point"}}"""));
        });
        // A node's list field of free text is a string at 31, compared by !== as written: no in, no trim, nothing said.
        Assert.Equal("""{"!==":[{"var":"item.value.heading"},"Plan"]}""", CanonicalJson.Write(Json(sources, "nodes/section_loop/point_loop/point_gate/index.json")["if"]));
        Assert.DoesNotContain(sources.Notices, n => n.Contains("item.value.heading", StringComparison.Ordinal) && n.Contains(" by in at 31", StringComparison.Ordinal));

        // composer-macros with a list of points on each section, and a loop over it inside a loop over the sections.
        var nested = Migrated(
            "composer-macros",
            root =>
            {
                var sections = root["inputs"]!.AsArray().OfType<JsonObject>().Single(i => (string?)i["id"] == "sections");
                sections["fields"]!.AsArray().Add(JsonNode.Parse("""{"id":"points","label":"Points","required":true,"type":"array","items":"text"}"""));
                root["deliverables"]![0]!["sources"]!.AsArray().Add("node.outline_loop");
                root["nodes"]!.AsArray().Add(JsonNode.Parse("""{"id":"outline_loop","label":"Outlines","for":"item in input.sections","nodes":["point_loop"],"ret":"node.point_loop"}"""));
                root["nodes"]!.AsArray().Add(JsonNode.Parse("""{"id":"point_loop","label":"Points","for":"item in item.value.points","nodes":["point_gate"],"ret":"node.point_gate"}"""));
                root["nodes"]!.AsArray().Add(JsonNode.Parse("""{"id":"point_gate","label":"Points not on the plan","if":"item.value != \"Plan\"","then":{"nodes":["point_note"],"ret":"node.point_note"}}"""));
                root["nodes"]!.AsArray().Add(JsonNode.Parse("""{"id":"point_note","label":"A point","format":"prose"}"""));
            },
            files => files["prompts/point_note.md"] = "Write the point {{ item.value }}.");
        var said = Assert.Single(nested.Notices, n => n.Contains("'item.value ≠ \"Plan\"' became", StringComparison.Ordinal));
        Assert.Equal("""{"!":[{"in":[{"trim":[{"var":"item.value"}]},["Plan"]]}]}""", CanonicalJson.Write(IfOf(nested, said)));
        Assert.EndsWith("became not (trim(item.value) in [\"Plan\"]); text is compared with a literal by in at 31, and an input's text is trimmed at both ends first, where 30 trimmed its end.", said, StringComparison.Ordinal);
        V31Contract.AssertSentence(new SourceRefusal("A10-074", said, ""));

        // The if of the file the notice names (its text up to ", if: ").
        static JsonNode? IfOf(Migration31Result result, string notice)
        {
            var file = notice[..notice.IndexOf(", if: ", StringComparison.Ordinal)];
            return file.EndsWith(".json", StringComparison.Ordinal) ? Json(result, file)["if"] : Md(result, file).Header["if"];
        }
    }

    /// <summary>
    /// #1508 (comment 5, item 2; Task 30 fix round 1): the usual "was it given?" gate on a text input, <c>!= ""</c>, is
    /// <c>x !== null and not (x in [""])</c>, said with A10-075, since 31 reads the input not given or blank as null where 30 read <c>""</c>;
    /// another comparison of an input's text with blank text (<c>lower(x) == ""</c>) is a hand edit (A10-076).
    /// </summary>
    [Fact]
    public void ATextInputComparedWithEmptyText_IsNullTested_AndAnyOtherIsAHandEdit()
    {
        var result = Migrated("composer-sources", root => Node(root, "plan_gate")["if"] = "input.consult_draft != \"\"");

        Assert.Equal(
            """{"and":[{"!==":[{"var":"input.consult_draft.content"},null]},{"!":[{"in":[{"var":"input.consult_draft.content"},[""]]}]}]}""",
            CanonicalJson.Write(Json(result, "nodes/plan_gate/index.json")["if"]));
        const string notice = "nodes/plan_gate/index.json, if: 'input.consult_draft.content ≠ \"\"' became input.consult_draft.content ≠ null and not (input.consult_draft.content in [\"\"]); 31 reads an input not given or blank as null, where 30 read \"\".";
        Assert.Contains(notice, result.Notices);
        Assert.DoesNotContain(result.HandEdits, e => e.Contains("plan_gate", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-075", notice, ""));

        const string lowered = "(string.downcase input.consult_draft) == \"\"";
        var edited = Migrated("composer-sources", root => Node(root, "plan_gate")["if"] = lowered);
        Assert.Equal(JsonValue.Create(lowered)!.ToJsonString(), Json(edited, "nodes/plan_gate/index.json")["if"]!.ToJsonString());
        var edit = Assert.Single(edited.HandEdits, e => e.Contains("plan_gate", StringComparison.Ordinal));
        Assert.Equal(
            $"Hand edit needed in nodes/plan_gate/index.json, if: The condition '{lowered}' compares lower(input.consult_draft.content), read from an input, with blank text, which 30 and 31 read differently when the text is blank or not given; rewrite it by hand.",
            edit);
        V31Contract.AssertSentence(new SourceRefusal("S10-002", edit, "nodes/plan_gate/index.json"));
    }

    [Fact]
    public void ASingleSnippetsIf_IsConverted_OrAHandEdit()
    {
        static Migration31Result WithIf(string condition) => Migrated("example-macros", _ => { }, files =>
            files["snippets/style.md"] = files["snippets/style.md"].Replace(
                "  \"label\": \"House style\"\n", $"  \"label\": \"House style\",\n  \"if\": {JsonSerializer.Serialize(condition)}\n"));

        var converted = WithIf("input.include_counselling == true");
        Assert.Equal(Compact("""{ "===": [ { "var": "input.include_counselling.value" }, true ] }"""),
            Md(converted, "snippets/style.md").Header["if"]!.ToJsonString());
        Assert.DoesNotContain(converted.HandEdits, e => e.Contains("snippets/style.md", StringComparison.Ordinal));

        var refused = WithIf("input.include_counselling == true && snippet.style.content != \"\"");
        Assert.Equal(JsonValue.Create("input.include_counselling == true && snippet.style.content != \"\"")!.ToJsonString(),
            Md(refused, "snippets/style.md").Header["if"]!.ToJsonString());
        var edit = Assert.Single(refused.HandEdits, e => e.Contains("snippets/style.md", StringComparison.Ordinal));
        Assert.StartsWith("Hand edit needed in snippets/style.md, if: The condition ", edit, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(MigrateLayoutTests.Packages), MemberType = typeof(MigrateLayoutTests))]
    public void EveryNodeFile_HasItsShape(string package)
    {
        var result = Migrated(package);
        var refusals = new List<SourceRefusal>();
        var checkedFiles = 0;

        foreach (var (path, text) in result.Files.Where(f => f.Key.StartsWith("nodes/", StringComparison.Ordinal) && f.Key != "nodes/index.json"))
        {
            var md = path.EndsWith(".md", StringComparison.Ordinal);
            var declaration = md ? JsonNode.Parse(FrontMatter.Split(text)!.Header)!.AsObject() : JsonNode.Parse(text)!.AsObject();
            var shape = ((string?)declaration["kind"]) switch
            {
                "agent" => SourceShapes.NodeAgent,
                "rendered" => SourceShapes.NodeRendered,
                "computed" => SourceShapes.NodeComputed,
                "for" => SourceShapes.FlowFor,
                "while" => SourceShapes.FlowWhile,
                "if" => SourceShapes.FlowIf,
                "case" => SourceShapes.FlowCase,
                var other => throw new Xunit.Sdk.XunitException($"{path}: kind {other}"),
            };
            Assert.Equal(md, shape != SourceShapes.FlowFor && shape != SourceShapes.FlowWhile && shape != SourceShapes.FlowIf && shape != SourceShapes.FlowCase);
            SourceMembers.Check(declaration, shape, shape.Name, path, refusals);
            Assert.Equal(shape.Members.Select(s => s.Name), declaration.Select(d => d.Key));
            checkedFiles++;
        }

        Assert.True(checkedFiles > 0);
        Assert.Empty(refusals);
    }

    /// <summary>The header <c>if</c> of <paramref name="path"/> in <paramref name="result"/>, compact (<c>null</c> written as null).</summary>
    private static string? IfOf(Migration31Result result, string path) => Md(result, path).Header["if"]?.ToJsonString();

    /// <summary>The A10-087 notice for <paramref name="file"/> gated by <paramref name="deliverables"/> (F-D6's words).</summary>
    private static string GateNotice(string file, params string[] deliverables) =>
        $"{file}, if: written so that the node runs only when deliverable {string.Join(" or ", deliverables)} applies, as 30 ran only what an applicable deliverable needed.";

    /// <summary>
    /// #1508 (2026-11-26, item 1; F-D1, F-D2, F-D6): 30 ran only what an applicable deliverable needed (its fire set), so a
    /// node only a deliverable with a condition needs ran only when that deliverable applied. 31 runs every node, so the
    /// migration writes the deliverable's <c>if</c> on each leaf of such a node: a <c>for</c> has no <c>if</c> member, so
    /// its body's leaves take it, and the loop's <c>index.json</c> is as before. Each gated file is said once (A10-087).
    /// </summary>
    [Fact]
    public void ANodeOnlyAConditionalDeliverableNeeds_GetsItsIf()
    {
        var result = Migrated("example-structured-intake");

        Assert.Equal(Compact("""{">=":[{"var":"input.patient.value.age"},65]}"""), IfOf(result, "deliverables/senior_review.md"));
        foreach (var (file, deliverable) in new[]
        {
            ("nodes/sections_senior_review_section/senior_review_section.md", "senior_review"),
            ("nodes/sections_long_stay_section/long_stay_section.md", "long_stay_summary"),
            ("nodes/prior_notes_index_note/index_note.md", "notes_index"),
        })
        {
            Assert.NotNull(IfOf(result, $"deliverables/{deliverable}.md"));
            Assert.Equal(IfOf(result, $"deliverables/{deliverable}.md"), IfOf(result, file));
            var notice = GateNotice(file, deliverable);
            Assert.Single(result.Notices, n => n == notice);
            Assert.Single(result.Notices, n => n.StartsWith(file + ", if: written so that", StringComparison.Ordinal));
            V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        }

        foreach (var loop in new[] { "sections_senior_review_section", "sections_long_stay_section", "prior_notes_index_note" })
        {
            var index = Json(result, $"nodes/{loop}/index.json");
            Assert.Equal(SourceShapes.FlowFor.Members.Select(s => s.Name), index.Select(member => member.Key));
            Assert.False(index.ContainsKey("if"));
        }
    }

    [Fact]
    public void ALoopsBodyLeaves_EachTakeTheGate()
    {
        var scope = Migrated("example-classifier-scope");
        foreach (var (file, deliverable) in new[]
        {
            ("nodes/plan_sections/plan_section.md", "plan"),
            ("nodes/letter_decline_letter/decline_letter.md", "decline_letter"),
            ("nodes/letter_information_request/information_request.md", "information_request"),
        })
        {
            Assert.Contains("node.scope.value.value", IfOf(scope, file), StringComparison.Ordinal);
            Assert.Equal(IfOf(scope, $"deliverables/{deliverable}.md"), IfOf(scope, file));
            Assert.Contains(GateNotice(file, deliverable), scope.Notices);
        }

        var documents = Migrated("example-conditional-documents");
        foreach (var (file, deliverable) in new[]
        {
            ("nodes/sections_consult_note_section/consult_note_section.md", "consult_note"),
            ("nodes/sections_progress_note_section/progress_note_section.md", "progress_note"),
        })
        {
            Assert.NotNull(IfOf(documents, file));
            Assert.Equal(IfOf(documents, $"deliverables/{deliverable}.md"), IfOf(documents, file));
        }
    }

    [Fact]
    public void AClassifierAndWhatADeliverablesConditionReads_AreNeverGated()
    {
        // F-D2: 30 always ran a classifier and what a condition reads, whatever the deliverables.
        Assert.Null(IfOf(Migrated("example-classifier-scope"), "nodes/scope.md"));

        // A node no classifier, read by a deliverable's condition: closing, which only pair (a condition) composes, is
        // gated; once tally's condition reads it, 30 ran it whatever the deliverables, and it is not.
        var gated = Migrated("composer-sources", root => DeliverableIf(root, "pair", "input.tone == \"formal\""));
        Assert.NotNull(IfOf(gated, "nodes/closing.md"));
        var read = Migrated("composer-sources", root =>
        {
            DeliverableIf(root, "pair", "input.tone == \"formal\"");
            DeliverableIf(root, "tally", "node.closing.content != \"\"");
        });
        Assert.Contains("node.closing", IfOf(read, "deliverables/tally.md"), StringComparison.Ordinal);
        Assert.Null(IfOf(read, "nodes/closing.md"));
    }

    [Fact]
    public void ANodeAnUnconditionalDeliverableNeeds_IsNotGated()
    {
        var result = Migrated("example-structured-intake");

        Assert.Null(IfOf(result, "nodes/sections_note_section/note_section.md"));
        Assert.Null(IfOf(result, "nodes/prior_notes_summarise_note/summarise_note.md"));
        Assert.DoesNotContain(result.Notices, n => n.StartsWith("nodes/sections_note_section/", StringComparison.Ordinal) && n.Contains("runs only when", StringComparison.Ordinal));
    }

    /// <summary>Sets deliverable <paramref name="id"/>'s 30 <c>if</c> in <paramref name="root"/>.</summary>
    internal static void DeliverableIf(JsonObject root, string id, string condition) =>
        root["deliverables"]!.AsArray().OfType<JsonObject>().Single(d => (string?)d["id"] == id)["if"] = condition;

    /// <summary>Removes deliverables <paramref name="ids"/> from <paramref name="root"/>.</summary>
    internal static void WithoutDeliverables(JsonObject root, params string[] ids)
    {
        var list = root["deliverables"]!.AsArray();
        foreach (var d in list.OfType<JsonObject>().Where(d => ids.Contains((string?)d["id"])).ToList())
            list.Remove(d);
    }

    [Fact]
    public void TwoConditionalDeliverables_GateTheirSharedNode_ByOr()
    {
        // opening is also a source of single and summary_then_opening, which have no condition; without them, pair and
        // topics_then_opening are the deliverables that need it, each with a condition on an input.
        var result = Migrated("composer-sources", root =>
        {
            WithoutDeliverables(root, "single", "summary_then_opening");
            DeliverableIf(root, "pair", "input.tone == \"formal\"");
            DeliverableIf(root, "topics_then_opening", "input.include_plan == true");
        });

        var pair = Md(result, "deliverables/pair.md").Header["if"]!;
        var topics = Md(result, "deliverables/topics_then_opening.md").Header["if"]!;
        Assert.Equal(new JsonObject { ["or"] = new JsonArray(pair.DeepClone(), topics.DeepClone()) }.ToJsonString(), IfOf(result, "nodes/opening.md"));
        Assert.Equal(pair.ToJsonString(), IfOf(result, "nodes/closing.md"));
        var notice = GateNotice("nodes/opening.md", "pair", "topics_then_opening");
        Assert.Single(result.Notices, n => n == notice);
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));

        // topics (no condition) needs topic_loop: its body is not gated.
        Assert.Null(IfOf(result, "nodes/topic_loop/topic_gate/draft_topic.md"));
    }

    [Fact]
    public void AHandEditedDeliverableCondition_GatesNothing()
    {
        // Converted, plan's condition gates plan_gate's leaf; refused by the converter (a hand edit), it gates nothing,
        // since nothing is joined to a condition not yet written (F-D2).
        var converted = Migrated("composer-sources", root => DeliverableIf(root, "plan", "input.tone == \"formal\""));
        Assert.NotNull(IfOf(converted, "nodes/plan_gate/draft_plan.md"));

        var refused = Migrated("composer-sources", root => DeliverableIf(root, "plan", "(input.consult_draft | string.upcase) == \"\""));
        Assert.Null(IfOf(refused, "nodes/plan_gate/draft_plan.md"));
        Assert.DoesNotContain(refused.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
    }

    // ---- #1549 (ruling 3, D16): the gates are derived from the migrated deliverables' conditions ---------------------

    /// <summary>The ruling's shape (<c>fixture-packages/edge-gated-leaf</c>): <c>urgent_letter</c> reads the case <c>urgent_plan</c> and the leaf <c>cover_note</c>.</summary>
    private const string GatedLeaf = "edge-gated-leaf";

    /// <summary>A6's term on <c>urgent_plan</c>, the whole migrated <c>if</c> of <c>urgent_letter</c>, which has no condition at 30.</summary>
    private const string UrgentPlanRan = """{"===":[{"var":"node.urgent_plan.state"},"completed"]}""";

    /// <summary>#1556 (ruling 4, D3): <c>urgent_plan</c>'s decision, true when the case takes its one branch: the classifier answered <c>urgent</c>.</summary>
    private const string TriageUrgent = """{"===":[{"var":"node.triage.value.value"},"urgent"]}""";

    /// <summary><see cref="WithARoutinePlan"/>'s <c>routine_plan</c>'s decision: the classifier answered <c>routine</c>.</summary>
    private const string TriageRoutine = """{"===":[{"var":"node.triage.value.value"},"routine"]}""";

    /// <summary>A10-095 (#1556, ruling 4, D5) for the deliverable <paramref name="file"/> and its sources <paramref name="reads"/> whose decision cannot be written.</summary>
    private static string NoDecisionNotice(string file, params string[] reads) =>
        $"In '{file}', whether the source {string.Join(", ", reads)} ran can't be written as a condition its nodes can read: the nodes it reaches run whenever the rest of the condition holds.";

    /// <summary>Adds the required boolean input <paramref name="id"/> to <paramref name="root"/>.</summary>
    private static void BooleanInput(JsonObject root, string id) =>
        root["inputs"]!.AsArray().Add(new JsonObject { ["id"] = id, ["label"] = "A choice", ["required"] = true, ["type"] = "boolean" });

    /// <summary>The 30 deliverable <paramref name="id"/> of <paramref name="root"/>.</summary>
    private static JsonObject Deliverable(JsonObject root, string id) =>
        root["deliverables"]!.AsArray().OfType<JsonObject>().Single(d => (string?)d["id"] == id);

    /// <summary>
    /// #1549 (ruling 3) and #1556 (ruling 4, D3, D4): 30 skipped <c>urgent_letter</c> when its source <c>urgent_plan</c>
    /// took no branch, so <c>cover_note</c>, which only it reads, did not run. The deliverable has no condition at 30: its
    /// migrated <c>if</c> is area 14's term alone, which reads the flow's state; the leaf's gate is that <c>if</c> with the
    /// term replaced by the flow's decision (the classifier answered the value its branch lists), which is known before
    /// the flow runs. With a condition at 30 too, the gate is 30's condition and the decision.
    /// </summary>
    [Fact]
    public void AGatedLeaf_ReadsTheSourceFlowsDecision_NotItsState()
    {
        var result = Migrated(GatedLeaf);

        Assert.Equal(UrgentPlanRan, IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/cover_note.md"));
        var notice = GateNotice("nodes/cover_note.md", "urgent_letter");
        Assert.Equal("nodes/cover_note.md, if: written so that the node runs only when deliverable urgent_letter applies, as 30 ran only what an applicable deliverable needed.", notice);
        Assert.Single(result.Notices, n => n == notice);
        Assert.Single(result.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        Assert.DoesNotContain(result.Notices, n => n.Contains("can't be written as a condition", StringComparison.Ordinal));
        Assert.Empty(NodesThatReadAState(result));
        Assert.Empty(MigratedPackagesTests.PublishAtTheEngine(result));

        var conditioned = Migrated(GatedLeaf, root =>
        {
            BooleanInput(root, "send_letter");
            DeliverableIf(root, "urgent_letter", "input.send_letter == true");
        });
        var written = IfOf(conditioned, "deliverables/urgent_letter.md");
        Assert.Equal($$"""{"and":[{"===":[{"var":"input.send_letter.value"},true]},{{UrgentPlanRan}}]}""", written);
        Assert.Equal($$"""{"and":[{"===":[{"var":"input.send_letter.value"},true]},{{TriageUrgent}}]}""", IfOf(conditioned, "nodes/cover_note.md"));
        Assert.Single(conditioned.Notices, n => n == notice);
    }

    [Fact]
    public void ANodeWhoseEveryReaderIsGated_GetsTheOrOfTheirConditions()
    {
        // urgent_copy, with a condition of its own, reads cover_note too: both readers are gated, so the leaf runs when
        // either applies, in 30's order.
        void WithACopy(JsonObject root)
        {
            BooleanInput(root, "send_copy");
            root["deliverables"]!.AsArray().Add(new JsonObject
            {
                ["id"] = "urgent_copy",
                ["label"] = "Urgent copy",
                ["sources"] = new JsonArray("node.cover_note"),
                ["if"] = "input.send_copy == true",
            });
        }

        var result = Migrated(GatedLeaf, WithACopy);

        const string copy = """{"===":[{"var":"input.send_copy.value"},true]}""";
        Assert.Equal(UrgentPlanRan, IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal(copy, IfOf(result, "deliverables/urgent_copy.md"));
        Assert.Equal($$"""{"or":[{{TriageUrgent}},{{copy}}]}""", IfOf(result, "nodes/cover_note.md"));
        var notice = GateNotice("nodes/cover_note.md", "urgent_letter", "urgent_copy");
        Assert.Single(result.Notices, n => n == notice);
        Assert.Single(result.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));

        // Every reader: once summary_note, which always applies, reads it too, 30 ran it whatever the others, and so does 31.
        var always = Migrated(GatedLeaf, root =>
        {
            WithACopy(root);
            Deliverable(root, "summary_note")["sources"]!.AsArray().Add("node.cover_note");
        });
        Assert.Null(IfOf(always, "nodes/cover_note.md"));
        Assert.DoesNotContain(always.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
    }

    /// <summary>
    /// Review Focus 5: a migrated <c>if</c> reads its source flow's own state (A6's term), and a node a deliverable's
    /// condition reads always runs, with its subtree: the flow's leaves are not gated by the state of the flow they are in.
    /// </summary>
    [Fact]
    public void AFlowsOwnLeaves_AreNotGatedByItsState()
    {
        var result = Migrated(GatedLeaf);

        Assert.Equal(UrgentPlanRan, IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Null(IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.False(Json(result, "nodes/urgent_plan/index.json").ContainsKey("if"));
        Assert.Null(IfOf(result, "nodes/triage.md"));
        Assert.DoesNotContain(result.Notices, n => n.StartsWith("nodes/urgent_plan/", StringComparison.Ordinal) && n.Contains("runs only when", StringComparison.Ordinal));

        // A deliverable whose only source is the flow (edge-no-branch's plan over plan_gate): nothing is gated.
        var alone = Migrated("edge-no-branch");
        Assert.Equal("""{"===":[{"var":"node.plan_gate.state"},"completed"]}""", IfOf(alone, "deliverables/plan.md"));
        Assert.Null(IfOf(alone, "nodes/plan_gate/plan_note.md"));
        Assert.DoesNotContain(alone.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
    }

    /// <summary>
    /// <see cref="GatedLeaf"/> with what reads a newly gated leaf: <c>cover_facts</c> (an object, which only
    /// <c>cover_note</c>'s prompt reads, by a member) and, unless <paramref name="promptOnly"/>, the macro
    /// <c>cover_line</c> the engine places after <c>cover_note</c>'s reply when a member of it is not empty, and the check
    /// <c>letter_coverage</c> on <c>urgent_letter</c>, over two <c>concept_list</c> leaves. With <paramref name="at30"/>,
    /// <c>urgent_letter</c> has that condition at 30.
    /// </summary>
    private static Migration31Result WithReadsOfTheGatedLeaf(string? at30 = null, bool promptOnly = false) => Migrated(GatedLeaf, root =>
    {
        root["formats"] = new JsonArray(new JsonObject { ["id"] = "cover", ["file"] = "formats/cover.json" });
        var nodes = root["nodes"]!.AsArray();
        nodes.Add(new JsonObject { ["id"] = "cover_facts", ["label"] = "Reading the urgency", ["format"] = "cover", ["onInvalid"] = "fail" });
        if (at30 is not null)
            DeliverableIf(root, "urgent_letter", at30);
        if (promptOnly)
            return;

        root["macros"] = new JsonArray("cover_line");
        Node(root, "cover_note")["macros"] = new JsonArray(new JsonObject { ["id"] = "cover_line", ["at"] = "after" });
        nodes.Add(new JsonObject { ["id"] = "extract_input_terms", ["label"] = "Extracting the draft's terms", ["format"] = "concept_list", ["onInvalid"] = "fail" });
        nodes.Add(new JsonObject { ["id"] = "extract_cover_terms", ["label"] = "Extracting the cover note's terms", ["format"] = "concept_list", ["onInvalid"] = "fail" });
        nodes.Add(new JsonObject
        {
            ["id"] = "letter_coverage",
            ["label"] = "Letter coverage check",
            ["format"] = "terms_subset",
            ["with"] = new JsonObject
            {
                ["of"] = "node.extract_cover_terms",
                ["in"] = "node.extract_input_terms",
                ["failWith"] = "The cover note names a clinical term the draft does not.",
            },
            ["onInvalid"] = "fail",
        });
        Deliverable(root, "urgent_letter")["check"] = "node.letter_coverage";
    }, files =>
    {
        files["formats/cover.json"] = """
            {
              "type": "object",
              "producer": "custom",
              "outputMacros": false,
              "description": "How urgent the referral is, in one line.",
              "schema": {
                "type": "object",
                "additionalProperties": false,
                "required": ["line"],
                "properties": { "line": { "type": "string" } }
              }
            }
            """;
        files["prompts/cover_facts.md"] = "Say how urgent this referral is, in one line.\n{{ input.consult_draft }}\n";
        files["prompts/cover_note.md"] = "Write a short cover note for an urgent letter from these problem paragraphs.\n{{ node.problem_loop.content }}\nUrgency: {{ node.cover_facts.value.line }}\n";
        if (promptOnly)
            return;

        files["macros/cover_line.md"] = "{\n  \"label\": \"Cover line\",\n  \"if\": \"node.cover_facts.value.line != \\\"\\\"\"\n}\nEnclosed with the urgent letter (fictional).\n";
        files["prompts/extract_input_terms.md"] = "Extract the clinical terms as concept-list JSON: {{ input.consult_draft }}\n";
        files["prompts/extract_cover_terms.md"] = "Extract the clinical terms as concept-list JSON: {{ node.cover_note.content }}\n";
    });

    /// <summary>
    /// The passes that read the gated set run on the final one: a prompt (<c>Templates</c>), a macro's condition
    /// (<c>Macros</c>) and a check (<c>Checks</c>) that read a leaf gated by the migrated condition alone are written exactly
    /// as they are for a leaf 30's own condition gates: the prompt's member read inside its null guard (R17), the macro's
    /// condition as typed over a value that can be null, and the check's operands, which can be null and so do not type as
    /// <c>concept_list</c>, left as 30 wrote them with their hand edit (as for any gated deliverable with a check, since
    /// #1508). No member is read through a value that can be null (A11-009), and with the prompt alone the package publishes.
    /// </summary>
    [Fact]
    public void ANewlyGatedLeafsReads_AreGuarded()
    {
        var result = WithReadsOfTheGatedLeaf();

        Assert.Equal(UrgentPlanRan, IfOf(result, "deliverables/urgent_letter.md"));
        foreach (var leaf in new[] { "cover_note", "cover_facts", "extract_input_terms", "extract_cover_terms" })
        {
            Assert.Equal(TriageUrgent, IfOf(result, $"nodes/{leaf}.md"));
            Assert.Single(result.Notices, n => n == GateNotice($"nodes/{leaf}.md", "urgent_letter"));
        }

        const string guarded = "Urgency: {{ if node.cover_facts.value }}{{ node.cover_facts.value.line }}{{ end }}\n";
        Assert.Contains(guarded, Md(result, "nodes/cover_note.md").Body, StringComparison.Ordinal);
        Assert.Equal("""{"!==":[{"var":"node.cover_facts.value.line"},""]}""", IfOf(result, "macros/cover_line.md"));
        Assert.Equal(
            """{"terms_subset":["node.extract_cover_terms.value","node.extract_input_terms.value","The cover note names a clinical term the draft does not."]}""",
            Md(result, "checks/letter_coverage.md").Header["expression"]!.ToJsonString());
        Assert.Equal(
            [
                "Hand edit needed in macros/cover_line.md, instruction: macro 'cover_line' was placed after the reply by the engine; say in its instruction where the model writes its marker.",
                "Hand edit needed in checks/letter_coverage.md, expression: Computed node 'node.extract_cover_terms.value' yields concept_list | null; it declares concept_list.",
                "Hand edit needed in checks/letter_coverage.md, expression: Computed node 'node.extract_input_terms.value' yields concept_list | null; it declares concept_list.",
            ],
            result.HandEdits);
        Assert.All(result.HandEdits, e => V31Contract.AssertSentence(new SourceRefusal("S10-002", e, "")));

        // As for leaves that 30's own condition gates: but for the condition itself, the same files, notices and hand
        // edits; and the source flow's own leaf, which with a condition at 30 takes that condition (the if without the term
        // on its flow) and with none always runs.
        var at30 = WithReadsOfTheGatedLeaf("node.triage.value == \"urgent\"");
        var gate30 = IfOf(at30, "deliverables/urgent_letter.md")!;
        const string urgent = """{"===":[{"var":"node.triage.value.value"},"urgent"]}""";
        const string flowLeaf = "nodes/urgent_plan/urgent_plan_text.md";
        Assert.Equal($$"""{"and":[{{urgent}},{{UrgentPlanRan}}]}""", gate30);
        Assert.Equal((null, urgent), (IfOf(result, flowLeaf), IfOf(at30, flowLeaf)));
        Assert.Equal(result.Files.Keys.Order(StringComparer.Ordinal), at30.Files.Keys.Order(StringComparer.Ordinal));
        // The deliverable's if is 30's condition and the term; a gated leaf's is 30's condition and the flow's decision
        // (here the same test twice, each as written), where with no condition at 30 it is the decision alone.
        var leaf30 = $$"""{"and":[{{urgent}},{{TriageUrgent}}]}""";
        Assert.Equal(leaf30, IfOf(at30, "nodes/cover_note.md"));
        foreach (var path in result.Files.Keys.Where(path => path != flowLeaf))
        {
            Assert.Equal(
                result.Files[path],
                at30.Files[path].Replace(gate30, UrgentPlanRan, StringComparison.Ordinal).Replace(leaf30, TriageUrgent, StringComparison.Ordinal));
        }

        Assert.Equal(result.Notices, at30.Notices.Where(n => n != GateNotice(flowLeaf, "urgent_letter")));
        Assert.Equal(result.HandEdits, at30.HandEdits);

        // What publish refuses is what the hand edits name, never a member read through a null value.
        Assert.Equal(["A04-001", "A04-001"], MigratedPackagesTests.PublishAtTheEngine(result).Select(r => r.Id));

        // The prompt alone: no hand edit, and the migrated package publishes.
        var prompt = WithReadsOfTheGatedLeaf(promptOnly: true);
        Assert.Contains(guarded, Md(prompt, "nodes/cover_note.md").Body, StringComparison.Ordinal);
        Assert.Equal(TriageUrgent, IfOf(prompt, "nodes/cover_facts.md"));
        Assert.Empty(prompt.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(prompt);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
    }

    /// <summary>
    /// D16: the passes run again on the final gate set, on a fresh working set each time, so each notice and hand edit is
    /// said once, in pass order, and a second migration of the same package gives the same files and says the same.
    /// </summary>
    [Fact]
    public void ThePassesThatRanAgain_SayNothingTwice_AndMigratingTwiceWritesNothingMore()
    {
        foreach (var migrate in new Func<Migration31Result>[]
        {
            () => Migrated(GatedLeaf),
            () => WithReadsOfTheGatedLeaf(),
            () => Migrated("example-structured-intake"),
            // #1556 (ruling 4): two source flows, each gated by the other's decision; and a source with no decision (A10-095).
            () => Migrated(GatedLeaf, WithTwoSourceFlows(), ExtraPlanPrompt),
            () => Migrated(GatedLeaf, WithAnExtraLetter(Refused30, at30: true), ExtraLetterPrompts),
        })
        {
            var first = migrate();
            var second = migrate();

            Assert.Contains(first.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));
            Assert.Equal(first.Notices.Distinct(StringComparer.Ordinal), first.Notices);
            Assert.Equal(first.HandEdits.Distinct(StringComparer.Ordinal), first.HandEdits);
            Assert.Equal(first.Notices, second.Notices);
            Assert.Equal(first.HandEdits, second.HandEdits);
            Assert.Equal(first.ManifestJson, second.ManifestJson);
            Assert.Equal(first.Files.OrderBy(f => f.Key, StringComparer.Ordinal), second.Files.OrderBy(f => f.Key, StringComparer.Ordinal));
        }

        // The notices of the ruling's shape, each once, in pass order.
        const string gated = "nodes/cover_note.md, if: written so that the node runs only when deliverable urgent_letter applies, as 30 ran only what an applicable deliverable needed.";
        const string skipped = "deliverables/urgent_letter.md, if: written to skip the deliverable when a source did not run (node.urgent_plan), as 30 skipped it.";
        Assert.Equal([gated, skipped], Migrated(GatedLeaf).Notices.Where(n => n.Contains(", if: written ", StringComparison.Ordinal)));
        V31Contract.AssertSentence(new SourceRefusal("A10-087", gated, ""));
        V31Contract.AssertSentence(new SourceRefusal("A10-079", skipped, ""));
    }

    // ---- #1549 (ruling 14, D16): the gate rule covers area 12's edges (PR #1539, For the owner 8) ---------------------

    /// <summary>The prompts one scenario's runs sent that the other did not (the comparison's sites), the 30 capture and the 31 run.</summary>
    private sealed record Ran(IReadOnlyList<string> Only30, IReadOnlyList<string> Only31, JsonObject Capture, OfflineResult Run);

    /// <summary>The name the constructed scenarios run under.</summary>
    private const string Constructed = "constructed";

    /// <summary>The comparison's site of the prompt 31 sends at row <paramref name="key"/>.</summary>
    private static string PromptSite(string key) => $"{GatedLeaf}/{Constructed}#prompts/{key}";

    /// <summary><see cref="GatedLeaf"/>'s scenario <paramref name="scenario"/> (<c>no-branch</c>, <c>branch-taken</c>), changed by <paramref name="change"/>.</summary>
    private static JsonObject ScenarioOf(string scenario, Action<JsonObject> change)
    {
        var json = EquivalenceFixture.Scenario(GatedLeaf, scenario);
        change(json);
        return json;
    }

    /// <summary>The 30 package <paramref name="package"/> run on <paramref name="scenario"/> by the real engine (<see cref="CaptureRun"/>), as a capture.</summary>
    private static async Task<JsonObject> RunAt30(WorkflowPackage package, JsonObject scenario)
    {
        var run = await CaptureRun.StartAsync(package, CaptureScenario.Read(scenario.ToJsonString()));
        var capture = JsonNode.Parse(PackageCapture.Write(GatedLeaf, null, Constructed, run))!.AsObject();
        Assert.Equal("Completed", (string?)capture["status"]);
        return capture;
    }

    /// <summary>
    /// <see cref="GatedLeaf"/> reshaped, run on <paramref name="scenario"/> at 30 by the real engine (<see cref="RunAt30"/>)
    /// and, migrated (<paramref name="edit"/> making its hand edits), at 31 offline on the request the comparison builds from
    /// that capture (<see cref="Equivalence.RequestFor"/>: 30's replies, and a generated one for a node 30 never ran).
    /// </summary>
    private static async Task<Ran> RunAt30And31(
        JsonObject scenario, Action<JsonObject> reshape, Action<Dictionary<string, string>>? change = null, Func<Migration31Result, Migration31Result>? edit = null)
    {
        var (json, files) = Reshaped(GatedLeaf, reshape, change);
        var capture = await RunAt30(ByteEquivalenceFixtures.Load(GatedLeaf, json, files), scenario);

        var migrated = WorkflowPackageMigration30To31.Migrate(json, files, MigrationFixture.Options(GatedLeaf));
        Assert.True(migrated.Succeeded, string.Join("\n", migrated.Refusals));
        migrated = edit?.Invoke(migrated) ?? migrated;
        var (refusals, compiled) = CompiledPackage.Publish(MigratedPackagesTests.Upload(migrated), V31Contract.PublishedTypes(), CompiledGoldenTests.Fixed);
        Assert.True(compiled != null, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
        var (plan, refusal) = RunPlan.Build(compiled!.Resolve, compiled.ResolveHash, compiled.LockHash, null);
        Assert.True(plan != null, refusal?.Sentence);
        var request = Equivalence.RequestFor(scenario, capture, migrated, plan!);
        var run = await OfflineRun.RunAsync(plan!, request);
        var texts = Equivalence.Compare(GatedLeaf, Constructed, capture, run, migrated, plan!, request);
        Assert.True(texts.Single(t => t.Site.EndsWith("#status", StringComparison.Ordinal)).Equal);

        var prompts = texts.Where(t => t.Site.Contains("#prompts", StringComparison.Ordinal)).ToList();
        return new Ran(
            [.. prompts.Where(t => t.OldHash != Equivalence.EmptyHash && t.NewHash == Equivalence.EmptyHash).Select(t => t.Site)],
            [.. prompts.Where(t => t.OldHash == Equivalence.EmptyHash && t.NewHash != Equivalence.EmptyHash).Select(t => t.Site)],
            capture,
            run);
    }

    /// <summary>The 30 keys of the prompts <paramref name="capture"/> holds, in order.</summary>
    private static List<string?> Asked30(JsonObject capture) => [.. capture["prompts"]!.AsArray().Select(p => (string?)p!["key"])];

    /// <summary>The state of row <paramref name="key"/> in <paramref name="run"/>, each instance's in order (an item's <c>:</c>, a pass's <c>#</c>).</summary>
    private static List<RowState> States(OfflineResult run, string key) =>
        [.. run.Rows.Where(r => r.Key == key || r.Key.StartsWith(key + ":", StringComparison.Ordinal) || r.Key.StartsWith(key + "#", StringComparison.Ordinal)).Select(r => r.State)];

    /// <summary>The migrated offer condition of <see cref="WithAReminder"/>'s macro.</summary>
    private const string ReminderOffered = """{"===":[{"var":"input.send_reminder.value"},true]}""";

    /// <summary>The <c>if</c> that reads judgement node <paramref name="key"/>'s answer.</summary>
    private static string Answer(string key) => $$"""{"===":[{"var":"{{key}}.value.answer"},true]}""";

    /// <summary>
    /// <see cref="GatedLeaf"/> with the macro <c>cover_reminder</c>, offered when the boolean input <c>send_reminder</c> holds,
    /// whose instruction leaves the choice to the model (so 31 asks a judgement node first, R13). <see cref="ReminderPlaced"/>
    /// places it.
    /// </summary>
    private static void WithAReminder(JsonObject root)
    {
        BooleanInput(root, "send_reminder");
        root["macros"] = new JsonArray("cover_reminder");
    }

    /// <summary><c>cover_reminder</c>'s file, the macro placed by <c>cover_note</c>'s prompt and, with <paramref name="bySummary"/>, by <c>summary</c>'s, which always runs.</summary>
    private static Action<Dictionary<string, string>> ReminderPlaced(bool bySummary = false) => files =>
    {
        files["macros/cover_reminder.md"] =
            "{\n  \"label\": \"Review reminder\",\n  \"instruction\": \"If the cover note names a review, write the reminder at its end; otherwise nothing.\",\n"
            + "  \"if\": \"input.send_reminder == true\"\n}\nPlease book the review with Sample Oncology Clinic (fictional).\n";
        files["prompts/cover_note.md"] += "{{ macro.cover_reminder.prompt }}\n";
        if (bySummary)
            files["prompts/summary.md"] += "{{ macro.cover_reminder.prompt }}\n";
    };

    /// <summary>The judgement's question written (A10-077's hand edit), so the migrated package publishes.</summary>
    private static Migration31Result Asked(Migration31Result result)
    {
        const string file = "nodes/cover_reminder_applies.md";
        Assert.Contains(result.HandEdits, e => e.StartsWith($"Hand edit needed in {file}, body:", StringComparison.Ordinal));
        return result with { Files = new Dictionary<string, string>(result.Files, StringComparer.Ordinal) { [file] = result.Files[file] + "Does the cover note name a review?\n" } };
    }

    /// <summary>The id listed just before <paramref name="id"/> in <c>nodes/index.json</c> of <paramref name="result"/>.</summary>
    private static string Before(Migration31Result result, string id)
    {
        var items = Json(result, "nodes/index.json")["items"]!.AsArray().Select(i => (string)i!).ToList();
        return items[items.IndexOf(id) - 1];
    }

    /// <summary>
    /// Ruling 14 (D16): 30's model chose a macro inside the placing prompt, so where the placing node did not run 30 made no
    /// choice. The judgement node R13 writes beside it is gated with it: its <c>if</c> is the macro's offer <c>if</c> and the
    /// placing node's gate (the macro's own <c>if</c> stays the offer and the answer). With no branch taken, 30 sent
    /// <c>cover_note</c> no prompt, and 31 asks no judgement; with the branch taken, 31 asks it beside <c>cover_note</c>.
    /// R13 writes one judgement per placing node, so each takes its own placer's gate: one beside a prompt that always runs
    /// is not gated.
    /// </summary>
    [Fact]
    public async Task TheAppliesJudgementOfAGatedPrompt_IsGatedWithIt()
    {
        var result = Migrated(GatedLeaf, WithAReminder, ReminderPlaced());
        Assert.Equal("cover_reminder_applies", Before(result, "cover_note"));
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/cover_note.md"));
        Assert.Equal($$"""{"and":[{{ReminderOffered}},{{TriageUrgent}}]}""", IfOf(result, "nodes/cover_reminder_applies.md"));
        Assert.Equal($$"""{"and":[{{ReminderOffered}},{{Answer("node.cover_reminder_applies")}}]}""", IfOf(result, "macros/cover_reminder.md"));
        Assert.Single(result.Notices, n => n.Contains("runs only when", StringComparison.Ordinal));

        var none = await RunAt30And31(ScenarioOf("no-branch", s => s["inputs"]!["send_reminder"] = true), WithAReminder, ReminderPlaced(), Asked);
        Assert.Empty(none.Only30);
        Assert.Empty(none.Only31);
        Assert.Equal([RowState.Skipped], States(none.Run, "node.cover_reminder_applies"));

        var taken = await RunAt30And31(ScenarioOf("branch-taken", s => s["inputs"]!["send_reminder"] = true), WithAReminder, ReminderPlaced(), Asked);
        Assert.Empty(taken.Only30);
        Assert.Equal([PromptSite("node.cover_reminder_applies")], taken.Only31);

        // Two placing prompts: summary's judgement keeps the offer alone; cover_note's takes cover_note's gate too.
        var two = Migrated(GatedLeaf, WithAReminder, ReminderPlaced(bySummary: true));
        Assert.Equal(ReminderOffered, IfOf(two, $"nodes/{Before(two, "summary")}.md"));
        Assert.Equal($$"""{"and":[{{ReminderOffered}},{{TriageUrgent}}]}""", IfOf(two, $"nodes/{Before(two, "cover_note")}.md"));
    }

    /// <summary>
    /// Ruling 14: the judgement's own offer <c>if</c> still comes first. With the branch taken <c>cover_note</c> runs, but the
    /// reminder is not offered: 30's model was offered no macro, and 31 asks no judgement.
    /// </summary>
    [Fact]
    public async Task TheMacrosOfferIf_WhenFalse_StillSkipsTheJudgement()
    {
        var taken = await RunAt30And31(ScenarioOf("branch-taken", s => s["inputs"]!["send_reminder"] = false), WithAReminder, ReminderPlaced(), Asked);

        Assert.Empty(taken.Only30);
        Assert.Empty(taken.Only31);
        Assert.Equal([RowState.Completed], States(taken.Run, "node.cover_note"));
        Assert.Equal([RowState.Skipped], States(taken.Run, "node.cover_reminder_applies"));
    }

    /// <summary>
    /// The final review's ruling on #1549's ruling 3, and #1556 (ruling 4, D4): a source flow whose state the migrated
    /// <c>if</c> reads only through area 14's term (A10-079) does not always run for that. Its own leaves take the <c>if</c>
    /// as written without the flow's own decision (the flow already decides them), which leaves 30's converted condition,
    /// so no leaf is gated by the state of the flow it is in; a leaf outside the flow takes 30's condition and the flow's
    /// decision. With the condition false and the branch taken, 30 sent neither prompt and 31 sends none; with it true,
    /// both send both.
    /// </summary>
    [Fact]
    public async Task ASourceFlowOfAConditionalDeliverable_TakesItsConditionWithoutItsOwnDecision()
    {
        static void Conditioned(JsonObject root)
        {
            BooleanInput(root, "send_letter");
            DeliverableIf(root, "urgent_letter", "input.send_letter == true");
        }

        const string at30 = """{"===":[{"var":"input.send_letter.value"},true]}""";
        var result = Migrated(GatedLeaf, Conditioned);
        Assert.Equal($$"""{"and":[{{at30}},{{UrgentPlanRan}}]}""", IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal(at30, IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Equal($$"""{"and":[{{at30}},{{TriageUrgent}}]}""", IfOf(result, "nodes/cover_note.md"));
        Assert.False(Json(result, "nodes/urgent_plan/index.json").ContainsKey("if"));
        Assert.Null(IfOf(result, "nodes/triage.md"));
        foreach (var file in new[] { "nodes/urgent_plan/urgent_plan_text.md", "nodes/cover_note.md" })
        {
            var notice = GateNotice(file, "urgent_letter");
            Assert.Single(result.Notices, n => n == notice);
            V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        }

        Assert.Equal(2, result.Notices.Count(n => n.Contains("runs only when", StringComparison.Ordinal)));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));

        // The condition false, the branch taken: 30 ran neither the flow's leaf nor cover_note.
        var unsent = await RunAt30And31(ScenarioOf("branch-taken", s =>
        {
            s["inputs"]!["send_letter"] = false;
            s["outputs"]!.AsObject().Remove("urgent_plan_text");
            s["outputs"]!.AsObject().Remove("cover_note");
        }), Conditioned);
        Assert.DoesNotContain("urgent_plan_text", Asked30(unsent.Capture));
        Assert.DoesNotContain("cover_note", Asked30(unsent.Capture));
        Assert.Empty(unsent.Only30);
        Assert.Empty(unsent.Only31);
        Assert.Equal([RowState.Skipped], States(unsent.Run, "node.urgent_plan.urgent_plan_text"));
        Assert.Equal([RowState.Skipped], States(unsent.Run, "node.cover_note"));

        // The condition true, the branch taken: both send both.
        var sent = await RunAt30And31(ScenarioOf("branch-taken", s => s["inputs"]!["send_letter"] = true), Conditioned);
        Assert.Contains("urgent_plan_text", Asked30(sent.Capture));
        Assert.Contains("cover_note", Asked30(sent.Capture));
        Assert.Empty(sent.Only30);
        Assert.Empty(sent.Only31);
        Assert.Equal([RowState.Completed], States(sent.Run, "node.urgent_plan.urgent_plan_text"));
        Assert.Equal([RowState.Completed], States(sent.Run, "node.cover_note"));
    }

    /// <summary><see cref="GatedLeaf"/> with a second case over <c>triage</c>, <c>routine_plan</c>, whose one branch (<c>routine</c>) drafts <c>routine_plan_text</c>.</summary>
    private static void WithARoutinePlan(JsonObject root)
    {
        var nodes = root["nodes"]!.AsArray();
        nodes.Add(new JsonObject
        {
            ["id"] = "routine_plan",
            ["label"] = "The plan, when the referral is routine",
            ["case"] = "node.triage.value",
            ["branches"] = new JsonArray(new JsonObject
            {
                ["when"] = new JsonArray("routine"),
                ["nodes"] = new JsonArray("routine_plan_text"),
                ["ret"] = "node.routine_plan_text",
            }),
        });
        nodes.Add(new JsonObject { ["id"] = "routine_plan_text", ["label"] = "Drafting the routine plan", ["format"] = "prose" });
    }

    /// <summary><see cref="WithARoutinePlan"/>'s prompt.</summary>
    private static void RoutinePlanPrompt(Dictionary<string, string> files) =>
        files["prompts/routine_plan_text.md"] = "Write the plan for a routine referral from this draft.\n{{ input.consult_draft }}\n";

    /// <summary>
    /// <see cref="GatedLeaf"/> with the <c>if</c> <c>extra_plan</c> (<c>composer-sources</c>' <c>plan_gate</c>: no
    /// <c>else</c>), which drafts <c>extra_plan_text</c> when <paramref name="condition"/> holds: by default, the required
    /// boolean input <c>include_extra</c>.
    /// </summary>
    private static void WithAnExtraPlan(JsonObject root, string condition = "input.include_extra == true")
    {
        BooleanInput(root, "include_extra");
        var nodes = root["nodes"]!.AsArray();
        nodes.Add(new JsonObject
        {
            ["id"] = "extra_plan",
            ["label"] = "The extra plan, when asked for",
            ["if"] = condition,
            ["then"] = new JsonObject { ["nodes"] = new JsonArray("extra_plan_text"), ["ret"] = "node.extra_plan_text" },
        });
        nodes.Add(new JsonObject { ["id"] = "extra_plan_text", ["label"] = "Drafting the extra plan", ["format"] = "prose" });
    }

    /// <summary><see cref="WithAnExtraPlan"/>'s prompt.</summary>
    private static void ExtraPlanPrompt(Dictionary<string, string> files) =>
        files["prompts/extra_plan_text.md"] = "Write the extra plan for this draft.\n{{ input.consult_draft }}\n";

    /// <summary><see cref="WithAnExtraPlan"/>'s decision as the converter writes its rule, and area 14's term on its state.</summary>
    private const string IncludeExtra = """{"===":[{"var":"input.include_extra.value"},true]}""";

    private const string ExtraPlanRan = """{"===":[{"var":"node.extra_plan.state"},"completed"]}""";

    /// <summary>A condition the converter refuses (a pipe it has no operator for): the <c>if</c> that holds it is a hand edit, kept as 30's text.</summary>
    private const string Refused30 = "(input.consult_draft | string.upcase) == \"\"";

    /// <summary>
    /// <see cref="WithAnExtraPlan"/> and the deliverable <c>extra_letter</c>, from <c>extra_plan</c> and the leaf
    /// <c>extra_note</c>, which only it reads; with <paramref name="at30"/>, on the boolean input <c>send_extra</c>.
    /// </summary>
    private static Action<JsonObject> WithAnExtraLetter(string condition = "input.include_extra == true", bool at30 = false) => root =>
    {
        WithAnExtraPlan(root, condition);
        root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "extra_note", ["label"] = "Drafting the extra note", ["format"] = "prose" });
        var letter = new JsonObject
        {
            ["id"] = "extra_letter",
            ["label"] = "Extra letter",
            ["sources"] = new JsonArray("node.extra_plan", "node.extra_note"),
        };
        if (at30)
        {
            BooleanInput(root, "send_extra");
            letter["if"] = "input.send_extra == true";
        }

        root["deliverables"]!.AsArray().Add(letter);
    };

    /// <summary><see cref="WithAnExtraLetter"/>'s prompts.</summary>
    private static void ExtraLetterPrompts(Dictionary<string, string> files)
    {
        ExtraPlanPrompt(files);
        files["prompts/extra_note.md"] = "Write a short note for the extra letter from these problem paragraphs.\n{{ node.problem_loop.content }}\n";
    }

    /// <summary><see cref="GatedLeaf"/> whose <c>urgent_letter</c> reads a second flow that may take no branch, <see cref="WithAnExtraPlan"/>'s, between its two sources.</summary>
    private static Action<JsonObject> WithTwoSourceFlows(string condition = "input.include_extra == true", string? at30 = null) => root =>
    {
        WithAnExtraPlan(root, condition);
        Deliverable(root, "urgent_letter")["sources"]!.AsArray().Insert(1, "node.extra_plan");
        if (at30 is not null)
            DeliverableIf(root, "urgent_letter", at30);
    };

    /// <summary>
    /// The node files of <paramref name="result"/> that read the state of a source flow of these tests (<c>urgent_plan</c>,
    /// <c>routine_plan</c>, <c>extra_plan</c>), by path. (A loop's stripping node reads its old <c>ret</c>'s state, which is
    /// no gate.)
    /// </summary>
    private static List<string> NodesThatReadAState(Migration31Result result) =>
        [.. result.Files.Where(f => f.Key.StartsWith("nodes/", StringComparison.Ordinal) && f.Value.Contains("_plan.state", StringComparison.Ordinal)).Select(f => f.Key).Order(StringComparer.Ordinal)];

    /// <summary>
    /// Review Focus 5 (#1556, ruling 4, D3): a <c>case</c> over the classifier's answer with two branches that hold nodes
    /// and one value missed takes a branch when the answer is either listed value: its decision is the <c>or</c> of the two,
    /// in branch order, and the leaf that carries it publishes.
    /// </summary>
    [Fact]
    public void ACaseWithTwoBranchesThatHoldNodes_DecidesByTheOrOfItsValues()
    {
        var result = Migrated(GatedLeaf, root =>
        {
            Node(root, "triage")["with"]!["values"] = new JsonArray("routine", "urgent", "soon");
            Node(root, "urgent_plan")["branches"]!.AsArray().Add(new JsonObject
            {
                ["when"] = new JsonArray("soon"),
                ["nodes"] = new JsonArray("soon_plan_text"),
                ["ret"] = "node.soon_plan_text",
            });
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "soon_plan_text", ["label"] = "Drafting the plan for a referral to see soon", ["format"] = "prose" });
        }, files => files["prompts/soon_plan_text.md"] = "Write the plan for a referral to see soon from this draft.\n{{ input.consult_draft }}\n");

        var flow = Json(result, "nodes/urgent_plan/index.json");
        Assert.Equal("node.triage.value.value", (string?)flow["case"]);
        Assert.Equal(
            ["""["urgent"]""", """["soon"]""", """["routine"]"""],
            flow["branches"]!.AsArray().Select(b => b!["when"]!.ToJsonString()));
        Assert.Equal(UrgentPlanRan, IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal(
            $$"""{"or":[{{TriageUrgent}},{"===":[{"var":"node.triage.value.value"},"soon"]}]}""",
            IfOf(result, "nodes/cover_note.md"));
        Assert.Null(IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Null(IfOf(result, "nodes/urgent_plan/soon_plan_text.md"));
        var notice = GateNotice("nodes/cover_note.md", "urgent_letter");
        Assert.Single(result.Notices, n => n == notice);
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        Assert.Empty(NodesThatReadAState(result));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
    }

    /// <summary>
    /// #1556 (ruling 4, D3): an <c>if</c> with no <c>else</c> takes its branch exactly when its rule holds, so its decision
    /// is the rule as the flow is written with it, not converted again. The leaf only its deliverable reads carries it; the
    /// flow's own leaf carries nothing, since the flow already decides it (D4).
    /// </summary>
    [Fact]
    public void AnIfSourceFlow_DecidesByItsRule()
    {
        var result = Migrated(GatedLeaf, WithAnExtraLetter(), ExtraLetterPrompts);

        var rule = Json(result, "nodes/extra_plan/index.json")["if"]!;
        Assert.Equal(IncludeExtra, rule.ToJsonString());
        Assert.Equal(ExtraPlanRan, IfOf(result, "deliverables/extra_letter.md"));
        Assert.True(JsonNode.DeepEquals(rule, Md(result, "nodes/extra_note.md").Header["if"]));
        Assert.Null(IfOf(result, "nodes/extra_plan/extra_plan_text.md"));
        var notice = GateNotice("nodes/extra_note.md", "extra_letter");
        Assert.Single(result.Notices, n => n == notice);
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        Assert.DoesNotContain(result.Notices, n => n.Contains("can't be written as a condition", StringComparison.Ordinal));
        Assert.Empty(NodesThatReadAState(result));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
    }

    /// <summary>
    /// #1556 (ruling 4, D4), the ruling's first bug: one deliverable with two source flows that may each take no branch. 30
    /// skipped it when either took none, and then ran neither flow's nodes. Each flow's leaves are gated by the other flow's
    /// decision (after 30's condition, when the deliverable has one), never by their own flow's, and no node reads a state:
    /// neither flow waits on the other. A leaf outside both takes both decisions.
    /// </summary>
    [Fact]
    public void TwoSourceFlowsOfOneDeliverable_EachTakeTheOthersDecision()
    {
        var result = Migrated(GatedLeaf, WithTwoSourceFlows(), ExtraPlanPrompt);

        Assert.Equal($$"""{"and":[{{UrgentPlanRan}},{{ExtraPlanRan}}]}""", IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal(IncludeExtra, IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/extra_plan/extra_plan_text.md"));
        Assert.Equal($$"""{"and":[{{TriageUrgent}},{{IncludeExtra}}]}""", IfOf(result, "nodes/cover_note.md"));
        Assert.Null(IfOf(result, "nodes/triage.md"));
        foreach (var file in new[] { "nodes/urgent_plan/urgent_plan_text.md", "nodes/extra_plan/extra_plan_text.md", "nodes/cover_note.md" })
        {
            var notice = GateNotice(file, "urgent_letter");
            Assert.Single(result.Notices, n => n == notice);
            V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        }

        Assert.Equal(3, result.Notices.Count(n => n.Contains("runs only when", StringComparison.Ordinal)));
        Assert.DoesNotContain(result.Notices, n => n.Contains("can't be written as a condition", StringComparison.Ordinal));
        Assert.Empty(NodesThatReadAState(result));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));

        // With a condition at 30: it comes first, in each.
        var conditioned = Migrated(GatedLeaf, root =>
        {
            BooleanInput(root, "send_letter");
            WithTwoSourceFlows(at30: "input.send_letter == true")(root);
        }, ExtraPlanPrompt);
        const string send = """{"===":[{"var":"input.send_letter.value"},true]}""";
        Assert.Equal($$"""{"and":[{{send}},{{UrgentPlanRan}},{{ExtraPlanRan}}]}""", IfOf(conditioned, "deliverables/urgent_letter.md"));
        Assert.Equal($$"""{"and":[{{send}},{{IncludeExtra}}]}""", IfOf(conditioned, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Equal($$"""{"and":[{{send}},{{TriageUrgent}}]}""", IfOf(conditioned, "nodes/extra_plan/extra_plan_text.md"));
        Assert.Equal($$"""{"and":[{{send}},{{TriageUrgent}},{{IncludeExtra}}]}""", IfOf(conditioned, "nodes/cover_note.md"));
        Assert.Empty(NodesThatReadAState(conditioned));
        Assert.Empty(MigratedPackagesTests.PublishAtTheEngine(conditioned));
    }

    /// <summary>
    /// #1556 (ruling 4, D4), the same across two deliverables (the shape of area 15's final review, second round): each has
    /// a condition at 30 and a source flow that may take no branch, and each reaches the other's flow through a leaf's
    /// prompt. A flow's leaves take, from its own deliverable, 30's condition (its own decision left out), and from the
    /// other, 30's condition and the other flow's decision: where area 15 dropped the terms, so that the other
    /// deliverable's condition alone ran them. No node reads a state, so neither flow waits on the other, and the migrated
    /// package publishes.
    /// </summary>
    [Fact]
    public void TwoSourceFlowsAcrossTwoDeliverables_TakeEachDeliverablesDecisions()
    {
        var result = Migrated(GatedLeaf, root =>
        {
            BooleanInput(root, "send_urgent");
            BooleanInput(root, "send_routine");
            WithARoutinePlan(root);
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "routine_note", ["label"] = "Drafting the routine note", ["format"] = "prose" });
            DeliverableIf(root, "urgent_letter", "input.send_urgent == true");
            root["deliverables"]!.AsArray().Add(new JsonObject
            {
                ["id"] = "routine_letter",
                ["label"] = "Routine letter",
                ["sources"] = new JsonArray("node.routine_plan", "node.routine_note"),
                ["if"] = "input.send_routine == true",
            });
        }, files =>
        {
            RoutinePlanPrompt(files);
            // Each deliverable's plain leaf reads the other deliverable's source flow.
            files["prompts/cover_note.md"] += "{{ node.routine_plan.content }}\n";
            files["prompts/routine_note.md"] = "Write a short note for a routine letter from these problem paragraphs.\n{{ node.problem_loop.content }}\n{{ node.urgent_plan.content }}\n";
        });

        const string urgent = """{"===":[{"var":"input.send_urgent.value"},true]}""";
        const string routine = """{"===":[{"var":"input.send_routine.value"},true]}""";
        const string routineRan = """{"===":[{"var":"node.routine_plan.state"},"completed"]}""";
        Assert.Equal($$"""{"and":[{{urgent}},{{UrgentPlanRan}}]}""", IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal($$"""{"and":[{{routine}},{{routineRan}}]}""", IfOf(result, "deliverables/routine_letter.md"));

        // Each flow's leaf: its own deliverable's condition, or the other's condition and the other flow's decision.
        Assert.Equal($$"""{"or":[{{urgent}},{"and":[{{routine}},{{TriageRoutine}}]}]}""", IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Equal($$"""{"or":[{"and":[{{urgent}},{{TriageUrgent}}]},{{routine}}]}""", IfOf(result, "nodes/routine_plan/routine_plan_text.md"));
        // Each plain leaf, which only its own deliverable reaches: 30's condition and its source flow's decision.
        Assert.Equal($$"""{"and":[{{urgent}},{{TriageUrgent}}]}""", IfOf(result, "nodes/cover_note.md"));
        Assert.Equal($$"""{"and":[{{routine}},{{TriageRoutine}}]}""", IfOf(result, "nodes/routine_note.md"));
        Assert.Null(IfOf(result, "nodes/triage.md"));
        Assert.Empty(NodesThatReadAState(result));

        Assert.DoesNotContain(result.HandEdits, e => e.Contains(", if: ", StringComparison.Ordinal));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
    }

    /// <summary>
    /// #1556 (ruling 4, D4), the ruling's second bug: a node under one deliverable's source flow (<c>urgent_plan_text</c>,
    /// under <c>urgent_letter</c>'s <c>urgent_plan</c>) that also feeds a second deliverable (<c>routine_letter</c>, through
    /// its leaf <c>routine_note</c>), whose source flow is another (<c>routine_plan</c>). It takes the <c>or</c> of the
    /// first deliverable's part (30's condition, its own flow's decision left out) and the second's decision: it no longer
    /// runs for the second deliverable when that one's source flow takes no branch.
    /// </summary>
    [Fact]
    public void ASharedNode_TakesEachDeliverablesDecision()
    {
        var result = Migrated(GatedLeaf, root =>
        {
            BooleanInput(root, "send_urgent");
            WithARoutinePlan(root);
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "routine_note", ["label"] = "Drafting the routine note", ["format"] = "prose" });
            DeliverableIf(root, "urgent_letter", "input.send_urgent == true");
            root["deliverables"]!.AsArray().Add(new JsonObject
            {
                ["id"] = "routine_letter",
                ["label"] = "Routine letter",
                ["sources"] = new JsonArray("node.routine_plan", "node.routine_note"),
            });
        }, files =>
        {
            RoutinePlanPrompt(files);
            files["prompts/routine_note.md"] = "Write a short note for a routine letter from these problem paragraphs.\n{{ node.problem_loop.content }}\n{{ node.urgent_plan.content }}\n";
        });

        const string urgent = """{"===":[{"var":"input.send_urgent.value"},true]}""";
        Assert.Equal($$"""{"and":[{{urgent}},{{UrgentPlanRan}}]}""", IfOf(result, "deliverables/urgent_letter.md"));
        Assert.Equal("""{"===":[{"var":"node.routine_plan.state"},"completed"]}""", IfOf(result, "deliverables/routine_letter.md"));

        Assert.Equal($$"""{"or":[{{urgent}},{{TriageRoutine}}]}""", IfOf(result, "nodes/urgent_plan/urgent_plan_text.md"));
        var notice = GateNotice("nodes/urgent_plan/urgent_plan_text.md", "urgent_letter", "routine_letter");
        Assert.Single(result.Notices, n => n == notice);
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        // routine_letter's own flow: its leaf is the flow's to decide; its plain leaf takes the flow's decision.
        Assert.Null(IfOf(result, "nodes/routine_plan/routine_plan_text.md"));
        Assert.Equal(TriageRoutine, IfOf(result, "nodes/routine_note.md"));
        Assert.Equal($$"""{"and":[{{urgent}},{{TriageUrgent}}]}""", IfOf(result, "nodes/cover_note.md"));
        Assert.Empty(NodesThatReadAState(result));
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));
    }

    /// <summary>
    /// #1556 (ruling 4, D5): a source flow whose <c>if</c> is a hand edit (30's text, which the converter refused) has no
    /// decision a leaf can read. Area 15's rule is kept for that source: what it reaches takes the deliverable's <c>if</c>
    /// without that term (30's condition; with none, it always runs), a node it does not reach keeps the term on its state,
    /// and the deliverable is said once (A10-095). Beside a source that has a decision, that one's is still written.
    /// </summary>
    [Fact]
    public void ASourceWhoseDecisionCantBeWritten_KeepsTodaysRule_AndIsSaid()
    {
        var result = Migrated(GatedLeaf, WithAnExtraLetter(Refused30, at30: true), ExtraLetterPrompts);

        const string send = """{"===":[{"var":"input.send_extra.value"},true]}""";
        Assert.Equal(Refused30, (string?)Json(result, "nodes/extra_plan/index.json")["if"]);
        Assert.Equal($$"""{"and":[{{send}},{{ExtraPlanRan}}]}""", IfOf(result, "deliverables/extra_letter.md"));
        Assert.Equal(send, IfOf(result, "nodes/extra_plan/extra_plan_text.md"));
        Assert.Equal($$"""{"and":[{{send}},{{ExtraPlanRan}}]}""", IfOf(result, "nodes/extra_note.md"));
        var notice = NoDecisionNotice("deliverables/extra_letter.md", "node.extra_plan");
        Assert.Equal(
            "In 'deliverables/extra_letter.md', whether the source node.extra_plan ran can't be written as a condition its nodes can read: the nodes it reaches run whenever the rest of the condition holds.",
            notice);
        Assert.Single(result.Notices, n => n == notice);
        Assert.Single(result.Notices, n => n.Contains("can't be written as a condition", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-095", notice, ""));
        // urgent_letter's source has a decision: nothing is said of it.
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/cover_note.md"));

        // With no condition at 30, nothing is left for what the source reaches: it always runs, as before.
        var bare = Migrated(GatedLeaf, WithAnExtraLetter(Refused30), ExtraLetterPrompts);
        Assert.Equal(ExtraPlanRan, IfOf(bare, "deliverables/extra_letter.md"));
        Assert.Null(IfOf(bare, "nodes/extra_plan/extra_plan_text.md"));
        Assert.Equal(ExtraPlanRan, IfOf(bare, "nodes/extra_note.md"));
        Assert.Single(bare.Notices, n => n == notice);

        // Beside a source with a decision: the decided term is replaced everywhere; the undecided one is left out of what
        // its source reaches and kept, as the read of its state, on the nodes it does not reach.
        var mixed = Migrated(GatedLeaf, WithTwoSourceFlows(Refused30), ExtraPlanPrompt);
        Assert.Equal($$"""{"and":[{{UrgentPlanRan}},{{ExtraPlanRan}}]}""", IfOf(mixed, "deliverables/urgent_letter.md"));
        Assert.Equal(TriageUrgent, IfOf(mixed, "nodes/extra_plan/extra_plan_text.md"));
        Assert.Equal(ExtraPlanRan, IfOf(mixed, "nodes/urgent_plan/urgent_plan_text.md"));
        Assert.Equal($$"""{"and":[{{TriageUrgent}},{{ExtraPlanRan}}]}""", IfOf(mixed, "nodes/cover_note.md"));
        var mixedNotice = NoDecisionNotice("deliverables/urgent_letter.md", "node.extra_plan");
        Assert.Single(mixed.Notices, n => n == mixedNotice);
        Assert.Single(mixed.Notices, n => n.Contains("can't be written as a condition", StringComparison.Ordinal));
        V31Contract.AssertSentence(new SourceRefusal("A10-095", mixedNotice, ""));
    }

    /// <summary>
    /// <see cref="GatedLeaf"/> with <c>cover_note</c> redrafted in the <c>while</c> <c>cover_redraft</c> (checked after each
    /// pass, while the boolean input <c>redraft</c> holds, at most two passes), which <c>urgent_letter</c> reads in its place.
    /// </summary>
    private static void WithARedraft(JsonObject root)
    {
        BooleanInput(root, "redraft");
        root["nodes"]!.AsArray().Add(new JsonObject
        {
            ["id"] = "cover_redraft",
            ["label"] = "Redrafting the cover note",
            ["while"] = "input.redraft == true",
            ["max"] = 2,
            ["nodes"] = new JsonArray("cover_note"),
            ["ret"] = "node.cover_note",
        });
        var sources = Deliverable(root, "urgent_letter")["sources"]!.AsArray();
        sources[1] = "node.cover_redraft";
    }

    /// <summary>
    /// Ruling 14 (F-D3): 30 ran a subtree holding a <c>while</c> only when a deliverable that needs it applied, as any other
    /// (the while's body joins the fire set whole, <c>DecideFireSet</c>). The body's leaves take the gate: with no branch
    /// taken, 30 sent <c>cover_note</c> no prompt in any pass, and 31 sends none (the while's passes run, each leaf skipped);
    /// with the branch taken, both send it twice.
    /// </summary>
    [Fact]
    public async Task ASubtreeHoldingAWhile_RunsWhat30Ran()
    {
        var result = Migrated(GatedLeaf, WithARedraft);
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/cover_redraft/cover_note.md"));
        var notice = GateNotice("nodes/cover_redraft/cover_note.md", "urgent_letter");
        Assert.Equal("nodes/cover_redraft/cover_note.md, if: written so that the node runs only when deliverable urgent_letter applies, as 30 ran only what an applicable deliverable needed.", notice);
        Assert.Single(result.Notices, n => n == notice);
        V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        Assert.False(Json(result, "nodes/cover_redraft/index.json").ContainsKey("if"));

        void Redraft(JsonObject scenario)
        {
            scenario["inputs"]!["redraft"] = true;
            scenario["outputs"]!.AsObject().Remove("cover_note");
        }

        var none = await RunAt30And31(ScenarioOf("no-branch", Redraft), WithARedraft);
        Assert.Empty(none.Only30);
        Assert.Empty(none.Only31);
        Assert.Equal([RowState.Skipped, RowState.Skipped], States(none.Run, "node.cover_redraft.cover_note"));

        var taken = await RunAt30And31(ScenarioOf("branch-taken", Redraft), WithARedraft);
        Assert.Empty(taken.Only30);
        Assert.Empty(taken.Only31);
        Assert.Equal([RowState.Completed, RowState.Completed], States(taken.Run, "node.cover_redraft.cover_note"));

        // composer-sources' refine, a while whose until reads its body's judge: both leaves take the or of the two
        // deliverables' conditions that read the while.
        var refine = Migrated("composer-sources", root =>
        {
            DeliverableIf(root, "summary", "input.tone == \"formal\"");
            DeliverableIf(root, "summary_then_opening", "input.tone == \"plain\"");
        });
        var gate = $$"""{"or":[{{IfOf(refine, "deliverables/summary.md")}},{{IfOf(refine, "deliverables/summary_then_opening.md")}}]}""";
        Assert.Equal(gate, IfOf(refine, "nodes/refine/draft_summary.md"));
        Assert.Equal(gate, IfOf(refine, "nodes/refine/judge.md"));
    }

    /// <summary>
    /// <see cref="WithARedraft"/> in <c>composer-sources</c>' <c>refine</c> shape: each pass also judges the note
    /// (<c>cover_judge</c>, of the package format <c>verdict</c>, good or revise), and the <c>while</c> stops at its
    /// <c>until</c>, which reads the judge, or at three passes.
    /// </summary>
    private static void WithAJudgedRedraft(JsonObject root)
    {
        WithARedraft(root);
        root["formats"] = new JsonArray(new JsonObject { ["id"] = "verdict", ["file"] = "formats/verdict.json" });
        root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "cover_judge", ["label"] = "Judging the cover note", ["format"] = "verdict", ["onInvalid"] = "fail" });
        var redraft = Node(root, "cover_redraft");
        redraft["nodes"]!.AsArray().Add("cover_judge");
        redraft["until"] = "node.cover_judge.value.verdict == \"good\"";
        redraft["max"] = 3;
    }

    /// <summary><see cref="WithAJudgedRedraft"/>'s format (<c>composer-sources</c>' <c>verdict</c>) and the judge's prompt.</summary>
    private static void JudgedRedraftFiles(Dictionary<string, string> files)
    {
        files["formats/verdict.json"] = ByteEquivalenceFixtures.ReadPackage("composer-sources").Files["formats/verdict.json"];
        files["prompts/cover_judge.md"] = "Is this cover note good, or should it be revised? Say why in one sentence.\n{{ node.cover_note.content }}\n";
    }

    /// <summary>
    /// Ruling 14 (F-D3's risk): a gated <c>while</c> whose <c>until</c> reads a gated leaf of its body. The migrated package
    /// has no hand edit and publishes with no refusal; with no branch taken, 30 sent neither leaf a prompt, and 31 sends
    /// none: the <c>until</c> reads the skipped judge as null, which is not <c>good</c>, so the passes run to the bound,
    /// each leaf skipped.
    /// </summary>
    [Fact]
    public async Task AGatedWhileWhoseUntilReadsAGatedLeaf_RunsWhat30Ran()
    {
        var result = Migrated(GatedLeaf, WithAJudgedRedraft, JudgedRedraftFiles);
        foreach (var leaf in new[] { "cover_note", "cover_judge" })
        {
            Assert.Equal(TriageUrgent, IfOf(result, $"nodes/cover_redraft/{leaf}.md"));
            var notice = GateNotice($"nodes/cover_redraft/{leaf}.md", "urgent_letter");
            Assert.Single(result.Notices, n => n == notice);
            V31Contract.AssertSentence(new SourceRefusal("A10-087", notice, ""));
        }

        Assert.Equal("""{"===":[{"var":"node.cover_judge.value.verdict"},"good"]}""", Json(result, "nodes/cover_redraft/index.json")["until"]!.ToJsonString());
        Assert.Empty(result.HandEdits);
        var refusals = MigratedPackagesTests.PublishAtTheEngine(result);
        Assert.True(refusals.Count == 0, string.Join("\n", refusals.Select(r => $"{r.Id} {r.Path}: {r.Sentence}")));

        void Redraft(JsonObject scenario)
        {
            scenario["inputs"]!["redraft"] = true;
            scenario["outputs"]!.AsObject().Remove("cover_note");
        }

        var none = await RunAt30And31(ScenarioOf("no-branch", Redraft), WithAJudgedRedraft, JudgedRedraftFiles);
        Assert.DoesNotContain(Asked30(none.Capture), k => k!.StartsWith("cover_", StringComparison.Ordinal));
        Assert.Empty(none.Only30);
        Assert.Empty(none.Only31);
        Assert.Equal([RowState.Skipped, RowState.Skipped, RowState.Skipped], States(none.Run, "node.cover_redraft.cover_note"));
        Assert.Equal([RowState.Skipped, RowState.Skipped, RowState.Skipped], States(none.Run, "node.cover_redraft.cover_judge"));

        // The while's own row, where 30 had none: it completes at its bound, as part 04 § 3.2 names the state.
        var row = none.Run.Rows.Single(r => r.Key == "node.cover_redraft");
        Assert.Equal(RowState.Completed, row.State);
        Assert.Equal((3, "bound", "stopped at its bound of 3; the check never stopped holding"),
            ((int)row.Detail["passes"]!, (string?)row.Detail["stopped"], (string?)row.Detail["reason"]));

        // The branch taken: both send each pass's note and judge.
        var taken = await RunAt30And31(ScenarioOf("branch-taken", Redraft), WithAJudgedRedraft, JudgedRedraftFiles);
        Assert.Empty(taken.Only30);
        Assert.Empty(taken.Only31);
        Assert.Contains(States(taken.Run, "node.cover_redraft.cover_judge"), s => s == RowState.Completed);
    }

    /// <summary>
    /// <see cref="GatedLeaf"/> with the loop <c>cover_loop</c> over the problems, which <c>urgent_letter</c> reads too: per
    /// problem, the classifier <c>cover_kind</c> (brief or full) and the line <c>cover_line</c>, which reads its answer.
    /// </summary>
    private static void WithACoverLoop(JsonObject root)
    {
        var nodes = root["nodes"]!.AsArray();
        nodes.Add(new JsonObject
        {
            ["id"] = "cover_loop",
            ["label"] = "Cover lines",
            ["for"] = "item in input.problems",
            ["nodes"] = new JsonArray("cover_kind", "cover_line"),
            ["ret"] = "node.cover_line",
        });
        nodes.Add(new JsonObject
        {
            ["id"] = "cover_kind",
            ["label"] = "Is the problem brief?",
            ["format"] = "classification",
            ["with"] = new JsonObject { ["values"] = new JsonArray("brief", "full") },
            ["onInvalid"] = "fail",
        });
        nodes.Add(new JsonObject { ["id"] = "cover_line", ["label"] = "Drafting a cover line", ["format"] = "prose" });
        Deliverable(root, "urgent_letter")["sources"]!.AsArray().Add("node.cover_loop");
    }

    /// <summary>The prompts of <see cref="WithACoverLoop"/>'s two leaves.</summary>
    private static void CoverLoopPrompts(Dictionary<string, string> files)
    {
        files["prompts/cover_kind.md"] = "Decide whether the problem \"{{ item.value }}\" is brief or full.\n";
        files["prompts/cover_line.md"] = "Write one cover line on the problem \"{{ item.value }}\" ({{ node.cover_kind.value }}).\n";
    }

    /// <summary>
    /// Ruling 14: a leaf 30 ran whatever the deliverables (a classifier, kept by <c>DecideFireSet</c> beside the firing
    /// closure), inside a node only a gated deliverable needs, runs at 31 as 30 ran it; its siblings take the gate.
    /// </summary>
    [Fact]
    public async Task ALeaf30AlwaysRanInsideAGatedNode_RunsWhat30Ran()
    {
        var result = Migrated(GatedLeaf, WithACoverLoop, CoverLoopPrompts);
        Assert.Equal(TriageUrgent, IfOf(result, "nodes/cover_loop/cover_line.md"));
        Assert.Null(IfOf(result, "nodes/cover_loop/cover_kind.md"));

        foreach (var (scenario, line) in new[] { ("no-branch", RowState.Skipped), ("branch-taken", RowState.Completed) })
        {
            // Both ask cover_kind for each problem; with no branch taken, 30 drafted no cover line, and 31 skips each.
            var ran = await RunAt30And31(ScenarioOf(scenario, _ => { }), WithACoverLoop, CoverLoopPrompts);
            Assert.Empty(ran.Only30);
            Assert.Empty(ran.Only31);
            Assert.Equal(2, Asked30(ran.Capture).Count(k => k!.StartsWith("cover_kind:", StringComparison.Ordinal)));
            Assert.Equal([RowState.Completed, RowState.Completed], States(ran.Run, "node.cover_loop.cover_kind"));
            Assert.Equal([line, line], States(ran.Run, "node.cover_loop.cover_line"));
        }
    }

    /// <summary>A 30 catalogue that also publishes <c>letter_kind</c>, an <c>enum</c> format of answers like <c>classification</c>.</summary>
    private static WorkflowFormatCatalog WithAnEnumFormat() =>
        TestFormats.Catalog with
        {
            Formats = new Dictionary<string, WorkflowFormatCatalogFormat>(TestFormats.Catalog.Formats, StringComparer.Ordinal)
            {
                ["letter_kind"] = TestFormats.Catalog.Formats["classification"] with { Id = "letter_kind" },
            },
        };

    /// <summary>
    /// <see cref="GatedLeaf"/> with <c>cover_kind</c>, of the format <paramref name="format"/> (its answers brief or full; with
    /// none, prose), whose reply only <c>cover_note</c>'s prompt reads.
    /// </summary>
    private static void WithACoverKind(JsonObject root, string? format) =>
        root["nodes"]!.AsArray().Add(format is null
            ? new JsonObject { ["id"] = "cover_kind", ["label"] = "Is the letter brief?", ["format"] = "prose" }
            : new JsonObject
            {
                ["id"] = "cover_kind",
                ["label"] = "Is the letter brief?",
                ["format"] = format,
                ["with"] = new JsonObject { ["values"] = new JsonArray("brief", "full") },
                ["onInvalid"] = "fail",
            });

    /// <summary><c>cover_kind</c>'s prompt, and <c>cover_note</c>'s reading its answer (its text when it is prose, <paramref name="prose"/>).</summary>
    private static Action<Dictionary<string, string>> CoverKindPrompts(bool prose = false) => files =>
    {
        files["prompts/cover_kind.md"] = "Decide whether the urgent letter should be brief or full.\n{{ input.consult_draft }}\n";
        files["prompts/cover_note.md"] += $"Make it {{{{ node.cover_kind.{(prose ? "content" : "value")} }}}}.\n";
    };

    /// <summary>
    /// Ruling 14: 30 took a node for a classifier by its format's type, any <c>enum</c> format
    /// (<c>WorkflowNodeRoles.IsClassifierOf</c>), not by the name <c>classification</c>, and ran it whatever the
    /// deliverables. A node of such a format that only a gated prompt reads is not gated, as one of <c>classification</c>
    /// is not; one of a format that is no <c>enum</c> is. (The migrated package does not publish at 31, whose catalogue has
    /// no <c>letter_kind</c>, so 30's run is the evidence: with no branch taken, it still asks <c>cover_kind</c>.)
    /// </summary>
    [Fact]
    public async Task AClassifierByAnyEnumFormat_IsRecognisedAs30RecognisedIt()
    {
        var catalog = WithAnEnumFormat();
        var (json, files) = Reshaped(GatedLeaf, root => WithACoverKind(root, "letter_kind"), CoverKindPrompts());
        var manifest = WorkflowPackageManifestJson.Read(json, $"{GatedLeaf}@v2026.11.1", WorkflowPackageManifestJson.ReaderSpecVersions);
        var package = WorkflowPackageStore.PackageOf(WorkflowPackageStore.Materialise(
            $"{GatedLeaf}@v2026.11.1", manifest, files, null, V29Catalog.Catalog, catalog, WorkflowPackageManifestJson.ReaderSpecVersions));
        Assert.True(WorkflowNodeRoles.IsClassifierOf(package.Nodes!.Single(n => n.Id == "cover_kind"), package));

        var asked = Asked30(await RunAt30(package, ScenarioOf("no-branch", _ => { })));
        Assert.Contains("cover_kind", asked);
        Assert.DoesNotContain("cover_note", asked);

        var migrated = WorkflowPackageMigration30To31.Migrate(json, files, MigrationFixture.Options(GatedLeaf) with { Formats30 = catalog });
        Assert.True(migrated.Succeeded, string.Join("\n", migrated.Refusals));
        Assert.Null(IfOf(migrated, "nodes/cover_kind.md"));
        Assert.Equal(TriageUrgent, IfOf(migrated, "nodes/cover_note.md"));

        // The same node of classification, as before; of prose, which is no enum, it is gated with what reads it.
        Assert.Null(IfOf(Migrated(GatedLeaf, root => WithACoverKind(root, "classification"), CoverKindPrompts()), "nodes/cover_kind.md"));
        Assert.Equal(TriageUrgent, IfOf(Migrated(GatedLeaf, root => WithACoverKind(root, null), CoverKindPrompts(prose: true)), "nodes/cover_kind.md"));
    }

    [Theory]
    [MemberData(nameof(MigrateLayoutTests.Packages), MemberType = typeof(MigrateLayoutTests))]
    public void EveryNodeOf30_IsWrittenOnce_OrIsACheck(string package)
    {
        var (json, _) = ByteEquivalenceFixtures.ReadPackage(package);
        var result = Migrated(package);

        foreach (var node in JsonNode.Parse(json)!["nodes"]!.AsArray().OfType<JsonObject>())
        {
            var id = (string)node["id"]!;
            var key = result.Keys[id];
            if (key.StartsWith("check.", StringComparison.Ordinal))
                continue;
            var path = "nodes/" + string.Join('/', key.Split('.').Skip(1));
            Assert.True(result.Files.ContainsKey(path + ".md") ^ result.Files.ContainsKey(path + "/index.json"), $"{package}: {id}");
        }
    }
}
