using System.Globalization;
using System.Text.Json.Nodes;

namespace Consultologist.PackageFormat;

/// <summary>
/// #1570 (ruling 5, D13): what <c>scripts/restore-pins-v31.cs</c> was given: the operator's folder (the bulk publish's), the
/// engine's URL (its base; the script calls only <c>&lt;engine&gt;/api/Operator/RestorePin</c>) and whether to write (without
/// <c>--write</c>, a preview).
/// </summary>
public sealed record RestorePinsArguments(string Folder, Uri Engine, bool Write);

/// <summary>
/// #1570 (ruling 5, the operator's side; D13, D15): the operator's restore of the pins the bulk publish moved, here so it is
/// tested; the script reads its arguments and the token, and calls <see cref="RunAsync"/>. It reads the pins saved before
/// the first publish (<see cref="BulkPublishScript.SavedPinsFile"/>) and the bulk publish's record
/// (<see cref="BulkPublishScript.RecordFile"/>) from the operator's folder; either missing, not reading, or written for
/// another engine (or the saved pins holding two entries for a package) is <see cref="Fault"/>, nothing sent. Then, for each
/// package of the record (its latest row), in its order: a row that is not <c>published</c> is
/// <see cref="NotPublishedPrefix"/> and its outcome's kind alone (<c>not migrated</c>, <c>would publish</c>,
/// <see cref="PinChangedKind"/>, <c>unknown</c>, the last of which may have been published; #1575, D10: a row that is
/// exactly <c>not migrated: The package is already at specVersion 31.</c> is <see cref="AlreadyAt31Kind"/>, a pin at 31 the
/// restore can't account for); a <c>published</c> row with no <c>newVersion</c> is
/// <see cref="NoVersionRecorded"/>; a package with no saved entry, or one it cannot read (its <c>pin</c> neither text nor
/// null, its <c>resolved</c> not text), is <see cref="NothingSaved"/>; one saved with no pin is <see cref="NoPinWasSet"/>;
/// one whose saved <c>resolved</c> is not the row's <c>oldVersion</c> (the version the engine migrated from), or whose row
/// has no <c>oldVersion</c>, is <see cref="SavedVersionDiffers"/>, both versions kept in its row (<c>savedVersion</c>,
/// <c>migratedFrom</c>): restoring to the version migrated instead is the owner's decision; none of these is sent. Any other is sent (<c>POST Operator/RestorePin</c>, one account a call) to move the pin from the
/// row's <c>newVersion</c> (the 31 version the bulk publish gave it) to the saved <c>resolved</c> version, the exact version
/// the pin named before, whatever form the saved pin had (<c>latest</c>, a name alone). The engine decides and answers
/// <see cref="Restored"/>, <see cref="WouldRestore"/>, <see cref="Changed"/> or <see cref="NotRestoredPrefix"/> with its
/// reason; an answer that is not one of those (a fault, a
/// timeout, a lost answer) is <c>unknown: &lt;fault&gt;</c>, without the answer's text, and stops the run: the next run asks
/// again, and the engine checks the pin before it writes. A <c>--write</c> run writes <see cref="RecordFile"/> after every
/// row (each row its owner, name, old pin, new pin, outcome and time; #1575, D9: the new pin <c>name@to</c> in a
/// <see cref="Restored"/> row alone, null in every other; <c>foundPin</c>, before the time, in a <see cref="Changed"/> row
/// always, null when the pin is gone, in a <see cref="PinChangedKind"/> row always, the bulk row's <c>pin</c>, and in any
/// other row that is not <see cref="Restored"/> whose answer carried a pin as text) through a temporary file moved over it, carrying
/// forward the latest earlier row of each package it did not answer whose outcome is <c>restored</c> or <c>unknown</c>; a
/// preview prints its rows and writes no record, so the last write run's results stay. It never writes the saved pins. An
/// exception is said by its type alone. Exits <see cref="Clean"/> when every pin is restored (or, in a preview, would be;
/// a package not migrated or a dry run's, whose pin the bulk publish never moved, does not count, nor a pin changed one
/// whose account has no pin, or whose pin names another package or another exact version),
/// <see cref="NotRestoredExit"/> when any is not (<see cref="AlreadyAt31Kind"/> among them, and a pin changed one whose pin runs, or may run, the 31
/// version: <c>name@latest</c>, <c>name@newVersion</c>, any other pin of the package that is not an exact version (the
/// name alone among them), or a bulk row with no <c>pin</c> member or one that is not text; its line says the pin),
/// <see cref="Fault"/> on a usage error, a file it cannot read or write, or an <c>unknown</c> row. It talks only to the
/// engine it is given, by the bulk publish's rule (<see cref="BulkPublishScript.ReadEngine"/>).
/// </summary>
public static class RestorePinsScript
{
    /// <summary>Exit 0: every pin restored, or, in a preview, would be.</summary>
    public const int Clean = 0;

