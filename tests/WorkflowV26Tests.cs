using System.Text.Json.Nodes;
using Consultologist.PackageFormat;

namespace Consultologist.Api.Tests;

/// <summary>
/// The 26 packages and the seam that lets them through while 26 is wired but
/// not yet accepted (#1150; the bump is #1149). <see cref="Minimal"/> is the
/// design's minimal 26 package (#1100: a loop over a snippet folder, its one
/// body node returned; #1101: the deliverable naming its sources; #1102: each
/// node naming its prompt file) — valid at 26. <see cref="FromV25"/> is the 25 minimal with its version
/// raised — invalid at 26 by design, every key 26 retires in it — for the
/// retirement facts.
/// </summary>
public static class V26Package
{
    public static readonly IReadOnlyCollection<int> Accepting26 = WorkflowPackageManifestJson.ReaderSpecVersions.Append(26).ToList();

    /// <summary>
    /// The minimal 26 package: extract (concept_list), scope (classification),
    /// assessment (prose; the closing macro after it), coverage (terms_subset),
    /// section_notes (prose) run by the loop `sections` over snippet.sections
    /// and returned by it; one deliverable, one macro, one folder of two items.
    /// </summary>
    public static (WorkflowPackageManifest Manifest, Dictionary<string, string> Files) Minimal()
    {
        var (manifest, files) = V25Package.Minimal();

        var at26 = manifest with
        {
            SpecVersion = 26,
            // #1102: a node names its prompt file; prompts[] is retired.
            Prompts = null,
            // #1105: a macro's label and instruction are its file's header's; the manifest keeps id and file.
            Macros = new List<WorkflowMacroSpec> { new("closing", null, "macros/closing.md") },
            Nodes = new List<WorkflowNodeSpec>
            {
                new("extract", "Extract concepts", Prompt: "prompts/extract.md", Format: "concept_list", OnInvalid: WorkflowOnInvalid.Fail),
                new("scope", "Scope", Prompt: "prompts/scope.md", Format: "classification", OnInvalid: WorkflowOnInvalid.Fail,
                    With: new Dictionary<string, JsonNode?> { ["values"] = new JsonArray("in_scope", "out_of_scope") }),
                new("assessment", "Assessment", Prompt: "prompts/assessment.md", Format: "prose",
                    Macros: new List<WorkflowNodeMacroSpec> { new("closing", At: WorkflowNodeMacroSpec.After) }),
                new("section_notes", "Section notes", Prompt: "prompts/section.md", Format: "prose"),
                new("coverage", "Coverage", Format: "terms_subset", OnInvalid: WorkflowOnInvalid.Fail,
                    With: new Dictionary<string, JsonNode?> { ["of"] = "node.extract", ["in"] = "node.extract", ["failWith"] = "The note names problems the source does not." }),
                new("sections", "Sections", For: "item in snippet.sections", Nodes: new List<string> { "section_notes" }, Ret: "node.section_notes"),
            },
            // #1101: the deliverable composes the assessment and the loop (the 25
            // aggregator's two sources), checked by coverage.
            Deliverables = new List<WorkflowDeliverableSpec> { new("consult", null, "Consultation note", Check: "node.coverage", Sources: new List<string> { "node.assessment", "node.sections" }) },
        };

        var files26 = new Dictionary<string, string>(files, StringComparer.Ordinal)
        {
            // #1105 (§ 5): a snippet, a folder item and a macro file open with a JSON
            // header — label (and the macro's instruction); the folder's index is the
            // ordered [{ id, file }] list; the item's gate (#1094) would be its header's if.
            ["snippets/sections/index.json"] = """[ { "id": "hpi", "file": "hpi.md" }, { "id": "plan", "file": "plan.md" } ]""",
            ["snippets/standards.md"] = Header("Local standards") + "Follow the local standards.",
            ["snippets/sections/hpi.md"] = Header("HPI") + "History: {{ input.notes }}",
            ["snippets/sections/plan.md"] = Header("Plan") + "Plan.",
            ["macros/closing.md"] = Header("Closing", instruction: "Add a closing line if the plan changed.") + "Closing: {{ profile.name }}.",
            ["prompts/section.md"] = "{{ item.label }}: {{ item.content }}",
        };

        return (at26, files26);
    }

    /// <summary>A JSON header (§ 5.1) to prefix a text with — the first line `{`, the last `}`, one newline consumed.</summary>
    public static string Header(string? label, string? instruction = null, string? @if = null, bool? optional = null, bool? @default = null)
    {
        var keys = new List<string>();
        if (label is not null) keys.Add($"  \"label\": {System.Text.Json.JsonSerializer.Serialize(label)}");
        if (instruction is not null) keys.Add($"  \"instruction\": {System.Text.Json.JsonSerializer.Serialize(instruction)}");
        if (optional is not null) keys.Add($"  \"optional\": {(optional.Value ? "true" : "false")}");
        if (@default is not null) keys.Add($"  \"default\": {(@default.Value ? "true" : "false")}");
        if (@if is not null) keys.Add($"  \"if\": {System.Text.Json.JsonSerializer.Serialize(@if)}");
        return "{\n" + string.Join(",\n", keys) + "\n}\n";
    }

