using System.Text.Json.Nodes;
using Consultologist.PackageFormat.V31.Migration;

namespace Consultologist.PackageFormat;

/// <summary>
/// #1507 (specVersion 31, area 10; part 10 § 1.1, D1): what the migration is given besides the package.
/// <paramref name="Registry"/> and <paramref name="Toolchain"/> are 31's (the published types the migrated package is
/// checked against, and the toolchain <c>lock.json</c> records); <paramref name="Formats30"/> is 30's catalogue (each
/// format's shape, a classifier's values), which the 30 package is read with. <paramref name="ResolveContract"/> is the
/// 24 → 25 rung's, for a package older than 25 (<see cref="WorkflowPackageMigrationChain"/>). <paramref name="Renames"/>
/// (D6, § 1.9) maps a reserved 30 id to its hand-chosen 31 id; an id with no entry takes its kind as a suffix.
/// <paramref name="WhenEmpty"/> (D7, § 1.10) maps a deliverable id to its <c>whenEmpty</c>; the default is
/// <c>"release"</c>. <paramref name="FolderFormats"/> (part 01 § 3, part 05 § 6.2) maps a snippet folder's id to the
/// package format its items' headers are values of; a folder with no entry takes <c>&lt;folder&gt;_item</c>.
/// <paramref name="WriteSnapshot"/> (part 10 § 4, D13; default <c>true</c>): whether
/// <see cref="WorkflowPackageMigration30To31.Migrate"/> ends by writing the snapshot test (publishing the migrated package
/// in memory and running it offline). With it <c>false</c> nothing is published or run, no A10-011, A10-060 or A10-061
/// is said, and <c>tests/index.json</c> is written with <c>"items": []</c>: for a caller that reads only the hand edits
/// and whether the migration succeeded (the operator's weekly summary). <paramref name="Limits"/> (#1508, Task 36 fix round 1;
/// default the engine's starting values, <see cref="WorkflowPackageMigration30To31.EngineLimits"/>): the limits the
/// migration counts its package against (A10-081) and its snapshot publishes at; the operator's bulk publish gives the
/// engine's configured ones, so a package within them is neither a hand edit nor refused. <paramref name="RunLimits"/>
/// (#1508, F9; default the spec's starting values): the limits the snapshot's offline run counts against; the bulk publish gives
/// the engine's configured ones.
/// </summary>
public sealed record Migration31Options(
    V31.TypeRegistry Registry,
    V31.Toolchain Toolchain,
    WorkflowFormatCatalog Formats30,
    Func<JsonNode, string?>? ResolveContract = null,
    IReadOnlyDictionary<string, string>? Renames = null,
    IReadOnlyDictionary<string, string>? WhenEmpty = null,
    IReadOnlyDictionary<string, string>? FolderFormats = null,
    bool WriteSnapshot = true,
    V31.PublishLimits? Limits = null,
    V31.Run.RunLimits? RunLimits = null)
{
    /// <summary>The members of <c>options.json</c> (R18), in the order it is written.</summary>
    private static readonly string[] Members = ["renames", "whenEmpty", "folderFormats"];

    /// <summary>The <c>whenEmpty</c> values a deliverable takes (part 06).</summary>
    internal static readonly string[] WhenEmptyValues = ["release", "hold", "fail"];

    /// <summary>
    /// #1508 (area 11, Task 29; R18, ruled on #1508 2026-11-25, comment 5 item 6): the options of a package's
    /// <c>options.json</c> (<see cref="MigrationOptionsFile"/>), beside its hand edits, with <paramref name="registry"/>,
    /// <paramref name="toolchain"/> and <paramref name="formats30"/> as given (no contract resolver; the snapshot written).
    /// <paramref name="json"/> is <c>{ "renames": {…}, "whenEmpty": {…}, "folderFormats": {…} }</c>, every member required
    /// and an object of text (<c>{}</c> for none), and no other member. Or <c>null</c> and the first thing it cannot read,
    /// in written order: a member that is no option (A10-070), then by member a missing one or one that is not an object of
    /// text (A10-071) or one with an empty id or choice (A10-082, as the flags refuse it), then a <c>whenEmpty</c> that is not
    /// <c>release</c>, <c>hold</c> or <c>fail</c> (A10-072). Never throws on the file's content.
    /// </summary>
    public static (Migration31Options? Options, string? Refusal) FromJson(
        JsonObject json, V31.TypeRegistry registry, V31.Toolchain toolchain, WorkflowFormatCatalog formats30)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(toolchain);
        ArgumentNullException.ThrowIfNull(formats30);

        if (json.Select(p => p.Key).FirstOrDefault(k => !Members.Contains(k, StringComparer.Ordinal)) is { } unknown)
            return (null, MigrationSentences.UnknownOption(unknown));

        var maps = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (var member in Members)
        {
            if (!json.TryGetPropertyValue(member, out var node) || node is not JsonObject map)
                return (null, MigrationSentences.OptionNotAMap(member));
            var read = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (key, value) in map)
            {
                if (value is not JsonValue text || !text.TryGetValue<string>(out var s))
                    return (null, MigrationSentences.OptionNotAMap(member));
                if (key.Length == 0 || s.Length == 0)
                    return (null, MigrationSentences.OptionEmpty(member));
                read[key] = s;
            }

            maps[member] = read;
        }

        if (maps["whenEmpty"].FirstOrDefault(p => !WhenEmptyValues.Contains(p.Value, StringComparer.Ordinal)) is { Key: { } deliverable })
            return (null, MigrationSentences.WhenEmptyNotAValue(deliverable));

        return (new Migration31Options(
            registry, toolchain, formats30,
            Renames: maps["renames"], WhenEmpty: maps["whenEmpty"], FolderFormats: maps["folderFormats"]), null);
    }

    /// <summary>
    /// #1508 (R18): the three choices as <c>options.json</c> has them, what <see cref="FromJson"/> reads:
    /// <c>renames</c>, <c>whenEmpty</c> and <c>folderFormats</c> in that order, each map's keys in ordinal order, <c>{}</c>
    /// for none (or <c>null</c>). The migration report records it (<c>options</c>).
    /// </summary>
    public JsonObject ToJson()
    {
        static JsonObject Map(IReadOnlyDictionary<string, string>? map)
        {
            var json = new JsonObject();
            foreach (var (key, value) in (map ?? new Dictionary<string, string>()).OrderBy(p => p.Key, StringComparer.Ordinal))
                json[key] = value;
            return json;
        }

        return new JsonObject
        {
            ["renames"] = Map(Renames),
            ["whenEmpty"] = Map(WhenEmpty),
            ["folderFormats"] = Map(FolderFormats),
        };
    }
}

