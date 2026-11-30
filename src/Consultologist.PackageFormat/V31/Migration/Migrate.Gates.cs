using System.Text.Json.Nodes;

namespace Consultologist.PackageFormat.V31.Migration;

/// <summary>
/// #1549 (ruling 3, D16) and #1556 (ruling 4): one leaf's gate: <paramref name="Rule"/>, the migrated conditions of the
/// deliverables that need it, each with its source-ran terms replaced by the sources' decisions (one, or joined by
/// <c>or</c>; canonical JSON Logic), which the nodes pass writes as its <c>if</c>, and
/// <paramref name="Deliverables"/>, those deliverables in 30's order (A10-087).
/// </summary>
internal sealed record DeliverableGate(JsonNode Rule, IReadOnlyList<string> Deliverables);

/// <summary>
/// #1508 (ruled by the owner, 2026-11-26, item 1; F-D1 to F-D5; part 10 § 1.2), #1549 (rulings 3 and 14, D16) and #1556 (ruling 4): the nodes only
/// deliverables with a condition need. 30 ran only what an applicable deliverable needed
/// (<c>ConsultGenerationJobStarter.DecideFireSet</c>: the firing deliverables' closure, classifiers and gating reads
/// always); 31 runs every node, so the migration writes the condition on each leaf of such a node
/// (<see cref="Migrated.Gates"/>), which <see cref="WriteNode"/> puts in the leaf's <c>if</c> with A10-087. The condition
/// is the deliverable's <b>migrated</b> one, read from the deliverable as written once every pass has run
/// (<see cref="GatesAsWritten"/>): the passes that read the gates run before the deliverables are written, so the
/// migration runs its passes again on the gates the run before it gave, until they are the ones it was given
/// (<c>WorkflowPackageMigration30To31.Migrate</c>).
/// </summary>
internal static partial class Migrate
{
    /// <summary>No leaf gated: the gates of a migration's first run, which knows no deliverable's migrated condition yet.</summary>
    public static IReadOnlyDictionary<string, DeliverableGate> NoDeliverableGates { get; } = new Dictionary<string, DeliverableGate>(StringComparer.Ordinal);

    /// <summary>
    /// The gates the package as written gives, by leaf (F-D2; #1549, ruling 3; #1556, ruling 4): read after every pass, from
    /// each deliverable's <c>if</c> in <see cref="Migrated.Sources"/>, so a pass that writes a deliverable's condition is
    /// covered with no wiring of its own. K, what 30 ran whatever the deliverables, is the closure over 30's edges (and each
    /// flow's edge to its children) of every classifier as 30 took one (<see cref="IsClassifier30"/>, ruling 14), every
    /// node 30's own part of a deliverable's written condition reads, every top-level <c>if</c>/<c>case</c> flow's
    /// decision reads (30 ran them before it decided, stage one), and the roots of every deliverable with no condition or
    /// one not yet written (30's text, a hand edit). A top-level node outside K, not a check, that a deliverable with a
    /// written condition reaches, is gated by those deliverables' parts for it in 30's order (one, or joined by
    /// <c>or</c>), for each leaf of it (F-D1) that is not a check and not in K: a leaf in K inside it runs as 30 ran it, and
    /// a <c>while</c> in it (ruling 14, where F-D3 left it ungated) runs its passes with its leaves skipped, as 30 ran none
    /// of them.
    /// <para>
    /// A deliverable's part (<see cref="GatingDeliverable.PartFor"/>) is its written <c>if</c> with each term on a source
    /// that may not run (A10-079, which reads the source's state) replaced by that source's <b>decision</b>
    /// (<see cref="Migrated.FlowDecisions"/>, D3), the condition under which the flow takes a branch, which reads only what
    /// K holds: 30 skipped the deliverable by the branch decision (<c>DecideFireSet</c>), so a node only it needs made no
    /// model call, and no gate waits for a flow to run. A flow's own decision is left out of the gate of the flow's own
    /// leaves (D4: the flow decides them; with nothing left they are not gated). A term whose source has no decision (D5,
    /// A10-095) keeps area 15's rule for that source: what it reaches takes, from every deliverable that reaches it, the
    /// <c>if</c> without the undecided terms, and always runs when one of them has nothing left; any other node keeps the
    /// term, the one read of a state a gate makes, on a source that does not reach the node.
    /// </para>
    /// </summary>
    public static Dictionary<string, DeliverableGate> GatesAsWritten(Migrated m)
    {
        ArgumentNullException.ThrowIfNull(m);
        var tree = new NodeTree(m.Manifest30.Nodes ?? []);
        var edges = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var (id, targets) in WorkflowNodeClosure.Edges(m.Manifest30.Nodes ?? [], m.Walk30.Edges))
            edges[id] = new HashSet<string>(targets, StringComparer.Ordinal);
        foreach (var (id, flow) in tree.ById.Where(n => WorkflowImpliedPaths.IsFlow(n.Value)))
        {
            if (!edges.TryGetValue(id, out var targets))
                edges[id] = targets = new HashSet<string>(StringComparer.Ordinal);
            targets.UnionWith(NodeTree.Children(flow));
        }

