using System.Text.Json.Nodes;

namespace Consultologist.PackageFormat.V31.Migration;

/// <summary>
/// #1549 (ruling 3, D16): one leaf's gate: <paramref name="Rule"/>, the migrated conditions of the deliverables that need
/// it (one, or joined by <c>or</c>; canonical JSON Logic), which the nodes pass writes as its <c>if</c>, and
/// <paramref name="Deliverables"/>, those deliverables in 30's order (A10-087).
/// </summary>
internal sealed record DeliverableGate(JsonNode Rule, IReadOnlyList<string> Deliverables);

/// <summary>
/// #1508 (ruled by the owner, 2026-11-26, item 1; F-D1 to F-D5; part 10 § 1.2) and #1549 (rulings 3 and 14, D16): the nodes only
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
    /// The gates the package as written gives, by leaf (F-D2; #1549, ruling 3): read after every pass, from each
    /// deliverable's <c>if</c> in <see cref="Migrated.Sources"/>, area 14's terms on its sources included (A10-079), so a
    /// pass that writes a deliverable's condition is covered with no wiring of its own. K, what 30 ran whatever the
    /// deliverables, is the closure over 30's edges (and each flow's edge to its children) of every classifier as 30 took one
    /// (<see cref="IsClassifier30"/>, ruling 14), every node a deliverable's written condition reads (a source flow whose
    /// <c>state</c> a term reads among them, so no leaf is gated by the state of the flow it is in), every top-level
    /// <c>if</c>/<c>case</c> flow's decision reads, and the roots of every deliverable with no condition or one not yet
    /// written (30's text, a hand edit). A top-level node outside K, not a check, that a deliverable with a written condition
    /// reaches, is gated by those deliverables' conditions in 30's order (one, or joined by <c>or</c>), for each leaf of it
    /// (F-D1) that is not a check and not in K: a leaf in K inside it runs as 30 ran it, and a <c>while</c> in it (ruling 14,
    /// where F-D3 left it ungated) runs its passes with its leaves skipped, as 30 ran none of them.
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

        var gating = new List<(string Id, JsonNode Rule, HashSet<string> Reach)>();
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

            foreach (var path in JsonLogicShape.Paths(rule))
            {
                var segments = path.Split('.');
                if (segments.Length > 1 && segments[0] is "node" or "check")
                    always.Add(segments[1]);
            }

            gating.Add((deliverable.Id, rule, WorkflowNodeClosure.Reachable(roots, edges)));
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

            var ids = by.Select(g => g.Id).ToList();
            foreach (var leaf in Leaves(m, tree, id, 0).Where(l => !ran.Contains(l)))
            {
                gates[leaf] = new DeliverableGate(
                    by.Count == 1
                        ? by[0].Rule.DeepClone()
                        : new JsonObject { ["or"] = new JsonArray([.. by.Select(g => g.Rule.DeepClone())]) },
                    ids);
            }
        }

        return gates;
    }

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
