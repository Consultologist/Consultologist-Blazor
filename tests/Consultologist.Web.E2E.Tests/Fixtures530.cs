using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Consultologist.PackageFormat;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1570 (area 18, ruling 3): the specVersion 5-30 package diagrams and run-job bodies the browser draws. The manifests are
/// fictional and written in the shapes the library's own fixtures use; a specVersion 30 package is read from
/// <c>tests/Fixtures/ByteEquivalence</c> (linked into this project's output, not copied). A diagram is made by the
/// code that makes it today: <see cref="WorkflowDagDiagram.Generate(WorkflowPackageManifest, WorkflowDerivedEdges.Walk?)"/>
/// over the manifest read as the Api reads it, with the walk the Api and the editor pass from 25.
/// </summary>
internal sealed record PackageShape(string Name, int SpecVersion, string ManifestJson, IReadOnlyDictionary<string, string> Files, string[] Labels, string? Stored = null);

internal static class Fixtures530
{
    private static readonly UTF8Encoding Strict = new(false, true);

    /// <remarks>A property, not a field: it reads files and the static fields below must be set first.</remarks>
    public static IReadOnlyList<PackageShape> Packages =>
    [
        new("chain-5", 5, Chain5, NoFiles, ["Extracting clinical concepts", "Identifying primary problem", "Building reference trajectory"]),
        new("foreach-6", 6, ForEach6, NoFiles, ["Drafting section", "Applying patient information", "Assemble note"]),
        new("deliverables-when-8", 8, Deliverables8, NoFiles, ["Assemble note", "Assemble letter", "Consultation note", "Patient letter", "when == follow_up"]),
        new("for-if-case-26", 26, FlowsAt26, Files26, ["Sections", "Triage", "Full work-up", "Brief update", "Route", "Plan", "Hold"]),
        new("macro-folder-26", 26, MacroFolderAt26, MacroFolderFiles26, ["Assessment", "Sections", "Section notes", "macro.section_notes"]),
        Disk("example-nested-note", ["Planning the sections", "Counting the sections", "Outlining the section", "Paragraphs", "Refining the summary", "Judging the summary"]),
        Disk("composer-sources", ["Topics", "Drafted topics only", "Refining the summary", "A line in the chosen tone", "Writing the formal line", "Counting the topics"]),
        Disk("example-macros", ["Standing sections", "Routing a section by its kind", "Drafting a narrative section", "Drafting a table section", "Closing summary"]),
    ];

    public static IEnumerable<object[]> PackageNames => Packages.Select(package => new object[] { package.Name });

    public static PackageShape Package(string name) => Packages.Single(package => package.Name == name);

    /// <summary>The manifest as the Api reads one (strict, the accepted versions), then drawn with the walk the Api passes from 25.</summary>
    public static string Diagram(PackageShape package)
    {
        var manifest = WorkflowPackageManifestJson.Read(package.ManifestJson, package.Name, WorkflowPackageManifestJson.ReaderSpecVersions);
        CheckSpecVersion(package, manifest);
        manifest = WorkflowImpliedPaths.WithImpliedPrompts(manifest, package.Files);
        var walk = manifest.SpecVersion >= 25 ? WorkflowDerivedEdges.WalkOf(manifest, package.Files, Catalogue.Value) : null;
        return WorkflowDagDiagram.Generate(manifest, walk);
    }

    private static void CheckSpecVersion(PackageShape package, WorkflowPackageManifest manifest)
    {
        if (manifest.SpecVersion != package.SpecVersion)
        {
            throw new InvalidOperationException($"{package.Name} declares specVersion {manifest.SpecVersion}, not {package.SpecVersion}.");
        }
    }