        var always = new List<string>();
        foreach (var (id, node) in tree.ById)
        {
            if (IsClassifier30(m, node))
                always.Add(id);
        }

        foreach (var id in tree.Top)
        {
            if (tree.ById[id] is { If: not null } or { Case: not null })
                always.AddRange(m.Walk30.EdgesOf(id));
        }

        var gating = new List<GatingDeliverable>();
        foreach (var deliverable in m.Manifest30.EffectiveDeliverables)
        {
            var roots = new List<string>();
            foreach (var source in (deliverable.Sources ?? []).Where(s => s is not null))
                roots.Add(source.StartsWith("node.", StringComparison.Ordinal) ? source["node.".Length..] : source);
            foreach (var macro in deliverable.Macros ?? [])
                roots.AddRange(m.Walk30.MacroEdges(macro.Id));
            if (deliverable.Check is { } check)
                roots.Add(check.StartsWith("node.", StringComparison.Ordinal) ? check["node.".Length..] : check);

            // The condition as the deliverables pass wrote it: JSON Logic, or nothing to gate by (none, or 30's text).
            if (!m.Sources.TryGetValue($"deliverables/{deliverable.Id}.md", out var written) || written.Json["if"] is not JsonObject rule)
            {
                always.AddRange(roots);
                continue;
            }

            // #1556 (ruling 4): the written if is 30's own part and then one term for each source that may not run
            // (A10-079). What 30's part reads always runs; a term reads its source's state, and no node runs for that: each
            // node takes the term's decision in its place (below), and what a decision reads always runs already (a
            // top-level if or case's reads, above). A deliverable whose whole if is terms with no decision (D5) has
            // nothing to give what those sources reach: they run whatever the deliverables, as before the term was a gate.
            var (at30, terms) = WithoutSourceRanTerms(m, deliverable.Id, rule);
            if (at30.Count == 0 && terms.All(t => t.Decision is null))
                always.AddRange(terms.Select(t => t.Source));
            foreach (var path in at30.SelectMany(JsonLogicShape.Paths))
            {
                var segments = path.Split('.');
                if (segments.Length > 1 && segments[0] is "node" or "check")
                    always.Add(segments[1]);
            }

            gating.Add(new GatingDeliverable(deliverable.Id, WorkflowNodeClosure.Reachable(roots, edges), at30, terms));
        }

        // D5, across deliverables (area 15's final review, second round, now for the undecided terms alone): what the source
        // of any term with no decision reaches takes, from every deliverable that reaches it, the condition without the
        // undecided terms, so no such node reads the state of a source that reaches it (two flows that reach each other
        // would each wait on the other's). One such deliverable with nothing left needs it whatever the others: K.
        var undecided = WorkflowNodeClosure.Reachable(
            gating.SelectMany(g => g.Terms).Where(t => t.Decision is null).Select(t => t.Source), edges);
        foreach (var id in tree.Top.Where(undecided.Contains))
        {
            if (gating.Any(g => g.Reach.Contains(id) && g.PartFor(id, undecided).Count == 0))
                always.Add(id);
        }

        var gates = new Dictionary<string, DeliverableGate>(StringComparer.Ordinal);
        var ran = WorkflowNodeClosure.Reachable(always, edges);
        foreach (var id in tree.Top)
        {
            if (IsCheck(m, tree.ById[id]) || ran.Contains(id))
                continue;
            var by = gating.Where(g => g.Reach.Contains(id)).ToList();
            if (by.Count == 0)
                continue;

            // D4: each deliverable's part for this node. One with nothing left (the node is the deliverable's source flow,
            // whose own decision is all its if holds) needs the node whenever the flow takes the branch it is in: the flow
            // decides its leaves, and they are not gated. What they read is not for that in K: it takes the decision.
            var parts = by.Select(g => g.PartFor(id, undecided)).ToList();
            if (parts.Any(p => p.Count == 0))
                continue;
            var rules = parts.Select(AndOf).ToList();
            var ids = by.Select(g => g.Id).ToList();
            foreach (var leaf in Leaves(m, tree, id, 0).Where(l => !ran.Contains(l)))
            {
                gates[leaf] = new DeliverableGate(
                    rules.Count == 1
                        ? rules[0].DeepClone()
                        : new JsonObject { ["or"] = new JsonArray([.. rules.Select(r => r.DeepClone())]) },
                    ids);
            }
        }