    /// <summary>The 25 minimal raised to 26 — every key 26 retires, for the retirement facts.</summary>
    public static (WorkflowPackageManifest Manifest, Dictionary<string, string> Files) FromV25()
    {
        var (manifest, files) = V25Package.Minimal();
        return (manifest with { SpecVersion = 26 }, files);
    }

    public static WorkflowPackageValidator.ValidationResult Validate((WorkflowPackageManifest Manifest, Dictionary<string, string> Files) bundle) =>
        WorkflowPackageValidator.Validate(bundle.Manifest, bundle.Files, TestOutputContracts.CatalogSchemas, null, V25Package.Catalog(), Accepting26);

    public static List<string> Errors((WorkflowPackageManifest Manifest, Dictionary<string, string> Files) bundle) => Validate(bundle).Errors;

    public static List<string> Warnings((WorkflowPackageManifest Manifest, Dictionary<string, string> Files) bundle) => Validate(bundle).Warnings;

    /// <summary>The errors of a 26 package built from the minimal — every one, since #1102 (the name stays for the facts that grew with the path).</summary>
    public static List<string> FlowErrors((WorkflowPackageManifest Manifest, Dictionary<string, string> Files) bundle) => Errors(bundle);

    public static List<string> FlowErrors(Func<WorkflowPackageManifest, WorkflowPackageManifest> change, Action<Dictionary<string, string>>? withFiles = null)
    {
        var (manifest, files) = Minimal();
        withFiles?.Invoke(files);
        return FlowErrors((change(manifest), files));
    }

    public static WorkflowNodeSpec Node(WorkflowPackageManifest manifest, string id) => manifest.Nodes!.First(n => n.Id == id);

    public static WorkflowPackageManifest WithNode(WorkflowPackageManifest manifest, string id, Func<WorkflowNodeSpec, WorkflowNodeSpec> change) =>
        manifest with { Nodes = manifest.Nodes!.Select(n => n.Id == id ? change(n) : n).ToList() };

    public static WorkflowPackageManifest WithNodes(WorkflowPackageManifest manifest, params WorkflowNodeSpec[] added) =>
        manifest with { Nodes = manifest.Nodes!.Concat(added).ToList() };
}

public class WorkflowV26Tests
{
    private static List<string> Errors(Func<WorkflowPackageManifest, WorkflowPackageManifest> change)
    {
        var (manifest, files) = V26Package.FromV25();
        return V26Package.Errors((change(manifest), files));
    }

    [Fact]
    public void ThePublicEntry_Accepts26_SinceTheBump_AndRefuses31()
    {
        // #1149: the accepted set carries 26 (with the store's set; the editor's
        // authoring mirror lags by name until #1164). The seam and the public
        // door agree; the version after the newest (27 since #1237) is what the
        // set refuses now.
        Assert.Contains(26, WorkflowPackageValidator.AcceptedSpecVersions);

        var (manifest, files) = V26Package.Minimal();
        var result = WorkflowPackageValidator.Validate(manifest, files, TestOutputContracts.CatalogSchemas, null, V25Package.Catalog());
        Assert.Empty(result.Errors);

        var next = WorkflowPackageValidator.Validate(manifest with { SpecVersion = 31 }, files, TestOutputContracts.CatalogSchemas, null, V25Package.Catalog());
        Assert.Contains(next.Errors, e => e.StartsWith("specVersion 31 is not supported", StringComparison.Ordinal));
    }

    [Fact]
    public void TheSeam_Routes26_ToThe26Path()
    {
        var errors = V26Package.Errors(V26Package.FromV25());

        Assert.DoesNotContain(errors, e => e.StartsWith("specVersion 26 is not supported", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("retired at specVersion 26", StringComparison.Ordinal));
    }

    [Fact]
    public void Prompts_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = V26Package.Errors(V26Package.FromV25());

        Assert.Contains("prompts is retired at specVersion 26; a node names its prompt file (nodes[].prompt: \"<path>\").", errors);
    }

    [Fact]
    public void ANodeForEach_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = V26Package.Errors(V26Package.FromV25());

