using System.Text.Json;
using System.Text.Json.Nodes;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Consultologist.PackageFormat.V31.Harness;
using Consultologist.PackageFormat.V31.Migration;
using Consultologist.PackageFormat.V31.Publish;
using Consultologist.PackageFormat.V31.Templates;
using Microsoft.Extensions.Logging;

namespace Consultologist.Api.V31;

/// <summary>
/// #1508 (area 11, Task 36; R21): what <c>POST Operator/MigratePackage</c> is asked: the account (<paramref name="Owner"/>,
/// its app user id), its active package (<paramref name="Name"/>), the package's <c>options.json</c> (<paramref name="Options"/>,
/// null for none: the defaults), the operator's hand edits (<paramref name="HandEdits"/>, path to text, null deleting the
/// file as a <c>.deleted</c> file does; <c>manifest.json</c> the manifest) and whether to publish (<paramref name="Publish"/>;
/// false is a dry run).
/// </summary>
public sealed record MigratePackageRequest(
    string Owner, string Name, JsonObject? Options, IReadOnlyDictionary<string, string?> HandEdits, bool Publish)
{
    private const string ManifestFile = "manifest.json";

    /// <summary>
    /// The request in <paramref name="body"/>: strict JSON (no member written twice), an object whose <c>owner</c> and
    /// <c>name</c> are text, <c>options</c> an object or null (or absent), <c>handEdits</c> an object of text or null (or
    /// absent: none) that does not delete <c>manifest.json</c>, and <c>publish</c> a boolean (or absent: false). Or null and
    /// why not, a sentence naming the member, never quoting a value.
    /// </summary>
    public static (MigratePackageRequest? Request, string? Error) Read(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (StrictJson.Parse(body) is not { Fault: null, Value: JsonObject json })
            return (null, "The body must be a JSON object, no member written twice.");

        if (json.Select(p => p.Key).FirstOrDefault(k => k is not ("owner" or "name" or "options" or "handEdits" or "publish")) is { } unknown)
            return (null, $"The body has the member '{unknown}'; its members are owner, name, options, handEdits and publish.");
        if (Text(json["owner"]) is not { Length: > 0 } owner)
            return (null, "owner must be the account's app user id, as text.");
        if (Text(json["name"]) is not { Length: > 0 } name)
            return (null, "name must be the account's package, as text.");

        JsonObject? options = null;
        if (json["options"] is JsonObject given)
            options = given;
        else if (json["options"] is not null)
            return (null, "options must be the package's options.json, an object, or null.");

        var edits = new Dictionary<string, string?>(StringComparer.Ordinal);
        if (json["handEdits"] is JsonObject handEdits)
        {
            foreach (var (path, value) in handEdits)
            {
                if (path.Length == 0)
                    return (null, "handEdits names an empty path.");
                if (value is null)
                {
                    if (path == ManifestFile)
                        return (null, "handEdits cannot delete manifest.json.");
                    edits[path] = null;
                }
                else if (Text(value) is { } text)
                {
                    edits[path] = text;
                }
                else
                {
                    return (null, $"handEdits must give '{path}' as text, or null to delete it.");
                }
            }
        }
        else if (json["handEdits"] is not null)
        {
            return (null, "handEdits must be an object of paths to text (null deletes a file), or null.");
        }

        var publish = false;
        if (json["publish"] is JsonValue flag && flag.GetValueKind() is JsonValueKind.True or JsonValueKind.False)
            publish = flag.GetValue<bool>();
        else if (json["publish"] is not null)
            return (null, "publish must be true or false.");

        return (new MigratePackageRequest(owner, name, options, edits, publish), null);
    }

    private static string? Text(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : null;
}

/// <summary>
/// #1508 (Task 36): one row of <c>GET Operator/MigratePackage</c>: an account, its active account package below 31, its version
/// and <c>specVersion</c> (null when its manifest does not read). #1570 (ruling 5, D12): with the account's pin as stored
/// (<paramref name="Pin"/>, the raw setting, null when it has none) and the package's latest version (<paramref name="Latest"/>).
/// </summary>
public sealed record AccountPackageBelow31(string Owner, string Name, string Version, int? SpecVersion, string? Pin, string Latest);

/// <summary>
/// #1508 (specVersion 31, area 11, Task 36; part 10 § 1.5; R11, R18, R21; ruled on #1508, comments 5 to 8): the operator's
/// migrate-and-publish of one account package, which <c>scripts/bulk-publish-v31.cs</c> drives over every account.
/// <see cref="ListAsync"/> names every account's active account package below 31 (<see cref="ActivePackages"/>, as the
/// weekly summary reads them). <see cref="RunAsync"/> migrates the package the account's pin names, as stored, with the
/// package's <c>options.json</c> (or the defaults, A10-083, §§ 1.9, 1.10), lays the operator's hand edits over it and, when
/// edits were given, writes its snapshot test anew (<see cref="WorkflowPackageMigration30To31.Snapshot"/>, at the engine's
/// configured limits, so a package past them is refused there); then publishes it through <see cref="V31PackagePublisher"/>
/// as the account's next version (D5: with its migration report, so the stamp has <c>migratedFrom</c>, the report's
/// <c>publishedBy</c> is <c>operator-migration</c> and the pin moves as any publish moves it), or with <c>publish: false</c>
/// runs that publish in memory. A package it cannot publish (a pin that does not name it, A11-016; a stored package that
/// cannot be read, A11-007; options it cannot read, A10-070 to A10-072 and A10-082; a migration refusal, A10-015 for a package
/// at 31 already among them; a hand edit left, S10-002, which is every hand edit whose file is not among the edits given,
/// edited or deleted; a publish refusal, A11-001 among them) is
/// <c>not migrated: &lt;first sentence&gt;</c> and nothing is written: its 30 version and its pin are as they were
/// (comment 8). #1543 (ruling 2's owners' notice, D9; the final review, finding 3): first, before the pin and the package
/// are read, the account's profile is read as a 31 start reads it (the chosen signature block, the closing), and each that
/// has a single line ending 31 would join (<see cref="MarkdownLineEndings.Find"/>) is told with its count of lines
/// (A11-018, A11-019) as <c>accountNotices</c>, whatever the package's outcome (A11-016 and A11-007 included), a dry run's
/// too; the member is last, and absent when there is none. It reaches only the owners the bulk publish visits: those
/// with an active account package below 31 (<see cref="ListAsync"/>); an account pinned to a public package is not visited. The answer carries ids, versions, sentences, counts, the publish report and the
/// choices only: no input, model or profile text. A failure reading the pin, the stored package, the type registry or the
/// migration itself is answered (A11-007, logged by its type); a failure of the account settings (reading the profile), of
/// the account store or of the registry's storage while publishing is not
/// caught here, and reaches the route as a 500: before the stamp nothing is published (an unstamped folder does not
/// exist for any reader); after it the version is stamped, and the pointer or the pin may not have moved. #1549 (ruling
/// 13, D13): so before migrating, the package's latest version is read (<see cref="V31PackagePublisher.FindMigrationAsync"/>,
/// its storage faults not caught either); when its stamp says this migration published it from the pinned version (the
/// pin move faulted), the package is not migrated or published again: the pin moves to that version and the answer is
/// <c>published</c> with it. When the pointer's write itself faulted, the pointer names no such version, and the rerun
/// publishes the package again as a new version. #1575 (ruling 3, D7): that pin moves only while it is still exactly the
/// version migrated from, with the table's conditional write; otherwise it is left alone and the answer is
/// <see cref="PinChanged"/>, with the 31 version and, last, the pin found (<c>pin</c>, which no other answer has).
/// </summary>
public sealed class MigratePackage(
    IAccountStore accounts,
    IAccountSettingsStore settings,
    IWorkflowPackagePinResolver pins,
    IWorkflowPackageSources sources,
    IWorkflowPackageVersions versions,
    V31PackagePublisher publisher,
    PublishedTypeRegistry registry,
    EngineToolchain toolchain,
    WorkflowFormatCatalog formats,
    OutputContractCatalog contracts,
    EngineLimitSettings limits,
    ILogger<MigratePackage> logger)
{
    /// <summary>
    /// #1549 (the final review): how the reads the migration moved are counted again over the operator's hand edits
    /// (<see cref="HandEditedReads.Recount"/>); the tests' seam for a fault in it.
    /// </summary>
    internal Func<Migration31Result, Migration31Result, IEnumerable<string>, TypeRegistry, Migration31Result> Recount { get; init; } = HandEditedReads.Recount;

    /// <summary>The outcome of a package published at 31.</summary>
    public const string Published = "published";

    /// <summary>The outcome of a dry run whose publish would succeed.</summary>
    public const string WouldPublish = "would publish";

    /// <summary>The outcome of a package left at 30 begins so; its reason, the first sentence, follows.</summary>
    public const string NotMigrated = "not migrated: ";

    /// <summary>
    /// #1575 (ruling 3, D7): the outcome of a rerun over a package already published from its pinned version whose pin is
    /// no longer exactly that version (the owner changed it, or it is written <c>latest</c> or as a name alone): the pin is
    /// left alone, and the answer says the 31 version and, last, the pin found.
    /// </summary>
    public const string PinChanged = "pin changed";

    private const string ManifestFile = "manifest.json";

    /// <summary>
    /// Every account's active account package below 31, by owner then name, and how many pins or packages could not be read.
    /// #1570 (D12): each row with the owner's pin as stored and the package's latest version; a package whose latest
    /// version, or an owner whose pin, cannot be read has no row and is counted as not read.
    /// </summary>
    public async Task<(IReadOnlyList<AccountPackageBelow31> Packages, int NotRead)> ListAsync(CancellationToken ct)
    {
        var listed = await accounts.ListAsync(ct);
        var (read, notRead) = await ActivePackages.ReadAsync(pins, sources, listed.Select(a => a.AppUserId), logger, ct);
        var rows = new List<AccountPackageBelow31>();
        foreach (var package in read.Where(p => ActivePackages.IsBelow31(p.Source)))
        {
            var (name, version) = Split(package.Source.Ref);
            if (!WorkflowPackageNaming.IsAccountPackage(name))
                continue;

            string latest;
            try
            {
                latest = await versions.ResolveVersionAsync(new WorkflowPackageRef(name, WorkflowPackageRef.LatestVersion), ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("Bulk publish: could not read a package's latest version. ExceptionType={ExceptionType}", ex.GetType().FullName);
                notRead++;
                continue;
            }

            foreach (var owner in package.Owners)
            {
                try
                {
                    var pin = await settings.GetAsync(owner, WorkflowPackagePinResolver.PackagePinSettingKey, ct);
                    rows.Add(new AccountPackageBelow31(owner, name, version, package.Source.SpecVersion, pin?.Value, latest));
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning("Bulk publish: could not read an account's pin. ExceptionType={ExceptionType}", ex.GetType().FullName);
                    notRead++;
                }
            }
        }

        return (rows.OrderBy(r => r.Owner, StringComparer.Ordinal).ThenBy(r => r.Name, StringComparer.Ordinal).ToList(), notRead);
    }

    /// <summary>The answer to <paramref name="request"/>, as <c>POST Operator/MigratePackage</c> gives it.</summary>
    public async Task<JsonObject> RunAsync(MigratePackageRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        var answer = new Answer(request.Owner, request.Name);

        // the account's own notices: about the owner, not the package, so read first and said whatever the package's
        // outcome (a pin that names another package and a package that cannot be read included)
        answer.AccountNotices = await AccountNoticesAsync(request.Owner, ct);

        // the package the account's pin names, as stored; #1575 (the final review): the pin is read with its ETag first, so
        // the publish moves it only while it is still as read here (PublishMigratedAsync)
        WorkflowPackageSource source;
        VersionedAccountSetting? pinRead;
        try
        {
            pinRead = await settings.GetVersionedAsync(request.Owner, WorkflowPackagePinResolver.PackagePinSettingKey, ct);
            var pin = await pins.ResolvePinAsync(request.Owner, ct);
            if (!WorkflowPackageNaming.IsAccountPackage(request.Name) || pin.Name != request.Name || pinRead is null)
                return answer.NotMigrated(PackagePublishSentences.NotTheActivePackage(request.Name));
            source = await sources.ReadSourceAsync(pin, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError("Bulk publish: could not read an account's active package. Package={Package}, ExceptionType={ExceptionType}", request.Name, ex.GetType().FullName);
            return answer.NotMigrated(PackagePublishSentences.EngineFailed().Sentence);
        }

        answer.OldVersion = Split(source.Ref).Version;
        var kind = await accounts.GetAccountKindAsync(request.Owner, ct);
        if (string.IsNullOrWhiteSpace(kind))
            kind = null;

        // #1549 (D13): a rerun after a publish whose pin move faulted: the version that publish stamped is not published
        // again; #1575 (D7): the pin moves to it only while it is still exactly the version migrated from (a dry run moves
        // nothing; a pin already at it is left as it is), and the answer is that publish's, as the version stores it, or
        // pin changed with the pin found
        if (await publisher.FindMigrationAsync(kind, request.Name, answer.OldVersion, ct) is { } already)
            return await AlreadyPublishedAsync(request, answer, already, ct);

        // the choices: the package's options.json, or the defaults (said)
        TypeRegistry types;
        Toolchain current;
        try
        {
            types = registry.Registry;
            current = toolchain.Current();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError("Bulk publish: could not read the type registry. ExceptionType={ExceptionType}", ex.GetType().FullName);
            return answer.NotMigrated(PackagePublishSentences.EngineFailed().Sentence);
        }

        var formats30 = source.Formats ?? formats;
        Migration31Options options;
        if (request.Options is { } given)
        {
            var (read, refusal) = Migration31Options.FromJson(given, types, current, formats30);
            if (read is null)
                return answer.NotMigrated(refusal!);
            options = read;
        }
        else
        {
            options = new Migration31Options(types, current, formats30);
            answer.Defaults = MigrationOptionsFile.Defaults;
        }

        // the engine's configured limits: the migration counts its package (A10-081) and the snapshot publishes at them
        options = options with
        {
            ResolveContract = schema => contracts.TryResolveContract(schema, out var id) ? id : null,
            Limits = limits.PublishLimits,
            RunLimits = limits.Limits,
        };
        answer.Options = options.ToJson();

        // the migration, the operator's edits laid over it, and the snapshot written anew when edits were made
        Migration31Result migrated;
        try
        {
            migrated = WorkflowPackageMigration30To31.Migrate(source.ManifestJson, source.Files, options);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not OutOfMemoryException)
        {
            logger.LogError("Bulk publish: the migration failed on a package. Package={Package}, ExceptionType={ExceptionType}", request.Name, ex.GetType().FullName);
            return answer.NotMigrated(PackagePublishSentences.EngineFailed().Sentence);
        }

        var handEdits = migrated.HandEdits.ToHashSet(StringComparer.Ordinal);
        answer.Notices = [.. migrated.Notices.Where(n => !handEdits.Contains(n))];
        if (!migrated.Succeeded)
            return answer.NotMigrated(migrated.Refusals[0]);

        // #1549 (D14): wherever a migration result exists, the files where a read moved to its own paragraph
        answer.MovedReads = MovedFiles(migrated);

        // a hand edit is made only when the file it names is among the edits (edited, or deleted); any other is left
        var left = migrated.HandEdits
            .Where((_, i) => i >= migrated.HandEditFiles.Count || !request.HandEdits.ContainsKey(migrated.HandEditFiles[i]))
            .ToList();
        if (left.Count > 0)
        {
            answer.HandEditsLeft = left;
            return answer.NotMigrated(left[0]);
        }

        var edited = migrated;
        if (request.HandEdits.Count > 0)
        {
            // #1549 (the final review): the count runs publish's parser and type rules over the operator's edits, so a
            // fault in it is answered as a fault in the migration is, never thrown to the host (a 500, the row unknown).
            try
            {
                edited = Recount(migrated, Overlay(migrated, request.HandEdits), request.HandEdits.Keys, types);
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not OutOfMemoryException)
            {
                logger.LogError("Bulk publish: counting the moved reads over the hand edits failed on a package. Package={Package}, ExceptionType={ExceptionType}", request.Name, ex.GetType().FullName);
                return answer.NotMigrated(PackagePublishSentences.EngineFailed().Sentence);
            }

            answer.MovedReads = MovedFiles(edited);
            var snapshot = WorkflowPackageMigration30To31.Snapshot(edited.ManifestJson, edited.Files, options);
            if (!snapshot.Succeeded)
                return answer.NotMigrated(snapshot.Refusals[0]);
            edited = edited with
            {
                Files = snapshot.Files,
                Notices = [.. edited.Notices.Where(n => n != MigrationSentences.NoSnapshotHandEditsRemain)],
            };
        }

        var report = MigrationReport.Of(answer.OldVersion, edited, options.ToJson(), [], MigrationReport.WorstCaseNote(edited, types, limits.Limits));
        answer.Notices = [.. report.Notices];

        // the publish, as the account's next version, or its dry run
        using var migration = JsonDocument.Parse(report.ToJson());
        var files = new Dictionary<string, string>(edited.Files, StringComparer.Ordinal) { [ManifestFile] = edited.ManifestJson };
        var publishRequest = new WorkflowPackagePublishRequest(
            Source: null, Manifest: null, Files: files, Target: request.Name, NewPackageSlug: null, FromUpload: false,
            MigrationReport: migration.RootElement.Clone());

        if (!request.Publish)
        {
            var (version, checkedReport) = await publisher.CheckAsync(kind, publishRequest, request.Name, ct);
            answer.Report = JsonNode.Parse(checkedReport.ToCanonical());
            if (!checkedReport.Published)
                return answer.NotMigrated(FirstOf(checkedReport));
            answer.NewVersion = version;
            return answer.As(WouldPublish);
        }

        var (published, publishReport, pinMoved, pinFound) =
            await publisher.PublishMigratedAsync(request.Owner, kind, publishRequest, request.Name, pinRead, ct);
        answer.Report = JsonNode.Parse(publishReport.ToCanonical());
        if (published is null)
            return answer.NotMigrated(FirstOf(publishReport));

        answer.NewVersion = published.Version;
        if (!pinMoved)
        {
            // #1575 (the final review): published, the pin changed while it was; it is left alone, as a rerun leaves it
            logger.LogInformation(
                "Bulk publish: an account package was migrated and published; its pin changed since it was read and was left alone. Package={Package}, From={From}, To={To}",
                request.Name, answer.OldVersion, published.Version);
            answer.Pin = pinFound;
            return answer.As(PinChanged);
        }

        logger.LogInformation(
            "Bulk publish: an account package was migrated and published. Package={Package}, From={From}, To={To}",
            request.Name, answer.OldVersion, published.Version);
        return answer.As(Published);
    }

    /// <summary>
    /// #1549 (D13): the answer for a package <paramref name="already"/> published from its pinned version: <c>published</c>
    /// (or, in a dry run, <c>would publish</c>) with that version, the pin moved to it unless a dry run, nothing else
    /// written; <c>notices</c> and <c>options</c> its stored migration report's, <c>report</c> its stored publish report,
    /// <c>defaults</c> said when the request gives no options, as a publish answers them. The package is not migrated again.
    /// #1575 (ruling 3, D7): the pin moves only while it is still exactly the version migrated from
    /// (<see cref="V31PackagePublisher.MovePinIfUnchangedAsync"/>); a pin found already at that version is left as it is
    /// and the answer is <c>published</c> (or <c>would publish</c>); otherwise nothing is written and the answer is
    /// <see cref="PinChanged"/>, with the pin found.
    /// </summary>
    private async Task<JsonObject> AlreadyPublishedAsync(MigratePackageRequest request, Answer answer, PublishedMigration already, CancellationToken ct)
    {
        answer.NewVersion = already.Version;
        answer.Notices = already.MigrationReport?["notices"] is JsonArray notices ? [.. notices.Select(Text).OfType<string>()] : [];
        answer.Options = already.MigrationReport?["options"] as JsonObject;
        // #1549 (D14): no migration result here; the stored notices hold A10-093 for each file the migration moved a read in
        answer.MovedReads = [.. answer.Notices.Select(HandEditedReads.FileOfNotice).OfType<string>().Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
        answer.Report = already.PublishReport;
        if (request.Options is null)
            answer.Defaults = MigrationOptionsFile.Defaults;

        // #1575 (D7): only while the pin is still exactly the version migrated from (or already that version, when nothing
        // is written); a dry run reads it and writes nothing
        var (moved, pin) = await publisher.MovePinIfUnchangedAsync(
            request.Owner, request.Name, answer.OldVersion!, already.Version, request.Publish, ct);
        if (!moved)
        {
            logger.LogInformation("Bulk publish: a package was published from its pinned version already, and its pin changed since; it was left alone.");
            answer.Pin = pin;
            return answer.As(PinChanged);
        }

        if (!request.Publish)
            return answer.As(WouldPublish);

        logger.LogInformation(
            "Bulk publish: an account package was published from its pinned version already; the pin is at it. Package={Package}, From={From}, To={To}",
            request.Name, answer.OldVersion, already.Version);
        return answer.As(Published);
    }

    /// <summary>
    /// #1543 (D9): A11-018 for the account's chosen signature block and A11-019 for its closing, each when its stored text
    /// has a single line ending that 31 would join (a text whose lines end with <c>\</c>, or are separated by a blank line,
    /// has none), with the text's count of lines that are not blank. The texts are read as a 31 start reads them
    /// (<see cref="V31StartChecks.Signature"/> with no block asked for: the chosen one) and are never kept, logged or answered.
    /// </summary>
    private async Task<IReadOnlyList<string>> AccountNoticesAsync(string owner, CancellationToken ct)
    {
        var notices = new List<string>();
        var blocks = SignatureBlocks.Parse((await settings.GetAsync(owner, AccountSettingKeys.ProfileSignatures, ct))?.Value);
        if (SeveralLines(V31StartChecks.Signature(blocks, null).Block?.Text) is { } signature)
            notices.Add(PackagePublishSentences.SignatureHasLines(signature));
        if (SeveralLines((await settings.GetAsync(owner, AccountSettingKeys.ProfileClosing, ct))?.Value) is { } closing)
            notices.Add(PackagePublishSentences.ClosingHasLines(closing));
        return notices;
    }

    /// <summary>
    /// The count of lines of <paramref name="text"/> that are not blank, when it has a line ending 31 would join (either kind
    /// of <see cref="MarkdownLineEndings.Find"/>'s hits); otherwise null. A profile text is not a template: every tag in it,
    /// if any, is read as an inline read, which is text.
    /// </summary>
    private static int? SeveralLines(string? text)
    {
        if (string.IsNullOrWhiteSpace(text) || MarkdownLineEndings.Find(text, _ => TagRole.InlineRead).Count == 0)
            return null;
        return text.Split('\n').Count(line => !string.IsNullOrWhiteSpace(line));
    }

    /// <summary>
    /// <paramref name="migrated"/> with <paramref name="edits"/> laid over it, as the fixtures' <c>hand-edits/</c> are: text
    /// replaces or adds its path (<c>manifest.json</c> the manifest), null removes it (a path the migration did not write
    /// is left absent).
    /// </summary>
    private static Migration31Result Overlay(Migration31Result migrated, IReadOnlyDictionary<string, string?> edits)
    {
        var manifest = migrated.ManifestJson;
        var files = new Dictionary<string, string>(migrated.Files, StringComparer.Ordinal);
        foreach (var (path, text) in edits.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            if (text is null)
                files.Remove(path);
            else if (path == ManifestFile)
                manifest = text;
            else
                files[path] = text;
        }

        return migrated with { ManifestJson = manifest, Files = files };
    }

    private static IReadOnlyList<string> MovedFiles(Migration31Result result) =>
        [.. result.MovedReads.Where(r => r.Value > 0).Select(r => r.Key).Order(StringComparer.Ordinal)];

    private static string? Text(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : null;

    private static string FirstOf(PublishReport report) =>
        report.Refusals.Count > 0 ? report.Refusals[0].Sentence : PackagePublishSentences.EngineFailed().Sentence;

    /// <summary><c>name@version</c> split at its last <c>@</c>.</summary>
    private static (string Name, string Version) Split(string reference)
    {
        var at = reference.LastIndexOf('@');
        return at < 0 ? (reference, "") : (reference[..at], reference[(at + 1)..]);
    }

    /// <summary>
    /// The answer as it is built: every member present (but <c>accountNotices</c> and <c>movedReads</c>, absent when empty,
    /// and <c>pin</c>, a <see cref="PinChanged"/> answer's alone), in the order the route writes them.
    /// </summary>
    private sealed class Answer(string owner, string name)
    {
        public string? OldVersion { get; set; }
        public string? NewVersion { get; set; }
        public IReadOnlyList<string> HandEditsLeft { get; set; } = [];
        public IReadOnlyList<string> Notices { get; set; } = [];
        public JsonNode? Report { get; set; }
        public JsonObject? Options { get; set; }
        public string? Defaults { get; set; }
        public IReadOnlyList<string> AccountNotices { get; set; } = [];
        public IReadOnlyList<string> MovedReads { get; set; } = [];
        public string? Pin { get; set; }

        public JsonObject NotMigrated(string sentence) => As(MigratePackage.NotMigrated + sentence);

        public JsonObject As(string outcome)
        {
            var answer = new JsonObject
            {
                ["owner"] = owner,
                ["name"] = name,
                ["oldVersion"] = OldVersion,
                ["newVersion"] = outcome is Published or WouldPublish or PinChanged ? NewVersion : null,
                ["outcome"] = outcome,
                ["handEditsLeft"] = new JsonArray([.. HandEditsLeft.Select(s => (JsonNode?)JsonValue.Create(s))]),
                ["notices"] = new JsonArray([.. Notices.Select(s => (JsonNode?)JsonValue.Create(s))]),
                ["report"] = Report?.DeepClone(),
                ["options"] = Options?.DeepClone(),
                ["defaults"] = Defaults,
            };

            // #1543 (D9): last and optional, so an answer without it reads as before (the script reads it tolerantly)
            if (AccountNotices.Count > 0)
                answer["accountNotices"] = new JsonArray([.. AccountNotices.Select(s => (JsonNode?)JsonValue.Create(s))]);

            // #1549 (D14): after it, and as optional: the files where the migration moved a read to its own paragraph
            if (MovedReads.Count > 0)
                answer["movedReads"] = new JsonArray([.. MovedReads.Select(s => (JsonNode?)JsonValue.Create(s))]);

            // #1575 (D7): a pin changed answer alone has it, last: the pin found (null when there is none)
            if (outcome == PinChanged)
                answer["pin"] = Pin;
            return answer;
        }
    }
}