        return gates;
    }

    /// <summary>
    /// One deliverable whose written <c>if</c> gates: its id, the top-level nodes it reaches, 30's own part of the
    /// <c>if</c> (<paramref name="At30"/>: its terms, none when the deliverable had no condition at 30) and the terms
    /// joined after it for its sources that may not run, each with its source's decision (<see cref="WithoutSourceRanTerms"/>).
    /// </summary>
    private sealed record GatingDeliverable(
        string Id, HashSet<string> Reach, IReadOnlyList<JsonNode> At30, IReadOnlyList<(string Source, JsonNode Term, JsonNode? Decision)> Terms)
    {
        /// <summary>
        /// #1556 (ruling 4, D4, D5): what this deliverable's <c>if</c> asks of the top-level node <paramref name="node"/>,
        /// as the terms of an <c>and</c>: 30's part, then, for each source-ran term in the order joined, the source's
        /// decision in its place. Left out: the decision of <paramref name="node"/> itself (a flow decides its own
        /// descendants; a node the flow only reaches through a read keeps it), and a term with no decision when
        /// <paramref name="node"/> is in <paramref name="undecided"/> (what the sources of such terms reach, across
        /// deliverables). Elsewhere a term with no decision stays as written, the read of its source's state. Empty when
        /// nothing is left.
        /// </summary>
        public List<JsonNode> PartFor(string node, IReadOnlySet<string> undecided)
        {
            var part = new List<JsonNode>(At30);
            foreach (var (source, term, decision) in Terms)
            {
                if (decision is null)
                {
                    if (!undecided.Contains(node))
                        part.Add(term);
                }
                else if (source != node)
                {
                    part.Add(decision);
                }
            }

            return part;
        }
    }

    /// <summary>The one of <paramref name="terms"/>, or their <c>and</c>, each as written (a term that is itself an <c>and</c> is kept whole).</summary>
    private static JsonNode AndOf(List<JsonNode> terms) =>
        terms.Count == 1 ? terms[0].DeepClone() : new JsonObject { ["and"] = new JsonArray([.. terms.Select(t => t.DeepClone())]) };

    /// <summary>
    /// The final review's ruling on #1549's ruling 3, and #1556 (ruling 4): <paramref name="rule"/> (deliverable
    /// <paramref name="id"/>'s <c>if</c> as written) taken apart: 30's own part, as its terms, and the terms the
    /// deliverables pass joined after it for its sources that may not run, each with its source and that source's decision
    /// (<see cref="Migrated.SourceRanTerms"/>). The joined terms are the last of the written <c>and</c>, in the order
    /// joined, or the whole rule: what comes before them is 30's condition as written (none when the deliverable had no
    /// condition). A rule whose end is not those terms is read whole, as 30's part, with no term.
    /// </summary>
    private static (IReadOnlyList<JsonNode> At30, IReadOnlyList<(string Source, JsonNode Term, JsonNode? Decision)> Terms) WithoutSourceRanTerms(
        Migrated m, string id, JsonObject rule)
    {
        if (!m.SourceRanTerms.TryGetValue(id, out var joined) || joined.Count == 0)
            return ([rule], []);
        var written = rule is { Count: 1 } && rule["and"] is JsonArray all ? all.ToList() : [rule];
        if (written.Count < joined.Count
            || !joined.Select(j => j.Term).SequenceEqual(written.Skip(written.Count - joined.Count), JsonNodeComparer))
        {
            return ([rule], []);
        }

        return ([.. written.Take(written.Count - joined.Count).Select(t => t!)], joined);
    }

    private static readonly IEqualityComparer<JsonNode?> JsonNodeComparer =
        EqualityComparer<JsonNode?>.Create(JsonNode.DeepEquals, node => node?.GetValueKind().GetHashCode() ?? 0);

    /// <summary>Whether <paramref name="one"/> and <paramref name="other"/> gate the same leaves, each by the same rule of the same deliverables.</summary>
    public static bool SameGates(IReadOnlyDictionary<string, DeliverableGate> one, IReadOnlyDictionary<string, DeliverableGate> other)
    {
        ArgumentNullException.ThrowIfNull(one);
        ArgumentNullException.ThrowIfNull(other);
        return one.Count == other.Count && one.All(gate =>
            other.TryGetValue(gate.Key, out var same)
            && JsonNode.DeepEquals(gate.Value.Rule, same.Rule)
            && gate.Value.Deliverables.SequenceEqual(same.Deliverables, StringComparer.Ordinal));
    }

    /// <summary>
    /// #1549 (ruling 14): whether 30 took <paramref name="node"/> for a classifier, as its engine did
    /// (<c>WorkflowNodeRoles.IsClassifierOf</c>): a node of kind <c>classifier</c>, or one whose format is of type
    /// <c>enum</c>, whatever its name. A package's own format is <c>custom</c>, which is an object, so only a catalogue
    /// format can be one.
    /// </summary>
    private static bool IsClassifier30(Migrated m, WorkflowNodeSpec node) =>
        WorkflowNodeKinds.IsClassifier(node)
        || (node.Format is { } format && m.Manifest30.Formats?.Any(f => f.Id == format) != true
            && m.Options.Formats30.TryGet(format, out var entry) && entry!.Spec.Type == WorkflowInputTypes.Enum);

    /// <summary>The leaves of node <paramref name="id"/>: itself when it is a leaf, else every leaf of its bodies, at any depth; never a check.</summary>
    private static IEnumerable<string> Leaves(Migrated m, NodeTree tree, string id, int depth)
    {
        if (depth > SourceBounds.JsonDepth || !tree.ById.TryGetValue(id, out var node) || IsCheck(m, node))
            return [];
        return WorkflowImpliedPaths.IsFlow(node)
            ? NodeTree.Children(node).SelectMany(c => Leaves(m, tree, c, depth + 1))
            : [id];
    }
}