/// <summary>
/// #1508 (area 11, Task 29; R18): the file that holds a package's migration choices, beside its hand edits
/// (<c>hand-edits/&lt;package&gt;/options.json</c> for the tests' fixtures, and the operator's bulk publish's own folder),
/// read with <see cref="Migration31Options.FromJson"/>. It is not a package file: an overlay of hand edits skips it.
/// </summary>
public static class MigrationOptionsFile
{
    /// <summary>The file's name.</summary>
    public const string FileName = "options.json";

    /// <summary>What <see cref="Parse"/> says of a file that is JSON but not an object.</summary>
    public const string NotAnObject = "options.json is not a JSON object.";

    /// <summary>A10-083 (#1508, Task 36): the defaults a package with no <c>options.json</c> is migrated with, said in the bulk publish's record.</summary>
    public const string Defaults = MigrationSentences.DefaultOptions;

    /// <summary>
    /// #1508 (Task 36, carried from Task 29's review): the text of an <c>options.json</c> as the script and the bulk publish
    /// read it: a leading byte-order mark dropped (as a package file's is, part 01 § 2.4), then strict JSON (no member written
    /// twice). The object, or <c>null</c> and why not: A10-019's sentence for text that is not strict JSON, or
    /// <see cref="NotAnObject"/>. <see cref="Migration31Options.FromJson"/> reads the object.
    /// </summary>
    public static (JsonObject? Json, string? Fault) Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var read = V31.StrictJson.Parse(Migrated.Normalise(text));
        if (read.Fault is { } fault)
            return (null, MigrationSentences.FileDoesNotRead(FileName, header: false, fault, read.Detail));
        return read.Value is JsonObject json ? (json, null) : (null, NotAnObject);
    }
}