    /// <summary>Exit 1: a pin is not restored (changed since, refused, no pin was set, nothing saved for it, no 31 version recorded, the saved version not the one migrated, its package unknown or already at specVersion 31 in the bulk record, or pin changed there with a pin that may run the 31 version).</summary>
    public const int NotRestoredExit = 1;

    /// <summary>Exit 2: a usage error, a file missing, not reading or of another engine, a record that cannot be written, or an <c>unknown</c> row.</summary>
    public const int Fault = 2;

    /// <summary>The restore's record, written in the operator's folder.</summary>
    public const string RecordFile = "restore-pins-record.json";

    /// <summary>The engine's route, below its base.</summary>
    public const string Route = "api/Operator/RestorePin";

    /// <summary>The variable that holds the operator account's bearer token, the bulk publish's.</summary>
    public const string TokenVariable = BulkPublishScript.TokenVariable;

    /// <summary>The usage line.</summary>
    public const string Usage = "usage: dotnet run -v q --file scripts/restore-pins-v31.cs -- <operator folder> --engine <url> [--write]";

    /// <summary>The route's outcome of a pin written to the saved version, or found there already (<c>RestorePin.Restored</c>).</summary>
    public const string Restored = "restored";

    /// <summary>The route's outcome of a preview whose write would be made (<c>RestorePin.WouldRestore</c>).</summary>
    public const string WouldRestore = "would restore";

    /// <summary>The route's outcome of a pin that no longer names the 31 version, left alone (<c>RestorePin.Changed</c>).</summary>
    public const string Changed = "changed";

    /// <summary>The route's outcome of a restore it refused begins so; its reason follows (<c>RestorePin.NotRestoredPrefix</c>).</summary>
    public const string NotRestoredPrefix = "not restored: ";

    /// <summary>The outcome of a published package with no saved entry, or one that does not read: not sent.</summary>
    public const string NothingSaved = "nothing saved";

    /// <summary>The outcome of a published package whose owner had no pin when it was saved: not sent.</summary>
    public const string NoPinWasSet = "no pin was set";

    /// <summary>
    /// The outcome of a package whose latest bulk row is not <c>published</c> begins so; the bulk outcome's kind follows
    /// (<c>not migrated</c>, <c>would publish</c>, <c>unknown</c>): not sent.
    /// </summary>
    public const string NotPublishedPrefix = "not published: ";

    /// <summary>
    /// #1575 (ruling 3, D10): after <see cref="NotPublishedPrefix"/>, the kind of a package whose latest bulk row is
    /// <c>not migrated: </c> and the sentence that it is already at specVersion 31: a pin at 31 the restore can't account
    /// for. Not sent, and the run exits <see cref="NotRestoredExit"/> at least.
    /// </summary>
    public const string AlreadyAt31Kind = "already at specVersion 31";

    /// <summary>
    /// #1575 (ruling 3, D8): after <see cref="NotPublishedPrefix"/>, the kind of a package whose latest bulk row is the
    /// rerun's <c>pin changed</c> (<c>MigratePackage.PinChanged</c>): the rerun left the pin as it found it. Not sent; its row
    /// has <c>foundPin</c>, the bulk row's <c>pin</c>. It leaves the exit as it is only when that pin does not run the 31
    /// version (null, another package's, or another exact version of the package); any other makes the exit
    /// <see cref="NotRestoredExit"/> at least, since the restore moves only a pin that is exactly the 31 version.
    /// </summary>
    public const string PinChangedKind = "pin changed";

    /// <summary>The outcome of a <c>published</c> row with no 31 version (a row marked published by hand without its <c>newVersion</c>): not sent.</summary>
    public const string NoVersionRecorded = "no 31 version recorded";

    /// <summary>
    /// The outcome of a <c>published</c> row whose saved version is not the version the engine migrated from (the row's
    /// <c>oldVersion</c>), or whose row has none: not sent, both versions kept in the row.
    /// </summary>
    public const string SavedVersionDiffers = "saved version differs from the version migrated";

