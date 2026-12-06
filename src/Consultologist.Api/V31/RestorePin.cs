using System.Text.Json;
using System.Text.Json.Nodes;
using Azure;
using Consultologist.Api.Auth;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Microsoft.Extensions.Logging;

namespace Consultologist.Api.V31;

/// <summary>
/// #1570 (ruling 5, D13): what <c>POST Operator/RestorePin</c> is asked: the account (<paramref name="Owner"/>, its app user
/// id), its package (<paramref name="Name"/>), the exact version the pin must still name (<paramref name="From"/>, the 31
/// version the bulk publish gave it), the exact version to write (<paramref name="To"/>) and whether to write
/// (<paramref name="Write"/>; false is a preview).
/// </summary>
public sealed record RestorePinRequest(string Owner, string Name, string From, string To, bool Write)
{
    /// <summary>
    /// The request in <paramref name="body"/>: strict JSON (no member written twice), an object whose <c>owner</c>,
    /// <c>name</c>, <c>from</c> and <c>to</c> are text and <c>write</c> a boolean (or absent: false), no other member. Or
    /// null and why not, a sentence naming the member, never quoting a value.
    /// </summary>
    public static (RestorePinRequest? Request, string? Error) Read(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (StrictJson.Parse(body) is not { Fault: null, Value: JsonObject json })
            return (null, "The body must be a JSON object, no member written twice.");

        if (json.Select(p => p.Key).FirstOrDefault(k => k is not ("owner" or "name" or "from" or "to" or "write")) is { } unknown)
            return (null, $"The body has the member '{unknown}'; its members are owner, name, from, to and write.");
        if (Text(json["owner"]) is not { Length: > 0 } owner)
            return (null, "owner must be the account's app user id, as text.");
        if (Text(json["name"]) is not { Length: > 0 } name)
            return (null, "name must be the account's package, as text.");
        if (Text(json["from"]) is not { Length: > 0 } from)
            return (null, "from must be the version the pin names now, as text.");
        if (Text(json["to"]) is not { Length: > 0 } to)
            return (null, "to must be the version to restore, as text.");

        var write = false;
        if (json["write"] is JsonValue flag && flag.GetValueKind() is JsonValueKind.True or JsonValueKind.False)
            write = flag.GetValue<bool>();
        else if (json["write"] is not null)
            return (null, "write must be true or false.");

        return (new RestorePinRequest(owner, name, from, to, write), null);
    }

    private static string? Text(JsonNode? node) =>
        node is JsonValue value && value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : null;
}

