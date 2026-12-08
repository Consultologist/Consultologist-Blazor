using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Consultologist.Api.Workflow;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Tests;

/// <summary>
/// #407: exports the conformance suite that consultologist-package-format
/// publishes — the artifact that lets somebody outside this repo check a
/// manifest without building the engine.
///
/// Expectations are not hand-written. Every case is run through the real
/// validator and whatever it says is what gets recorded, so a fixture can
/// never claim an error message the engine does not produce.
///
/// Skipped unless CONFORMANCE_EXPORT names a directory to write into: this is
/// a generator, and regenerating on every CI run would be a slow way to write
/// files nobody reads.
/// </summary>
public partial class ConformanceFixtureExport
{
    private sealed record Case(
        string Id,
        int SpecVersion,
        string Description,
        WorkflowPackageManifest Manifest,
        IReadOnlyDictionary<string, string> Files);

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static List<Case> Cases()
    {
        var v5 = V5Fixtures.Manifest();
        var v6 = V6Fixtures.SingleCollection();
        var v7 = V7Fixtures.Minimal();
        var v7Multi = V7Fixtures.MultiDeliverable();
        var v8 = V8Fixtures.Minimal();
        var v8Typed = V8Fixtures.Typed();
        var v8Conditional = V8Fixtures.Conditional();

        var cases = new List<Case>
        {
            new("v5-minimal", 5, "The canonical v5 package: one collection, forEach sections, a single result.", v5, V5Fixtures.Files(v5)),
            new("v6-single-collection", 6, "v5 with an aggregator node as the deliverable — the v6 closure.", v6, V6Fixtures.Files(v6)),
            new("v7-minimal", 7, "One declared input, one deliverable. The smallest v7 package.", v7, V6Fixtures.Files(v7)),
            new("v7-multi-deliverable", 7, "Two independent chains, two declared deliverables, one optional input.", v7Multi, V6Fixtures.Files(v7Multi)),
            new("v8-minimal-is-v7-plus-a-line", 8, "The migration v8 promises: a valid v7 manifest with specVersion 8 and nothing else changed.", v8, V6Fixtures.Files(v8)),
            new("v8-typed-inputs", 8, "One input of each declared type: text, date, enum with values, optional boolean.", v8Typed, V6Fixtures.Files(v8Typed)),
            new("v8-conditional-deliverable", 8, "A deliverable that fires only when an enum input takes a given value.", v8Conditional, V6Fixtures.Files(v8Conditional)),
        };

        // Invalid cases. Each breaks exactly one rule against a baseline that is
        // otherwise valid, so the recorded error is attributable.
        void Invalid(string id, int spec, string description, WorkflowPackageManifest manifest, IReadOnlyDictionary<string, string>? files = null)
            => cases.Add(new Case(id, spec, description, manifest, files ?? V6Fixtures.Files(manifest)));

        Invalid("invalid-spec-version-unsupported", 3,
            "A specVersion the engine does not accept. Pre-v5 packages are archived, not executable.",
            v8 with { SpecVersion = 3 });

        Invalid("invalid-derived-from-latest", 8,
            "derivedFrom naming a moving pointer. Lineage must always be a concrete version.",
            v8 with { DerivedFrom = "general@latest" });

        Invalid("invalid-inputs-before-v7", 6,
            "Declared inputs on a v6 manifest. A section the version does not have is an error, never a silently ignored field.",
            v6 with { Inputs = new List<WorkflowInputSpec> { new("consult_draft", "Consult draft") } });

        Invalid("invalid-results-before-v7", 6,
            "A declared result set on a v6 manifest, which knows only a single result.",
            v6 with { Results = new List<WorkflowDeliverableSpec> { new("note", "node:assemble-note", "Note") } });

        // From the multi-deliverable baseline, which declares results and no
        // result: adding result to v7-minimal changes nothing, because minimal
        // already carries the singular form inherited from v6.
        Invalid("invalid-result-and-results-together", 7,
            "Both the v5/v6 single result and the v7 result set. One package, one answer.",
            v7Multi with { Result = "node:assemble-note" });

        Invalid("invalid-typed-input-before-v8", 7,
            "An input declaring a type on a v7 manifest. Types arrive with v8.",
            v7 with { Inputs = new List<WorkflowInputSpec> { new("consult_draft", "Consult draft", Type: WorkflowInputTypes.Date) } });

        Invalid("invalid-condition-before-v8", 7,
            "A deliverable condition on a v7 manifest. Conditions arrive with v8.",
            v7Multi with { Results = v7Multi.Results!.Select((r, i) => i == 1 ? r with { When = "encounter_kind == follow_up" } : r).ToList() });

        Invalid("invalid-values-without-enum", 8,
            "values declared on an input that is not an enum. values belongs to enum and to nothing else.",
            V8Fixtures.WithInput(new WorkflowInputSpec("seen_on", "Date seen", Type: WorkflowInputTypes.Date,
                Values: new List<string> { "yes", "no" })));

        Invalid("invalid-enum-without-values", 8,
            "An enum input with no values to choose from.",
            V8Fixtures.WithInput(new WorkflowInputSpec("encounter_kind", "Encounter kind", Type: WorkflowInputTypes.Enum)));

        Invalid("invalid-unknown-input-type", 8,
            "An input type the format does not define.",
            V8Fixtures.WithInput(new WorkflowInputSpec("seen_on", "Date seen", Type: "timestamp")));

        Invalid("invalid-missing-prompt-file", 8,
            "A prompt the manifest references and the bundle does not carry.",
            v8, V6Fixtures.Files(v8).Where(f => !f.Key.EndsWith("section-instructions.md", StringComparison.Ordinal))
                .ToDictionary(f => f.Key, f => f.Value, StringComparer.Ordinal));

        // Same reason: emptied on the baseline that uses the result SET, or the
        // singular result survives and the package fails the "not both" rule
        // instead — a different error wearing this case's name.
        Invalid("invalid-empty-results", 8,
            "A result set declaring no deliverables. A package that can produce nothing is not a package.",
            v7Multi with { SpecVersion = 8, Results = new List<WorkflowDeliverableSpec>() });

        // v9 (#453). Generated here ahead of the registry release; published
        // with the v9 prose by #430. Tags are required at 9, so the minimal v9
        // manifest is v8's plus the version line AND an empty tags array.
        var v9 = V9Fixtures.Minimal();
        var v9Tagged = v9 with { Tags = new List<string> { "oncology", "Breast", "new-patient" } };
        cases.Add(new Case("v9-minimal-is-v8-plus-two-lines", 9,
            "The migration v9 promises: a valid v8 manifest with specVersion 9 and an empty tags array, nothing else changed.",
            v9, V6Fixtures.Files(v9)));
        cases.Add(new Case("v9-tagged", 9,
            "Three tags in authored order; case is kept as written.",
            v9Tagged, V6Fixtures.Files(v9Tagged)));

        // #448: a name is a path; a nested derivedFrom is a well-formed ref on
        // every version. Recorded at 9 beside the other v9 cases.
        var v9Nested = v9 with { DerivedFrom = "oncology/breast@v2026.08.1" };
        cases.Add(new Case("v9-nested-derived-from", 9,
            "A derivedFrom naming a nested package (oncology/breast). Package names are paths of up to four segments; a flat name is a one-segment path.",
            v9Nested, V6Fixtures.Files(v9Nested)));

        Invalid("invalid-tags-omitted-at-v9", 9,
            "A v9 manifest without tags. Every v9 manifest states its tags; an empty array is how it says none.",
            v9 with { Tags = null });

        Invalid("invalid-tags-before-v9", 8,
            "A tags array on a v8 manifest, even an empty one. A section the version does not have is an error.",
            v8 with { Tags = new List<string>() });

        Invalid("invalid-tag-repeated-ignoring-case", 9,
            "Two tags that differ only in case. A filter treats them as one, so the manifest may not declare two.",
            v9 with { Tags = new List<string> { "oncology", "Oncology" } });

        // ----- #430: the v9 release's coverage — a rejection case for every
        // publish-time refusal the design record names (§§ 4–6). § 7's rules
        // (document multiplicity, the aggregate cap, the content floor) and
        // the supplied-value rules of § 4's wire table are START-TIME: they
        // guard a request, not a manifest, so the validator this suite replays
        // never says them and no case can carry them. The same holds for the
        // empty fan (v9 § 5, #434): an empty array is a request.

        // § 4 metadata — title and description (#432).
        Invalid("invalid-title-before-v9", 8,
            "A title on a v8 manifest. The section arrives at 9; before it, a known field is an error, never ignored.",
            v8Typed with { Title = "Breast oncology consults" });
        Invalid("invalid-description-before-v9", 8,
            "A description on a v8 manifest, for the same rule.",
            v8Typed with { Description = "Referral triage." });
        Invalid("invalid-title-empty", 9,
            "A whitespace-only title. Clearing is done by omitting the field, not by blanking it.",
            v9 with { Title = "   " });
        Invalid("invalid-title-multiline", 9,
            "A title spanning lines. It is shown beside the ref on one line everywhere.",
            v9 with { Title = "Breast\nclinic" });
        Invalid("invalid-title-too-long", 9,
            "A title over 80 UTF-16 code units.",
            v9 with { Title = new string('a', 81) });
        Invalid("invalid-description-empty", 9,
            "A whitespace-only description.",
            v9 with { Description = " " });
        Invalid("invalid-description-too-long", 9,
            "A description over 500 UTF-16 code units.",
            v9 with { Description = new string('a', 501) });

        // § 4 metadata — tags (#453), beyond the three cases above.
        Invalid("invalid-tag-empty", 9,
            "A blank tag, named by position.",
            v9 with { Tags = new List<string> { "oncology", "   " } });
        Invalid("invalid-tag-multiline", 9,
            "A tag spanning lines.",
            v9 with { Tags = new List<string> { "breast\nclinic" } });
        Invalid("invalid-tag-untrimmed", 9,
            "A tag with leading or trailing whitespace. The stored spelling is the label.",
            v9 with { Tags = new List<string> { " oncology" } });
        Invalid("invalid-tag-too-long", 9,
            "A tag over 32 UTF-16 code units.",
            v9 with { Tags = new List<string> { new string('a', 33) } });
        Invalid("invalid-too-many-tags", 9,
            "Twenty-one tags. Twenty is the ceiling.",
            v9 with { Tags = Enumerable.Range(0, 21).Select(i => $"tag-{i}").ToList() });

        // § 4 structured inputs — version gates at 8.
        Invalid("invalid-structured-type-at-v8", 8,
            "A number input on a v8 manifest. The scalar set widens at 9.",
            V8Fixtures.Typed() with { Inputs = V8Fixtures.Typed().Inputs!
                .Append(new WorkflowInputSpec("length_of_stay", "Length of stay", Required: false, Type: WorkflowInputTypes.Number)).ToList() });
        Invalid("invalid-items-at-v8", 8,
            "An items declaration on a v8 manifest. Arrays arrive at 9.",
            V8Fixtures.Typed() with { Inputs = V8Fixtures.Typed().Inputs!
                .Append(new WorkflowInputSpec("prior_notes", "Prior notes", Required: false, Items: WorkflowInputTypes.Text)).ToList() });
        Invalid("invalid-fields-at-v8", 8,
            "A fields declaration on a v8 manifest. Objects arrive at 9.",
            V8Fixtures.Typed() with { Inputs = V8Fixtures.Typed().Inputs!
                .Append(new WorkflowInputSpec("patient", "Patient", Required: false,
                    Fields: new List<WorkflowFieldSpec> { new("age", "Age") })).ToList() });

        // § 4 structured inputs — shape rules at 9.
        // (A5 #1018: the id was "invalid-unknown-input-type" — the v8 case's — until
        // the suite required ids unique across versions.)
        Invalid("invalid-unknown-input-type-at-v9", 9,
            "A type name outside the v9 vocabulary.",
            V9Fixtures.WithInput(new WorkflowInputSpec("stamp", "Timestamp", Required: false, Type: "timestamp")));
        Invalid("invalid-array-without-items", 9,
            "An array that does not say what its elements are.",
            V9Fixtures.WithInput(new WorkflowInputSpec("prior_notes", "Prior notes", Required: false, Type: WorkflowInputTypes.Array)));
        Invalid("invalid-array-of-arrays", 9,
            "items: array. Structure is one level deep by design.",
            V9Fixtures.WithInput(new WorkflowInputSpec("prior_notes", "Prior notes", Required: false, Type: WorkflowInputTypes.Array, Items: WorkflowInputTypes.Array)));
        Invalid("invalid-unknown-items-type", 9,
            "An items name outside the element vocabulary.",
            V9Fixtures.WithInput(new WorkflowInputSpec("prior_notes", "Prior notes", Required: false, Type: WorkflowInputTypes.Array, Items: "attachment")));
        Invalid("invalid-items-on-a-scalar", 9,
            "items on a non-array input.",
            V9Fixtures.WithInput(new WorkflowInputSpec("seen_on", "Seen on", Type: WorkflowInputTypes.Date, Items: WorkflowInputTypes.Text)));
        Invalid("invalid-array-of-objects-without-fields", 9,
            "An array of objects that does not declare the object's fields.",
            V9Fixtures.WithInput(new WorkflowInputSpec("medications", "Medications", Required: false, Type: WorkflowInputTypes.Array, Items: WorkflowInputTypes.Object)));
        Invalid("invalid-object-without-fields", 9,
            "An object with no fields is a shape that admits nothing.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object)));
        Invalid("invalid-fields-on-a-scalar", 9,
            "fields on a non-object input.",
            V9Fixtures.WithInput(new WorkflowInputSpec("seen_on", "Seen on", Type: WorkflowInputTypes.Date,
                Fields: new List<WorkflowFieldSpec> { new("year", "Year") })));
        Invalid("invalid-object-field-bad-id", 9,
            "A field id that is not snake_case. Ids are read in conditions and bindings.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("Family Name", "Family name") })));
        Invalid("invalid-object-duplicate-field", 9,
            "The same field id twice.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("age", "Age"), new("age", "Age again") })));
        Invalid("invalid-object-field-without-label", 9,
            "A field with no label. The intake renders the label.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("age", " ") })));
        Invalid("invalid-object-field-structured", 9,
            "A field typed object. Structure is one level deep: a field holds a scalar.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("history", "History", Type: WorkflowInputTypes.Object) })));
        Invalid("invalid-object-field-unknown-type", 9,
            "A field type outside the scalar vocabulary.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("age", "Age", Type: "years") })));
        Invalid("invalid-object-field-values-on-non-enum", 9,
            "values on a non-enum field.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("age", "Age", Type: WorkflowInputTypes.Number, Values: new List<string> { "old" }) })));
        Invalid("invalid-field-enum-single-value", 9,
            "A field enum with one value is a constant, not a choice — the enum rules hold inside an object too.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("sex", "Sex", Type: WorkflowInputTypes.Enum, Values: new List<string> { "female" }) })));

        // § 5 — fanning over a caller-supplied array.
        cases.Add(new Case("v9-fanned-array", 9,
            "A required array of text fanned by forEach, its elements bound as item:value.",
            V9Fixtures.Fanned(), V6Fixtures.Files(V9Fixtures.Fanned())));
        var fannedOptional = V9Fixtures.Fanned() with
        {
            Inputs = V9Fixtures.Fanned().Inputs!
                .Select(input => input.Id == "prior_notes" ? input with { Required = false } : input)
                .ToList()
        };
        cases.Add(new Case("v9-fanned-optional-input-warns", 9,
            "An optional array fanned by forEach: valid, with the warning that an empty consult is refused at start. The demonstration package carries exactly this shape on purpose.",
            fannedOptional, V6Fixtures.Files(fannedOptional)));
        Invalid("invalid-fan-of-undeclared-input", 9,
            "forEach naming an input the manifest does not declare.",
            V9Fixtures.Fanned(forEach: "input:missing_notes"));
        Invalid("invalid-fan-of-a-non-array", 9,
            "forEach over a text input. Only an array can be fanned.",
            V9Fixtures.Fanned(forEach: "input:consult_draft"));
        Invalid("invalid-fan-item-field", 9,
            "A binding reading an item field an input fan does not carry (they carry: id, name, value).",
            V9Fixtures.Fanned(binding: "item:text"));
        Invalid("invalid-input-fan-before-v9", 8,
            "forEach over an input on a v8 manifest, where forEach must be a data: collection reference.",
            V8Fixtures.Typed() with { Nodes = V9Fixtures.Fanned().Nodes, Prompts = V9Fixtures.Fanned().Prompts,
                Inputs = V8Fixtures.Typed().Inputs!.Append(new WorkflowInputSpec("prior_notes", "Prior notes")).ToList() });

        // § 6 — the condition grammar, each refusal by name. Ids and triggers
        // mirror WorkflowV9Tests.TheGrammarRejects; the recorded sentence is
        // whatever the validator says, as everywhere in this suite.
        var conditionRefusals = new (string Id, string When, string Description)[]
        {
            ("orders-an-enum", "encounter_kind > follow_up", "An ordering operator on an enum. Ordering applies to a number or a date."),
            ("orders-a-boolean", "billable >= true", "An ordering operator on a boolean."),
            ("orders-an-enum-field", "patient.sex < female", "An ordering operator on an enum field."),
            ("tests-a-text", "consult_draft == urgent", "A text input in a condition. Free text is never compared."),
            ("tests-a-text-field", "patient.family_name == Smith", "A text field, for the same rule."),
            ("bare-enum", "encounter_kind", "A bare enum tests nothing; compare it to one of its values."),
            ("bare-number", "length_of_stay", "A bare number tested for truth."),
            ("bare-object", "patient", "A bare object tested for truth."),
            ("bare-number-field", "patient.age", "A bare number field tested for truth."),
            ("compares-an-object", "patient == x", "A whole object compared. Its fields or its count are what compare."),
            ("compares-an-array", "prior_notes == x", "A whole array compared."),
            ("path-into-a-date", "seen_on.year == 2026", "A field read of a non-object."),
            ("path-into-an-array", "medications.name == x", "A field read of an array."),
            ("path-to-undeclared-field", "patient.weight > 90", "A field the object does not declare."),
            ("counts-an-object", "count(patient) > 0", "count() of a non-array."),
            ("bare-count", "count(prior_notes)", "count() without a comparison."),
            ("count-not-whole", "count(prior_notes) > 1.5", "A count compared to a non-whole number."),
            ("count-negative", "count(prior_notes) > -1", "A count compared to a negative literal."),
            ("number-literal-not-decimal", "length_of_stay > abc", "A number compared to a non-decimal literal."),
            ("number-literal-exponent", "length_of_stay > 1e3", "Exponent form. A literal is a plain decimal, as a supplied value is."),
            ("date-literal-not-iso", "seen_on > 2026-1-1", "A date literal not written YYYY-MM-DD."),
            ("enum-literal-undeclared", "patient.sex == other", "A value the enum does not declare."),
            ("boolean-literal-not-true-false", "billable == yes", "A boolean compared to a word."),
            ("reads-undeclared-input", "urgency == high", "An input the manifest does not declare."),
            ("counts-undeclared-input", "count(urgency) > 0", "count() of an undeclared input."),
            ("trailing-operator", "patient.age >=", "An operator with nothing after it."),
            ("blank", "   ", "A blank condition."),
            ("stray-quote", "encounter_kind == \"new_patient", "An unbalanced quote in the literal."),
        };

        foreach (var refusal in conditionRefusals)
        {
            Invalid($"invalid-condition-{refusal.Id}", 9, refusal.Description, V9Fixtures.Conditional(refusal.When));
        }

        // § 6 — the v9 forms are refused by name on a v8 manifest.
        Invalid("invalid-condition-path-at-v8", 8,
            "A field read on a v8 manifest. Paths arrive at 9.",
            V8Fixtures.Conditional("seen_on.year == 2026"));
        Invalid("invalid-condition-count-at-v8", 8,
            "count() on a v8 manifest.",
            V8Fixtures.Conditional("count(consult_draft) > 0"));
        Invalid("invalid-condition-ordering-at-v8", 8,
            "An ordering operator on a v8 manifest, where only equality and bare booleans compare.",
            V8Fixtures.Conditional("seen_on > 2026-01-01"));

        // § 4/§ 6 together — the accepted showcase: the demo package's shape.
        var v9Structured = V9Fixtures.Conditional("patient.age >= 65") with
        {
            Title = "Structured intake demo",
            Description = "An array fanned by forEach, an object read by path, a number ordered, a count() gate.",
            Tags = new List<string> { "demo", "structured-intake" }
        };
        cases.Add(new Case("v9-structured-consult", 9,
            "The v9 width in one valid manifest: structured inputs, a path condition, title, description and tags.",
            v9Structured, V6Fixtures.Files(v9Structured)));

        // ----- v10 (#500): the deferred grammar — package-format-v10-design.md § 4–§ 7, § 9. -----
        // Generated with the gate flipped; published with the v10 prose.
        void Bundle(string id, int spec, string description, (WorkflowPackageManifest Manifest, IReadOnlyDictionary<string, string> Files) bundle)
            => cases.Add(new Case(id, spec, description, bundle.Manifest, bundle.Files));

        // § 4 — the classifying node: accepted, and each of its rules refused by name.
        Bundle("v10-classifier", 10,
            "A classifier over the draft: kind classifier, the values it may answer, bound to an input.",
            V10Fixtures.WithClassifier());
        Bundle("invalid-classifier-kind-aggregator", 10,
            "kind 'aggregator' spelled on a node. An aggregator is declared by aggregate, never by kind. A node of no known kind references no prompt, so the second error follows from the first.",
            Consumed(V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Kind = "aggregator" })));
        Bundle("invalid-classifier-kind-unknown", 10,
            "A kind the format does not define. A node of no known kind references no prompt, so the second error follows from the first.",
            Consumed(V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Kind = "router" })));
        Bundle("invalid-classifier-values-without-kind", 10,
            "values on a node that is not a classifier. Only kind 'classifier' answers from a value set; the node is not read as a prompt node either, so its prompt goes unreferenced — the second error follows from the first.",
            Consumed(V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Kind = null })));
        Bundle("invalid-classifier-without-values", 10,
            "A classifier with no values to answer.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Values = null }));
        Bundle("invalid-classifier-one-value", 10,
            "A classifier with one value is a constant, not a choice.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier(values: new List<string> { "only" })));
        Bundle("invalid-classifier-value-not-snake-case", 10,
            "A classifier value that is not snake_case.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier(values: new List<string> { "In Scope", "out" })));
        Bundle("invalid-classifier-value-repeated", 10,
            "A classifier declaring the same value twice.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier(values: new List<string> { "a", "a" })));
        Bundle("invalid-classifier-declares-output", 10,
            "A classifier declaring output. Its output is the classification contract, implied by its kind.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier(output: new WorkflowNodeOutputSpec("concept-list"))));
        Bundle("invalid-classifier-declares-foreach", 10,
            "A classifier declaring forEach. A classification is one answer; a classifier is never fanned.",
            V10Fixtures.WithClassifier(V10Fixtures.Classifier(forEach: "input:prior_notes")));
        {
            var promptNodeId = V10Fixtures.Minimal().Nodes!.First(n => n.Aggregate is null).Id;
            Bundle("invalid-classifier-binds-a-prompt-node", 10,
                "A classifier binding a prompt node's output. A classifier may read inputs and classifiers only.",
                V10Fixtures.WithClassifier(V10Fixtures.Classifier(
                    bindings: new Dictionary<string, WorkflowBindingValue> { ["referral"] = new($"node:{promptNodeId}") })));
        }
        {
            var (manifest, files) = V10Fixtures.WithClassifier();
            var aggregator = manifest.Nodes!.First(n => n.Aggregate != null);
            var nodes = manifest.Nodes!.Select(n => n.Id == aggregator.Id
                ? n with { Aggregate = new List<string>(n.Aggregate!) { "node:scope" } }
                : n).ToList();
            Bundle("invalid-aggregator-aggregates-a-classifier", 10,
                "An aggregator listing a classifier as a source. A classifier's value is bindable, never aggregated.",
                (manifest with { Nodes = nodes }, files));
        }
        {
            var (manifest, files) = V10Fixtures.WithClassifier();
            var second = V10Fixtures.Classifier(id: "urgency",
                bindings: new Dictionary<string, WorkflowBindingValue> { ["referral"] = new("node:scope") },
                values: new List<string> { "routine", "urgent" });
            var nodes = new List<WorkflowNodeSpec> { second };
            nodes.AddRange(manifest.Nodes!);
            Bundle("v10-classifier-reads-a-classifier", 10,
                "A classifier bound to another classifier's answer, and a deliverable conditioned on both.",
                (manifest with { Nodes = nodes }, files));
        }

        // § 4, below 10 — kind and values refused by name on a v9 manifest.
        Bundle("invalid-classifier-kind-at-v9", 9,
            "kind on a v9 manifest. The classifying node arrives at 10; below it the node references no prompt, so the second error follows from the first.",
            Consumed(V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Values = null }, from: V9Fixtures.Structured())));
        Bundle("invalid-classifier-values-at-v9", 9,
            "values on a v9 manifest. Below 10 the node references no prompt, so the second error follows from the first.",
            Consumed(V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { Kind = null }, from: V9Fixtures.Structured())));

        // § 6 — conditions at 10: the expression forms accepted, and each refusal by name.
        var v10Conditions = new (string Id, string When, string Description)[]
        {
            ("and", "length_of_stay > 7 and billable", "Two clauses joined by and."),
            ("or-and-not-grouped", "(encounter_kind == follow_up or billable) and not length_of_stay > 30", "or, and, not and explicit grouping."),
            ("arithmetic", "length_of_stay - 2 > 5", "Arithmetic on the left of a comparison."),
            ("date-plus-days", "seen_on + 30 >= 2026-01-01", "A date plus whole days compared with a date."),
            ("count-times-two", "count(prior_notes) * 2 > length_of_stay", "A count in arithmetic compared with a number."),
            ("node-value", "node:scope == in_scope", "A classifier's answer compared with one of its values."),
            ("node-value-and-boolean", "node:scope != out_of_scope and billable", "A classifier's answer beside a boolean."),
        };
        foreach (var form in v10Conditions)
        {
            Bundle($"v10-condition-{form.Id}", 10, form.Description, WithClassifierAt10(form.When));
        }

        var v10Refusals = new (string Id, string When, string Description)[]
        {
            ("node-not-a-classifier", "node:nope == x", "A node: operand naming a node that is not a classifier."),
            ("bare-node", "node:scope", "A classifier tested for truth; compare it to one of its values."),
            ("node-ordered", "node:scope > in_scope", "An ordering operator on a classifier's value; only == and != compare it."),
            ("node-value-undeclared", "node:scope == elsewhere", "A value the classifier does not declare."),
            ("node-in-arithmetic", "node:scope + 1 > 0", "A classifier's value in arithmetic; a symbol, not a number."),
            ("arithmetic-on-enum", "encounter_kind + 1 > 0", "Arithmetic on an enum; arithmetic applies to a number, a count or a date."),
            ("arithmetic-without-comparison", "length_of_stay + 1", "Arithmetic with no comparison."),
            ("divides-by-zero", "length_of_stay / 0 > 1", "Division by a literal zero."),
            ("date-times-number", "seen_on * 2 > 2026-01-01", "A date multiplied; a date admits only ± whole days."),
            ("date-compared-with-number", "seen_on + 1 > 7", "A date compared with a number; both sides are numbers, or both dates."),
            ("arithmetic-undeclared-input", "length_of_stay + abc > 1", "An undeclared input inside arithmetic."),
            ("arithmetic-literal-exponent", "length_of_stay + 1e3 > 1", "An exponent literal in arithmetic."),
            ("path-into-a-number", "patient.age.years > 1", "A deeper path into a number."),
            ("path-to-undeclared-nested-field", "patient.contact.phone == x", "A deeper path to a field the object does not declare."),
            ("and-undeclared-input", "length_of_stay > 7 and urgency == high", "An undeclared input in the second clause."),
            ("and-bare-enum", "billable and encounter_kind", "A bare enum in the second clause."),
            ("trailing-and", "a and", "An and with nothing after it."),
            ("unbalanced-parenthesis", "(a or b", "A parenthesis never closed."),
        };
        foreach (var refusal in v10Refusals)
        {
            Bundle($"invalid-condition-{refusal.Id}", 10, refusal.Description, WithClassifierAt10(refusal.When));
        }

        // § 6, below 10 — each expression form refused by name on a v9 manifest.
        var v9Gates = new (string Id, string When, string Description)[]
        {
            ("and", "length_of_stay > 7 and billable", "and on a v9 manifest. Expressions arrive at 10."),
            ("or", "billable or length_of_stay > 7", "or on a v9 manifest."),
            ("not", "not billable", "not on a v9 manifest."),
            ("arithmetic", "length_of_stay - 2 > 5", "Arithmetic on a v9 manifest."),
            ("deep-path", "patient.age.x >= 1", "A path of three segments on a v9 manifest."),
        };
        foreach (var gate in v9Gates)
        {
            Invalid($"invalid-condition-{gate.Id}-at-v9", 9, gate.Description, V9Fixtures.Conditional(gate.When));
        }
        Invalid("invalid-condition-node-at-v9", 9,
            "node: on a v9 manifest. A classifier's answer is a v10 operand.",
            V9Fixtures.Conditional("node:assemble-note == x"));

        // § 7 — nested structure: accepted, refused by name, and the email warning.
        var familyHistory = new WorkflowInputSpec("family_history", "Family history", Required: true, Type: WorkflowInputTypes.Array, Items: WorkflowInputTypes.Object,
            Fields: new List<WorkflowFieldSpec>
            {
                new("relative", "Relative"),
                new("conditions", "Conditions", Required: false, Type: WorkflowInputTypes.Array, Items: WorkflowInputTypes.Text),
                new("contact", "Contact", Required: false, Type: WorkflowInputTypes.Object, Fields: new List<WorkflowFieldSpec>
                {
                    new("phone", "Phone"),
                    new("preferred", "Preferred", Required: false, Type: WorkflowInputTypes.Enum, Values: new List<string> { "phone", "email" })
                })
            });
        var grid = new WorkflowInputSpec("grid", "Grid", Required: false, Type: WorkflowInputTypes.Array,
            Items: new WorkflowElementSpec(WorkflowInputTypes.Array, Items: WorkflowInputTypes.Number));
        Invalid("v10-nested-structure", 10,
            "Structure below one level: an array of objects whose fields are an array and an object, and an array of arrays as an element spec. Valid; a required array deeper than one level warns about the email door.",
            V10Fixtures.WithInput(familyHistory) with { Inputs = new List<WorkflowInputSpec>(V10Fixtures.WithInput(familyHistory).Inputs!) { grid } });
        Invalid("invalid-nested-field-enum-one-value", 10,
            "A nested enum field with one value.",
            V10Fixtures.WithInput(familyHistory with
            {
                Fields = familyHistory.Fields!.Select(f => f.Id == "contact"
                    ? f with { Fields = new List<WorkflowFieldSpec> { new("kind", "Kind", Type: WorkflowInputTypes.Enum, Values: new List<string> { "only" }) } }
                    : f).ToList()
            }));
        Invalid("invalid-nested-array-field-without-items", 10,
            "A nested array field declaring no items.",
            V10Fixtures.WithInput(familyHistory with
            {
                Fields = familyHistory.Fields!.Select(f => f.Id == "conditions" ? f with { Items = null } : f).ToList()
            }));
        Invalid("invalid-element-enum-without-values", 10,
            "An element spec typed enum with no values.",
            V10Fixtures.WithInput(grid with { Items = new WorkflowElementSpec(WorkflowInputTypes.Enum) }));
        Invalid("invalid-element-spec-and-fields-together", 10,
            "An element spec beside fields on the array. A spec carries its own fields and values.",
            V10Fixtures.WithInput(grid with
            {
                Items = new WorkflowElementSpec(WorkflowInputTypes.Object, Fields: new List<WorkflowFieldSpec> { new("a", "A") }),
                Fields = new List<WorkflowFieldSpec> { new("b", "B") }
            }));

        // § 7, below 10 — the shapes refused by name on a v9 manifest.
        Invalid("invalid-items-spec-at-v9", 9,
            "items as an element spec on a v9 manifest. A spec requires 10.",
            V9Fixtures.WithInput(grid));
        Invalid("invalid-field-array-at-v9", 9,
            "A field typed array on a v9 manifest, where a field holds a scalar.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object, Fields: new List<WorkflowFieldSpec>
            {
                new("history", "History", Type: WorkflowInputTypes.Array, Items: WorkflowInputTypes.Text)
            })));
        Invalid("invalid-field-object-at-v9", 9,
            "A field typed object on a v9 manifest.",
            V9Fixtures.WithInput(new WorkflowInputSpec("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object, Fields: new List<WorkflowFieldSpec>
            {
                new("contact", "Contact", Type: WorkflowInputTypes.Object, Fields: new List<WorkflowFieldSpec> { new("phone", "Phone") })
            })));

        // § 12 — the accepted showcase: the demo package's shape (scope → plan, decline letter or a request for information).
        Bundle("v10-classifier-scope-demo", 10,
            "The v10 width in one valid manifest: a three-way classifier, three deliverables each conditioned on its answer, a prompt node reading the classifier.",
            ScopeDemo());

        // ----- v11 (#566): macros, the signed flag, reproducible —
        // package-format-v11-design.md § 4–§ 6, § 8. Generated with the gate
        // flipped; published with the v11 prose. -----

        var v10Minimal = V10Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v11 used.
        Bundle("v11-minimal-is-v10-plus-a-line", 11,
            "The migration v11 promises: a valid v10 manifest with specVersion 11 and nothing else changed.",
            (v10Minimal with { SpecVersion = 11 }, V6Fixtures.Files(v10Minimal)));

        {
            // The v11 width in one valid manifest — the demo's shape.
            var (classifier, classifierFiles) = V10Fixtures.WithClassifier();
            var (manifest, files) = V11Fixtures.WithMacro(
                "This determination ({{classification:scope}}) was made on {{run:date}} by {{profile:name}}, "
                + "from {{input:consult_draft}} under {{data:intro}} ({{run:package}} at {{run:host}}, job {{run:job}}).",
                from: V11Fixtures.WithResultsList(classifier with { SpecVersion = 11 }),
                macroId: "closing");
            foreach (var pair in classifierFiles)
            {
                files.TryAdd(pair.Key, pair.Value);
            }

            manifest = manifest with
            {
                Data = new Dictionary<string, string>(manifest.Data ?? new Dictionary<string, string>()) { ["intro"] = "data/intro.md" },
                Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Signature = true } : r).ToList(),
                Nodes = manifest.Nodes!.Select(n => WorkflowNodeKinds.IsClassifier(n) ? n with { Reproducible = true } : n).ToList()
            };
            files["data/intro.md"] = "A scalar the macro reads.";
            Bundle("v11-macro-signed-reproducible", 11,
                "The v11 width in one valid manifest: a macro over every namespace appended to a signed deliverable, and a reproducible classifier.",
                (manifest, files));
        }

        Bundle("v11-macro-optional-input-warns", 11,
            "A macro reading an optional input: valid, with the warning recorded — absent renders as empty at assembly.",
            V11Fixtures.WithMacro("Stay: {{input:length_of_stay}}."));

        // § 4's rules, each refused by name against an otherwise-valid baseline.
        {
            var manifest = V11Fixtures.Minimal() with
            {
                Macros = new List<WorkflowMacroSpec> { new("closing", "Closing paragraph", "macros/closing.md") }
            };
            var files = new Dictionary<string, string>(V6Fixtures.Files(manifest), StringComparer.Ordinal)
            {
                ["macros/closing.md"] = "Thank you for this referral."
            };
            Bundle("invalid-macro-orphaned", 11,
                "A declared macro no result references. The orphan rule, as prompts have.",
                (manifest, files));
        }
        {
            var manifest = V11Fixtures.Minimal();
            Invalid("invalid-macro-reference-undeclared", 11,
                "A result naming a macro the manifest does not declare.",
                manifest with { Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Macros = new List<WorkflowDeliverableMacroSpec> { "ghost" } } : r).ToList() });
        }
        {
            var (manifest, files) = V11Fixtures.WithMacro();
            Bundle("invalid-macro-listed-twice", 11,
                "The same macro twice on one deliverable.",
                (manifest with { Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Macros = new List<WorkflowDeliverableMacroSpec> { "disclaimer", "disclaimer" } } : r).ToList() }, files));
        }
        {
            var (manifest, files) = V11Fixtures.WithMacro();
            var trimmed = new Dictionary<string, string>(files, StringComparer.Ordinal);
            trimmed.Remove("macros/disclaimer.md");
            Bundle("invalid-macro-file-missing", 11, "A macro whose file is not in the package.", (manifest, trimmed));
        }
        Bundle("invalid-macro-file-empty", 11,
            "A macro whose file is blank. Prompts check presence only; a macro's file must carry text.",
            V11Fixtures.WithMacro("   "));
        Bundle("invalid-macro-id-not-snake-case", 11,
            "A macro id with a dash. Macro ids are snake_case, the declared-id grammar; the malformed id is undeclarable, so the reference to it fails too — a second error that follows from the first.",
            V11Fixtures.WithMacro(macroId: "Bad-Id"));
        {
            var (manifest, files) = V11Fixtures.WithMacro();
            Bundle("invalid-macro-without-label", 11, "A macro with a blank label.",
                (manifest with { Macros = new List<WorkflowMacroSpec> { manifest.Macros![0] with { Label = " " } } }, files));
        }

        // The placeholder scanner: closed namespaces, every miss named.
        Bundle("invalid-macro-token-unknown-input", 11,
            "A macro placeholder naming an input the manifest does not declare.",
            V11Fixtures.WithMacro("Stay: {{input:nope}}."));
        Bundle("invalid-macro-token-unknown-run-word", 11,
            "A run: word outside the closed set (date, job, package, host).",
            V11Fixtures.WithMacro("At {{run:time}}."));
        Bundle("invalid-macro-token-profile-signature", 11,
            "profile:signature arrives at 12 (the v12 fold) — on an 11-manifest it is a version requirement, never an unknown word; the signature there is the results[].signature flag.",
            V11Fixtures.WithMacro("Signed {{profile:signature}}."));
        Bundle("invalid-macro-token-unknown-namespace", 11,
            "A namespace outside the closed set.",
            V11Fixtures.WithMacro("Do {{sql:drop}}."));
        Bundle("invalid-macro-token-without-namespace", 11,
            "A token with no namespace at all.",
            V11Fixtures.WithMacro("Just {{closing}}."));

        // The gates at v10 (§ 8): each new form refused below 11 by name.
        var v10WithResults = V11Fixtures.WithResultsList(v10Minimal);
        Invalid("invalid-macros-at-v10", 10,
            "A macros section on a v10 manifest. The section arrives at 11.",
            v10Minimal with { Macros = new List<WorkflowMacroSpec> { new("closing", "Closing", "macros/closing.md") } });
        Invalid("invalid-result-macros-at-v10", 10,
            "A deliverable's macro list on a v10 manifest.",
            v10WithResults with { Results = v10WithResults.Results!.Select((r, i) => i == 0 ? r with { Macros = new List<WorkflowDeliverableMacroSpec> { "closing" } } : r).ToList() });
        Invalid("invalid-result-signature-at-v10", 10,
            "A deliverable's signature flag on a v10 manifest — presence, not truth, is the error.",
            v10WithResults with { Results = v10WithResults.Results!.Select((r, i) => i == 0 ? r with { Signature = false } : r).ToList() });
        Invalid("invalid-reproducible-at-v10", 10,
            "A node's reproducible claim on a v10 manifest.",
            v10Minimal with { Nodes = v10Minimal.Nodes!.Select((n, i) => i == 0 ? n with { Reproducible = true } : n).ToList() });

        // ----- v12 (#623): optional macros, placement, the signature token,
        // the check node, conditional macros, the template node —
        // package-format-v12-design.md §§ 3-5, 8, 13-15. Generated with the
        // gate flipped; published with the v12 prose. -----

        var v11Minimal = V11Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v12 used.
        Bundle("v12-minimal-is-v11-plus-a-line", 12,
            "The migration v12 promises: a valid v11 manifest with specVersion 12 and nothing else changed.",
            (v11Minimal with { SpecVersion = 12 }, V6Fixtures.Files(v11Minimal)));

        Bundle("v12-optional-macro-with-default", 12,
            "An optional macro with its declared default — the per-run choice the setup form offers (§ 3).",
            V12ExportFixtures.OptionalMacro());

        Bundle("v12-macro-placed-before-section", 12,
            "A macro placed before one of its deliverable's aggregated sections (§ 4).",
            V12ExportFixtures.PlacedMacro());

        Bundle("v12-macro-signature-token", 12,
            "A macro embedding {{profile:signature}} — the signature where its macro sits, signed once (§ 5).",
            V12ExportFixtures.SignatureTokenMacro());

        Bundle("v12-check-node", 12,
            "A terms-subset check over two package-declared concept-list extractions, gating one deliverable (§ 13).",
            (V12Fixtures.WithCheck(), V6Fixtures.Files(V12Fixtures.WithCheck())));

        Bundle("v12-conditional-macro", 12,
            "Two when-gated macros on one deliverable — the match/case, decided by a classifier (§ 14).",
            V12ExportFixtures.ConditionalMacro());

        Bundle("v12-template-node", 12,
            "A template node: its prompt renders deterministically and the render IS the output (§ 15).",
            V12ExportFixtures.TemplateNode());

        Bundle("v12-all-constructs-demo", 12,
            "The six constructs in one package: a placed macro, a chosen optional macro, an embedded signature, "
            + "conditional arms on a classifier, a template-rendered letter, and checks on both deliverables — "
            + "the letter's failing deterministically. The rung (g) live demo's own manifest.",
            V12ExportFixtures.AllConstructsDemo());

        // § 3 rules.
        Bundle("invalid-macro-optional-without-default", 12,
            "An optional macro with no default: the package must say what a run that makes no choice does.",
            V12ExportFixtures.OptionalMacro(withDefault: false));
        Bundle("invalid-macro-default-without-optional", 12,
            "A default on a macro that is not optional; only optional: true takes a per-run choice.",
            V12ExportFixtures.OptionalMacro(optional: false));

        // § 4 rules.
        Bundle("invalid-macro-placement-both-anchors", 12,
            "A placed entry naming both before and after; a placement names exactly one.",
            V12ExportFixtures.PlacedMacro(alsoAfter: true));
        Bundle("invalid-macro-placement-anchor-not-aggregated", 12,
            "A placement anchoring on a node its deliverable's aggregator does not aggregate.",
            V12ExportFixtures.PlacedMacro(anchor: "node:scope"));

        // § 5 rules.
        Bundle("invalid-signature-token-in-optional-macro", 12,
            "The signature token inside an optional macro — a per-run signature choice was rejected (#516) and stays rejected.",
            V12ExportFixtures.SignatureTokenMacro(optional: true));
        Bundle("invalid-signature-flag-beside-token", 12,
            "The signed flag on a result whose macro carries the token — a deliverable is signed once.",
            V12ExportFixtures.SignatureTokenMacro(signedFlag: true));
        Bundle("invalid-signature-token-twice", 12,
            "The token in two of one result's macros — a deliverable is signed once.",
            V12ExportFixtures.SignatureTokenMacro(twice: true));

        // § 13 rules, each against the valid check baseline.
        Bundle("invalid-check-without-op", 12, "A check with no op.",
            V12ExportFixtures.BrokenCheck(node => node with { Op = null }));
        Bundle("invalid-check-unknown-op", 12, "A check with an op outside the closed set.",
            V12ExportFixtures.BrokenCheck(node => node with { Op = "terms-equal" }));
        Bundle("invalid-check-without-of", 12, "A check with no of operand.",
            V12ExportFixtures.BrokenCheck(node => node with { Of = null }));
        Bundle("invalid-check-without-in", 12, "A check with no in operand; unreached, its of-extraction also trips the reach rule — a second error that follows from the first.",
            V12ExportFixtures.BrokenCheck(node => node with { In = null }));
        Bundle("invalid-check-without-fail-with", 12, "A check with a blank failWith — a failed check must speak the package's own sentence.",
            V12ExportFixtures.BrokenCheck(node => node with { FailWith = " " }));
        Bundle("invalid-check-of-not-concept-list", 12, "A check operand naming a node without the concept-list contract.",
            V12ExportFixtures.BrokenCheck(node => node with { Of = "node:section-instructions" }));
        Bundle("invalid-check-declares-prompt-fields", 12, "A check carrying the prompt family — the property is the behaviour.",
            V12ExportFixtures.BrokenCheck(node => node with { Prompt = "extract-patient-concepts" }));
        Bundle("invalid-check-reproducible", 12, "reproducible on a check — deterministic by construction, and the claim is not its to make.",
            V12ExportFixtures.BrokenCheck(node => node with { Reproducible = true }));
        Bundle("invalid-check-members-on-a-prompt", 12, "op on a prompt node; only kind check declares it.",
            V12ExportFixtures.CheckPackage(manifest => manifest with
            {
                Nodes = manifest.Nodes!.Select(n => n.Id == "extract-document-terms" ? n with { Op = WorkflowCheckOps.TermsSubset } : n).ToList()
            }));
        Bundle("invalid-result-check-not-a-node-ref", 12, "results[].check must be a node:<id> reference; the unnamed check is then an orphan too — a second error that follows from the first.",
            V12ExportFixtures.CheckPackage(manifest => manifest with
            {
                Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Check = "coverage" } : r).ToList()
            }));
        Bundle("invalid-result-check-not-a-check-node", 12, "results[].check naming a node that is not a check; the real check is then an orphan too — a second error that follows from the first.",
            V12ExportFixtures.CheckPackage(manifest => manifest with
            {
                Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Check = "node:scope" } : r).ToList()
            }));
        Bundle("invalid-check-orphaned", 12, "A check no result names — it gates a deliverable, or it is dead weight.",
            V12ExportFixtures.CheckPackage(manifest => manifest with
            {
                Results = manifest.Results!.Select((r, i) => i == 0 ? r with { Check = null } : r).ToList()
            }));

        // § 14 rules.
        Bundle("invalid-macro-condition-blank", 12, "A macro entry gated by a blank when.",
            V12ExportFixtures.ConditionalMacro(when: "   "));
        Bundle("invalid-macro-condition-value-undeclared", 12, "A macro when comparing a classifier to a value it does not declare.",
            V12ExportFixtures.ConditionalMacro(when: "node:scope == maybe"));
        Bundle("invalid-conditional-signature", 12, "A when-gated macro carrying the token — a conditional signature was rejected (#516) and stays rejected.",
            V12ExportFixtures.ConditionalMacro(template: "Sincerely, {{profile:signature}}"));

        // § 15 rules.
        Bundle("invalid-template-reproducible", 12, "reproducible on a template — deterministic by construction, and the claim is not its to make.",
            V12ExportFixtures.TemplateNode(reproducible: true));
        Bundle("invalid-template-classification-output", 12, "A template whose output schema resolves to the classification contract — a template renders, it does not answer.",
            V12ExportFixtures.TemplateNode(classificationOutput: true));
        Bundle("invalid-node-kind-unknown-at-v12", 12, "An unknown node kind at 12 — the sentence names the four kinds this version may spell; a node of no known kind references no prompt, the second error that follows.",
            V12ExportFixtures.TemplateNode(kind: "router"));

        // The gates at v11 (§ 8): each new form refused below 12 by name.
        Bundle("invalid-macro-optional-at-v11", 11, "optional on a v11 macro. The pair arrives at 12.",
            V12ExportFixtures.AtEleven(V12ExportFixtures.OptionalMacro(withDefault: false, optionalOnly: true)));
        Bundle("invalid-macro-default-at-v11", 11, "default on a v11 macro.",
            V12ExportFixtures.AtEleven(V12ExportFixtures.OptionalMacro(optional: false)));
        Bundle("invalid-result-macro-placement-at-v11", 11, "A placed macro entry on a v11 manifest.",
            V12ExportFixtures.AtEleven(V12ExportFixtures.PlacedMacro()));
        Bundle("invalid-result-macro-when-at-v11", 11, "A when-gated macro entry on a v11 manifest — the object entry form and the when inside it, each refused by version, two sentences.",
            V12ExportFixtures.AtEleven(V12ExportFixtures.ConditionalMacro()));
        Bundle("invalid-result-check-at-v11", 11, "results[].check on a v11 manifest, on a bundle carrying the whole construct: the check kind, each of its four members, the aggregate gap and the reference — every v12 word refused by version at once, seven sentences.",
            V12ExportFixtures.AtEleven((V12Fixtures.WithCheck(), V6Fixtures.Files(V12Fixtures.WithCheck()))));
        Bundle("invalid-template-kind-at-v11", 11, "kind template on a v11 manifest — refused by version before the unknown-kind sentence can fire, and the v11 kind sentence follows, two sentences.",
            V12ExportFixtures.AtEleven(V12ExportFixtures.TemplateNode()));

        // ----- v13 (#728): declarable input content channels — transcript and
        // form. Generated with the gate flipped; published with the v13 prose. -----

        var v12Minimal = V12Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v13 used.
        Bundle("v13-minimal-is-v12-plus-a-line", 13,
            "The migration v13 promises: a valid v12 manifest with specVersion 13 and nothing else changed.",
            (v12Minimal with { SpecVersion = 13 }, V6Fixtures.Files(v12Minimal)));

        WorkflowPackageManifest V13(WorkflowInputSpec input) => V13Fixtures.WithInput(input);

        cases.Add(new Case("v13-transcript-slot", 13,
            "A text input the package declares a transcript: its uploaded document stamps the transcript origin, no caller assertion needed.",
            V13(new("meeting_transcript", "Meeting transcript", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Transcript)),
            V6Fixtures.Files(V13(new("meeting_transcript", "Meeting transcript", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Transcript)))));

        cases.Add(new Case("v13-form-slot", 13,
            "An enum input the package declares a form: its value is filled from a held form response, coerced to the declared type.",
            V13(new("encounter_kind", "Encounter kind",
                Type: WorkflowInputTypes.Enum, Values: new List<string> { "new_patient", "follow_up" },
                ExpectedContent: WorkflowExpectedContent.Form)),
            V6Fixtures.Files(V13(new("encounter_kind", "Encounter kind",
                Type: WorkflowInputTypes.Enum, Values: new List<string> { "new_patient", "follow_up" },
                ExpectedContent: WorkflowExpectedContent.Form)))));

        // The rules, each refused by name against an otherwise-valid baseline.
        Invalid("invalid-expected-content-at-v12", 12,
            "expectedContent on a v12 manifest. The channel arrives at 13; before it, a known field is an error, never ignored.",
            V13(new("meeting_transcript", "Meeting transcript", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Transcript)) with { SpecVersion = 12 });

        Invalid("invalid-expected-content-unknown", 13,
            "A content channel outside the closed set.",
            V13(new("voicemail", "Voicemail", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: "voicemail")));

        Invalid("invalid-expected-content-transcript-on-number", 13,
            "expectedContent 'transcript' on a number input. A transcript is a document read into a text input.",
            V13(new("length_of_stay", "Length of stay", Required: false,
                Type: WorkflowInputTypes.Number, ExpectedContent: WorkflowExpectedContent.Transcript)));

        Invalid("invalid-expected-content-form-on-object", 13,
            "expectedContent 'form' on an object input. A form answer coerces to a value, never to an object.",
            V13(new("patient", "Patient", Required: false, Type: WorkflowInputTypes.Object,
                Fields: new List<WorkflowFieldSpec> { new("age", "Age") },
                ExpectedContent: WorkflowExpectedContent.Form)));

        // ----- v14 (#729): union input types — an input accepts one of several
        // value types. Generated with the gate flipped; published with the v14 prose. -----

        var v13Minimal = V13Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v14 used.
        Bundle("v14-minimal-is-v13-plus-a-line", 14,
            "The migration v14 promises: a valid v13 manifest with specVersion 14 and nothing else changed.",
            (v13Minimal with { SpecVersion = 14 }, V6Fixtures.Files(v13Minimal)));

        WorkflowPackageManifest V14(WorkflowInputSpec input) => V14Fixtures.WithInput(input);

        cases.Add(new Case("v14-union-text-or-array", 14,
            "An input accepting a text OR an array of text — the one-or-many union; the input's items serves the array arm.",
            V14(new("notes", "Notes", Required: false,
                Type: V14Fixtures.Union(WorkflowInputTypes.Text, WorkflowInputTypes.Array),
                Items: WorkflowInputTypes.Text)),
            V6Fixtures.Files(V14(new("notes", "Notes", Required: false,
                Type: V14Fixtures.Union(WorkflowInputTypes.Text, WorkflowInputTypes.Array),
                Items: WorkflowInputTypes.Text)))));

        Invalid("invalid-union-below-14", 13,
            "A union type on a v13 manifest. Unions arrive at 14; before it, a known field is an error, never ignored.",
            V14(new("notes", "Notes", Required: false,
                Type: V14Fixtures.Union(WorkflowInputTypes.Text, WorkflowInputTypes.Number))) with { SpecVersion = 13 });

        Invalid("invalid-union-unknown-arm", 14,
            "A union naming a type the format does not define.",
            V14(new("notes", "Notes", Required: false,
                Type: V14Fixtures.Union(WorkflowInputTypes.Text, "timestamp"))));

        Invalid("invalid-union-two-structured-arms", 14,
            "A union pairing array and object; a union carries at most one type that needs a sub-declaration.",
            V14(new("either", "Either", Required: false,
                Type: V14Fixtures.Union(WorkflowInputTypes.Array, WorkflowInputTypes.Object),
                Items: WorkflowInputTypes.Text,
                Fields: new List<WorkflowFieldSpec> { new("a", "A") })));

        // ----- v15 (#731): plain-text prompts — a `raw` toggle that sends the
        // text verbatim, skipping Scriban. Generated with the gate flipped;
        // published with the v15 prose. -----

        var v14Minimal = V14Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v15 used.
        Bundle("v15-minimal-is-v14-plus-a-line", 15,
            "The migration v15 promises: a valid v14 manifest with specVersion 15 and nothing else changed.",
            (v14Minimal with { SpecVersion = 15 }, V6Fixtures.Files(v14Minimal)));

        Bundle("v15-raw-template-node", 15,
            "A raw template node: its text — literal JSON and braces that would fail Scriban — is emitted verbatim as a deliverable block.",
            V15Fixtures.WithRawTemplateNode());

        {
            var (manifest, files) = V15Fixtures.WithRawTemplateNode();
            Bundle("invalid-raw-below-15", 14,
                "A raw prompt on a v14 manifest. The toggle arrives at 15; before it, a known field is an error, never ignored.",
                (manifest with { SpecVersion = 14 }, files));
        }

        Bundle("invalid-raw-with-variables", 15,
            "A raw prompt declaring variables. A verbatim prompt interpolates nothing, so it declares none.",
            V15Fixtures.WithRawTemplateNode(variables: new List<string> { "seen_on" }));

        // ----- v16 (#730): an `image` content channel — an input expecting an
        // uploaded raw image (PNG/JPEG/TIFF) read into text by OCR. Like
        // transcript, image is a text channel. Generated with the gate flipped;
        // published with the v16 prose. -----

        var v15Minimal = V15Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v16 used.
        Bundle("v16-minimal-is-v15-plus-a-line", 16,
            "The migration v16 promises: a valid v15 manifest with specVersion 16 and nothing else changed.",
            (v15Minimal with { SpecVersion = 16 }, V6Fixtures.Files(v15Minimal)));

        WorkflowPackageManifest V16(WorkflowInputSpec input) => V16Fixtures.WithInput(input);

        cases.Add(new Case("v16-image-slot", 16,
            "An input expecting an uploaded image; its OCR'd text fills the text input, and the engine stamps the image origin.",
            V16(new("referral_letter", "Referral letter", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Image)),
            V6Fixtures.Files(V16(new("referral_letter", "Referral letter", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Image)))));

        Invalid("invalid-expected-content-image-below-16", 15,
            "expectedContent 'image' on a v15 manifest. The image channel arrives at 16; before it, it is outside the closed set.",
            V16(new("referral_letter", "Referral letter", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.Image)) with { SpecVersion = 15 });

        Invalid("invalid-expected-content-image-on-number", 16,
            "expectedContent 'image' on a number input. An image is OCR'd into a text input, never a scalar.",
            V16(new("length_of_stay", "Length of stay", Required: false,
                Type: WorkflowInputTypes.Number, ExpectedContent: WorkflowExpectedContent.Image)));

        // ----- v17 (#673): an `ambient-note` content channel — an input expecting
        // an ambient-scribe clinical note (Dragon Copilot). Like transcript, a
        // text channel and a submitter assertion; a distinct kind so the
        // SaMD/anti-ambient boundary stays legible. Generated with the gate
        // flipped; published with the v17 prose. -----

        var v16Minimal = V16Fixtures.Minimal();

        // The § 7 control: one edit, nothing of v17 used.
        Bundle("v17-minimal-is-v16-plus-a-line", 17,
            "The migration v17 promises: a valid v16 manifest with specVersion 17 and nothing else changed.",
            (v16Minimal with { SpecVersion = 17 }, V6Fixtures.Files(v16Minimal)));

        WorkflowPackageManifest V17(WorkflowInputSpec input) => V17Fixtures.WithInput(input);

        cases.Add(new Case("v17-ambient-note-slot", 17,
            "An input expecting an ambient-scribe clinical note; its text fills the text input, and the engine stamps the ambient-note origin.",
            V17(new("encounter_note", "Encounter note", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.AmbientNote)),
            V6Fixtures.Files(V17(new("encounter_note", "Encounter note", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.AmbientNote)))));

        Invalid("invalid-expected-content-ambient-note-below-17", 16,
            "expectedContent 'ambient-note' on a v16 manifest. The channel arrives at 17; before it, it is outside the closed set.",
            V17(new("encounter_note", "Encounter note", Required: false,
                Type: WorkflowInputTypes.Text, ExpectedContent: WorkflowExpectedContent.AmbientNote)) with { SpecVersion = 16 });

        Invalid("invalid-expected-content-ambient-note-on-number", 17,
            "expectedContent 'ambient-note' on a number input. An ambient note is read into a text input, never a scalar.",
            V17(new("length_of_stay", "Length of stay", Required: false,
                Type: WorkflowInputTypes.Number, ExpectedContent: WorkflowExpectedContent.AmbientNote)));

        // ----- v18 (#822): a node's own `when` — condition-gated node
        // inclusion with cascade. Same condition grammar as a deliverable's
        // when; refused on a classifier; below 18 refused by name. -----

        var v17Minimal = V17Fixtures.Minimal();

        // The § control: one edit, nothing of v18 used.
        Bundle("v18-minimal-is-v17-plus-a-line", 18,
            "The migration v18 promises: a valid v17 manifest with specVersion 18 and nothing else changed.",
            (v17Minimal with { SpecVersion = 18 }, V6Fixtures.Files(v17Minimal)));

        var v18NodeWhen = V18Fixtures.WithNodeWhen("contextualize", "encounter_kind == follow_up");
        cases.Add(new Case("v18-node-when", 18,
            "A node gated by its own when: `contextualize` runs only for a follow-up, and the deliverable that consumes it cascades with it.",
            v18NodeWhen, V6Fixtures.Files(v18NodeWhen)));

        Invalid("invalid-node-when-below-18", 17,
            "A node when on a v17 manifest. The node-level gate arrives at 18; before it, when is a deliverable's alone.",
            V18Fixtures.WithNodeWhen("contextualize", "encounter_kind == follow_up") with { SpecVersion = 17 });

        var v18ClassifierWhen = V10Fixtures.WithClassifier(V10Fixtures.Classifier() with { When = "consult_draft" }).Manifest with { SpecVersion = 18 };
        Invalid("invalid-node-when-on-classifier", 18,
            "A when on a classifier. A classifier always runs to make its decision, so it may not carry a gate.",
            v18ClassifierWhen);

        // ----- v19 (#845): a macro anchored to ONE item of a forEach data-fan
        // via forItem; below 19 refused; refused when the item does not exist. -----

        var v18Minimal = V18Fixtures.Minimal();
        Bundle("v19-minimal-is-v18-plus-a-line", 19,
            "The migration v19 promises: a valid v18 manifest with specVersion 19 and nothing else changed.",
            (v18Minimal with { SpecVersion = 19 }, V6Fixtures.Files(v18Minimal)));

        var v19ForItem = V12ExportFixtures.PlacedMacro(forItem: "hpi");
        Bundle("v19-macro-for-item", 19,
            "A macro anchored to one item ('hpi') of the forEach data-fan its deliverable aggregates — it lands after that section's block, not around the whole fan (§ 4).",
            (v19ForItem.Manifest with { SpecVersion = 19 }, v19ForItem.Files));

        var v19Below = V12ExportFixtures.PlacedMacro(forItem: "hpi");
        Bundle("invalid-macro-for-item-below-19", 18,
            "forItem on a v18 manifest. The fan-item anchor arrives at 19; before it, a placement wraps the whole fanned section.",
            (v19Below.Manifest with { SpecVersion = 18 }, v19Below.Files));

        var v19Missing = V12ExportFixtures.PlacedMacro(forItem: "nonexistent");
        Bundle("invalid-macro-for-item-missing", 19,
            "forItem naming an item the fanned collection does not contain.",
            (v19Missing.Manifest with { SpecVersion = 19 }, v19Missing.Files));

        // ----- v20 (#863): a deliverable's macro reference may be `slot: true`.
        // The model places it inline via a `[[slot:<id>]]` marker in a section's
        // output; the engine fills the marker at assembly. Below 20 refused; a
        // slot names no anchor; a slot macro may not carry the signature. -----

        var v19MinimalForV20 = V18Fixtures.Minimal() with { SpecVersion = 19 };
        Bundle("v20-minimal-is-v19-plus-a-line", 20,
            "The migration v20 promises: a valid v19 manifest with specVersion 20 and nothing else changed.",
            (v19MinimalForV20 with { SpecVersion = 20 }, V6Fixtures.Files(v19MinimalForV20)));

        Bundle("v20-macro-slot", 20,
            "A macro referenced as a slot: the model places it inline via a [[slot:<id>]] marker it emits, and the engine fills the marker at assembly.",
            V20Fixtures.SlotMacro());

        Bundle("invalid-slot-below-20", 19,
            "A slot macro reference on a v19 manifest. The inline slot arrives at 20.",
            V20Fixtures.SlotMacro(specVersion: 19));

        Bundle("invalid-slot-with-placement", 20,
            "A slot reference that also anchors with before/after/forItem. The model owns a slot's position, so it names no anchor.",
            V20Fixtures.SlotMacro(alsoAnchor: true));

        Bundle("invalid-slot-with-signature", 20,
            "A slot macro carrying {{profile:signature}}. A deliverable is signed once, not wherever the model drops a marker.",
            V20Fixtures.SlotMacro(text: "Sincerely,\n\n{{profile:signature}}"));

        // ----- v21 (#923): a declared output schema may be a REFERENCE to a
        // published catalog output-contract by name (schema id -> contract id),
        // instead of an inline body carried in the bundle that must canonically
        // match the catalog. A referenced schema has no file; it resolves by the
        // named contract id. Below 21 refused; a reference naming a contract the
        // catalog does not publish refused; declaring a schema both inline and as
        // a reference refused. -----

        var v20MinimalForV21 = V18Fixtures.Minimal() with { SpecVersion = 20 };
        Bundle("v21-minimal-is-v20-plus-a-line", 21,
            "The migration v21 promises: a valid v20 manifest with specVersion 21 and nothing else changed.",
            (v20MinimalForV21 with { SpecVersion = 21 }, V6Fixtures.Files(v20MinimalForV21)));

        Bundle("v21-schema-ref", 21,
            "An output schema declared as a reference to the catalog's concept-list contract by name — no inline body in the bundle; it resolves by the contract id (§ 4).",
            V21Fixtures.SchemaRef());

        Bundle("invalid-schema-refs-below-21", 20,
            "A schemaRefs declaration on a v20 manifest. The reference form arrives at 21.",
            V21Fixtures.SchemaRef(specVersion: 20));

        Bundle("invalid-schema-ref-unknown-contract", 21,
            "A schema reference naming a contract the catalog does not publish.",
            V21Fixtures.SchemaRef(contract: "no-such-contract"));

        Bundle("invalid-schema-declared-inline-and-as-reference", 21,
            "One schema id declared both as an inline body and as a reference — a schema is one or the other.",
            V21Fixtures.SchemaRef(alsoInline: true));

        // ----- v22 (#760): a declared output schema may be a CUSTOM, user-defined
        // shape — customSchemas: { "<id>": "schemas/<id>.json" } — whose inline body
        // is not a catalog contract and is not canonically matched, run by a generic
        // no-tool agent (unattested). Below 22 refused; a body outside the strict
        // structured-output subset refused; an id declared in two of schemas/
        // schemaRefs/customSchemas refused.
        var v21MinimalForV22 = V18Fixtures.Minimal() with { SpecVersion = 21 };
        Bundle("v22-minimal-is-v21-plus-a-line", 22,
            "The migration v22 promises: a valid v21 manifest with specVersion 22 and nothing else changed.",
            (v21MinimalForV22 with { SpecVersion = 22 }, V6Fixtures.Files(v21MinimalForV22)));

        Bundle("v22-custom-schema", 22,
            "A node whose output is a custom, user-defined schema (inline body, no canonical match, run unattested).",
            V22Fixtures.Custom());

        Bundle("invalid-custom-schemas-below-22", 21,
            "A customSchemas declaration on a v21 manifest. The custom form arrives at 22.",
            V22Fixtures.Custom(specVersion: 21));

        Bundle("invalid-custom-schema-declared-in-two-maps", 22,
            "One schema id declared both as custom and inline — a schema lives in exactly one of schemas, schemaRefs or customSchemas.",
            V22Fixtures.Custom(alsoInline: true));

        Bundle("invalid-custom-schema-outside-the-subset", 22,
            "A custom body missing additionalProperties:false — outside the strict structured-output subset a json_schema agent can enforce.",
            V22Fixtures.Custom(body: """
                { "type": "object", "required": ["summary"], "properties": { "summary": { "type": "string" } } }
                """));

        // ----- v23 (#955): node macros — a library macro composed into a node's
        // prompt, before or after the rendered template, gated by the node-level
        // when (a classifier-gated one makes that classifier a scheduling
        // dependency). The bare form is what a prelude migrates to; a macro no
        // result or node references is an orphan; below 23 the attachment is refused.
        var v22MinimalForV23 = V18Fixtures.Minimal() with { SpecVersion = 22 };
        Bundle("v23-minimal-is-v22-plus-a-line", 23,
            "The migration v23 promises: a valid v22 manifest with specVersion 23 and nothing else changed.",
            (v22MinimalForV23 with { SpecVersion = 23 }, V6Fixtures.Files(v22MinimalForV23)));

        Bundle("v23-node-macro", 23,
            "A library macro composed before a node's prompt (the bare form) and again after it, gated on a classifier's answer.",
            V23Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec>
            {
                "tool_guidance",
                new("tool_guidance", At: WorkflowNodeMacroSpec.After, When: "node:scope == in_scope")
            }));

        {
            var (undeclared, undeclaredFiles) = V23Fixtures.WithNodeMacros(
                new List<WorkflowNodeMacroSpec> { "ghost" }, declare: false);
            Invalid("invalid-node-macro-undeclared", 23,
                "A node macro naming a library macro the manifest does not declare.", undeclared, undeclaredFiles);
            Invalid("invalid-node-macros-at-v22", 22,
                "A node's macros list on a v22 manifest. The attachment arrives at 23.",
                undeclared with { SpecVersion = 22 }, undeclaredFiles);
        }

        // ----- v24 (#957): the per-item layer of a node macro on a node that fans
        // a data: collection — forItem anchors it to one item, item:id gates it
        // per item (the collection's ids are a closed set, compared like a
        // classifier's value), {{item:…}} tokens fill per item. An input fan's
        // items are the caller's; a deliverable composes no fan item.
        var v23MinimalForV24 = V18Fixtures.Minimal() with { SpecVersion = 23 };
        Bundle("v24-minimal-is-v23-plus-a-line", 24,
            "The migration v24 promises: a valid v23 manifest with specVersion 24 and nothing else changed.",
            (v23MinimalForV24 with { SpecVersion = 24 }, V6Fixtures.Files(v23MinimalForV24)));

        Bundle("v24-node-macro-per-item", 24,
            "A per-item node macro on a data: fan: composed after the prompt for the one item its when names, and before it for the one item forItem anchors, its text filled from the item's fields.",
            V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec>
            {
                new(V24Fixtures.MacroId, At: WorkflowNodeMacroSpec.After, When: "item:id == hpi"),
                new(V24Fixtures.MacroId, ForItem: "pmh")
            }, "Section {{item:name}}: keep to {{item:content}}."));

        {
            var scalar = V23Fixtures.FirstPromptNode(V23Fixtures.Base().Manifest);
            var (forItemAt23, forItemAt23Files) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, ForItem: "hpi") }, specVersion: 23);
            Invalid("invalid-node-macro-for-item-at-v23", 23,
                "forItem on a node macro of a v23 manifest. The per-item layer arrives at 24.", forItemAt23, forItemAt23Files);
            var (itemWhenAt23, itemWhenAt23Files) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, When: "item:id == hpi") }, specVersion: 23);
            Invalid("invalid-node-macro-item-when-at-v23", 23,
                "An item:id operand in a node macro's when on a v23 manifest. The per-item layer arrives at 24.", itemWhenAt23, itemWhenAt23Files);
            var (itemTokenAt23, itemTokenAt23Files) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { V24Fixtures.MacroId }, "Draft {{item:name}}.", specVersion: 23);
            Invalid("invalid-node-macro-item-token-at-v23", 23,
                "An {{item:name}} token in a node macro's text on a v23 manifest — a version requirement, not an unknown word.", itemTokenAt23, itemTokenAt23Files);

            var (forItemMissing, forItemMissingFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, ForItem: "ros") });
            Invalid("invalid-node-macro-for-item-missing", 24,
                "forItem naming an item the fanned collection does not contain.", forItemMissing, forItemMissingFiles);
            var (forItemScalar, forItemScalarFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, ForItem: "hpi") }, onNode: scalar);
            Invalid("invalid-node-macro-for-item-on-scalar-node", 24,
                "forItem on a node that does not fan — there is no item to anchor to.", forItemScalar, forItemScalarFiles);
            var (itemWhenScalar, itemWhenScalarFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, When: "item:id == hpi") }, onNode: scalar);
            Invalid("invalid-node-macro-item-when-on-scalar-node", 24,
                "An item:id operand on a node that does not fan — there is no item to read.", itemWhenScalar, itemWhenScalarFiles);
            var (itemWhenName, itemWhenNameFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, When: "item:name == hpi") });
            Invalid("invalid-node-macro-item-when-not-id", 24,
                "An item:name operand — a condition reads item:id only; an item's other fields are text, which is never compared.", itemWhenName, itemWhenNameFiles);
            var (itemWhenUndeclared, itemWhenUndeclaredFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { new(V24Fixtures.MacroId, When: "item:id == ros") });
            Invalid("invalid-node-macro-item-when-value-undeclared", 24,
                "item:id compared to an id the fanned collection does not contain — the closed set a classifier's values are.", itemWhenUndeclared, itemWhenUndeclaredFiles);
            var (itemTokenScalar, itemTokenScalarFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { V24Fixtures.MacroId }, "Draft {{item:name}}.", onNode: scalar);
            Invalid("invalid-node-macro-item-token-on-scalar-node", 24,
                "An {{item:name}} token composed into a node that does not fan — nothing fills it.", itemTokenScalar, itemTokenScalarFiles);
            var (itemTokenUnknownField, itemTokenUnknownFieldFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { V24Fixtures.MacroId }, "Draft {{item:value}}.");
            Invalid("invalid-node-macro-item-token-unknown-field", 24,
                "An item token naming a field the fanned collection does not declare.", itemTokenUnknownField, itemTokenUnknownFieldFiles);
            var (itemTokenOnResult, itemTokenOnResultFiles) = V24Fixtures.WithNodeMacros(new List<WorkflowNodeMacroSpec> { V24Fixtures.MacroId }, "Draft {{item:name}}.");
            itemTokenOnResult = itemTokenOnResult with
            {
                Results = itemTokenOnResult.Results!.Select((r, i) => i == 0
                    ? r with { Macros = new List<WorkflowDeliverableMacroSpec> { new(V24Fixtures.MacroId) } }
                    : r).ToList()
            };
            Invalid("invalid-macro-item-token-on-result", 24,
                "A macro carrying an item token attached to a deliverable — assembly has no fan item to fill it.", itemTokenOnResult, itemTokenOnResultFiles);
        }

        // ----- v25 (#1018): the object-template format — ConformanceFixtureExport.V25.cs -----
        AddV25Cases(cases);

        // ----- v26 (#1151, #1149): the program manifest — ConformanceFixtureExport.V26.cs -----
        AddV26Cases(cases);
        // ----- v27 (#1234): a flow node inside a for — ConformanceFixtureExport.V27.cs -----
        AddV27Cases(cases);
        // ----- v28 (#1283): a file's name is its id — ConformanceFixtureExport.V28.cs -----
        AddV28Cases(cases);
        // ----- v29 (#1301): a loop over a node's value — ConformanceFixtureExport.V29.cs -----
        AddV29Cases(cases);
        AddV30Cases(cases);
        // ----- #1149: the below-26 gates, filed under v25/ -----
        AddV25GateCases(cases);

        return cases;
    }

    /// <summary>
    /// #1151: the cases above the engine's accepted ceiling — a version wired
    /// but not yet accepted (the seam carries its tests). The export holds them
    /// back: validated through the public entry they would record the
    /// accepted-set sentence, and the registry files an unsupported version
    /// under any/. The bump (#1149) lifts them by accepting the version.
    /// </summary>
    private static IReadOnlyList<Case> HeldBack(IEnumerable<Case> cases)
    {
        var ceiling = WorkflowPackageManifestJson.ReaderSpecVersions.Max();
        return cases.Where(c => c.SpecVersion > ceiling).ToList();
    }

    [Theory]
    [InlineData(26)]
    [InlineData(27)]
    [InlineData(28)]
    [InlineData(29)]
    [InlineData(30)]
    public void TheCasesAboveTheCeiling_AreHeldBack_UntilTheBump(int version)
    {
        var cases = Cases();
        var held = HeldBack(cases);
        var atVersion = cases.Where(c => c.SpecVersion == version).ToList();

        Assert.NotEmpty(atVersion);
        Assert.Equal(WorkflowPackageManifestJson.ReaderSpecVersions.Contains(version) ? 0 : atVersion.Count, held.Count(c => c.SpecVersion == version));
        // The one case about the accepted set itself (specVersion 3) is below the ceiling and exports as ever.
        Assert.DoesNotContain(held, c => c.Id == "invalid-spec-version-unsupported");
    }

    [Theory]
    [InlineData(26)]
    [InlineData(27)]
    [InlineData(28)]
    [InlineData(29)]
    [InlineData(30)]
    public void TheCases_SayWhatTheValidatorSays_AtTheSeam(int version)
    {
        // What the export will capture at the bump is what the seam says today:
        // a valid case validates, an invalid one meets at least one sentence —
        // the suites pin the sentences themselves.
        var accepting = version switch { 26 => V26Package.Accepting26, 27 => V27Package.Accepting27, 28 => V28Package.Accepting28, 29 => V29Package.Accepting29, _ => V30Package.Accepting30 };

        foreach (var testCase in Cases().Where(c => c.SpecVersion == version))
        {
            var result = WorkflowPackageValidator.Validate(
                testCase.Manifest, testCase.Files, TestOutputContracts.CatalogSchemas, null, V25Package.Catalog(), accepting);

            if (testCase.Id.StartsWith("invalid-", StringComparison.Ordinal))
            {
                Assert.False(result.IsValid, $"{testCase.Id} should be refused");
            }
            else
            {
                Assert.True(result.IsValid, $"{testCase.Id}: {string.Join(" | ", result.Errors)}");
            }
        }
    }

    /// <summary>
    /// A5 (#1018): the manifest as the registry publishes it. At 25 a prompt has
    /// no variables (the model's non-null list would serialise as an empty
    /// array, which the closed v25 schema refuses); below 25 the record is the
    /// payload, so the published bytes do not move.
    /// </summary>
    private static object ManifestPayload(Case testCase)
    {
        if (testCase.SpecVersion < 25)
        {
            return testCase.Manifest;
        }

        var root = JsonSerializer.SerializeToNode(testCase.Manifest, Json)!.AsObject();
        foreach (var prompt in (root["prompts"] as JsonArray ?? new JsonArray()).OfType<JsonObject>())
        {
            if (prompt["variables"] is JsonArray { Count: 0 })
            {
                prompt.Remove("variables");
            }
        }

        return root;
    }

    [Fact]
    public void EveryCaseId_IsUnique()
    {
        // The registry's validate.yml keys SHAPE_BLIND by id across the whole
        // suite, and one file per id: a duplicate would silently overwrite.
        var ids = Cases().Select(c => c.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void TheMigratedBaseline_StartsFromAValid24Package_AndMigrates()
    {
        // The v25 migrated-minimal vector is only the migration's promise if
        // what goes in is a valid 24 package.
        var (manifest, files) = V24MinimalWithoutPreludes();
        var at24 = WorkflowPackageValidator.Validate(manifest, files, TestOutputContracts.CatalogSchemas);
        Assert.True(at24.IsValid, string.Join(" | ", at24.Errors));

        var (migrated, migratedFiles) = MigratedV24Minimal();
        var at25 = WorkflowPackageValidator.Validate(migrated, migratedFiles, TestOutputContracts.CatalogSchemas, null, V25Package.Catalog());
        Assert.True(at25.IsValid, string.Join(" | ", at25.Errors));
        Assert.Equal(25, migrated.SpecVersion);
    }

    /// <summary>The classifier's answer bound into the first prompt node, so a case about the node's own rules is refused for that rule alone.</summary>
    private static (WorkflowPackageManifest Manifest, IReadOnlyDictionary<string, string> Files) Consumed((WorkflowPackageManifest Manifest, IReadOnlyDictionary<string, string> Files) bundle)
    {
        var (manifest, files) = bundle;
        var nodes = manifest.Nodes!.Select(n => n.Aggregate is null && n.Id != "scope" && n.Prompt != null && n.Bindings != null && !n.Bindings.ContainsKey("scope")
            ? n with { Bindings = new Dictionary<string, WorkflowBindingValue>(n.Bindings) { ["scope"] = new("node:scope") } }
            : n).ToList();
        var prompts = manifest.Prompts!.Select(p => nodes.Any(n => n.Prompt == p.Id && n.Bindings?.ContainsKey("scope") == true) && !p.Variables.Contains("scope")
            ? p with { Variables = new List<string>(p.Variables) { "scope" } }
            : p).ToList();
        return (manifest with { Nodes = nodes, Prompts = prompts }, files);
    }

    private static (WorkflowPackageManifest Manifest, IReadOnlyDictionary<string, string> Files) WithClassifierAt10(string when) =>
        V10Fixtures.WithClassifier(from: V9Fixtures.Conditional(when) with { SpecVersion = 10 });

    /// <summary>
    /// The demo package's shape (package-format-v10-design.md § 12): one
    /// input, a classifier answering three values, three aggregated
    /// deliverables each firing on one answer, the plan fanned over a data
    /// collection and the letters reading the classifier's answer.
    /// </summary>
    private static (WorkflowPackageManifest Manifest, IReadOnlyDictionary<string, string> Files) ScopeDemo()
    {
        var baseline = V10Fixtures.Minimal();
        var manifest = baseline with
        {
            Result = null,
            Title = "Scope classifier demo",
            Description = "A classifier decides whether the referral is in scope; the package produces a plan, a decline letter or a request for information. Not intended for clinical use.",
            Tags = new List<string> { "demo", "classifier" },
            Inputs = new List<WorkflowInputSpec> { new("consult_draft", "Consult draft") },
            Prompts = new List<WorkflowPromptSpec>
            {
                new("classify-scope", "prompts/classify-scope.md", new List<string> { "referral" }),
                new("draft-plan-section", "prompts/draft-plan-section.md", new List<string> { "section_name", "section_content", "consult_draft" }),
                new("draft-decline-letter", "prompts/draft-decline-letter.md", new List<string> { "consult_draft", "scope" }),
                new("draft-information-request", "prompts/draft-information-request.md", new List<string> { "consult_draft" })
            },
            Results = new List<WorkflowDeliverableSpec>
            {
                new("plan", "node:assemble-plan", "Plan", When: "node:scope == in_scope"),
                new("decline_letter", "node:assemble-decline", "Decline letter", When: "node:scope == out_of_scope"),
                new("information_request", "node:assemble-request", "Request for information", When: "node:scope == needs_information")
            },
            Nodes = new List<WorkflowNodeSpec>
            {
                V10Fixtures.Classifier(values: new List<string> { "in_scope", "out_of_scope", "needs_information" }) with { Prompt = "classify-scope" },
                new("draft-plan", "Drafting the plan", Prompt: "draft-plan-section", ForEach: "data:standards",
                    Bindings: new Dictionary<string, WorkflowBindingValue>
                    {
                        ["section_name"] = new("item:name"), ["section_content"] = new("item:content"), ["consult_draft"] = new("input:consult_draft")
                    }),
                new("assemble-plan", "Assembling the plan", Aggregate: new List<string> { "node:draft-plan" }),
                // Every deliverable fans (a deliverable with no fan has no consult):
                // the letters fan over the same collection, one section each in the demo.
                new("draft-decline", "Drafting the decline letter", Prompt: "draft-decline-letter", ForEach: "data:standards",
                    Bindings: new Dictionary<string, WorkflowBindingValue> { ["consult_draft"] = new("input:consult_draft"), ["scope"] = new("node:scope") }),
                new("assemble-decline", "Assembling the decline letter", Aggregate: new List<string> { "node:draft-decline" }),
                new("draft-request", "Drafting the request for information", Prompt: "draft-information-request", ForEach: "data:standards",
                    Bindings: new Dictionary<string, WorkflowBindingValue> { ["consult_draft"] = new("input:consult_draft") }),
                new("assemble-request", "Assembling the request", Aggregate: new List<string> { "node:draft-request" })
            }
        };
        var files = new Dictionary<string, string>(V6Fixtures.Files(baseline), StringComparer.Ordinal)
        {
            ["prompts/classify-scope.md"] = "Is this referral within the clinic's scope? {{ referral }}",
            ["prompts/draft-plan-section.md"] = "Draft the {{ section_name }} section of the plan from {{ section_content }} and {{ consult_draft }}.",
            ["prompts/draft-decline-letter.md"] = "Write a decline letter for {{ consult_draft }}; the referral was classified {{ scope }}.",
            ["prompts/draft-information-request.md"] = "Write a request for the information missing from {{ consult_draft }}."
        };
        return (manifest, files);
    }

    [Fact]
    public void Export()
    {
        // A no-op without the variable rather than a skip: adding a package
        // just to render one line of CI output differently is a poor trade.
        var outDir = Environment.GetEnvironmentVariable("CONFORMANCE_EXPORT");
        if (string.IsNullOrWhiteSpace(outDir))
        {
            return;
        }

        var index = new List<object>();
        // A5 (#1018): a 25 case resolves its catalogue formats against the
        // fixture catalogue the suite ships (conformance/format-catalog.json);
        // below 25 the argument is never read.
        var formats = V25Package.Catalog();

        var all = Cases();
        var held = HeldBack(all);

        foreach (var testCase in all.Except(held))
        {
            var result = WorkflowPackageValidator.Validate(
                testCase.Manifest, testCase.Files, TestOutputContracts.CatalogSchemas, null, formats);

            // Cases about one format live under that format; a case about the
            // ACCEPTED SET itself belongs to no version — filing it under v3
            // would read as "the rules for specVersion 3", which do not exist
            // here at all.
            var group = WorkflowPackageManifestJson.ReaderSpecVersions.Contains(testCase.SpecVersion)
                ? $"v{testCase.SpecVersion}"
                : "any";
            var dir = Path.Combine(outDir!, group);
            Directory.CreateDirectory(dir);

            var payload = new
            {
                id = testCase.Id,
                specVersion = testCase.SpecVersion,
                description = testCase.Description,
                expect = new
                {
                    valid = result.IsValid,
                    errors = result.Errors,
                    warnings = result.Warnings
                },
                manifest = ManifestPayload(testCase),
                files = testCase.Files,
            };

            File.WriteAllText(Path.Combine(dir, $"{testCase.Id}.json"), JsonSerializer.Serialize(payload, Json));
            index.Add(new { id = testCase.Id, specVersion = testCase.SpecVersion, valid = result.IsValid, path = $"{group}/{testCase.Id}.json" });
        }

        File.WriteAllText(Path.Combine(outDir!, "catalog-schemas.json"),
            JsonSerializer.Serialize(TestOutputContracts.CatalogSchemas, Json));
        var (catalogIndex, catalogFiles) = V25Package.CatalogFiles();
        File.WriteAllText(Path.Combine(outDir!, "format-catalog.json"),
            JsonSerializer.Serialize(new { index = catalogIndex, files = catalogFiles }, Json));
        File.WriteAllText(Path.Combine(outDir!, "index.json"),
            JsonSerializer.Serialize(new { cases = index }, Json));

        if (held.Count > 0)
        {
            Console.WriteLine($"held back {held.Count} case(s) above specVersion {WorkflowPackageManifestJson.ReaderSpecVersions.Max()}: {string.Join(", ", held.Select(c => c.Id))}");
        }
    }
}