    private const string NotMigratedKind = "not migrated";

    private const string WouldPublishKind = "would publish";

    private const string UnknownKind = "unknown";

    /// <summary>#1575 (D10): the bulk row of a package the engine listed at 31 already: <c>not migrated: </c> and A10-015's sentence for 31.</summary>
    private static readonly string AlreadyAt31Outcome = NotMigratedKind + ": " + V31.Migration.MigrationSentences.AlreadyAt(31);

    /// <summary>The outcome of a row the engine did not answer for (it may have been written): <c>unknown: &lt;fault&gt;</c>.</summary>
    private const string UnknownPrefix = "unknown: ";

    private const string RecordShape = "a restore record ({ engine, rows }, each row an object)";

    /// <summary>The arguments of <paramref name="args"/>, or null and why not.</summary>
    public static (RestorePinsArguments? Arguments, string? Usage) Parse(IReadOnlyList<string> args)
    {
        ArgumentNullException.ThrowIfNull(args);
        string? folder = null;
        Uri? engine = null;
        var write = false;
        for (var i = 0; i < args.Count; i++)
        {
            switch (args[i])
            {
                case "--write":
                    write = true;
                    break;
                case "--engine":
                    if (engine != null)
                        return (null, "--engine is given twice.");
                    var (url, refusal) = BulkPublishScript.ReadEngine(i + 1 < args.Count ? args[++i] : null);
                    if (url is null)
                        return (null, refusal);
                    engine = url;
                    break;
                default:
                    if (args[i].StartsWith("--", StringComparison.Ordinal))
                        return (null, $"{args[i]} is not an option of the restore.");
                    if (folder != null)
                        return (null, $"'{args[i]}' is a second operator folder.");
                    folder = args[i];
                    break;
            }
        }

        if (folder == null)
            return (null, "The operator folder is not given.");
        if (engine == null)
            return (null, "--engine is not given.");
        return (new RestorePinsArguments(folder, engine, write), null);
    }