        Assert.Contains("Node 'section_notes' declares forEach, which is retired at specVersion 26; a for node whose body holds the node (nodes[].for: \"item in snippet.<folder>\" | \"item in input.<id>\").", errors);
    }

    [Fact]
    public void ANodeWhen_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = Errors(m => V25Package.WithNode(m, "assessment", n => n with { When = "input.kind == \"new\"" }));

        Assert.Contains("Node 'assessment' declares when, which is retired at specVersion 26; an if node whose body holds the node (nodes[].if).", errors);
    }

    [Fact]
    public void ANodeAggregate_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = V26Package.Errors(V26Package.FromV25());

        Assert.Contains("Node 'all' declares aggregate, which is retired at specVersion 26; a deliverable names its sources (deliverables[].sources).", errors);
    }

    [Fact]
    public void ANodeInstanceForItem_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = Errors(m => V25Package.WithNode(m, "section_notes", n => n with
        {
            Macros = new List<WorkflowNodeMacroSpec> { new("closing", At: WorkflowNodeMacroSpec.After, ForItem: "hpi") },
        }));

        Assert.Contains("Node 'section_notes' macro 'closing' declares forItem, which is retired at specVersion 26; the instance's if on item.id (if: \"item.id == \\\"<item>\\\"\").", errors);
    }

    [Fact]
    public void ANodeInstanceWhen_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = Errors(m => V25Package.WithNode(m, "assessment", n => n with
        {
            Macros = new List<WorkflowNodeMacroSpec> { new("closing", At: WorkflowNodeMacroSpec.After, When: "input.kind == \"new\"") },
        }));

        Assert.Contains("Node 'assessment' macro 'closing' declares when, which is retired at specVersion 26; a gate is keyed if; when is a case branch's label only.", errors);
    }

    [Fact]
    public void ADeliverableNode_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = V26Package.Errors(V26Package.FromV25());

        Assert.Contains("Deliverable 'consult' declares node, which is retired at specVersion 26; a deliverable names its sources (deliverables[].sources).", errors);
    }

    [Fact]
    public void ADeliverableWhen_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = Errors(m => m with
        {
            Deliverables = m.Deliverables!.Select(d => d with { When = "input.kind == \"new\"" }).ToList(),
        });

        Assert.Contains("Deliverable 'consult' declares when, which is retired at specVersion 26; a gate is keyed if; when is a case branch's label only.", errors);
    }

    [Fact]
    public void ADeliverableInstanceWhen_RetiredAt26_IsRefusedWithItsReplacement()
    {
        var errors = Errors(m => m with
        {
            Deliverables = m.Deliverables!.Select(d => d with
            {
                Macros = new List<WorkflowDeliverableMacroSpec> { new("closing", At: "append", When: "input.kind == \"new\"") },
            }).ToList(),
        });

        Assert.Contains("Deliverable 'consult' macro 'closing' declares when, which is retired at specVersion 26; a gate is keyed if; when is a case branch's label only.", errors);
    }

    [Fact]
    public void AFolderItemWhen_RetiredAt26_IsRefusedWithItsReplacement()
    {
        // #1105: the 25 index object is refused whole (its items unread), so the
        // item's when is met on the 26 list — a when key on an item of [{ id, file }].
        var errors = V26Package.FlowErrors(m => m, files => files["snippets/sections/index.json"] =
            """[ { "id": "hpi", "file": "hpi.md" }, { "id": "plan", "file": "plan.md", "when": "input.kind == \"new\"" } ]""");

        Assert.Contains("Snippet folder 'sections' item 'plan' declares when, which is retired at specVersion 26; a gate is keyed if in the item file's header; when is a case branch's label only.", errors);
        Assert.DoesNotContain(errors, e => e.StartsWith("Snippet folder 'sections' item 'hpi' declares when", StringComparison.Ordinal));

        var raised = V26Package.Errors(V26Package.FromV25());
        Assert.Contains("Snippet folder 'sections' index.json at specVersion 26 is an ordered list [{ id, file }]; name and when live in the item file's header.", raised);
    }

    [Fact]
    public void The25Retirements_StillHold_At26()
    {
        var errors = Errors(m => m with { Preludes = new Dictionary<string, string> { ["x"] = "prompts/_x.md" } });

        Assert.Contains(errors, e => e.StartsWith("preludes is retired at specVersion 25;", StringComparison.Ordinal));
    }

    [Fact]
    public void AKeyAbsent_MeetsNoRetirementSentence()
    {
        // The raised 25 minimal meets only the retirements its keys earn: the
        // prompts, forEach, aggregate, deliverable node, the macro's label and
        // instruction in the manifest (#1105), and the folder index's item name
        // (×2) and the one when (the 25 index object is refused whole first —
        // its items are not read; those three ride the index sentence).
        var errors = V26Package.Errors(V26Package.FromV25()).Where(e => e.Contains("retired at specVersion 26", StringComparison.Ordinal)).ToList();

        Assert.Equal(6, errors.Count);
    }

    [Fact]
    public void TheMinimalPackage_IsValid()
    {
        // #1102: the first 26 package the path accepts whole — the design's minimal.
        var result = V26Package.Validate(V26Package.Minimal());

        Assert.True(result.IsValid, string.Join(" | ", result.Errors));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void TheV25Minimal_IsUntouched_ByThe26Path()
    {
        var result = V25Package.Validate(V25Package.Minimal(), V25Package.Catalog());

        Assert.True(result.IsValid, string.Join(" | ", result.Errors));
    }
}