    /// <summary>The formats catalogue the engine bundles (<c>external/consultologist-agents/agents</c>), bound as the Api binds it.</summary>
    private static readonly Lazy<WorkflowFormatCatalog> Catalogue = new(() =>
    {
        var directory = Path.Combine(BrowserFixture.RepoRoot(), "external", "consultologist-agents", "agents");
        var errors = new List<string>();
        if (!WorkflowFormatCatalogIndexJson.TryRead(File.ReadAllText(Path.Combine(directory, WorkflowFormatRegistry.IndexFileName)), "the bundled formats catalogue", errors, out var index))
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }

        return WorkflowFormatCatalog.Build(index!, file => File.Exists(Path.Combine(directory, file)) ? File.ReadAllText(Path.Combine(directory, file)) : null, errors)
            ?? throw new InvalidOperationException(string.Join(" ", errors));
    });

    private static readonly IReadOnlyDictionary<string, string> NoFiles = new Dictionary<string, string>();

    /// <summary>A specVersion 30 package of the byte-equivalence fixtures, linked into <c>Packages530/</c>: its files, and its <c>dag.mmd</c>, the diagram stored beside it (a fixture package has none).</summary>
    private static PackageShape Disk(string name, string[] labels)
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Packages530", name);
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var path in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(directory, path).Replace(Path.DirectorySeparatorChar, '/');
            if (relative is not ("manifest.json" or "dag.mmd"))
            {
                files[relative] = Strict.GetString(File.ReadAllBytes(path));
            }
        }

        return new(name, 30, Strict.GetString(File.ReadAllBytes(Path.Combine(directory, "manifest.json"))), files, labels,
            File.Exists(Path.Combine(directory, "dag.mmd")) ? Strict.GetString(File.ReadAllBytes(Path.Combine(directory, "dag.mmd"))) : null);
    }

    // 5: a plain chain.
    private const string Chain5 = """
        {
          "name": "chain-demo", "version": "v2026.08.1", "specVersion": 5,
          "templating": { "engine": "scriban", "engineVersion": "7.2.5" },
          "prompts": [
            { "id": "extract-patient-concepts", "file": "prompts/extract-patient-concepts.md", "variables": [ "consult_draft" ] },
            { "id": "identify-problem", "file": "prompts/identify-problem.md", "variables": [ "patient_concepts" ] },
            { "id": "create-typical-trajectory", "file": "prompts/create-typical-trajectory.md", "variables": [ "problem_concepts" ] }
          ],
          "nodes": [
            { "id": "extract-patient-concepts", "label": "Extracting clinical concepts", "prompt": "extract-patient-concepts",
              "bindings": { "consult_draft": "input:consult_draft" } },
            { "id": "identify-problem", "label": "Identifying primary problem", "prompt": "identify-problem",
              "bindings": { "patient_concepts": "node:extract-patient-concepts" } },
            { "id": "create-typical-trajectory", "label": "Building reference trajectory", "prompt": "create-typical-trajectory",
              "bindings": { "problem_concepts": "node:identify-problem" } }
          ],
          "result": "node:create-typical-trajectory"
        }
        """;

    // 6: forEach over a data collection, and an aggregator.
    private const string ForEach6 = """
        {
          "name": "foreach-demo", "version": "v2026.08.1", "specVersion": 6,
          "templating": { "engine": "scriban", "engineVersion": "7.2.5" },
          "prompts": [
            { "id": "extract-patient-concepts", "file": "prompts/extract-patient-concepts.md", "variables": [ "consult_draft" ] },
            { "id": "standard-section-draft", "file": "prompts/standard-section-draft.md", "variables": [ "section_name", "patient_concepts" ] },
            { "id": "patient-section-draft", "file": "prompts/patient-section-draft.md", "variables": [ "standard_section_draft", "section_name" ] }
          ],
          "nodes": [
            { "id": "extract-patient-concepts", "label": "Extracting clinical concepts", "prompt": "extract-patient-concepts",
              "bindings": { "consult_draft": "input:consult_draft" } },
            { "id": "standard-section-draft", "label": "Drafting section", "prompt": "standard-section-draft",
              "bindings": { "section_name": "item:name", "patient_concepts": { "from": "node:extract-patient-concepts", "as": "concept-context" } },
              "forEach": "data:standards" },
            { "id": "patient-section-draft", "label": "Applying patient information", "prompt": "patient-section-draft",
              "bindings": { "standard_section_draft": "node:standard-section-draft", "section_name": "item:name" },
              "forEach": "data:standards" },
            { "id": "assemble-note", "label": "Assemble note", "aggregate": [ "node:patient-section-draft" ] }
          ],
          "data": { "standards": "data/standards/" },
          "result": "node:assemble-note"
        }
        """;

    // 8: two deliverables, the second one only for a follow-up.
    private const string Deliverables8 = """
        {
          "name": "deliverables-demo", "version": "v2026.08.1", "specVersion": 8,
          "templating": { "engine": "scriban", "engineVersion": "7.2.5" },
          "prompts": [
            { "id": "extract-patient-concepts", "file": "prompts/extract-patient-concepts.md", "variables": [ "consult_draft" ] },
            { "id": "section-draft", "file": "prompts/section-draft.md", "variables": [ "section_name", "patient_concepts" ] },
            { "id": "letter-draft", "file": "prompts/letter-draft.md", "variables": [ "patient_concepts" ] }
          ],
          "nodes": [
            { "id": "extract-patient-concepts", "label": "Extracting clinical concepts", "prompt": "extract-patient-concepts",
              "bindings": { "consult_draft": "input:consult_draft" } },
            { "id": "section-draft", "label": "Drafting section", "prompt": "section-draft",
              "bindings": { "section_name": "item:name", "patient_concepts": "node:extract-patient-concepts" },
              "forEach": "data:standards" },
            { "id": "letter-draft", "label": "Drafting the patient letter", "prompt": "letter-draft",
              "bindings": { "patient_concepts": "node:extract-patient-concepts" } },
            { "id": "assemble-note", "label": "Assemble note", "aggregate": [ "node:section-draft" ] },
            { "id": "assemble-letter", "label": "Assemble letter", "aggregate": [ "node:letter-draft" ] }
          ],
          "inputs": [
            { "id": "consult_draft", "label": "Consult draft", "required": true },
            { "id": "encounter_kind", "label": "Encounter kind", "required": true, "type": "enum", "values": [ "new_patient", "follow_up" ] }
          ],
          "data": { "standards": "data/standards/" },
          "results": [
            { "id": "consult_note", "node": "node:assemble-note", "label": "Consultation note" },
            { "id": "patient_letter", "node": "node:assemble-letter", "label": "Patient letter", "when": "encounter_kind == follow_up" }
          ]
        }
        """;

    private const string Header26 = """
        {
          "name": "flows-demo", "version": "v2026.08.1", "specVersion": 26,
          "templating": { "engine": "scriban", "engineVersion": "7.2.5" },
        """;

    // 26: a for, an if with an else, and a case over a classifier's value.
    private static readonly string FlowsAt26 = Header26 + """

          "nodes": [
            { "id": "extract", "label": "Extract concepts", "prompt": "prompts/extract.md", "format": "concept_list", "onInvalid": "fail" },
            { "id": "scope", "label": "Scope", "prompt": "prompts/scope.md", "format": "classification",
              "with": { "values": [ "in_scope", "out_of_scope" ] }, "onInvalid": "fail" },
            { "id": "assessment", "label": "Assessment", "prompt": "prompts/assessment.md", "macros": [ { "id": "closing", "at": "after" } ], "format": "prose" },
            { "id": "section_notes", "label": "Section notes", "prompt": "prompts/section.md", "format": "prose" },
            { "id": "coverage", "label": "Coverage", "format": "terms_subset",
              "with": { "of": "node.extract", "in": "node.extract", "failWith": "The note names problems the source does not." }, "onInvalid": "fail" },
            { "id": "sections", "label": "Sections", "for": "item in snippet.sections", "nodes": [ "section_notes" ], "ret": "node.section_notes" },
            { "id": "full_workup", "label": "Full work-up", "prompt": "prompts/extract.md", "format": "prose" },
            { "id": "brief_update", "label": "Brief update", "prompt": "prompts/extract.md", "format": "prose" },
            { "id": "triage", "label": "Triage", "if": "input.kind == \"new\"",
              "then": { "nodes": [ "full_workup" ], "ret": "node.full_workup" },
              "else": { "nodes": [ "brief_update" ], "ret": "node.brief_update" } },
            { "id": "plan", "label": "Plan", "prompt": "prompts/extract.md", "format": "prose" },
            { "id": "hold", "label": "Hold", "prompt": "prompts/extract.md", "format": "prose" },
            { "id": "route", "label": "Route", "case": "node.scope.value",
              "else": { "nodes": [ "hold" ], "ret": "node.hold" },
              "branches": [ { "when": [ "in_scope" ], "nodes": [ "plan" ], "ret": "node.plan" } ] }
          ],
          "inputs": [
            { "id": "notes", "label": "Referral notes", "required": true },
            { "id": "kind", "label": "Kind", "required": true, "type": "enum", "values": [ "new", "follow_up" ] }
          ],
          "tags": [],
          "macros": { "closing": "macros/closing.md" },
          "deliverables": [
            { "id": "consult", "label": "Consultation note", "check": "node.coverage",
              "sources": [ "node.assessment", "node.sections", "node.triage", "node.route" ] }
          ],
          "snippets": { "standards": "snippets/standards.md", "sections": "snippets/sections/" }
        }
        """;

    // 26: a macro folder, read by a prompt as an iterable.
    private static readonly string MacroFolderAt26 = Header26 + """

          "nodes": [
            { "id": "extract", "label": "Extract concepts", "prompt": "prompts/extract.md", "format": "concept_list", "onInvalid": "fail" },
            { "id": "assessment", "label": "Assessment", "prompt": "prompts/assessment.md", "macros": [ { "id": "closing", "at": "after" } ], "format": "prose" },
            { "id": "section_notes", "label": "Section notes", "prompt": "prompts/section.md", "format": "prose" },
            { "id": "sections", "label": "Sections", "for": "item in snippet.sections", "nodes": [ "section_notes" ], "ret": "node.section_notes" }
          ],
          "inputs": [ { "id": "notes", "label": "Referral notes", "required": true } ],
          "tags": [],
          "macros": { "closing": "macros/closing.md", "section_notes": "macros/section_notes/" },
          "deliverables": [ { "id": "consult", "label": "Consultation note", "sources": [ "node.assessment", "node.sections" ] } ],
          "snippets": { "standards": "snippets/standards.md", "sections": "snippets/sections/" }
        }
        """;

    private static string Item(string label, string? instruction = null) =>
        "{\n  \"label\": \"" + label + "\"" + (instruction is null ? "" : ",\n  \"instruction\": \"" + instruction + "\"") + "\n}\n";

    private const string FolderIndex = """[ { "id": "hpi", "file": "hpi.md" }, { "id": "plan", "file": "plan.md" } ]""";

    private static readonly IReadOnlyDictionary<string, string> Files26 = new Dictionary<string, string>
    {
        ["prompts/assessment.md"] = "Assess.\n{{ snippet.standards.content }}\n{{ input.notes }}\n{{ for c in node.extract.value.concepts }}- {{ c }}\n{{ end }}",
        ["prompts/extract.md"] = "Extract the concepts from:\n{{ input.notes }}",
        ["prompts/scope.md"] = "Is this in scope? {{ input.notes }}",
        ["prompts/section.md"] = "{{ item.label }}: {{ item.content }}",
        ["snippets/standards.md"] = Item("Local standards") + "Follow the local standards.",
        ["snippets/sections/index.json"] = FolderIndex,
        ["snippets/sections/hpi.md"] = Item("HPI") + "History: {{ input.notes }}",
        ["snippets/sections/plan.md"] = Item("Plan") + "Plan.",
        ["macros/closing.md"] = Item("Closing", "Add a closing line if the plan changed.") + "Closing: {{ profile.name }}.",
    };

    private static readonly IReadOnlyDictionary<string, string> MacroFolderFiles26 = new Dictionary<string, string>(Files26)
    {
        ["prompts/assessment.md"] = "Assess. {{ for m in macro.section_notes }}{{ m.label }}: {{ m.prompt }}{{ end }}",
        ["macros/section_notes/index.json"] = FolderIndex,
        ["macros/section_notes/hpi.md"] = Item("HPI notes", "Note the history.") + "History noted: {{ profile.name }}.",
        ["macros/section_notes/plan.md"] = Item("Plan notes", "Note the plan.") + "Plan noted.",
    };

    // ----- run diagrams ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A run (<see cref="Job"/>'s body, as the Api serves it), the boxes the run diagram must show with their state class,
    /// and text its diagram must also show.
    /// </summary>
    internal sealed record RunShape(string Name, string Detail, (string Class, string Box)[] States, string[] Texts, bool Dashed = false);

    private static readonly JsonSerializerOptions Camel = new(JsonSerializerDefaults.Web);

    private static string Json(object value) => JsonSerializer.Serialize(value, Camel);

    /// <summary>One node of a job's snapshot.</summary>
    private static object Node(string id, string label, string? from = null, string? forEach = null) => new
    {
        id,
        label,
        promptId = "p",
        forEach,
        bindings = from is null ? null : new Dictionary<string, object> { ["in"] = new { from = "node:" + from } },
    };

    private static object Row(string id, string label, string status, string? error = null, string? reason = null) =>
        new { nodeId = id, label, status, error, reason };

    /// <summary>A job body of <paramref name="status"/> over its nodes and rows (a row's key is its node's id, or <c>node:item</c>).</summary>
    private static string Job(string status, object[] nodes, Dictionary<string, object> rows, int schemaVersion = 10, object? more = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["jobId"] = "0123456789abcdef0123456789abcdef",
            ["appUserId"] = "u1",
            ["status"] = status,
            ["totalBlockCount"] = 1,
            ["completedBlockCount"] = status == "Completed" ? 1 : 0,
            ["failedBlockCount"] = status == "Failed" ? 1 : 0,
            ["generatedBlocks"] = new Dictionary<string, string>(),
            ["failedBlocks"] = new Dictionary<string, string>(),
            ["success"] = status == "Completed",
            ["schemaVersion"] = schemaVersion,
            ["nodes"] = nodes,
            ["nodeOutputs"] = rows,
        };
        foreach (var pair in more is null ? [] : JsonSerializer.SerializeToElement(more, Camel).EnumerateObject())
        {
            body[pair.Name] = pair.Value;
        }

        return Json(body);
    }

    private static object[] Chain() =>
    [
        Node("extract", "Extracting clinical concepts"),
        Node("identify", "Identifying primary problem", "extract"),
        Node("draft", "Drafting the note", "identify"),
    ];

    private static Dictionary<string, object> Rows(params (string Key, string Status)[] rows) =>
        rows.ToDictionary(row => row.Key, row => Row(row.Key.Split(':')[0], row.Key, row.Status));

    /// <summary>A loop row (<c>kind: for</c>), a while row, and the body nodes of a specVersion 30 record.</summary>
    private static object Flow(string id, string label, string kind, string[] body, string ret, object? extra = null)
    {
        var node = new Dictionary<string, object?>
        {
            ["id"] = id,
            ["label"] = label,
            ["kind"] = kind,
            ["body"] = body,
            ["ret"] = ret,
        };
        foreach (var pair in extra is null ? [] : JsonSerializer.SerializeToElement(extra, Camel).EnumerateObject())
        {
            node[pair.Name] = pair.Value;
        }

        return node;
    }

    private static object Body(string id, string label, string owner) => new { id, label, promptId = "p", @in = owner };

    public static IReadOnlyList<RunShape> Runs { get; } =
    [
        new("chain-completed", Job("Completed", Chain(), Rows(("extract", "Completed"), ("identify", "Completed"), ("draft", "Completed")),
                more: new { assembledDocuments = new[] { new { resultId = "consult", label = "Consultation note", text = "The note." } } }),
            [("done", "Extracting clinical concepts"), ("done", "Identifying primary problem"), ("done", "Drafting the note"), ("done", "Consultation note")],
            []),
        new("one-node-skipped", Job("Completed",
                [Node("extract", "Extracting clinical concepts"), Node("letter", "Drafting the patient letter", "extract")],
                Rows(("extract", "Completed"), ("letter", "Skipped")),
                more: new { skippedDocuments = new[] { new { resultId = "letter", label = "Patient letter", reason = "A new patient gets no letter." } } }),
            [("done", "Extracting clinical concepts"), ("skipped", "Drafting the patient letter"), ("skipped", "Patient letter")],
            [], Dashed: true),
        new("failed-with-later-nodes-yet-to-run", Job("Failed", Chain(),
                new Dictionary<string, object>
                {
                    ["extract"] = Row("extract", "Extracting clinical concepts", "Completed"),
                    ["identify"] = Row("identify", "Identifying primary problem", "Failed", error: "The reply was not valid."),
                }),
            [("done", "Extracting clinical concepts"), ("failed", "Identifying primary problem"), ("ranNot", "Drafting the note")],
            []),
        new("running", Job("Running", Chain(), Rows(("extract", "Completed"), ("identify", "Running"))),
            [("done", "Extracting clinical concepts"), ("running", "Identifying primary problem"), ("ranNot", "Drafting the note")],
            []),
        new("for-stopped-early", Job("Completed",
                [
                    Flow("sections", "Sections", "for", ["draft"], "draft", new { collection = "snippet.sections", count = 3 }),
                    Body("draft", "Drafting a section", "sections"),
                ],
                new Dictionary<string, object>
                {
                    ["sections"] = Row("sections", "Sections", "Completed"),
                    ["draft:hpi"] = Row("draft", "Drafting a section", "Completed"),
                    ["sections:plan"] = Row("sections", "Sections", "Skipped", reason: "not run: the until held"),
                    ["sections:exam"] = Row("sections", "Sections", "Skipped", reason: "not run: the until held"),
                }, schemaVersion: 11),
            [("done", "Drafting a section"), ("done", "for item in snippet.sections")],
            ["1/1 · 2 not run"]),
        new("foreach-items-one-failed", Job("Failed",
                [
                    Node("draft", "Drafting section", forEach: "data:standards"),
                    Node("apply", "Applying patient information", "draft", forEach: "data:standards"),
                    Node("tidy", "Tidying section", "apply", forEach: "data:standards"),
                ],
                new Dictionary<string, object>
                {
                    ["draft:history"] = Row("draft", "Drafting section", "Completed"),
                    ["draft:plan"] = Row("draft", "Drafting section", "Completed"),
                    ["draft:exam"] = Row("draft", "Drafting section", "Completed"),
                    ["apply:history"] = Row("apply", "Applying patient information", "Completed"),
                    ["apply:plan"] = Row("apply", "Applying patient information", "Failed", error: "The reply was not valid."),
                },
                schemaVersion: 8,
                more: new
                {
                    collections = new[]
                    {
                        new { collectionId = "standards", items = new[] { new { id = "history", name = "History" }, new { id = "plan", name = "Plan" }, new { id = "exam", name = "Exam" } } },
                    },
                }),
            [("done", "Drafting section"), ("failed", "Applying patient information"), ("ranNot", "Tidying section")],
            ["per data:standards item (3/3)", "per data:standards item (1/3)", "per data:standards item (0/3)"]),
        new("case-one-branch-taken", Job("Completed",
                [
                    Node("scope", "Scoping the referral"),
                    Flow("route", "Routing the referral", "case", ["plan", "hold"], "plan", new { expression = "node.scope.value", branch = "in_scope" }),
                    Body("plan", "Planning the visit", "route"),
                ],
                Rows(("scope", "Completed"), ("route", "Completed"), ("plan", "Completed")), schemaVersion: 11),
            [("done", "Scoping the referral"), ("done", "Planning the visit"), ("done", "case: node.scope.value"), ("skipped", "hold")],
            ["branch: in_scope", "pruned"], Dashed: true),
        new("for-in-for", Job("Completed",
                [
                    Flow("parts", "Sections", "for", ["outline", "paragraphs"], "paragraphs", new { collection = "snippet.sections", count = 2 }),
                    Body("outline", "Outlining the section", "parts"),
                    Flow("paragraphs", "Paragraphs", "for", ["draft_paragraph"], "draft_paragraph", new { collection = "node.outline.value.points", @in = "parts" }),
                    Body("draft_paragraph", "Drafting the paragraph", "paragraphs"),
                ],
                new Dictionary<string, object>
                {
                    ["parts"] = Row("parts", "Sections", "Completed"),
                    ["paragraphs"] = Row("paragraphs", "Paragraphs", "Completed"),
                    ["outline:history"] = Row("outline", "Outlining the section", "Completed"),
                    ["outline:plan"] = Row("outline", "Outlining the section", "Completed"),
                    ["draft_paragraph:history/1"] = Row("draft_paragraph", "Drafting the paragraph", "Completed"),
                    ["draft_paragraph:history/2"] = Row("draft_paragraph", "Drafting the paragraph", "Completed"),
                    ["draft_paragraph:plan/1"] = Row("draft_paragraph", "Drafting the paragraph", "Completed"),
                },
                schemaVersion: 11,
                more: new
                {
                    loopInstances = new[]
                    {
                        new { loopId = "paragraphs", path = "history", count = 2, resolvedAtUtc = "2026-09-01T10:01:00Z" },
                        new { loopId = "paragraphs", path = "plan", count = 1, resolvedAtUtc = "2026-09-01T10:02:00Z" },
                    },
                }),
            [("done", "Outlining the section"), ("done", "Drafting the paragraph"), ("done", "for item in node.outline.value.points")],
            ["2 instances"]),
        new("while-stopped-at-its-bound", Job("Completed",
                [
                    Flow("refine", "Refining the summary", "while", ["draft_summary", "judge"], "draft_summary",
                        new { expression = "node.judge.value.verdict != \"good\"", max = 3, passes = 3, stopped = "bound", stopReason = "the bound of 3 passes was reached" }),
                    Body("draft_summary", "Drafting the summary", "refine"),
                    Body("judge", "Judging the summary", "refine"),
                ],
                new Dictionary<string, object>
                {
                    ["refine"] = Row("refine", "Refining the summary", "Completed"),
                    ["draft_summary:1"] = Row("draft_summary", "Drafting the summary", "Completed"),
                    ["judge:1"] = Row("judge", "Judging the summary", "Completed"),
                    ["draft_summary:2"] = Row("draft_summary", "Drafting the summary", "Completed"),
                    ["judge:2"] = Row("judge", "Judging the summary", "Completed"),
                    ["draft_summary:3"] = Row("draft_summary", "Drafting the summary", "Completed"),
                    ["judge:3"] = Row("judge", "Judging the summary", "Completed"),
                }, schemaVersion: 11),
            [("done", "Drafting the summary"), ("done", "Judging the summary"), ("done", "while: node.judge.value.verdict")],
            ["3 passes — stopped at its bound", "(3/3 passes)"]),
    ];

    public static IEnumerable<object[]> RunNames => Runs.Select(run => new object[] { run.Name });

    public static RunShape Run(string name) => Runs.Single(run => run.Name == name);
}