    /// <summary>
    /// Runs the restore of <paramref name="arguments"/> through <paramref name="http"/> (each request with
    /// <paramref name="token"/> as its bearer token when given), the time of each row from <paramref name="clock"/>, one line
    /// per package and the summary to <paramref name="output"/>, faults to <paramref name="error"/>; the exit code.
    /// </summary>
    public static async Task<int> RunAsync(
        RestorePinsArguments arguments, HttpClient http, string? token, TimeProvider clock, TextWriter output, TextWriter error,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        var root = Path.GetFullPath(arguments.Folder);
        if (!Directory.Exists(root))
        {
            error.WriteLine($"error: no folder {root}");
            return Fault;
        }

        var engine = arguments.Engine.AbsoluteUri;

        // the pins saved before the first publish, read only: this tool never writes them
        var savedPath = Path.Combine(root, BulkPublishScript.SavedPinsFile);
        if (!File.Exists(savedPath))
        {
            error.WriteLine($"error: no {savedPath}: the bulk publish's --publish run saves the pins before its first publish. Nothing is sent.");
            return Fault;
        }

        var (entries, _, savedFault) = BulkPublishScript.ReadSavedPins(savedPath, engine);
        if (entries is null)
        {
            error.WriteLine($"error: {savedFault}. Nothing is sent.");
            return Fault;
        }

        // the bulk publish's record: its published rows, each with the 31 version the pin was moved to
        var bulkPath = Path.Combine(root, BulkPublishScript.RecordFile);
        if (!File.Exists(bulkPath))
        {
            error.WriteLine($"error: no {bulkPath}: the bulk publish's record names the packages it published. Nothing is sent.");
            return Fault;
        }

        if (ReadFor(bulkPath, engine, error, null) is not { } bulkRows)
            return Fault;

        // the restore's own record, whose restored and unknown rows a rerun carries forward
        var recordPath = Path.Combine(root, RecordFile);
        if (ReadFor(recordPath, engine, error, RecordShape) is not { } earlier)
            return Fault;

        // every package of the record, its latest row: a published one with the 31 version it was given; any other is
        // reported by its kind alone (the bulk row's own text stays in the bulk record)
        var asks = new List<(string Owner, string Name, string? From, string? MigratedFrom, string? NotSent)>();
        // #1575 (the final review): the pin a pin changed bulk row found, and whether it runs, or may run, the 31 version
        var pinChanged = new Dictionary<(string Owner, string Name), (string? Pin, string Said, bool Runs31)>();
        foreach (var row in BulkPublishScript.Latest(bulkRows))
        {
            if (Text(row?["owner"]) is not { } owner || Text(row?["name"]) is not { } name
                || !BulkPublishScript.IsSegments(owner, nested: false) || !BulkPublishScript.IsSegments(name, nested: true))
            {
                error.WriteLine($"error: {bulkPath} has a row without a usable owner and name. Nothing is sent.");
                return Fault;
            }

            var bulkOutcome = Text(row?["outcome"]);
            if (bulkOutcome == AlreadyAt31Outcome)
                asks.Add((owner, name, null, null, NotPublishedPrefix + AlreadyAt31Kind));
            else if (bulkOutcome != "published")
            {
                asks.Add((owner, name, null, null, NotPublishedPrefix + KindOf(bulkOutcome)));
                if (bulkOutcome == PinChangedKind)
                    pinChanged[(owner, name)] = PinFound(row!.AsObject(), name);
            }
            else if (Text(row?["newVersion"]) is { } from && from.Length > 0)
                asks.Add((owner, name, from, Text(row?["oldVersion"]) is { Length: > 0 } old ? old : null, null));
            else
                asks.Add((owner, name, null, null, NoVersionRecorded));
        }

        var saved = entries.ToDictionary(e => (Text(e["owner"])!, Text(e["name"])!));
        var route = new Uri(new Uri(engine.TrimEnd('/') + "/"), Route);
        var rows = new JsonArray();
        var carried = new List<JsonNode?>();
        var exit = Clean;
        string? Persist()
        {
            var answered = rows.Select(r => (Text(r?["owner"]), Text(r?["name"]))).ToHashSet();
            carried = BulkPublishScript.Latest(earlier.Where(r => IsCarried(Text(r?["outcome"])) && !answered.Contains((Text(r?["owner"]), Text(r?["name"])))));
            try
            {
                BulkPublishScript.Write(recordPath, new JsonObject
                {
                    ["engine"] = engine,
                    ["rows"] = new JsonArray([.. carried.Select(r => r!.DeepClone()), .. rows.Select(r => r!.DeepClone())]),
                });
                return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return $"{recordPath} could not be written ({ex.GetType().Name})";
            }
        }

        foreach (var (owner, name, from, migratedFrom, notSent) in asks)
        {
            string? to = null;
            string? found = null;
            string? savedVersion = null;
            string outcome;
            var stop = false;
            if (notSent is not null)
            {
                outcome = notSent;
            }
            else if (!saved.TryGetValue((owner, name), out var entry) || !entry.TryGetPropertyValue("pin", out var pin)
                || (pin is not null && Text(pin) is null) || Text(entry["resolved"]) is not { } resolved)
            {
                outcome = NothingSaved;
            }
            else if (pin is null)
            {
                outcome = NoPinWasSet;
            }
            else if (resolved != migratedFrom)
            {
                // the engine migrated from another version (one published after the pins were saved): writing the saved
                // one would run an older workflow than before the migration, so both are kept for the owner's decision
                outcome = SavedVersionDiffers;
                savedVersion = resolved;
            }
            else
            {
                to = resolved;
                var body = new JsonObject { ["owner"] = owner, ["name"] = name, ["from"] = from, ["to"] = to, ["write"] = arguments.Write };
                var (answer, fault, rowFault) = await BulkPublishScript.SendAsync(http, HttpMethod.Post, route, body, token, ct, exceptionText: false);
                if (Text(answer?["outcome"]) is { } said && (said is Restored or WouldRestore or Changed || said.StartsWith(NotRestoredPrefix, StringComparison.Ordinal)))
                {
                    outcome = said;
                    // #1575 (D9): the pin the engine found (the owner's, or anyone's, set since), a package reference, for
                    // whoever follows up
                    found = Text(answer!["pin"]);
                }
                else
                {
                    error.WriteLine($"error: POST {route} for {owner} {name}: {fault ?? "its answer has no outcome"}");
                    outcome = UnknownPrefix + (rowFault ?? "its answer has no outcome");
                    exit = Fault;
                    stop = true;
                }
            }

            // #1575 (D9): the record's new pin is the pin written, so only a restored row has one; a row that did not write
            // keeps the pin found, when the engine answered one (a changed row always, null when the pin is gone)
            var result = new JsonObject
            {
                ["owner"] = owner,
                ["name"] = name,
                ["oldPin"] = from is null ? null : $"{name}@{from}",
                ["newPin"] = outcome == Restored ? $"{name}@{to}" : null,
                ["outcome"] = outcome,
            };
            (string? Pin, string Said, bool Runs31)? changedRow = pinChanged.TryGetValue((owner, name), out var changedPin) ? changedPin : null;
            if (changedRow is { } bulkPin)
                found = bulkPin.Pin;
            if (outcome == Changed || changedRow is not null || (outcome != Restored && found is not null))
                result["foundPin"] = found;
            if (outcome == SavedVersionDiffers)
            {
                result["savedVersion"] = savedVersion;
                result["migratedFrom"] = migratedFrom;
            }
            result["time"] = BulkPublishScript.Time(clock);
            rows.Add(result);
            var pinLine = changedRow is { } shown
                ? $" ({shown.Said}{(shown.Runs31 ? ", which may run the 31 version: tell the owner" : "")})"
                : "";
            if (!stop)
                output.WriteLine($"{owner} {name}{(from is null ? "" : $"@{from}")}{(to is null ? "" : $" -> {name}@{to}")}: {outcome}{pinLine}");
            // a package whose pin never moved (not migrated, a dry run's, a pin changed one whose pin does not run the 31
            // version) leaves the exit as it is
            var left = changedRow is { } held ? !held.Runs31 : LeftAtItsPin(outcome);
            if (outcome is not (Restored or WouldRestore) && !left && exit == Clean)
                exit = NotRestoredExit;

            if (arguments.Write && Persist() is { } writeFault)
            {
                error.WriteLine($"error: {writeFault}");
                return Fault;
            }

            if (stop)
                break;
        }

        if (arguments.Write && rows.Count == 0 && Persist() is { } emptyFault)
        {
            error.WriteLine($"error: {emptyFault}");
            return Fault;
        }

        // an unknown row carried from an earlier run: its package was not asked again, so its pin is not known
        foreach (var row in carried.Where(r => Text(r?["outcome"])!.StartsWith(UnknownPrefix, StringComparison.Ordinal)))
        {
            error.WriteLine($"error: {Text(row?["owner"])} {Text(row?["name"])} is unknown in the record: the engine did not answer for it. Run the restore again.");
            exit = Fault;
        }

        var outcomes = rows.Select(r => Text(r?["outcome"]) ?? "").ToList();
        var unknownNow = outcomes.Count(o => o.StartsWith(UnknownPrefix, StringComparison.Ordinal));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{outcomes.Count(o => o == Restored)} restored, {outcomes.Count(o => o == WouldRestore)} would restore, "
            + $"{outcomes.Count(o => o == Changed)} changed, {outcomes.Count(o => o.StartsWith(NotRestoredPrefix, StringComparison.Ordinal))} not restored, "
            + $"{outcomes.Count(o => o == NothingSaved)} nothing saved, {outcomes.Count(o => o == NoPinWasSet)} no pin was set"
            + $"{Counted(outcomes, NoVersionRecorded, NoVersionRecorded)}"
            + $"{Counted(outcomes, SavedVersionDiffers, SavedVersionDiffers)}"
            + $"{Counted(outcomes, NotPublishedPrefix + NotMigratedKind, "not published (not migrated)")}"
            + $"{Counted(outcomes, NotPublishedPrefix + WouldPublishKind, "not published (would publish)")}"
            + $"{Counted(outcomes, NotPublishedPrefix + UnknownKind, "not published (unknown)")}"
            + $"{Counted(outcomes, NotPublishedPrefix + AlreadyAt31Kind, $"not published ({AlreadyAt31Kind})")}"
            + $"{Counted(outcomes, NotPublishedPrefix + PinChangedKind, $"not published ({PinChangedKind})")}"
            + $"{(unknownNow > 0 ? $", {unknownNow} unknown" : "")}"
            + $"{(arguments.Write ? $"; written {RecordFile}." : " (preview; pass --write to restore); no record written.")}"));
        return exit;
    }

    /// <summary>", <n> <paramref name="label"/>" when <paramref name="outcomes"/> has any <paramref name="outcome"/>, else nothing.</summary>
    private static string Counted(List<string> outcomes, string outcome, string label) =>
        outcomes.Count(o => o == outcome) is var n and > 0 ? string.Create(CultureInfo.InvariantCulture, $", {n} {label}") : "";

    /// <summary>
    /// The kind of a bulk row's outcome that is not <c>published</c>, never its text: <c>not migrated</c> and
    /// <c>would publish</c> (a dry run's), whose pin never moved; <c>unknown</c> for an <c>unknown: …</c> row, which may have
    /// been published, and for any other.
    /// </summary>
    private static string KindOf(string? outcome) =>
        outcome is null ? UnknownKind
        : outcome.StartsWith(NotMigratedKind + ": ", StringComparison.Ordinal) ? NotMigratedKind
        : outcome == WouldPublishKind ? WouldPublishKind
        : outcome == PinChangedKind ? PinChangedKind
        : UnknownKind;

    /// <summary>
    /// Whether <paramref name="outcome"/> is of a package whose pin the bulk publish never moved: nothing to restore. A
    /// <c>pin changed</c> row is decided by its pin (<see cref="PinFound"/>).
    /// </summary>
    private static bool LeftAtItsPin(string outcome) =>
        outcome is NotPublishedPrefix + NotMigratedKind or NotPublishedPrefix + WouldPublishKind;

    /// <summary>
    /// #1575 (the final review): the pin a <c>pin changed</c> bulk <paramref name="row"/> of <paramref name="name"/>
    /// found (its <c>pin</c>: text, or null when it is null, missing or not text), how the line says it, and whether it
    /// runs, or may run, the 31 version (the row's <c>newVersion</c>), which the restore does not move. The pin is
    /// classed trimmed, as the engine reads it. It does not when the pin is null (the account has none), names another
    /// package, or is <paramref name="name"/>@ an exact version (<see cref="CalVerVersion"/>) other than
    /// <c>newVersion</c>. Any other does: <c>name@latest</c> follows the latest pointer, which the bulk publish moved
    /// to the 31 version; <c>name@newVersion</c> is the 31 version; any other pin of the package that is not an exact
    /// version (the name alone among them) and a <c>pin</c> member missing or not text are counted too, since the tool
    /// cannot tell what such a pin runs.
    /// </summary>
    private static (string? Pin, string Said, bool Runs31) PinFound(JsonObject row, string name)
    {
        if (!row.TryGetPropertyValue("pin", out var node) || (node is not null && Text(node) is null))
            return (null, "pin not recorded", true);
        if (Text(node) is not { } pin)
            return (null, "no pin found", false);

        // classed as the engine reads it (WorkflowPackageRef.TryParse trims); recorded as found
        var read = pin.Trim();
        var at = read.IndexOf('@', StringComparison.Ordinal);
        var pinned = at < 0 ? read : read[..at];
        var runs31 = pinned == name
            && !(at >= 0 && CalVerVersion.TryParse(read[(at + 1)..], out var exact)
                && !(CalVerVersion.TryParse(Text(row["newVersion"]), out var version31) && exact == version31));
        return (pin, $"pin found: {pin}", runs31);
    }

    /// <summary>
    /// The rows of the record at <paramref name="path"/> (none when there is no file), or null, the reason said on
    /// <paramref name="error"/>: it does not read as <paramref name="shape"/> (null: the bulk publish's record), or it was
    /// written for another engine.
    /// </summary>
    private static IReadOnlyList<JsonNode?>? ReadFor(string path, string engine, TextWriter error, string? shape)
    {
        var (rows, written, fault) = shape is null
            ? BulkPublishScript.ReadRecord(path, exceptionText: false)
            : BulkPublishScript.ReadRecord(path, shape, exceptionText: false);
        if (rows is null)
        {
            error.WriteLine($"error: {fault}. Nothing is sent.");
            return null;
        }

        if (written is not null && !BulkPublishScript.SameEngine(written, engine))
        {
            error.WriteLine($"error: {path} was written for the engine {written}, not {engine}; use one operator folder for each engine. Nothing is sent.");
            return null;
        }

        return rows;
    }

    /// <summary>Whether a row of <paramref name="outcome"/> is carried forward until its package is asked again: <c>restored</c>, or <c>unknown: …</c>.</summary>
    private static bool IsCarried(string? outcome) =>
        outcome is not null && (outcome == Restored || outcome.StartsWith(UnknownPrefix, StringComparison.Ordinal));

    private static string? Text(JsonNode? node) => BulkPublishScript.Text(node);
}