/// <summary>
/// #1507 (part 10 § 1.1, D1): what the 30 → 31 migration produced, in the earlier rewriters' shape so that every caller
/// treats every rung alike: the 31 manifest, the 31 files (without <c>manifest.json</c>), every notice, and the
/// refusals that stopped it (a refusal writes nothing: the result holds the input's manifest and files).
/// <see cref="HandEdits"/> are the S10-002 notices, a subset of <see cref="Migration31Result.Notices"/>;
/// <see cref="Report"/> is what the migration report lists of the rest; <see cref="Keys"/> maps each 30 node id to its
/// 31 rooted key and each deliverable's 30 key <c>deliverable.&lt;id&gt;</c> to its 31 key.
/// </summary>
public sealed record Migration31Result(
    string ManifestJson,
    Dictionary<string, string> Files,
    IReadOnlyList<string> Notices,
    IReadOnlyList<string> Refusals)
{
    /// <summary>Whether the migration wrote a package: no refusal.</summary>
    public bool Succeeded => Refusals.Count == 0;

    /// <summary>The hand-edit notices (S10-002, § 1.4), in <see cref="Notices"/>' order.</summary>
    public IReadOnlyList<string> HandEdits { get; init; } = [];

    /// <summary>
    /// #1508 (Task 36 fix round 1): the file each of <see cref="HandEdits"/> names, in its order (one entry per notice):
    /// the operator's bulk publish counts a hand edit made only when its file is among the edits it is given.
    /// </summary>
    public IReadOnlyList<string> HandEditFiles { get; init; } = [];

    /// <summary>The notices that need no edit, by what the migration report lists them as (D9).</summary>
    public MigrationNotes Report { get; init; } = MigrationNotes.None;

    /// <summary>
    /// Each 30 node id to its 31 rooted key; each deliverable's 30 key <c>deliverable.&lt;id&gt;</c> to its 31 key (the
    /// root is kept in the deliverable's entry, so a node and a deliverable of one id, as <c>composer-sources</c>' <c>plan</c>,
    /// keep an entry each).
    /// </summary>
    public IReadOnlyDictionary<string, string> Keys { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// #1507 (Task 15; R5, part 05 § 8.6): the 31 files, in ordinal order, whose body is a 30 macro's body: a macro, a macro
    /// folder's item, and a macro written as a snippet (D4). 30 trimmed all trailing white space where it placed one; 31
    /// keeps its own rule, so the byte-equivalence comparison reads these to explain the difference.
    /// </summary>
    public IReadOnlyList<string> MacroBodies { get; init; } = [];

    /// <summary>
    /// #1508 (R14; area 11 Task 32 fix round 1): each macro the migration renamed (§ 1.9), its 31 id to its 30 id, and
    /// each macro folder's item it renamed, keyed <c>&lt;30 folder id&gt;/&lt;31 item id&gt;</c>, to its 30 item id: 30's
    /// model wrote a macro's marker with its 30 id, which the byte-equivalence comparison reads.
    /// </summary>
    public IReadOnlyDictionary<string, string> MacroIds30 { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// #1510 (#1509 comment 7207709261, item 1; F-D1): each <c>rendered</c> node the migration wrote as a loop's <c>ret</c> to
    /// strip each item as 30 did, its rooted key to the rooted key of the loop's old <c>ret</c>, whose text it strips. These
    /// nodes have no 30 id; the byte-equivalence comparison reads them to credit their texts (<c>loop-item-strip-node</c>).
    /// </summary>
    public IReadOnlyDictionary<string, string> StripNodes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// #1510 (#1509 comment 7209167166, item 4; G-D8, G-D9): each Markdown body in which the migration ended a line with
    /// <c>\</c> (an explicit hard break) where 30's pipeline broke a single line ending, its file to how many it wrote. The
    /// byte-equivalence comparison credits those <c>\</c> only in a package that holds one (<c>explicit-hard-break</c>).
    /// </summary>
    public IReadOnlyDictionary<string, int> HardBreaks { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>
    /// #1543 (ruling 2, D7, D8): each Markdown body in which the migration separated a <c>markdown_block</c> read from the
    /// text beside it by a blank line (text on the read's line, or a line of text next to the read's own), its file to how
    /// many reads it separated. The byte-equivalence comparison credits those blank lines only in a package that holds one
    /// (<c>block-read-own-line</c>).
    /// </summary>
    public IReadOnlyDictionary<string, int> MovedReads { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>
    /// #1543 (ruling 2, D8): the reads of <see cref="MovedReads"/>, each file to the tags separated there as its body writes
    /// them (one per tag, in order): the comparison takes the places it credits from these tags' positions in the file, so
    /// a line ending elsewhere in a moved file is never credited to <c>block-read-own-line</c>.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> SeparatedReads { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
}

/// <summary>
/// #1507 (part 10 § 3.2, D1, D9): the notices that need no edit, as the migration report lists them: the renames
/// (A10-006, A10-065, S10-006), the macro choices now inputs with a <c>_macro</c> suffix and each macro choice that
/// <c>MacroChoices</c> cannot set at a 31 start (A10-067), the <c>!x</c> converted to
/// <c>blank(x)</c> (A10-008) and each <c>trim(x) == ""</c> whose <c>blank(x)</c> answers otherwise for a null <c>x</c>
/// (A10-050), the suggested text formats (A10-021), and the <c>reproducible</c> claims that differed (A10-010).
/// </summary>
public sealed record MigrationNotes(
    IReadOnlyList<string> Renames,
    IReadOnlyList<string> MacroInputs,
    IReadOnlyList<string> BlankConversions,
    IReadOnlyList<string> Suggestions,
    IReadOnlyList<string> Reproducible)
{
    /// <summary>No notes.</summary>
    public static MigrationNotes None { get; } = new([], [], [], [], []);
}

/// <summary>
/// #1507 (specVersion 31, area 10; part 10 § 1): the migration of a workflow package from specVersion 30 to 31, beside
/// the 24 → 25, 25 → 26 and 27 → 28 rewriters. It reads specVersion 30; an older package is first raised through the
/// existing chain in the same run (<see cref="WorkflowPackageMigrationChain.To30"/>). Its gates (§ 1.4, D2): a manifest
/// that does not read (A10-016), a version below 5 (A10-012) and a package already at 31 or past it (A10-015) are
/// refused, as is a rung's own refusal or validation error (A10-017) and a rung's failure on the package (A10-018);
/// a refusal writes nothing. It never throws on package content and is
/// deterministic.
/// </summary>
public static class WorkflowPackageMigration30To31
{
    /// <summary>The version the migration writes.</summary>
    public const int Target = 31;

    /// <summary>
    /// <paramref name="manifestJson"/> and <paramref name="files"/> (without <c>manifest.json</c>) migrated to 31 with
    /// <paramref name="options"/>. The 30 package (raised by the chain when older) is read and checked at 30
    /// (<see cref="Migrated.Read"/>: a file that is not strict JSON, A10-019; a package 30 refuses, A10-017; a reader that
    /// fails on it, A10-020), its reserved and long ids renamed (<see cref="V31.Migration.Migrate.Renames"/>, § 1.9: a hand
    /// choice that cannot be made, A10-033), then rewritten pass by pass on one working set (<see cref="Migrated"/>): the layout, the
    /// manifest and the formats (<see cref="V31.Migration.Migrate.Layout"/>), the inputs
    /// (<see cref="V31.Migration.Migrate.Inputs"/>), the nodes, the flows and their conditions
    /// (<see cref="V31.Migration.Migrate.Nodes"/>), the template bodies (<see cref="V31.Migration.Migrate.Templates"/>), the
    /// macros and their choices (<see cref="V31.Migration.Migrate.Macros"/>), the checks
    /// (<see cref="V31.Migration.Migrate.Checks"/>), the deliverables (<see cref="V31.Migration.Migrate.Deliverables"/>) and,
    /// last, every header's derived flags (<see cref="V31.Migration.Migrate.Derived"/>, D15). The files are serialised once,
    /// at the end. #1549 (ruling 3): when the deliverables as written gate a leaf the passes did not gate
    /// (<see cref="V31.Migration.Migrate.GatesAsWritten"/>), the passes run again on those gates, on a working set read
    /// anew, and the last run is the result.
    /// </summary>
    public static Migration31Result Migrate(string manifestJson, IReadOnlyDictionary<string, string> files, Migration31Options options) =>
        Migrate(manifestJson, files, options, V31.SourceBounds.FileBytes);

    /// <summary>
    /// <see cref="Migrate(string, IReadOnlyDictionary{string, string}, Migration31Options)"/> with the snapshot held to
    /// <paramref name="snapshotFileBytes"/> in place of <see cref="V31.SourceBounds.FileBytes"/> (the tests' seam for A10-060).
    /// </summary>
    internal static Migration31Result Migrate(
        string manifestJson, IReadOnlyDictionary<string, string> files, Migration31Options options, int snapshotFileBytes)
    {
        ArgumentNullException.ThrowIfNull(manifestJson);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(options);

        // Part 01 § 2.4: line endings and a byte-order mark are normalised first, as import does, so the gates and every
        // rung read the text a checkout's settings cannot change.
        var json = Migrated.Normalise(manifestJson);
        var normalised = files.ToDictionary(f => f.Key, f => Migrated.Normalise(f.Value), StringComparer.Ordinal);

        if (!WorkflowPackageMigrationChain.TryReadVersion(json, out _, out var from))
        {
            return Refused(manifestJson, files, [MigrationSentences.ManifestDoesNotRead]);
        }

        if (from >= Target)
        {
            return Refused(manifestJson, files, [MigrationSentences.AlreadyAt(from)]);
        }

        var at30 = WorkflowPackageMigrationChain.To30(json, normalised, options.ResolveContract, options.Formats30);
        if (!at30.Succeeded)
        {
            return Refused(manifestJson, files, at30.Refusals);
        }

        var (read, refusals) = Migrated.Read(at30.ManifestJson, at30.Files, options);
        if (read is null)
        {
            return Refused(manifestJson, files, refusals);
        }

        // Final review A7: the passes are wrapped as Migrated.Read is (the same filter). They are the engine's and the
        // checker's readers, called on content they may not have been written for; the migration never throws on package
        // content, so a fault in one is A10-020 and nothing is written.
        Migration31Result result;
        try
        {
            result = Passes();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return Refused(manifestJson, files, [MigrationSentences.PackageDoesNotRead]);
        }

        if (!result.Succeeded)
            return result;

        // #1549 (ruling 3, D16): a leaf only deliverables with a condition need is gated by their migrated conditions,
        // which the deliverables pass writes after the passes that read the gates (the nodes, the templates, the macros and
        // the checks). So the passes run on the gates they are given (none at first), the gates are then read from the
        // deliverables as written, and while those differ from the ones given, every pass runs again on them, on a working
        // set read anew: only the last run's files, notices and hand edits are the result, each said once, in pass order.
        // A package no deliverable of which gates a leaf is migrated by the first run alone.
        Migration31Result Passes()
        {
            var gates = V31.Migration.Migrate.NoDeliverableGates;
            var working = read;
            for (var run = 1; ; run++)
            {
                // § 1.9: the reserved and long ids are renamed on the 30 package before any 31 file is written.
                var (migrated, renameRefusals) = V31.Migration.Migrate.Renames.Apply(working);
                if (migrated is null)
                {
                    return Refused(manifestJson, files, renameRefusals);
                }

                migrated.Gates = gates;

                // A10-026: a lone \r became a line end (part 01 § 2.4 refuses one), so the file's bytes changed there.
                if (Migrated.HasLoneCarriageReturn(manifestJson))
                {
                    migrated.Notice(MigrationSentences.LoneCarriageReturn("manifest.json"));
                }

                foreach (var file in files.Keys.Where(k => Migrated.HasLoneCarriageReturn(files[k])).Order(StringComparer.Ordinal))
                {
                    migrated.Notice(MigrationSentences.LoneCarriageReturn(file));
                }

                V31.Migration.Migrate.Layout(migrated);
                V31.Migration.Migrate.Inputs(migrated);
                V31.Migration.Migrate.Nodes(migrated);
                V31.Migration.Migrate.Templates(migrated);
                V31.Migration.Migrate.Macros(migrated);
                V31.Migration.Migrate.Checks(migrated);
                V31.Migration.Migrate.Deliverables(migrated);
                V31.Migration.Migrate.StripLoopItems(migrated);
                V31.Migration.Migrate.LineEndings(migrated);
                V31.Migration.Migrate.Derived(migrated);

                var written = V31.Migration.Migrate.GatesAsWritten(migrated);
                if (V31.Migration.Migrate.SameGates(written, gates))
                {
                    PastTheInstanceLimit(migrated);
                    return migrated.Result(at30.Notices);
                }

                // Why the runs settle: a deliverable's condition reads only nodes that always run (what it reads is never
                // gated), and its term on a source is judged by 30's always-valued, so the written conditions, and the gates
                // they give, are the same in every run: the second run is given the gates it writes. Past the bound the
                // package is one the passes were not written for: the fault is A10-020, as any fault in a pass, and
                // nothing is written.
                if (run == GateRuns)
                    throw new InvalidOperationException("The deliverables' gates did not settle.");
                gates = written;
                working = Migrated.Read(at30.ManifestJson, at30.Files, options).Migrated
                    ?? throw new InvalidOperationException("The 30 package did not read a second time.");
            }
        }

        // Part 10 § 4, D13: a package with no hand edit gets its snapshot test; one with hand edits gets A10-011, and
        // Snapshot writes it once the edits are made. A snapshot that cannot be written is a notice, never a hand edit.
        if (!options.WriteSnapshot)
            return result;
        if (result.HandEdits.Count > 0)
            return result with { Notices = [.. result.Notices, MigrationSentences.NoSnapshotHandEditsRemain] };
        var (snapshot, why, _) = WithSnapshot(result.ManifestJson, result.Files, options, snapshotFileBytes);
        return snapshot is not null ? result with { Files = snapshot } : result with { Notices = [.. result.Notices, why!] };
    }

    /// <summary>
    /// #1549 (ruling 3, D16): how many times the passes may run before the gates they are given are the gates their
    /// deliverables give. Two runs settle every package (a deliverable's condition reads nothing a gate changes); the
    /// bound keeps a package the passes were not written for from running without end.
    /// </summary>
    private const int GateRuns = 4;

    /// <summary>
    /// #1508 (ruled by the owner, B2 of 2026-11-26 and its clarification; R11): publish refuses a package whose worst case
    /// opens more instances than one job may (A11-001, <see cref="V31.PublishNotes.Refusals"/>), so the migration says it
    /// first: the migrated package, as written, is checked and counted against the engine's default limits
    /// (<see cref="V31.Run.RunLimits"/>), and when it passes them, a hand edit on the outermost loop's <c>max</c> on the
    /// heaviest path (A10-081) carries A11-001's count and limit. No <c>max</c> is written: the owner ruled that none is
    /// guessed (#1508). A package whose check stops before its nodes are resolved (an earlier hand edit's construct) is not
    /// counted; its publish counts it once the edits are made.
    /// </summary>
    private static void PastTheInstanceLimit(Migrated m)
    {
        var upload = m.Files().ToDictionary(f => f.Key, f => System.Text.Encoding.UTF8.GetBytes(f.Value), StringComparer.Ordinal);
        upload["manifest.json"] = System.Text.Encoding.UTF8.GetBytes(Migrated.Json(m.Manifest));
        var check = V31.SourceCheck.Run(upload, m.Options.Registry);
        if (check.Parse.Package is not { } package || check.Resolution is not { } resolution)
            return;
        if (V31.PublishNotes.PastInstances(package, resolution, m.Options.Limits ?? EngineLimits) is { } past)
            m.HandEdit(past.Path, "max", MigrationSentences.PastTheInstanceLimit(past.Count, past.Through, past.Limit));
    }

    /// <summary>
    /// #1508 (R11): the engine's default limits (<see cref="V31.Run.RunLimits"/>' starting values) as publish measures a
    /// package against them: the agent calls at once, the items a loop, the agent calls a job and the instances a job.
    /// The migration counts its package against them, and its snapshot publishes at them.
    /// </summary>
    internal static V31.PublishLimits EngineLimits { get; } = Limits(new V31.Run.RunLimits());

    private static V31.PublishLimits Limits(V31.Run.RunLimits run) =>
        new(run.MaxAgentCalls, run.LoopItems, run.JobAgentCalls, run.JobInstances);

    /// <summary>
    /// #1507 (part 10 § 4; part 07 § 8; D13): the 31 source <paramref name="manifestJson"/> and <paramref name="files"/>
    /// (without <c>manifest.json</c>) with its snapshot test: published in memory with <paramref name="options"/>'
    /// <see cref="Migration31Options.Registry"/> and <see cref="Migration31Options.Toolchain"/>
    /// (<see cref="V31.CompiledPackage.Publish"/>; #1508, R11: at <see cref="EngineLimits"/>, so a package past the instances
    /// limit is refused with A11-001), run offline on <see cref="V31.Harness.SnapshotTest.Fictional"/>'s request
    /// (<see cref="V31.Harness.OfflineRun"/>), and written (<see cref="V31.Harness.SnapshotTest.Write"/>): the same files with
    /// <c>tests/migration_snapshot.json</c> (written anew when the source has one) and <c>tests/index.json</c> listing
    /// <c>migration_snapshot</c>. It is what the operator runs once a package's hand edits are made. A source that does
    /// not publish is refused with the checker's sentences; a run that does not complete (A10-061) and a snapshot past
    /// <see cref="V31.SourceBounds"/> (A10-060) are refused with their sentence. A refusal writes nothing.
    /// </summary>
    public static Migration31Result Snapshot(string manifestJson, IReadOnlyDictionary<string, string> files, Migration31Options options) =>
        Snapshot(manifestJson, files, options, V31.SourceBounds.FileBytes);

    /// <summary><see cref="Snapshot(string, IReadOnlyDictionary{string, string}, Migration31Options)"/> held to <paramref name="snapshotFileBytes"/>.</summary>
    internal static Migration31Result Snapshot(
        string manifestJson, IReadOnlyDictionary<string, string> files, Migration31Options options, int snapshotFileBytes)
    {
        ArgumentNullException.ThrowIfNull(manifestJson);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(options);

        // A source that does not publish is refused with the checker's own sentences; anything else with its A10 sentence.
        var (snapshot, why, unpublished) = WithSnapshot(manifestJson, files, options, snapshotFileBytes);
        return snapshot is not null ? new Migration31Result(manifestJson, snapshot, [], [])
            : Refused(manifestJson, files, unpublished ?? [why!]);
    }

    /// <summary>
    /// The upload published for a snapshot: the source without <c>tests/migration_snapshot.json</c>, its
    /// <c>tests/index.json</c> no longer listing it (a snapshot is written anew), every other test as given.
    /// </summary>
    private static Dictionary<string, byte[]> Upload(string manifestJson, IReadOnlyDictionary<string, string> files)
    {
        var upload = files
            .Where(f => f.Key != V31.Harness.SnapshotTest.File)
            .ToDictionary(f => f.Key, f => System.Text.Encoding.UTF8.GetBytes(f.Value), StringComparer.Ordinal);
        if (files.TryGetValue(TestsIndexFile, out var index) && WithoutSnapshot(index) is { } without)
            upload[TestsIndexFile] = System.Text.Encoding.UTF8.GetBytes(without);
        upload["manifest.json"] = System.Text.Encoding.UTF8.GetBytes(manifestJson);
        return upload;
    }

    /// <summary>
    /// <paramref name="text"/> (a <c>tests/index.json</c>) without <c>migration_snapshot</c> in its <c>items</c>, other
    /// members and items as they are; <c>null</c> when it does not list it or does not read (it is then published as given).
    /// </summary>
    private static string? WithoutSnapshot(string text)
    {
        if (V31.StrictJson.Parse(text) is not { Fault: null, Value: JsonObject index } || index["items"] is not JsonArray items)
            return null;
        var listed = items.Where(IsSnapshotId).ToList();
        if (listed.Count == 0)
            return null;
        foreach (var item in listed)
            items.Remove(item);
        return Migrated.Json(index);
    }

    private static bool IsSnapshotId(JsonNode? item) =>
        item is JsonValue v && v.TryGetValue<string>(out var id) && id == V31.Harness.SnapshotTest.Id;

    /// <summary>
    /// The files with the snapshot test, or <c>null</c> and the one notice that says why not (part 10 § 4, D13): A10-061
    /// when the source does not publish (its checker's sentences in it), its plan does not build, its run on
    /// <see cref="V31.Harness.SnapshotTest.Fictional"/>'s request is refused at the start, fails or times out, or anything
    /// on the way faults (the migration never throws on package content); A10-060 when the file would pass
    /// <see cref="V31.SourceBounds"/>. <c>Unpublished</c> holds the checker's sentences when the source does not publish.
    /// Never throws.
    /// </summary>
    internal static (Dictionary<string, string>? Files, string? Why, IReadOnlyList<string>? Unpublished) WithSnapshot(
        string manifestJson, IReadOnlyDictionary<string, string> files, Migration31Options options, int snapshotFileBytes)
    {
        try
        {
            var upload = Upload(manifestJson, files);
            // #1508 (R11): published as the engine publishes it, at its default limits, so a package past the instances one
            // job may open (A11-001) gets no snapshot.
            var (publishRefusals, compiled) = V31.CompiledPackage.Publish(upload, options.Registry, options.Toolchain, options.Limits ?? EngineLimits);
            if (compiled is null)
            {
                var sentences = publishRefusals.Select(r => r.Sentence).ToList();
                return (null, MigrationSentences.SnapshotNotRun(MigrationSentences.DoesNotPublish(sentences)), sentences);
            }

            var (plan, _) = V31.Run.RunPlan.Build(compiled.Resolve, compiled.ResolveHash, compiled.LockHash, null);
            if (plan is null)
                return (null, MigrationSentences.SnapshotNotRun(MigrationSentences.CannotRun), null);

            var request = V31.Harness.SnapshotTest.Fictional(plan);
            if (options.RunLimits is { } runLimits)
                request = request with { Limits = runLimits };
            // The offline host answers every call at once, so the run ends without waiting on a clock.
            var run = V31.Harness.OfflineRun.RunAsync(plan, request).GetAwaiter().GetResult();
            var (written, why) = Written(files, upload, plan, request, run, snapshotFileBytes);
            return (written, why, null);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            // The migration never throws on package content: a snapshot the engine cannot make is a notice.
            return (null, MigrationSentences.SnapshotNotRun(MigrationSentences.CannotRun), null);
        }
    }

    /// <summary>The files with the snapshot of <paramref name="run"/>, or why not: A10-061 for a run that did not complete, A10-060 past a bound.</summary>
    internal static (Dictionary<string, string>? Files, string? Why) Written(
        IReadOnlyDictionary<string, string> files, IReadOnlyDictionary<string, byte[]> upload, V31.Run.RunPlan plan,
        V31.Harness.OfflineRequest request, V31.Harness.OfflineResult run, int snapshotFileBytes)
    {
        var how = run.State switch
        {
            null => MigrationSentences.RefusedAtStart,
            V31.Run.RunState.Failed => MigrationSentences.FailsItsRun,
            V31.Run.RunState.TimedOut => MigrationSentences.TimesOut,
            _ => null,
        };
        if (how is not null)
            return (null, MigrationSentences.SnapshotNotRun(how));

        var text = Migrated.Json(V31.Harness.SnapshotTest.Write(plan, request, run));
        var size = System.Text.Encoding.UTF8.GetByteCount(text);
        var indexText = Migrated.Json(TestsIndex(files.GetValueOrDefault(TestsIndexFile)));
        var total = upload.Where(f => f.Key != TestsIndexFile).Sum(f => (long)f.Value.Length)
            + size + System.Text.Encoding.UTF8.GetByteCount(indexText);
        var count = upload.Count + (upload.ContainsKey(TestsIndexFile) ? 1 : 2);
        var bound = size > snapshotFileBytes ? "fileBytes"
            : total > V31.SourceBounds.TotalBytes ? "totalBytes"
            : count > V31.SourceBounds.Files ? "files"
            : null;
        if (bound is not null)
            return (null, MigrationSentences.SnapshotPastBound(bound));

        var written = new Dictionary<string, string>(files, StringComparer.Ordinal)
        {
            [V31.Harness.SnapshotTest.File] = text,
            [TestsIndexFile] = indexText,
        };
        return (written, null);
    }

    private const string TestsIndexFile = "tests/index.json";

    /// <summary><paramref name="text"/> (the source's <c>tests/index.json</c>, or none) listing <c>migration_snapshot</c> once, its other members kept.</summary>
    private static JsonObject TestsIndex(string? text)
    {
        var index = text is null ? null : V31.StrictJson.Parse(text) is { Fault: null, Value: JsonObject read } ? read : null;
        index ??= new JsonObject { ["description"] = null, ["items"] = new JsonArray() };
        if (index["items"] is not JsonArray items)
            index["items"] = items = new JsonArray();
        if (!items.Any(IsSnapshotId))
            items.Add(V31.Harness.SnapshotTest.Id);
        return index;
    }

    private static Migration31Result Refused(string manifestJson, IReadOnlyDictionary<string, string> files, IReadOnlyList<string> refusals) =>
        new(manifestJson, new Dictionary<string, string>(files, StringComparer.Ordinal), [], refusals);
}
