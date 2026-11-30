using System.Text.Json.Nodes;
using Consultologist.PackageFormat.V31.Run;

namespace Consultologist.Api.Tests.V31Migration;

/// <summary>
/// #1556 (ruling 4, D3 to D5; Task B2): 31 makes the model calls 30 made, for every mix the ruling's tests list. Each test
/// runs the reshaped <see cref="GatedLeaf"/> at 30 by the real engine and, migrated, at 31 offline on the same request
/// (<see cref="RunAt30And31"/>), and asserts that neither side sent a prompt the other did not and that each node the
/// test names was asked at 30, and completed at 31, exactly when 30's deliverables needed it. A scenario pins the
/// classifier's reply and drops the pinned replies of nodes 30 does not ask.
/// </summary>
public partial class MigrateNodesTests
{
    /// <summary>One node a test follows: its 30 key (the capture's), its 31 row and whether 30's deliverables needed it.</summary>
    private sealed record Follow(string Key30, string Row31, bool Asked);

    /// <summary>
    /// <see cref="GatedLeaf"/>'s scenario with the classifier answering <paramref name="answer"/> (<c>urgent</c> takes
    /// <c>urgent_plan</c>'s branch), <paramref name="inputs"/> set, and no pinned reply for a node of
    /// <paramref name="follow"/> 30 does not ask.
    /// </summary>
    private static JsonObject Mix(string answer, IReadOnlyDictionary<string, bool> inputs, IEnumerable<Follow> follow) =>
        ScenarioOf(answer == "routine" ? "no-branch" : "branch-taken", s =>
        {
            s["outputs"]!["triage"] = new JsonObject { ["value"] = answer };
            foreach (var (id, value) in inputs)
                s["inputs"]![id] = value;
            foreach (var node in follow.Where(f => !f.Asked))
                s["outputs"]!.AsObject().Remove(node.Key30);
        });

    /// <summary>Each node of <paramref name="follow"/> asked at 30, and completed at 31, exactly when it is needed.</summary>
    private static void AssertFollowed(Ran ran, IEnumerable<Follow> follow)
    {
        var asked = Asked30(ran.Capture);
        foreach (var node in follow)
        {
            Assert.True(node.Asked == asked.Contains(node.Key30), $"30 {(node.Asked ? "did not ask" : "asked")} {node.Key30}.");
            Assert.True(
                node.Asked == States(ran.Run, node.Row31).Contains(RowState.Completed),
                $"31's {node.Row31}: {string.Join(", ", States(ran.Run, node.Row31))}.");
        }
    }

    /// <summary><see cref="AssertFollowed"/>, with no prompt sent on one side only.</summary>
    private static void AssertRanWhat30Ran(Ran ran, IEnumerable<Follow> follow)
    {
        Assert.Empty(ran.Only30);
        Assert.Empty(ran.Only31);
        AssertFollowed(ran, follow);
    }

    private static Dictionary<string, bool> Inputs(params (string Id, bool? Value)[] inputs) =>
        inputs.Where(i => i.Value is not null).ToDictionary(i => i.Id, i => i.Value!.Value, StringComparer.Ordinal);