/// <summary>
/// #1570 (ruling 5, the engine's side; D13, D14): moves one account's pin back from the 31 version the bulk publish gave it
/// to an exact 5–30 version of the same package. In order, writing nothing until the last step: <c>from</c> and <c>to</c>
/// are exact versions (never <c>latest</c>, never a name), the package is an account package, the account exists and the
/// package is the account's; <c>name@to</c> exists, loads as a 5–30 job start loads it
/// (<see cref="IWorkflowPackageStore.ResolveAsync"/>) and is at a <see cref="WorkflowPackageStore.SupportedSpecVersions"/>
/// version below 31; #1575 (ruling 3, D6): <c>name@from</c> has a 31 stamp in the account's registry
/// (<see cref="V31PackagePublisher.ReadMigratedFromAsync"/>) whose <c>migratedFrom</c> is <c>to</c>; the pin is read with
/// its ETag (none: not restored; already <c>name@to</c>: <see cref="Restored"/>; anything but exactly <c>name@from</c>:
/// <see cref="Changed"/>); a preview is <see cref="WouldRestore"/>; then the pin is replaced only while it is as read
/// (<see cref="IAccountSettingsStore.SaveIfUnchangedAsync"/>), so a change made in between is never overwritten
/// (<see cref="Changed"/>, with the pin read again), and a write that answered false whose pin, read again, is
/// <c>name@to</c> (its answer was lost, D5) is <see cref="Restored"/>. It never moves a latest pointer, writes the registry,
/// saves another setting or starts a job: the publisher is held for <c>from</c>'s stamp alone. A storage fault (a pin, the
/// account, a version's blobs, a stamp) is not caught: the route's 500. Log lines carry no request text.
/// </summary>
public sealed class RestorePin(
    IAccountStore accounts,
    IAccountSettingsStore settings,
    IWorkflowPackageOwnership ownership,
    IWorkflowPackageSources sources,
    IWorkflowPackageStore packages,
    V31PackagePublisher publisher,
    ILogger<RestorePin> logger)
{
    /// <summary>The outcome of a pin written to <c>name@to</c>, or found there already.</summary>
    public const string Restored = "restored";

    /// <summary>The outcome of a preview whose write would be made.</summary>
    public const string WouldRestore = "would restore";

    /// <summary>The outcome of a pin that is not <c>name@from</c> (changed since the bulk publish, or between the read and the write): left alone.</summary>
    public const string Changed = "changed";

    /// <summary>The outcome of a restore refused begins so; its reason follows.</summary>
    public const string NotRestoredPrefix = "not restored: ";

    /// <summary>The answer to <paramref name="request"/>, as <c>POST Operator/RestorePin</c> gives it.</summary>
    public async Task<JsonObject> RunAsync(RestorePinRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (owner, name, from, to) = (request.Owner, request.Name, request.From, request.To);

        // 1. exact versions of the account's own package
        if (!IsExactVersion(from) || !IsExactVersion(to))
            return Answer(request, NotRestoredPrefix + "from and to must each be an exact version (vYYYY.MM.N).", null);
        if (!WorkflowPackageRef.TryParse($"{name}@{to}", out var target) || !WorkflowPackageNaming.IsAccountPackage(name))
            return Answer(request, NotRestoredPrefix + "the package is not an account package.", null);
        if (string.IsNullOrWhiteSpace(await accounts.TryGetStatusAsync(owner, ct)))
            return Answer(request, NotRestoredPrefix + "the account does not exist.", null);
        if (!await ownership.OwnsAsync(owner, name, ct))
            return Answer(request, NotRestoredPrefix + "the package is not the account's.", null);

        // 2. the version exists, loads as a 5–30 job start loads it, and is 5–30
        if (await LoadRefusalAsync(target!, ct) is { } refusal)
            return Answer(request, NotRestoredPrefix + refusal, null);

        // 3. (#1575, D6) from is a published 31 version of the package, and its stamp says it was migrated from to
        var kind = await accounts.GetAccountKindAsync(owner, ct);
        var (is31, migratedFrom) = await publisher.ReadMigratedFromAsync(string.IsNullOrWhiteSpace(kind) ? null : kind, name, from, ct);
        if (!is31)
            return Answer(request, NotRestoredPrefix + "from is not a published specVersion 31 version of the package.", null);
        if (migratedFrom != to)
            return Answer(request, NotRestoredPrefix + "from was not migrated from to.", null);

        // 4. the pin, with its ETag
        var pinKey = WorkflowPackagePinResolver.PackagePinSettingKey;
        var restored = target!.ToString();
        if (await settings.GetVersionedAsync(owner, pinKey, ct) is not { } pin)
            return Answer(request, NotRestoredPrefix + "the account has no pin.", null);
        if (pin.Setting.Value == restored)
            return Answer(request, Restored, pin.Setting.Value);
        if (pin.Setting.Value != $"{name}@{from}")
            return Answer(request, Changed, pin.Setting.Value);

        // 5. a preview
        if (!request.Write)
            return Answer(request, WouldRestore, pin.Setting.Value);

        // 6. the write, only while the pin is as read
        if (await settings.SaveIfUnchangedAsync(owner, pinKey, restored, "text/plain", pin.ETag, ct))
        {
            logger.LogInformation("Restore pin: an account's pin was restored to an exact 5-30 version.");
            return Answer(request, Restored, restored);
        }

        // (#1575, D5) a write that worked but whose answer was lost (a retry met its own 412): the pin is the version restored
        var again = (await settings.GetVersionedAsync(owner, pinKey, ct))?.Setting.Value;
        if (again == restored)
        {
            logger.LogInformation("Restore pin: an account's pin was found restored after a write that answered false.");
            return Answer(request, Restored, again);
        }

        logger.LogInformation("Restore pin: an account's pin changed between its read and the write; it was left alone.");
        return Answer(request, Changed, again);
    }

    /// <summary>
    /// Whether <paramref name="specVersion"/> is 5–30: one the 5–30 store supports and below 31, so a 31 version is refused
    /// even once 31 joins <see cref="WorkflowPackageStore.SupportedSpecVersions"/>.
    /// </summary>
    private static bool Is5To30(int specVersion) =>
        WorkflowPackageStore.SupportedSpecVersions.Contains(specVersion) && specVersion < WorkflowPackageMigration30To31.Target;

    /// <summary>
    /// Why <paramref name="target"/> cannot be restored to, or null: a version that does not exist (its blob is not found),
    /// one that is not 5–30 (or whose manifest does not read), or one the 5–30 load refuses. Any other fault is thrown.
    /// </summary>
    private async Task<string?> LoadRefusalAsync(WorkflowPackageRef target, CancellationToken ct)
    {
        try
        {
            var source = await sources.ReadSourceAsync(target, ct);
            if (source.SpecVersion is not { } at || !Is5To30(at))
                return "the version is not specVersion 5 to 30.";

            var package = await packages.ResolveAsync(target, ct);
            return Is5To30(package.Manifest.SpecVersion)
                ? null
                : "the version is not specVersion 5 to 30.";
        }
        catch (InvalidOperationException ex) when (ex.InnerException is RequestFailedException { Status: 404 })
        {
            return "the version does not exist.";
        }
        catch (Exception ex) when (ex is WorkflowPackageContentException or WorkflowPackageSpecVersionException)
        {
            logger.LogWarning("Restore pin: the version asked for does not load. ExceptionType={ExceptionType}", ex.GetType().FullName);
            return "the version does not load.";
        }
    }

    /// <summary>A version as written <c>vYYYY.MM.N</c>: never <c>latest</c>, a name, or padded with spaces.</summary>
    private static bool IsExactVersion(string version) =>
        version == version.Trim() && CalVerVersion.TryParse(version, out _);

    private static JsonObject Answer(RestorePinRequest request, string outcome, string? pin) => new()
    {
        ["owner"] = request.Owner,
        ["name"] = request.Name,
        ["from"] = request.From,
        ["to"] = request.To,
        ["outcome"] = outcome,
        ["pin"] = pin,
    };
}