    /// <summary>
    /// The ruling's first bug: <c>urgent_letter</c> reads two source flows that may each take no branch, the case
    /// <c>urgent_plan</c> and the <c>if</c> <c>extra_plan</c> (<see cref="WithTwoSourceFlows"/>). 30 skipped the letter
    /// when either took none, and then asked neither flow's leaf nor <c>cover_note</c>; 31 gates each flow's leaf by the
    /// other's decision and <c>cover_note</c> by both, so it asks what 30 asked in each of the four mixes, and, with a
    /// condition at 30 (<paramref name="send"/>), only when it holds too.
    /// </summary>
    [Theory]
    [InlineData(true, true, null)]
    [InlineData(true, false, null)]
    [InlineData(false, true, null)]
    [InlineData(false, false, null)]
    [InlineData(true, true, true)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    public async Task TwoSourceFlows_RunWhat30Ran(bool urgent, bool extra, bool? send)
    {
        void Shape(JsonObject root)
        {
            if (send is not null)
                BooleanInput(root, "send_letter");
            WithTwoSourceFlows(at30: send is null ? null : "input.send_letter == true")(root);
        }

        var fires = urgent && extra && send != false;
        Follow[] follow =
        [
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", fires),
            new("extra_plan_text", "node.extra_plan.extra_plan_text", fires),
            new("cover_note", "node.cover_note", fires),
        ];

        var ran = await RunAt30And31(
            Mix(urgent ? "urgent" : "routine", Inputs(("include_extra", extra), ("send_letter", send)), follow), Shape, ExtraPlanPrompt);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// <see cref="GatedLeaf"/> with <see cref="WithAnExtraLetter"/>'s <c>extra_letter</c> beside <c>urgent_letter</c>, each
    /// reaching the other's source flow through its plain leaf's prompt (<c>cover_note</c> reads <c>extra_plan</c>,
    /// <c>extra_note</c> reads <c>urgent_plan</c>); with <paramref name="conditioned"/>, each on a boolean input at 30
    /// (<c>send_urgent</c>, <c>send_extra</c>).
    /// </summary>
    private static Action<JsonObject> AcrossTwoDeliverables(bool conditioned) => root =>
    {
        WithAnExtraLetter(at30: conditioned)(root);
        if (conditioned)
        {
            BooleanInput(root, "send_urgent");
            DeliverableIf(root, "urgent_letter", "input.send_urgent == true");
        }
    };

    private static void AcrossTwoDeliverablesPrompts(Dictionary<string, string> files)
    {
        ExtraLetterPrompts(files);
        files["prompts/cover_note.md"] += "{{ node.extra_plan.content }}\n";
        files["prompts/extra_note.md"] += "{{ node.urgent_plan.content }}\n";
    }

    /// <summary>
    /// The ruling's first bug across two deliverables (<see cref="AcrossTwoDeliverables"/>): 30 asked a flow's leaf when
    /// its flow took the branch and a deliverable that reaches it fired, its own or the other (by the plain leaf's read),
    /// and each plain leaf only when its own deliverable fired. The four mixes, with no condition at 30 and with each
    /// deliverable's condition true or false.
    /// </summary>
    [Theory]
    [InlineData(true, true, null, null)]
    [InlineData(true, false, null, null)]
    [InlineData(false, true, null, null)]
    [InlineData(false, false, null, null)]
    [InlineData(true, true, true, true)]
    [InlineData(true, false, true, true)]
    [InlineData(false, true, true, true)]
    [InlineData(false, false, true, true)]
    [InlineData(true, true, false, true)]
    [InlineData(true, false, false, true)]
    [InlineData(true, true, true, false)]
    [InlineData(false, true, true, false)]
    public async Task TwoSourceFlowsAcrossTwoDeliverables_RunWhat30Ran(bool urgent, bool extra, bool? sendUrgent, bool? sendExtra)
    {
        var urgentFires = urgent && sendUrgent != false;
        var extraFires = extra && sendExtra != false;
        Follow[] follow =
        [
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", urgent && (urgentFires || extraFires)),
            new("extra_plan_text", "node.extra_plan.extra_plan_text", extra && (urgentFires || extraFires)),
            new("cover_note", "node.cover_note", urgentFires),
            new("extra_note", "node.extra_note", extraFires),
        ];

        var ran = await RunAt30And31(
            Mix(urgent ? "urgent" : "routine", Inputs(("include_extra", extra), ("send_urgent", sendUrgent), ("send_extra", sendExtra)), follow),
            AcrossTwoDeliverables(sendUrgent is not null),
            AcrossTwoDeliverablesPrompts);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// The ruling's second bug: <c>urgent_plan_text</c>, under <c>urgent_letter</c>'s source flow (<c>urgent_letter</c>
    /// on <c>send_urgent</c> at 30), also feeds <c>extra_letter</c> through <c>extra_note</c>'s read of the flow. 30 asked
    /// it only when a deliverable that needs it was written: <c>urgent_letter</c>, or <c>extra_letter</c>, which it skipped
    /// when <c>extra_plan</c> took no branch. 31's gate on it is the <c>or</c> of <c>send_urgent</c> and
    /// <c>extra_plan</c>'s decision, so it is not asked for <c>extra_letter</c> when that one is skipped.
    /// </summary>
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, true, false)]
    [InlineData(true, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, true)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    [InlineData(false, false, false)]
    public async Task ASharedNode_RunsOnlyWhenADeliverableThatNeedsItIsWritten(bool urgent, bool extra, bool sendUrgent)
    {
        static void Shape(JsonObject root)
        {
            WithAnExtraLetter()(root);
            BooleanInput(root, "send_urgent");
            DeliverableIf(root, "urgent_letter", "input.send_urgent == true");
        }

        static void Prompts(Dictionary<string, string> files)
        {
            ExtraLetterPrompts(files);
            files["prompts/extra_note.md"] += "{{ node.urgent_plan.content }}\n";
        }

        const string send = """{"===":[{"var":"input.send_urgent.value"},true]}""";
        Assert.Equal($$"""{"or":[{{send}},{{IncludeExtra}}]}""", IfOf(Migrated(GatedLeaf, Shape, Prompts), "nodes/urgent_plan/urgent_plan_text.md"));

        var urgentFires = urgent && sendUrgent;
        Follow[] follow =
        [
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", urgent && (urgentFires || extra)),
            new("cover_note", "node.cover_note", urgentFires),
            new("extra_plan_text", "node.extra_plan.extra_plan_text", extra),
            new("extra_note", "node.extra_note", extra),
        ];

        var ran = await RunAt30And31(
            Mix(urgent ? "urgent" : "routine", Inputs(("include_extra", extra), ("send_urgent", sendUrgent)), follow), Shape, Prompts);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// An <c>if</c> as the source flow (<see cref="WithAnExtraLetter"/>'s <c>extra_plan</c>, no <c>else</c>): 30 asked
    /// its leaf and <c>extra_note</c> only when its rule held (and, with a condition at 30, that held too); 31 asks the
    /// same, <c>extra_note</c> gated by the rule itself.
    /// </summary>
    [Theory]
    [InlineData(true, null)]
    [InlineData(false, null)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task AnIfSourceFlow_RunsWhat30Ran(bool include, bool? send)
    {
        var fires = include && send != false;
        Follow[] follow =
        [
            new("extra_plan_text", "node.extra_plan.extra_plan_text", fires),
            new("extra_note", "node.extra_note", fires),
        ];

        var ran = await RunAt30And31(
            Mix("routine", Inputs(("include_extra", include), ("send_extra", send)), follow), WithAnExtraLetter(at30: send is not null), ExtraLetterPrompts);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// A <c>case</c> as the source flow: <c>urgent_plan</c> as the fixture has it (one branch, <c>urgent</c>) and, with
    /// <paramref name="soon"/>, with a second branch (<c>soon</c>) that holds a node and the value <c>routine</c> missed
    /// (Review Focus 5's shape). 30 asked <c>cover_note</c> when the case took a branch, and each branch's leaf when its
    /// value was the answer; 31's gate on <c>cover_note</c> is the <c>or</c> of the listed values.
    /// </summary>
    [Theory]
    [InlineData("urgent", false)]
    [InlineData("routine", false)]
    [InlineData("urgent", true)]
    [InlineData("soon", true)]
    [InlineData("routine", true)]
    public async Task ACaseSourceFlow_RunsWhat30Ran(string answer, bool soon)
    {
        void Shape(JsonObject root)
        {
            if (!soon)
                return;
            Node(root, "triage")["with"]!["values"] = new JsonArray("routine", "urgent", "soon");
            Node(root, "urgent_plan")["branches"]!.AsArray().Add(new JsonObject
            {
                ["when"] = new JsonArray("soon"),
                ["nodes"] = new JsonArray("soon_plan_text"),
                ["ret"] = "node.soon_plan_text",
            });
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "soon_plan_text", ["label"] = "Drafting the plan for a referral to see soon", ["format"] = "prose" });
        }

        void Prompts(Dictionary<string, string> files)
        {
            if (soon)
                files["prompts/soon_plan_text.md"] = "Write the plan for a referral to see soon from this draft.\n{{ input.consult_draft }}\n";
        }

        List<Follow> follow =
        [
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", answer == "urgent"),
            new("cover_note", "node.cover_note", answer != "routine"),
        ];
        if (soon)
            follow.Add(new("soon_plan_text", "node.urgent_plan.soon_plan_text", answer == "soon"));

        var ran = await RunAt30And31(Mix(answer, Inputs(), follow), Shape, Prompts);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// <c>cover_note</c> and the judgement R13 writes beside it for the macro its prompt places
    /// (<see cref="WithAReminder"/>): with no branch taken, 30 asked neither <c>cover_note</c> nor (inside it) the
    /// macro's choice, and 31 asks neither <c>cover_note</c> nor <c>cover_reminder_applies</c>, offered or not. With the
    /// branch taken, the judgement is 31's one call more, R13's, and only when the macro is offered.
    /// </summary>
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task CoverNoteAndItsAppliesJudgement_RunWhat30Ran(bool taken, bool offered)
    {
        Follow[] follow = [new("cover_note", "node.cover_note", taken), new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", taken)];

        var ran = await RunAt30And31(
            Mix(taken ? "urgent" : "routine", Inputs(("send_reminder", offered)), follow), WithAReminder, ReminderPlaced(), Asked);

        Assert.Empty(ran.Only30);
        string[] judgement = taken && offered ? [PromptSite("node.cover_reminder_applies")] : [];
        Assert.Equal(judgement, ran.Only31);
        AssertFollowed(ran, follow);
        Assert.Equal(taken && offered, States(ran.Run, "node.cover_reminder_applies").Contains(RowState.Completed));
        Assert.DoesNotContain("cover_reminder_applies", Asked30(ran.Capture));
    }

    /// <summary>
    /// Review Focus 4: <c>urgent_plan_text</c>, the source flow's leaf, reads <c>plan_facts</c>, a node outside the flow
    /// that nothing else needs. When the flow takes its branch while <c>urgent_letter</c>'s own condition at 30
    /// (<paramref name="send"/>) is false, 30 skipped the letter and asked neither the leaf nor <c>plan_facts</c>; 31's
    /// gate on <c>plan_facts</c> is that condition and the flow's decision, so it is skipped as at 30. With no condition
    /// at 30, it takes the decision alone.
    /// </summary>
    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, null)]
    [InlineData(false, null)]
    public async Task ASourceFlowThatTakesItsBranch_WhileThe30ConditionIsFalse_RunsWhat30Ran(bool urgent, bool? send)
    {
        void Shape(JsonObject root)
        {
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "plan_facts", ["label"] = "Drafting the facts the plan needs", ["format"] = "prose" });
            if (send is null)
                return;
            BooleanInput(root, "send_letter");
            DeliverableIf(root, "urgent_letter", "input.send_letter == true");
        }

        static void Prompts(Dictionary<string, string> files)
        {
            files["prompts/plan_facts.md"] = "List the facts an urgent plan needs from this draft.\n{{ input.consult_draft }}\n";
            files["prompts/urgent_plan_text.md"] += "{{ node.plan_facts.content }}\n";
        }

        const string at30 = """{"===":[{"var":"input.send_letter.value"},true]}""";
        Assert.Equal(
            send is null ? TriageUrgent : $$"""{"and":[{{at30}},{{TriageUrgent}}]}""",
            IfOf(Migrated(GatedLeaf, Shape, Prompts), "nodes/plan_facts.md"));

        var fires = urgent && send != false;
        Follow[] follow =
        [
            new("plan_facts", "node.plan_facts", fires),
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", fires),
            new("cover_note", "node.cover_note", fires),
        ];

        var ran = await RunAt30And31(Mix(urgent ? "urgent" : "routine", Inputs(("send_letter", send)), follow), Shape, Prompts);

        AssertRanWhat30Ran(ran, follow);
    }

    /// <summary>
    /// A known gap, recorded for the owner on #1556: a model call whose result nothing uses, outside ruling 4's definition
    /// of a decision. <c>urgent_plan</c> has two branches (<c>urgent</c>, <c>soon</c>) and misses <c>routine</c>;
    /// <c>plan_facts</c>, a top-level node, is read only by the <c>urgent</c> branch's leaf. A <c>case</c>'s decision is
    /// at flow level (the <c>or</c> of every value a 30 branch lists), so with <c>soon</c> taken 31 still asks
    /// <c>plan_facts</c>, where 30 pruned the untaken branch and never asked it. This test pins today's behaviour: when
    /// the gap is fixed, its expectation for <c>soon</c> changes to an empty <c>Only31</c>.
    /// </summary>
    [Theory]
    [InlineData("soon")]
    [InlineData("urgent")]
    public async Task KnownGap_ANodeOnlyOneBranchReads_StillRunsWhenAnotherBranchIsTaken(string answer)
    {
        static void Shape(JsonObject root)
        {
            Node(root, "triage")["with"]!["values"] = new JsonArray("routine", "urgent", "soon");
            Node(root, "urgent_plan")["branches"]!.AsArray().Add(new JsonObject
            {
                ["when"] = new JsonArray("soon"),
                ["nodes"] = new JsonArray("soon_plan_text"),
                ["ret"] = "node.soon_plan_text",
            });
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "soon_plan_text", ["label"] = "Drafting the plan for a referral to see soon", ["format"] = "prose" });
            root["nodes"]!.AsArray().Add(new JsonObject { ["id"] = "plan_facts", ["label"] = "Drafting the facts the plan needs", ["format"] = "prose" });
        }

        static void Prompts(Dictionary<string, string> files)
        {
            files["prompts/soon_plan_text.md"] = "Write the plan for a referral to see soon from this draft.\n{{ input.consult_draft }}\n";
            files["prompts/plan_facts.md"] = "List the facts an urgent plan needs from this draft.\n{{ input.consult_draft }}\n";
            files["prompts/urgent_plan_text.md"] += "{{ node.plan_facts.content }}\n";
        }

        var urgent = answer == "urgent";
        Follow[] follow =
        [
            new("urgent_plan_text", "node.urgent_plan.urgent_plan_text", urgent),
            new("soon_plan_text", "node.urgent_plan.soon_plan_text", !urgent),
            new("cover_note", "node.cover_note", true),
        ];

        var ran = await RunAt30And31(Mix(answer, Inputs(), follow), Shape, Prompts);

        Assert.Empty(ran.Only30);
        string[] gap = urgent ? [] : [PromptSite("node.plan_facts")];
        Assert.Equal(gap, ran.Only31);
        AssertFollowed(ran, follow);
        Assert.Equal(urgent, Asked30(ran.Capture).Contains("plan_facts"));
        Assert.Contains(RowState.Completed, States(ran.Run, "node.plan_facts"));
    }
}
