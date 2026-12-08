using System.Globalization;
using System.Text.Json.Nodes;
using Consultologist.Api.Agents;
using Consultologist.Api.Documents;
using Consultologist.Api.Auth;
using Consultologist.Api.Models;
using Consultologist.Api.RateLimiting;
using Consultologist.Api.Workflow;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.DurableTask.Client.Entities;
using Microsoft.DurableTask.Entities;
using Microsoft.Extensions.Logging;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Jobs;

public static class ConsultGenerationJobSources
{
    public const string App = "app";
    public const string Email = "email";

    // #543 (provenance@v2026.09.2): a held form response the account chose
    // to run at once — the response is the consult, the way an email is.
    public const string Forms = "forms";
}

public sealed record ConsultGenerationJobOrigin(
    string Source,
    string? ReplyToAddress = null,
    // #518: decided at start from delivery.emailPdf — false only when the
    // account chose not to email app-initiated runs. Email-door jobs always
    // reply, so they never set it.
    bool EmailRequested = true,
    // #549: set only by the rerun door — the completed run whose held inputs
    // this start replays. Server-derived, never from the wire: it makes the
    // starter stamp a rerun origin on every effective input.
    string? RerunOfJobId = null,
    // #582: the source's hashes, captured by the rerun door beside the id —
    // the verdict's evidence, seeded onto the new job's record at Initialize.
    ConsultRerunBaseline? RerunBaseline = null,
    // #1509 (D8; part 08 § 5.1): at 31 only, set by the rerun door and never read from a request: the source job's origins of
    // the inputs that held an earlier run's text, by input id, which the rerun's record repeats so that text stays
    // model-derived. Absent for every other start.
    IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? InheritedInputOrigins = null);

public enum ConsultGenerationJobStartError
{
    MalformedPackageRef,
    ForeignPackageRef,
    RegistryUnavailable,
    PackageNotExecutable,
    SpecVersionNotYetExecutable,
    // #374: the package resolved and downloaded fine; this engine will not
    // accept its content. Chiefly a declared schema matching no contract in the
    // loaded catalog — which can happen to an immutable package that was valid
    // when published, because the match is re-evaluated at every load and the
    // catalog moved underneath it. Reported as RegistryUnavailable it sent an
    // operator to look at storage that was working.
    PackageContentRejected,
    InputsMismatch,
    // #238: a supplied document could not be read. Well-formed request,
    // unsatisfiable content — 422 like InputsMismatch, not 400.
    InputFileUnreadable,
    // #428: an input's documents read to more text than an input may carry.
    // Well-formed, every document readable, the sum over the cap — refused,
    // never truncated: a consult written from most of a referral with nothing
    // saying so is the worst available outcome (v9 design § 7).
    InputTooLong,
    // #266: the account has spent its window. The one error here that is
    // about the caller's history rather than about this request, and the
    // only one the email door must not answer with a rejection reply.
    RateLimited,
    // #290: a required input is present but carries no referral. Distinct
    // from InputsMismatch, which is about the shape of the request; this is
    // about there being nothing in it to generate from.
    InputWithoutContent,
    // #510: an input refers to a previous run that is not this account's (or
    // does not exist — the two are one answer, never a 403), that did not
    // complete or has no such deliverable, or whose produced text the
    // retention sweep has deleted. Well-formed, unsatisfiable: 422.
    InputRefNotFound,
    InputRefNotCompleted,
    InputRefTextDeleted,
    // #291: the referral is behind a link we cannot open. Distinct from
    // InputWithoutContent because the remedy differs -- there IS a document,
    // it just never arrived.
    InputBehindACloudLink,
    // #315: every declared deliverable's condition is false for these inputs,
    // so the job would produce nothing. Knowable at start because conditions
    // read declared inputs only — refused rather than run. #434: refused AND
    // recorded — the outcome carries a job id born Failed.
    NoApplicableDeliverable,

    // #540: an input's form-response reference names a response that is not
    // this account's (or does not exist — one answer, never a 403), one
    // whose values the discard or the sweep deleted (named by the day), or
    // one whose held answer, coerced by the declaration, does not equal the
    // submitted value. Well-formed, unsatisfiable: 422.
    InputFormRefNotFound,
    InputFormRefValuesDeleted,
    InputFormRefMismatch,

    // v12 #618 (design § 3): a MacroChoices key names a macro the package
    // does not declare, or one that is not optional. Well-formed,
    // unsatisfiable against this package: 422.
    MacroChoiceMismatch,

    // #991: a questionnaire file that could not be read as a JSON object, that
    // names an input which is not a form-channel object input, or whose object
    // misfits the declaration; and a submitted value that does not equal the
    // file's coerced object. Distinct from InputFormRef* so the start log's
    // Kind says which door refused. Well-formed, unsatisfiable: 422. Appended last.
    InputFormFileInvalid,
    InputFormFileMismatch,

    // #1302: new jobs are on hold for a release (Jobs__HoldNewJobs). Not the
    // request's fault and not the account's: 503, and the email door queues
    // the message as it does a rate limit. Appended last.
    Held,

    // #1508 (specVersion 31, area 11; Review Focus 4): the pinned version is a spec version this deployment does not admit
    // (31 where the engine does not admit it; this build always admits it): S09-001, a 400. Appended last.
    SpecVersionNotAdmitted,

    // #1571 (D3): the pinned version is a 31 one with no stamp (a publish that died before its last write), which the
    // compiled store does not start: A06-004's "isn't published", a 400, as WorkflowPackages/Current answers it. Appended last.
    VersionNotPublished
}

/// <summary>
/// The outcome of resolving a request's inputs against the package declaration:
/// Effective is the resolver map (every declared id present; absent optional
/// inputs as empty strings), Supplied the caller's map for hashing (absent
/// optional inputs omitted). Both null on the v5/v6 legacy path.
/// </summary>
internal sealed record EffectiveInputsResolution(
    IReadOnlyDictionary<string, string>? Effective,
    IReadOnlyDictionary<string, ConsultInputValue>? Supplied,
    string? Error,
    // #369: Error when it names only declared ids and declared values, so the
    // email door may quote it back to the sender. Null for the canonical-form
    // complaints, which end in got '<supplied value>'.
    string? SenderSafeError = null,
    // #729: for each union input, the arm the supplied value matched (first-match
    // in declared order). Null when no input is a union.
    IReadOnlyDictionary<string, string>? ResolvedInputTypes = null);

/// <summary>
/// JobId without Error: started. Error without JobId: refused, no row. Both
/// (#434): refused because no deliverable applied, and a row born Failed says
/// so — the one kind that carries both, so each door keeps its message and
/// gains the pointer.
/// </summary>
public sealed record ConsultGenerationJobStartOutcome(
    string? JobId,
    ConsultGenerationJobStartError? Error = null,
    string? ErrorDetail = null,
    // #369: the same sentence when — and only when — it is composed of
    // AUTHORED package content and request structure: input ids, result
    // labels, condition literals, declared enum values. Null whenever the
    // detail quotes a SUPPLIED value, because the email door replies to the
    // sender and a supplied value can be PHI (a date of service is the plain
    // case). Safety is a property of the sentence, not of the error kind —
    // InputsMismatch composes both sorts — so it is decided here, at the one
    // place that knows how the string was built, rather than re-derived
    // downstream from an error code that cannot express it.
    string? SenderSafeDetail = null,
    // #266: how long until the caller's window resets. Only set on
    // RateLimited and Held (#1302), and only the HTTP door renders it — as Retry-After.
    TimeSpan? RetryAfter = null);

public interface IConsultGenerationJobStarter
{
    /// <summary>
    /// Starts a consult-generation job for an already-resolved app user. The
    /// request must have passed ValidateRequest. Callers: the HTTP endpoint
    /// (bearer-authed) and the email-intake poller (sender-matched).
    /// </summary>
    Task<ConsultGenerationJobStartOutcome> StartAsync(
        DurableTaskClient client,
        ConsultGenerationRequest request,
        string appUserId,
        ConsultGenerationJobOrigin origin,
        CancellationToken cancellationToken);
}

public sealed class ConsultGenerationJobStarter : IConsultGenerationJobStarter
{
    private readonly ILogger<ConsultGenerationJobStarter> _logger;
    private readonly IWorkflowPackageStore _packageStore;
    private readonly IWorkflowPackagePinResolver _pinResolver;
    private readonly OutputContractCatalog _catalog;
    private readonly WorkflowFormatCatalog _formats;
    private readonly EngineAttestationResponse _engine;
    private readonly ITerminologyAttestationSource _terminology;
    private readonly IAccountRateLimiter _rateLimiter;
    private readonly IWorkflowPackageOwnership _ownership;
    private readonly IAccountStore _accounts;
    private readonly IAccountSettingsStore _settingsStore;
    private readonly IJobOutputsBlobStore _outputsBlobs;
    private readonly IJobInputsBlobStore _inputsBlobs;
    private readonly IConsultGenerationLinkStore _links;
    private readonly Forms.IFormResponseStore _formResponses;
    private readonly Forms.IFormResponseBlobStore _formResponseBlobs;
    private readonly IDocumentOcr _ocr;
    private readonly ISpeechToText? _speechToText;
    private readonly IJobIntakeHold? _hold;
    private readonly V31.V31JobStarter? _v31;
    private readonly IEngineDrain? _drain;
    private readonly V31.IRecordRowStore? _recordRows;
    private readonly V31.IRecordBlobStore? _recordBlobs;

    public ConsultGenerationJobStarter(
        ILogger<ConsultGenerationJobStarter> logger,
        IWorkflowPackageStore packageStore,
        IWorkflowPackagePinResolver pinResolver,
        OutputContractCatalog catalog,
        IAccountRateLimiter rateLimiter,
        IWorkflowPackageOwnership ownership,
        EngineAttestationResponse engine,
        ITerminologyAttestationSource terminology,
        IAccountStore accounts,
        IAccountSettingsStore settingsStore,
        IJobOutputsBlobStore outputsBlobs,
        IJobInputsBlobStore inputsBlobs,
        IConsultGenerationLinkStore links,
        Forms.IFormResponseStore formResponses,
        Forms.IFormResponseBlobStore formResponseBlobs,
        IDocumentOcr ocr,
        WorkflowFormatCatalog formats,
        // #1063: speech-to-text for recordings; null (a test) reads as unconfigured.
        ISpeechToText? speechToText = null,
        // #1302: the release hold; null (a test) reads as never held.
        IJobIntakeHold? hold = null,
        // #1503 (specVersion 31): the 31 branch; null (a test) runs no 31 job.
        V31.V31JobStarter? v31 = null,
        // #1503 (D9): the drain before a deploy; null (a test) reads as never draining.
        IEngineDrain? drain = null,
        // #1543 (ruling 9, D17): a 31 job's record rows and retained text, which an earlier 31 run's deliverable is read
        // from when a reference names it; null (a test) reads no record, so such a reference finds no deliverable.
        V31.IRecordRowStore? recordRows = null,
        V31.IRecordBlobStore? recordBlobs = null)
    {
        _v31 = v31;
        _drain = drain;
        _recordRows = recordRows;
        _recordBlobs = recordBlobs;
        _speechToText = speechToText;
        _hold = hold;
        _logger = logger;
        _packageStore = packageStore;
        _pinResolver = pinResolver;
        _catalog = catalog;
        _formats = formats;
        _engine = engine;
        _terminology = terminology;
        _rateLimiter = rateLimiter;
        _ownership = ownership;
        _accounts = accounts;
        _settingsStore = settingsStore;
        _outputsBlobs = outputsBlobs;
        _inputsBlobs = inputsBlobs;
        _links = links;
        _formResponses = formResponses;
        _formResponseBlobs = formResponseBlobs;
        _ocr = ocr;
    }

    public async Task<ConsultGenerationJobStartOutcome> StartAsync(
        DurableTaskClient client,
        ConsultGenerationRequest request,
        string appUserId,
        ConsultGenerationJobOrigin origin,
        CancellationToken cancellationToken)
    {
        // #1302: the release hold comes before everything, the rate limit
        // included — a held start spends no unit, writes no row and signals no
        // entity. Every door reaches this one starter, so this is the hold.
        if (_hold?.IsHeld == true)
        {
            _logger.LogWarning(
                "Rejected job start: new jobs are on hold. AppUserId={AppUserId}, Source={Source}",
                appUserId,
                origin.Source);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.Held,
                JobIntakeHold.Sentence,
                SenderSafeDetail: JobIntakeHold.Sentence,
                RetryAfter: JobIntakeHold.RetryAfter);
        }

        // #266: first, before any registry read. This door and the preview
        // endpoint are the only two enforcement points, and between them they
        // cover all three ways in — email reaches the parser through here.
        //
        // A malformed package ref therefore costs a unit. That is correct: it
        // was still a submission, and moving the check below resolution would
        // buy an attacker free registry round trips.
        var decision = await _rateLimiter.AcquireOrAllowAsync(appUserId, _logger, cancellationToken);

        if (!decision.Allowed)
        {
            _logger.LogWarning(
                "Rejected job start: the account is over its submission limit. AppUserId={AppUserId}, Source={Source}, Limit={Limit}",
                appUserId,
                origin.Source,
                decision.Limit);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.RateLimited,
                $"This account has submitted {decision.Limit} consults in the past hour, which is its limit. Please try again shortly.",
                // No SenderSafeDetail: the email door never replies to this at
                // all — it queues the message (EmailIntakeProcessor) — so there
                // is no sender-facing sentence to authorise.
                RetryAfter: decision.RetryAfter);
        }

        var jobId = Guid.NewGuid().ToString("N");
        var entityId = new EntityInstanceId(nameof(ConsultGenerationJobEntity), jobId);

        // A workflow package is mandatory: resolve the ref here (request → account
        // pin → default) to a concrete immutable version and snapshot it into the
        // job, so the whole run — and the provenance record — uses one version even
        // when the pin says "latest". Registry failure stops the job before it exists.
        if (!WorkflowPackageRef.TryParse(request.WorkflowPackage, out var packageRef))
        {
            if (!string.IsNullOrWhiteSpace(request.WorkflowPackage))
            {
                _logger.LogWarning("Invalid consult job request: malformed workflow package ref '{PackageRef}'.", request.WorkflowPackage);
                return new ConsultGenerationJobStartOutcome(
                    null,
                    ConsultGenerationJobStartError.MalformedPackageRef,
                    "WorkflowPackage is not a valid package reference.");
            }

            packageRef = await _pinResolver.ResolvePinAsync(appUserId, cancellationToken);
        }
        else if (!await _ownership.CanAccessAsync(packageRef!.Name, appUserId, cancellationToken))
        {
            // The acct-* access rule at job start: a caller-supplied ref to a
            // foreign account package is rejected before any registry read.
            _logger.LogWarning(
                "Rejected foreign account-package ref at job start. AppUserId={AppUserId}, Ref={Ref}",
                appUserId,
                request.WorkflowPackage);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.ForeignPackageRef,
                "Workflow package is not accessible from this account.");
        }

        // #1503 (specVersion 31, area 06): a version stamped 31 starts from its compiled package, and only on a
        // deployment that runs 31; anything else (null) continues on today's path, unchanged.
        if (_v31 != null
            && await _v31.StartAsync(
                client, request, appUserId, origin, packageRef!, jobId,
                (v31Request, manifest) => ExtractFor31Async(client.Entities, v31Request, manifest, origin, appUserId, cancellationToken),
                cancellationToken) is { } started31)
        {
            return started31;
        }

        // #1505 (specVersion 31, area 08; D15): the signature block a request names is read at 31 only; a 5–30 start
        // ignores it, so its durable payload is the one it always was.
        request = request with { SignatureBlockId = null };

        WorkflowPackage package;
        try
        {
            package = await _packageStore.ResolveAsync(packageRef!, cancellationToken);
        }
        catch (WorkflowPackageSpecVersionException ex)
        {
            // #1508 (Review Focus 4), #1571 (D3): a 31 pin the 31 branch did not start is answered as WorkflowPackages/Current
            // answers it: S09-001 where 31 is not admitted, else "isn't published" (no stamp) or the registry's.
            if (_v31 != null && await _v31.NotStartedAsync(packageRef!, ex.SpecVersion, cancellationToken) is { } notStarted)
            {
                _logger.LogWarning(
                    "Rejected job start: the pinned package is specVersion 31 and was not started at 31. Pin={Pin}, Kind={Kind}",
                    packageRef,
                    notStarted.Error);
                return new ConsultGenerationJobStartOutcome(null, notStarted.Error, notStarted.Detail);
            }

            // The package is there and readable; this engine will not run that
            // version. A warning, not an error — nothing is broken, and calling
            // it a registry outage sent people looking in the wrong place.
            _logger.LogWarning(
                "Rejected job start: the pinned package is a specVersion this engine does not run. Pin={Pin}, SpecVersion={SpecVersion}",
                packageRef,
                ex.SpecVersion);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.SpecVersionNotYetExecutable,
                ex.Message);
        }
        catch (WorkflowPackageContentException ex)
        {
            // A warning, not an error: nothing is broken. The package is there,
            // the registry is there, and the two disagree — which an operator
            // can act on only if told so.
            _logger.LogWarning(
                "Rejected job start: the pinned package's content is not accepted by this engine. Pin={Pin}, Detail={Detail}",
                packageRef,
                ex.Message);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.PackageContentRejected,
                ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Workflow package resolution failed at job start. Pin={Pin}", packageRef);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.RegistryUnavailable,
                "Workflow package registry is unavailable.");
        }

        // #238: documents become text before anything else looks at the
        // request, so everything downstream — validation, resolution, hashing,
        // the orchestration — stays the string-keyed pipeline it already was.
        // Extraction is the pre-step docs/DOCUMENT_INPUT.md describes, not a
        // new kind of input.
        // #510: references to previous runs become text first, the way
        // documents do — the server copies, so the origin is observed.
        var resolution = await ResolveInputRefsAsync(
            client.Entities, _outputsBlobs, new RecordReads(_recordRows, _recordBlobs, _accounts), request, appUserId, cancellationToken);
        if (resolution.Error != null)
        {
            _logger.LogWarning("Rejected job start: a previous-run reference was refused. Kind={Kind}", resolution.ErrorKind);
            return new ConsultGenerationJobStartOutcome(null, resolution.ErrorKind, resolution.Error);
        }

        request = resolution.Request;

        // #540: form-response references are the other observed origin — the
        // caller asserts a source BESIDE the value, and the server verifies
        // the held response still holds that value coerced by the
        // declaration. The origin itself is recorded after the effective map
        // exists, over exactly what entered it.
        var formVerification = await VerifyInputFormRefsAsync(request, package.Manifest, appUserId, cancellationToken);
        if (formVerification.Error != null)
        {
            _logger.LogWarning("Rejected job start: a form-response reference was refused. Kind={Kind}", formVerification.ErrorKind);
            return new ConsultGenerationJobStartOutcome(null, formVerification.ErrorKind, formVerification.Error);
        }

        var formRefs = formVerification.Refs;
        request = request with { InputFormRefs = null };

        // #991: the questionnaire files are the FormResponse kind's file-sourced
        // variant — the same posture (re-coerce, require equality) with the
        // bytes inline, so nothing resolves. Verified BEFORE the effective map
        // is resolved so a disagreeing value is refused by this door's sentence
        // rather than the resolver's canonical-form complaint: a value equal to
        // the coerced object always passes the resolver (declared fields,
        // declared order, no nulls, required present).
        var formFileVerification = VerifyInputFormFiles(request, package.Manifest);
        if (formFileVerification.Error != null)
        {
            _logger.LogWarning("Rejected job start: a questionnaire file was refused. Kind={Kind}", formFileVerification.ErrorKind);
            return new ConsultGenerationJobStartOutcome(null, formFileVerification.ErrorKind, formFileVerification.Error);
        }

        var formFiles = formFileVerification.FileHashes;
        request = request with { InputFormFiles = null };

        // v12 #618 (design § 3): the optional macros resolve ONCE, here —
        // the request's choice, else the declared default — for every door
        // and both descriptor birthplaces (the boundary filters with the
        // resolved map, since DecideActivity never sees the request). A
        // choice naming the wrong macro refuses the start by name.
        // v26 (#1157): optional and default are the header's at 26 — the effective manifest.
        var macroChoices = ResolveMacroChoices(request, package.EffectiveManifest);
        if (macroChoices.Error != null)
        {
            _logger.LogWarning("Rejected job start: a macro choice was refused. Kind={Kind}", ConsultGenerationJobStartError.MacroChoiceMismatch);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.MacroChoiceMismatch,
                macroChoices.Error,
                // Safety is a property of the sentence: it quotes macro ids,
                // which are authored package content, never supplied values.
                SenderSafeDetail: macroChoices.Error);
        }

        // #239: the account's OCR confidence policy — the minimum a scan's
        // read must clear, or null when the gate is off. Read here so it flows
        // into extraction, the same shape as the signature/emailPdf reads.
        var ocrGate = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.OcrConfidenceGate, cancellationToken);
        var ocrMin = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.OcrMinConfidence, cancellationToken);
        var ocrMinConfidence = OcrConfidenceSettings.EffectiveMinConfidence(ocrGate?.Value, ocrMin?.Value);
        // #1063: the speech-to-text gate, the OCR gate's twin.
        var sttGate = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.SttConfidenceGate, cancellationToken);
        var sttMin = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.SttMinConfidence, cancellationToken);
        var sttMinConfidence = SttConfidenceSettings.EffectiveMinConfidence(sttGate?.Value, sttMin?.Value);

        // #874: a previous-run reference that STANDS ALONE (its id carries no
        // typed value and no document) is written into the value map and its
        // origin recorded by ResolveInputRefsAsync above — resolution.Origins
        // names exactly those ids, and they are excluded from the combine the
        // way they always were. A reference that SHARES its id with typed rows
        // or documents is not in resolution.Origins; it rides in
        // resolution.RefGroups and is combined by ExtractInputFilesAsync into
        // the array<text> input (typed → documents → previous-run) below.
        // #872 task 3.5 (defensive): a form-ref'd id is under the combine
        // hazard the standalone reference used to be — its Inputs[id] is the
        // value the form response verified, not a typed row to prepend, and a
        // document alongside it is refused by name (form stays its own mode,
        // #874 does not combine it). Union formRefs' ids into the same
        // exclude/overwrite treatment.
        // Rerun ids are deliberately NOT unioned in here: a rerun request
        // never carries InputFiles (its source values were already resolved
        // to text on the run it replays), so a rerun id can never reach
        // ExtractInputFilesAsync's combine and this set never needs to name
        // one. If a rerun ever starts carrying InputFiles, rerun ids must
        // join this set too.
        var refResolvedIds = resolution.Origins?.Keys.ToHashSet(StringComparer.Ordinal);
        if (formRefs is { Count: > 0 })
        {
            refResolvedIds = refResolvedIds is { Count: > 0 }
                ? new HashSet<string>(refResolvedIds.Concat(formRefs.Keys), StringComparer.Ordinal)
                : new HashSet<string>(formRefs.Keys, StringComparer.Ordinal);
        }

        // #991: a questionnaire-filled id is replaced, never concatenated, the
        // same way (the door already refuses the same id in InputFiles).
        if (formFiles is { Count: > 0 })
        {
            refResolvedIds = refResolvedIds is { Count: > 0 }
                ? new HashSet<string>(refResolvedIds.Concat(formFiles.Keys), StringComparer.Ordinal)
                : new HashSet<string>(formFiles.Keys, StringComparer.Ordinal);
        }

        var extraction = await ExtractInputFilesAsync(
            request, package.Manifest, GateWaitFor(origin), _ocr, ocrMinConfidence, cancellationToken,
            refResolvedIds, resolution.RefGroups, _speechToText, sttMinConfidence);
        if (extraction.Error != null)
        {
            _logger.LogWarning(
                "Rejected job start: attached documents were refused. Kind={Kind}, Outcome={Outcome}",
                extraction.ErrorKind,
                extraction.Outcome);
            // #217: the extraction complaint names an authored input id, never
            // the attachment's filename — a filename can itself be PHI.
            return new ConsultGenerationJobStartOutcome(
                null,
                extraction.ErrorKind,
                extraction.Error,
                SenderSafeDetail: extraction.SenderSafeError);
        }

        request = NormalizeInputs(extraction.Request);
        // The same exclusion set — but a ref-resolved id that also carried
        // documents is refused upstream now (ExtractInputFilesAsync's
        // same-id-both-maps check, task 3.5), so extraction.Origins never
        // actually holds a competing record for an id in refResolvedIds by
        // the time execution reaches here. Passing refResolvedIds as
        // overwriteForIds is belt-and-suspenders dead-path defense: if that
        // upstream refusal were ever loosened, this keeps the ref's origin
        // from being silently concatenated with a document's.
        var inputOrigins = MergeOrigins(resolution.Origins, extraction.Origins, refResolvedIds);

        var inputs = ResolveEffectiveInputs(request, package.Manifest);
        if (inputs.Error != null)
        {
            _logger.LogWarning(
                "Rejected job start: inputs do not satisfy the package declaration. Package={Package}, Detail={Detail}",
                package.Ref,
                inputs.Error);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.InputsMismatch,
                inputs.Error,
                // Set for some mismatches and not others — the single clearest
                // reason this cannot be an allowlist over error kinds.
                SenderSafeDetail: inputs.SenderSafeError);
        }

        // #540: the verified form fills, each naming its held response; the
        // digest is over the value as it entered the effective map, the
        // rerun origin's own convention.
        // #872 task 3.5: a form-ref'd id that also carried documents is
        // refused upstream by name (ExtractInputFilesAsync's same-id-both-
        // maps check), so it never reaches a combine to concatenate onto in
        // the first place. overwriteForIds here is belt-and-suspenders
        // dead-path defense for the same reason as the merge above — not the
        // mechanism that keeps this FormResponse origin from being doubled.
        if (formRefs is { Count: > 0 } && inputs.Effective != null)
        {
            inputOrigins = MergeOrigins(inputOrigins, formRefs
                .Where(pair => inputs.Effective.ContainsKey(pair.Key))
                .ToDictionary(
                    pair => pair.Key,
                    pair => (IReadOnlyList<ConsultInputOrigin>)new[]
                    {
                        new ConsultInputOrigin(
                            ConsultInputOriginKinds.FormResponse,
                            TextSha256: ConsultGenerationProvenance.Sha256Hex(inputs.Effective[pair.Key]),
                            SourceFormId: pair.Value.FormId,
                            SourceResponseId: pair.Value.ResponseId)
                    },
                    StringComparer.Ordinal),
                refResolvedIds);
        }

        // #991: the verified questionnaire files — the same kind, told apart by
        // its fields: FileSha256 over the bytes as received, TextSha256 over the
        // object as it entered the effective map, and no source ids (nothing was
        // held). History already reads this variant as "from a questionnaire file".
        if (formFiles is { Count: > 0 } && inputs.Effective != null)
        {
            inputOrigins = MergeOrigins(inputOrigins, formFiles
                .Where(pair => inputs.Effective.ContainsKey(pair.Key))
                .ToDictionary(
                    pair => pair.Key,
                    pair => (IReadOnlyList<ConsultInputOrigin>)new[]
                    {
                        new ConsultInputOrigin(
                            ConsultInputOriginKinds.FormResponse,
                            FileSha256: pair.Value,
                            TextSha256: ConsultGenerationProvenance.Sha256Hex(inputs.Effective[pair.Key]))
                    },
                    StringComparer.Ordinal),
                refResolvedIds);
        }

        // #549: a rerun replays the source's held inputs, so every effective
        // input names the run it came from. Built server-side like every
        // origin; the digest is over the effective value verbatim, equal to
        // the source's input values by construction.
        // #872 task 3.5 (defensive): same overwriteForIds, so a ref/form-ref'd
        // id a rerun replays cannot double its origin against a combine
        // either — never observed to reach this state today, but the gate
        // that made it reachable at all just opened.
        // refResolvedIds itself carries no rerun ids (see its construction
        // above) — moot here regardless, since this id is the one THIS
        // request is a rerun of, not one it also supplied InputFiles for; a
        // rerun request never carries InputFiles at all, so this branch and
        // ExtractInputFilesAsync's combine never fire for the same id.
        if (origin.RerunOfJobId is { } rerunOf && inputs.Effective != null)
        {
            inputOrigins = MergeOrigins(inputOrigins, inputs.Effective.ToDictionary(
                pair => pair.Key,
                pair => (IReadOnlyList<ConsultInputOrigin>)new[]
                {
                    new ConsultInputOrigin(
                        ConsultInputOriginKinds.Rerun,
                        TextSha256: ConsultGenerationProvenance.Sha256Hex(pair.Value),
                        SourceJobId: rerunOf)
                },
                StringComparer.Ordinal),
                refResolvedIds);
        }

        // #290: present is not the same as filled. ResolveEffectiveInputs has
        // just confirmed every required input exists and is not whitespace —
        // which a body containing only a OneDrive link satisfies. Generating
        // from that produced a complete consult whose every section read
        // "not documented", and delivered it.
        var withoutContent = InputContent.FindInputWithoutContent(
            request,
            package.Manifest,
            inputs.Supplied,
            InputContent.MinimumCharacters,
            // #802: an input the submitter acknowledged as intentionally short is
            // not refused here — the length floor only; the cloud-link guard
            // below is untouched.
            request.AcknowledgedShortInputs);

        if (withoutContent != null)
        {
            _logger.LogWarning(
                "Rejected job start: a required input carries no referral. Package={Package}, Input={Input}, Characters={Characters}, Minimum={Minimum}",
                package.Ref,
                withoutContent,
                inputs.Supplied is null
                    ? InputContent.MeaningfulLength(request.ConsultDraft)
                    : InputContent.MeaningfulLength(inputs.Supplied.GetValueOrDefault(withoutContent)),
                InputContent.MinimumCharacters);

            var withoutContentDetail =
                $"'{withoutContent}' does not contain a referral to work from. "
                    + "If the document was attached as a cloud link, please attach the file itself and re-send.";

            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.InputWithoutContent,
                withoutContentDetail,
                // An authored input id and fixed prose; the input's CONTENT —
                // the thing that was too short — is never quoted.
                SenderSafeDetail: withoutContentDetail);
        }

        // #802: the floor passed; record which required ids were below it and
        // acknowledged, so the record shows the override was conscious. Only the
        // ids actually overridden — a spurious acknowledgement of a fine input
        // records nothing.
        var acknowledgedShort = InputContent.AcknowledgedBelowFloor(
            request,
            package.Manifest,
            inputs.Supplied,
            InputContent.MinimumCharacters,
            request.AcknowledgedShortInputs);

        // Its work is done at the floor; like InputFormRefs, it must not ride the
        // durable payload a sleeping instance re-reads. The record keeps it.
        request = request with { AcknowledgedShortInputs = null };

        // #291: #290's content floor is necessary but not sufficient. A body
        // holding only a OneDrive link and a signature cleared forty
        // characters and generated a consult anyway. The link is the signal
        // the floor cannot see.
        var behindLink = InputContent.FindInputBehindACloudLink(
            request,
            package.Manifest,
            inputs.Effective,
            inputOrigins);

        if (behindLink != null)
        {
            _logger.LogWarning(
                "Rejected job start: a required input points at a file we cannot open. Package={Package}, Input={Input}",
                package.Ref,
                behindLink);

            var behindLinkDetail =
                $"'{behindLink}' refers to a file stored in the cloud rather than containing the referral itself. "
                    + "We cannot open linked files — please attach the document to the message and re-send.";

            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.InputBehindACloudLink,
                behindLinkDetail,
                // An authored input id and fixed prose; the link itself, which
                // may carry a filename, is not quoted.
                SenderSafeDetail: behindLinkDetail);
        }

        // A consult_draft-only Inputs map against a legacy package folds into
        // the draft field, so everything downstream sees the v5/v6 shape.
        if (package.Manifest.SpecVersion < 7 && request.Inputs is { Count: > 0 })
        {
            request = request with { ConsultDraft = request.Inputs[ConsultDraftInputId].Canonical, Inputs = null };
        }

        // A multi-deliverable v7 package resolves ResultNodeId null by design —
        // its result SET is the executability signal.
        if (package.Nodes is not { Count: > 0 }
            || (package.ResultNodeId is null && package.Results is not { Count: > 0 }))
        {
            _logger.LogWarning("Workflow package {Package} (specVersion {SpecVersion}) has no executable nodes; jobs require specVersion 2 or newer.", package.Ref, package.Manifest.SpecVersion);
            return new ConsultGenerationJobStartOutcome(
                null,
                ConsultGenerationJobStartError.PackageNotExecutable,
                $"Workflow package {package.Ref} (specVersion {package.Manifest.SpecVersion}) predates prompt templates; pin a specVersion 2 or newer package.");
        }

        // v5: the result node's collection is the one section source. v6/v7:
        // Items carries the deliverable BLOCKS (each result aggregator's
        // expansion — WorkflowPackageBlocks dispatches the id scheme by spec)
        // and Collections carries one item set per fanned collection
        // (package-format-v6-design.md §§ 4–5; package-format-v7.md).
        // v8: the fire set, decided once, here. Conditions read declared inputs
        // only, so this is knowable before anything runs — which is what lets
        // the block skeleton still be built up front and TotalBlockCount stay
        // the stored scalar #176 made it.
        //
        // v10 (#496, package-format-v10-design.md § 5): a package with
        // classifiers decides at the BOUNDARY instead — the classifier closure
        // runs first, then DecideActivity evaluates every condition over the
        // supplied inputs and the answers, and the entity's Decide stamps the
        // count. Nothing here moves for a package without one: by control
        // flow, as #355 did it, so every v9 payload byte is untouched.
        //
        // Filtering the PACKAGE rather than teaching the engine about
        // conditions is the whole trick: block expansion, deliverable
        // resolution and the outcome rule all walk the result list and need no
        // change at all.
        // v25 (B8 #1027): a 25 classifier is an enum format, not a kind.
        // v25 (#1038, design § 16): at 25 a job decides at the boundary when a
        // gating when — a node's own, a deliverable's, a placement's — reads a
        // node (its value or its text) or a profile fact: stage one runs the
        // closure of those nodes and the boundary judges every when over their
        // outputs through the render scope. A package whose whens read inputs
        // and run facts only is judged here, at start, over the same scope.
        var gatingReads = GatingReads(package);
        var deciding = gatingReads is not null
            ? gatingReads.Count > 0 || GatingReadsProfile(package)
            : package.Nodes.Any(node => WorkflowNodeRoles.IsClassifierOf(node, package));
        var startScope = gatingReads is not null && inputs.Effective is not null
            ? StartScope(package, inputs.Effective, inputs.Supplied, jobId, _engine.ApiHost)
            : null;
        var skipped = new List<ConsultSkippedDocument>();
        // v26 (#1154): the branches the start-time decision took, for the rows.
        IReadOnlyDictionary<string, string>? branches = null;
        // #434: the deliverables as declared, before the fire set narrows
        // package.Results — the born-Failed record lists every one of them.
        var declaredResults = package.Results ?? new List<WorkflowResolvedResult>();

        if (!deciding && package.Results is { Count: > 0 })
        {
            var fireSet = DecideFireSet(package, inputs.Supplied, classifications: null, startScope);
            skipped = fireSet.Skipped;
            branches = fireSet.Branches;

            if (fireSet.Firing.Count == 0)
            {
                // Knowable before any model call, so nothing is spent. #434:
                // the job is created all the same — born Failed, carrying the
                // deliverables that did not apply and what each wanted — so
                // History holds a row for a submission that produced nothing.
                // The doors keep their messages; the row is what is new.
                _logger.LogWarning(
                    "Rejected job start: no deliverable applies to these inputs. JobId={JobId}, Package={Package}, Declared={Declared}",
                    jobId,
                    package.Ref,
                    skipped.Count);
                var noneApplyDetail = NoneApplyDetail(skipped);

                // #369: authored throughout. Labels and condition literals
                // come from the manifest, and WorkflowResultCondition.Explain
                // prints only what is safe on every surface: a declared enum
                // value, true/false, and a count of entries. A number, a date
                // or a field's value — which v9 conditions may read (#427) —
                // is the patient's and is never printed; the sentence says
                // what was needed and that it was not met.
                return await RecordNoApplicableDeliverableAsync(
                    client, entityId, jobId, appUserId, request, package, inputs, origin, inputOrigins, skipped, noneApplyDetail, macroChoices.Entries);
            }

            if (fireSet.Package.Nodes!.Count < package.Nodes.Count)
            {
                _logger.LogInformation(
                    "Pruned nodes outside the fire set. Package={Package}, Firing={Firing}, Skipped={Skipped}, Dropped={Dropped}",
                    package.Ref,
                    fireSet.Firing.Count,
                    skipped.Count,
                    package.Nodes.Count - fireSet.Package.Nodes.Count);
            }

            package = fireSet.Package;
        }

        IReadOnlyList<IReadOnlyDictionary<string, string>> items;
        IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>>? collectionSets = null;
        IReadOnlyList<ConsultCollectionRoster>? collectionRosters = null;
        IReadOnlyList<string>? unresolvedLoops = null;

        if (deciding)
        {
            // The skeleton is the boundary's: no blocks yet, no fans yet, the
            // count not yet decided. The rail draws the job's nodes from the
            // snapshot and the data-collection rosters ride so a fan it will
            // later run is already drawable.
            items = Array.Empty<IReadOnlyDictionary<string, string>>();
            var skeleton = ResolveSkeleton(package, inputs.Supplied, startScope);
            collectionSets = skeleton.CollectionSets;
            collectionRosters = skeleton.CollectionRosters;
            unresolvedLoops = skeleton.UnresolvedLoops;
        }
        else if (package.Manifest.SpecVersion >= 6)
        {
            var skeleton = ResolveSkeleton(package, inputs.Supplied, startScope);

            // An empty fan produces no items, no blocks, no document — v8's
            // empty-fire-set case wearing different clothes, and recorded the
            // same way: at start, by name, before anything is spent (v9 § 5,
            // #434). Every declared deliverable is the one not produced, for
            // the same reason — the fan feeds them all — unless a condition
            // had already skipped it, in which case its own reason stands.
            if (skeleton.EmptyFanLabels.Count > 0)
            {
                _logger.LogWarning(
                    "Rejected job start: a fanned input has no entries. JobId={JobId}, Package={Package}, Inputs={Inputs}",
                    jobId,
                    package.Ref,
                    string.Join(", ", skeleton.EmptyFanLabels));
                var notProduced = NotProducedByEmptyFan(declaredResults, skipped, skeleton.EmptyFanLabels);
                var emptyFanDetail = EmptyFanDetail(skeleton.EmptyFanLabels);

                return await RecordNoApplicableDeliverableAsync(
                    client, entityId, jobId, appUserId, request, package, inputs, origin, inputOrigins, notProduced, emptyFanDetail, macroChoices.Entries);
            }

            items = skeleton.Items;
            collectionSets = skeleton.CollectionSets;
            collectionRosters = skeleton.CollectionRosters;
            unresolvedLoops = skeleton.UnresolvedLoops;
        }
        else
        {
            var collection = WorkflowPackageBlocks.ResolveCollection(package);
            items = collection.Items
                .Select(item => (IReadOnlyDictionary<string, string>)item.Fields)
                .ToList();
        }

        var dataScalars = package.Data?.Scalars;

        var resolvedPackageRef = package.Ref;
        // The per-section step list is the forEach chain, in manifest order — the
        // display/progress skeleton the section-prose-step events hang off.
        var sectionSteps = deciding ? null : ChainSteps(package);
        var derivedEdges = DeriveEdges(package);
        // v26 (#1154): the flow nodes, for their rows and their bodies' fans.
        var flows = FlowsOf(package);
        // v26 (#1155): the deliverables each node reads, for the render.
        var nodeDeliverableReads = NodeDeliverableReads(package);
        // v25 (B4 #1003): the formats catalogue a node resolves against - the
        // package's own stamped version at 25, else the engine's pin, whose
        // generic custom agent a 22-24 custom-schema node now runs on.
        // v26 (#1157): the texts as a render reads them (a format or schema file
        // is byte-identical in both maps) and the macros with their header facts.
        var nodes = package.Nodes.Select(node => DescribeNode(node, package.SchemaContracts, package.ContractAgents, package.TextFiles, package.EffectiveManifest.Macros, package.Formats ?? _formats, package.Stamp?.Formats, derivedEdges?.GetValueOrDefault(node.Id), inputs.Effective, package.Manifest, flows, branches?.GetValueOrDefault(node.Id), nodeDeliverableReads?.GetValueOrDefault(node.Id), collectionSets)).ToList();

        // Provenance: identify the artifacts and input that produce this consult.
        // v5/v6: the hash covers the draft only (definition version 2). v7: the
        // supplied input map (definition version 3 — absent optional inputs
        // omitted). Sections are package content, covered by the
        // workflowPackage ref; agent identities are covered by catalogRef — the
        // record stores refs, not copies (#105).
        // See docs/customizable-workflow/provenance.md.
        // Five definitions. v10 hashes the map recursed (definition 6, the
        // same bytes as 5 for a map with no nesting — v10 § 8). v9 hashes the
        // STRUCTURED map — field ids sorted, arrays in the caller's order,
        // UTF-8 as-is (package-format-v9-design.md § 8). v8 hashes the typed
        // map, so a boolean hashes as `true` and not as `"true"` (v8 § 6). v7
        // keeps hashing canonical strings; v5/v6 keep the draft-only
        // definition. Never compared across versions.
        //
        // The `>= 8` arm is the one #422 exists for: before the `>= 9` arm
        // above it, a v9 job would have been hashed by definition 4 and
        // stamped 4, with nothing erroring. Definition 4 now refuses
        // structure, so a gate that slips again fails the start instead.
        var specVersion = package.Manifest.SpecVersion;
        var (effectiveInputHash, effectiveInputHashVersion) = EffectiveInputHashOf(specVersion, request, inputs);

        // Only v8 has types, and only the non-text ones are worth carrying:
        // null here means a v5-v7 job's payload is byte-identical to before.
        var declaredInputTypes = specVersion >= 8
            ? package.Manifest.Inputs?
                .Where(input => WorkflowInputTypes.Of(input) != WorkflowInputTypes.Text)
                .ToDictionary(input => input.Id, WorkflowInputTypes.Of, StringComparer.Ordinal)
            : null;

        if (declaredInputTypes is { Count: 0 })
        {
            declaredInputTypes = null;
        }

        // v12 #631 (§ 14): a non-deciding job judges its macro whens here,
        // at start, with the supplied inputs — the boundary never runs for
        // it. A deciding job's whens wait for the boundary, where the
        // classifier answers are in hand; its starter descriptors are
        // superseded by the decision's either way.
        var excludedMacros = new List<ConsultExcludedMacro>();
        var deliverableReads = DeliverableReads(package);
        // v26 (#1155): the deliverables each deliverable's macros read.
        var deliverableDeliverableReads = DeliverableDeliverableReads(package);
        var resultDescriptors = package.Results?
            .Select(result =>
            {
                var whenKept = result.Macros;
                var whenPlacements = result.MacroPlacements;

                if (!deciding)
                {
                    var judged = DecidePlacementWhens(result, inputs.Supplied, classifications: null, startScope);
                    whenKept = judged.Macros;
                    whenPlacements = judged.Placements;
                    excludedMacros.AddRange(judged.Excluded);
                }

                return DescribeResult(result, whenKept, whenPlacements, macroChoices.Resolved, deliverableReads?.GetValueOrDefault(result.Id), deliverableDeliverableReads?.GetValueOrDefault(result.Id));
            })
            .ToList();

        // v11 #513: the macro templates and the account's display name,
        // snapshotted at start — what was promised when the job was submitted,
        // not what the package or profile says when it wakes. Null unless the
        // package declares macros, so every pre-v11 payload writes the bytes
        // it always wrote, and no macro-less start pays the table read.
        IReadOnlyDictionary<string, string>? macroTexts = null;
        string? profileName = null;
        if (package.EffectiveManifest.Macros is { Count: > 0 } macroSpecs)
        {
            // v26 (#1157): the bodies — a header is a string the model never
            // sees; a folder entry (#1182) is no text.
            macroTexts = macroSpecs
                .Where(macro => !macro.File.EndsWith('/'))
                .ToDictionary(
                    macro => macro.Id,
                    macro => package.TextOf(macro.File),
                    StringComparer.Ordinal);
            profileName = await _accounts.GetDisplayNameAsync(appUserId, cancellationToken);
        }

        // #557: the account's kind — which text container the outputs blob
        // lands in. Read unconditionally: every completed job writes one.
        var accountKind = await _accounts.GetAccountKindAsync(appUserId, cancellationToken);

        // #547: the held inputs — the effective map, exactly what will run,
        // and each supplied value's typed wire form (what a rerun resubmits) —
        // written before the orchestration is scheduled. A storage blip never
        // refuses a start: the job runs unheld and a rerun later refuses by
        // name. v5/v6 jobs carry no effective map and are not held.
        ConsultInputsBlobPointer? inputsBlob = null;
        if (inputs.Effective != null)
        {
            try
            {
                inputsBlob = await _inputsBlobs.WriteAsync(
                    accountKind, appUserId, jobId,
                    new JobInputsPayload(JobInputsPayload.CurrentVersion, inputs.Effective, SuppliedCarrier(inputs.Supplied)),
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Inputs blob not written; the run proceeds unheld. JobId={JobId}", jobId);
            }
        }

        // #546: the lineage edges, inverted — one row per copied element and
        // one per replay, keyed by the source so its History can say "used
        // by". Best-effort like the hold above: a storage blip never refuses
        // a start, and the consumer's own origins remain the truth this
        // index merely projects.
        var lineageLinks = LinksFrom(jobId, appUserId, inputOrigins, origin.RerunOfJobId, DateTimeOffset.UtcNow);
        if (lineageLinks.Count > 0)
        {
            try
            {
                await _links.WriteAsync(lineageLinks, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Lineage links not written; the run proceeds. JobId={JobId}", jobId);
            }
        }

        // v11 #516: the chosen signature block, snapshotted at start — what
        // was promised when the job was submitted, through both doors. Only
        // a package that marks a deliverable signed pays the table read; no
        // chosen block travels as the flag without a snapshot, which the
        // engine records as produced unsigned.
        ConsultSignatureSnapshot? signatureSnapshot = null;
        // v12 #620 (§ 5): the gate widens — a referenced macro carrying
        // {{profile:signature}} needs the block too. The orphan rule means
        // every declared macro is referenced, and the token is refused in
        // optional macros, so scanning the snapshotted templates is exact.
        var signatureTokenCarried = macroTexts?.Values
            .Any(WorkflowMacroPlaceholders.CarriesSignatureToken) == true;
        // v25 (B8 #1027): at 25 the carrier is a macro text reading
        // profile.signature (the walk's fact), placed on a deliverable.
        if (!signatureTokenCarried && IsAt25(package) && package.SourceFiles is not null)
        {
            var signatureReaders = WorkflowDerivedEdges.SignatureReaders(package.Manifest, package.SourceFiles, package.Formats);
            signatureTokenCarried = package.Results?.Any(result => result.MacroPlacements?.Any(p => p.At != null && signatureReaders.Contains(p.Id)) == true) == true;
        }

        if (package.Results?.Any(result => result.Signature == true) == true || signatureTokenCarried)
        {
            var signatureSetting = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.ProfileSignatures, cancellationToken);
            var chosen = SignatureBlocks.Chosen(SignatureBlocks.Parse(signatureSetting?.Value));
            if (chosen != null)
            {
                signatureSnapshot = new ConsultSignatureSnapshot(
                    chosen.Id,
                    chosen.Text,
                    chosen.UpdatedAtUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }
        }

        await client.Entities.SignalEntityAsync(
            entityId,
            nameof(ConsultGenerationJobEntity.Initialize),
            new ConsultGenerationJobInitialize(
                jobId,
                appUserId,
                items,
                resolvedPackageRef,
                effectiveInputHash,
                sectionSteps,
                nodes,
                EffectiveInputHashVersion: effectiveInputHashVersion,
                Source: origin.Source,
                ScheduledAtUtc: request.ScheduledAtUtc,
                InputDocumentOrigins: inputOrigins,
                ResolvedInputTypes: inputs.ResolvedInputTypes,
                // #802: the short-input acknowledgements this job honoured.
                AcknowledgedShortInputs: acknowledgedShort.Count > 0 ? acknowledgedShort : null,
                SkippedDocuments: skipped.Count > 0 ? skipped : null,
                Collections: collectionRosters,
                // v29 (#1303): the loops whose count is not yet known.
                UnresolvedLoops: unresolvedLoops,
                // #373: what the manifest was written against, recorded rather
                // than resolved later — a fork lives in the private registry
                // that nothing outside can read, and a pin can be re-pointed.
                PackageSpecVersion: specVersion,
                // #432: and its title, as the pinned manifest carries it.
                PackageTitle: package.Manifest.Title,
                // #453: and its tags.
                PackageTags: package.Manifest.Tags,
                // v10 (#496): by name, last — a package without a classifier
                // leaves it null and writes the bytes it always wrote.
                Deciding: deciding ? true : null,
                // #547: where the held inputs live; null when unheld.
                InputsBlob: inputsBlob,
                // #582: the source's hashes when this is a rerun.
                RerunBaseline: origin.RerunBaseline,
                // v12 #618: the optional-macro resolutions, for the record.
                MacroChoices: macroChoices.Entries,
                // v12 #631 (§ 14): the when-excluded macros of a job decided
                // at start; a deciding job's ride the boundary's signal.
                ExcludedMacros: excludedMacros.Count > 0 ? excludedMacros : null));

        var terminology = await _terminology.GetAsync(cancellationToken);
        var orchestrationInput = new ConsultGenerationOrchestrationInput(
                request,
                appUserId,
                resolvedPackageRef,
                effectiveInputHash,
                sectionSteps,
                nodes,
                package.ResultNodeId,
                items,
                dataScalars,
                EffectiveInputHashVersion: effectiveInputHashVersion,
                InputTypes: declaredInputTypes,
                SkippedDocuments: skipped.Count > 0 ? skipped : null,
                // #923 phase 2: the record stamps the catalog the package actually
                // resolved against (its own stamped version), not the global pin.
                CatalogRef: package.CatalogRef ?? _catalog.ResolvedRef,
                Collections: collectionSets,
                // v25 (B2 #1001): the formats catalogue the package resolved against (its stamp's, else the global pin).
                FormatsRef: package.FormatsRef ?? _formats.ResolvedRef,
                // v25 (#1038): the deciding stage's frontier — what the gating whens read.
                DecidingNodes: deciding && gatingReads is { Count: > 0 } ? gatingReads.Order(StringComparer.Ordinal).ToList() : null,
                // v29 (#1303): the loops over a node's value, resolved as their sources complete.
                UnresolvedLoops: unresolvedLoops,
                // v29 (#1304): the folder items decided once the nodes their if reads complete.
                ItemGates: NodeGatedItems(package) is { Count: > 0 } itemGates ? itemGates : null,
                // v29 (#1305): the engine's at-29 rules read it.
                PackageSpecVersion: package.Manifest.SpecVersion,
                Source: origin.Source,
                ReplyToAddress: origin.ReplyToAddress,
                Results: resultDescriptors,
                Inputs: inputs.Effective,
                InputDocumentOrigins: inputOrigins,
                // #398: the rules this job's package is read by, and the contract
                // its record conforms to — the versions this build was built
                // against, as Public/Engine attests them.
                PackageFormatRef: EngineAttestation.RefOf(EngineAttestation.PackageFormatRegistry, _engine.PackageFormat),
                ProvenanceRef: EngineAttestation.RefOf(EngineAttestation.ProvenanceRegistry, _engine.Provenance),
                // #403: the edition the terminology server had loaded, and its build.
                Terminology: terminology?.Terminology,
                TerminologyServerRef: terminology?.ServerRef,
                TerminologyServerRelease: terminology?.ServerRelease,
                // v10 (#496): the boundary's inputs, only when there is one.
                Deciding: deciding ? true : null,
                // v23 (#955): the orchestrator also needs the typed supplied map to
                // judge a node macro's `when` at dispatch, so carry it when a
                // deciding boundary needs it OR the package declares node macros.
                SuppliedInputs: (deciding || package.Nodes.Any(node => node.Macros is { Count: > 0 }))
                    ? SuppliedCarrier(inputs.Supplied)
                    : null,
                // #514: where this runs and what runs it, as Public/Engine attests.
                ApiHost: _engine.ApiHost,
                EngineCommit: _engine.Commit,
                EngineRelease: _engine.Release,
                // #518: the choice made at start; the reply leg reads only this.
                EmailRequested: origin.EmailRequested,
                // v11 #513: the expansion facts assembly needs, when macros are declared.
                MacroTexts: macroTexts,
                ProfileName: profileName,
                // v11 #516: the chosen signature as of this start, when the
                // package marks a deliverable signed.
                Signature: signatureSnapshot,
                // #557: the outputs container's kind.
                AccountKind: accountKind,
                // v12 #618: the resolved choices the deciding boundary
                // filters descriptors with.
                MacroChoices: macroChoices.Resolved,
                // #1503 (D9): this build drains; the orchestration checks the drain after its schedule wait.
                DrainAware: true);

        // #1503 (part 09 § 3.6; D9): during a drain the job is recorded as above and waits, parked; the door still answers with its id.
        if (await EngineDrainJobs.ParkIfDrainingAsync(_drain, client, jobId, nameof(ConsultGenerationOrchestrator), orchestrationInput, accountKind, _logger, cancellationToken))
        {
            return new ConsultGenerationJobStartOutcome(jobId);
        }

        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(ConsultGenerationOrchestrator),
            orchestrationInput,
            new StartOrchestrationOptions { InstanceId = jobId },
            cancellationToken);

        _logger.LogInformation(
            "Consult generation job started. JobId={JobId}, Source={Source}, BlockCount={BlockCount}",
            instanceId,
            origin.Source,
            items.Count);

        return new ConsultGenerationJobStartOutcome(instanceId);
    }

    /// <summary>
    /// #1503 (specVersion 31): a 31 request's documents read as today's start reads them — the account's OCR and
    /// speech-to-text gates, the door's wait — against <paramref name="manifest"/>, the plan's inputs. #1509 (area 12,
    /// R2): its references first, as today's start reads them and in its order (<see cref="ResolveInputRefsAsync(DurableEntityClient, IJobOutputsBlobStore, RecordReads, ConsultGenerationRequest, string, IReadOnlyDictionary{string, DeclaredInput31}, CancellationToken)"/>,
    /// then <see cref="VerifyInputFormRefsAsync(ConsultGenerationRequest, IReadOnlyDictionary{string, DeclaredInput31}, string, CancellationToken)"/> and
    /// <see cref="VerifyInputFormFiles(ConsultGenerationRequest, IReadOnlyDictionary{string, DeclaredInput31})"/>): each fills
    /// its input in the request's <c>Inputs</c>, an earlier run's elements combined with typed rows and documents at their
    /// positions, and the earlier runs' origins join the documents'. A refusal is today's, outcome and words, with no
    /// sender-safe sentence, as today's start answers it, and is logged here, once, as what it refused.
    /// </summary>
    private async Task<InputFileExtraction> ExtractFor31Async(
        DurableEntityClient entities, ConsultGenerationRequest request, WorkflowPackageManifest manifest, ConsultGenerationJobOrigin origin, string appUserId,
        CancellationToken cancellationToken)
    {
        var declared = DeclaredInput31.Of(manifest);
        var resolution = await ResolveInputRefsAsync(
            entities, _outputsBlobs, new RecordReads(_recordRows, _recordBlobs, _accounts), request, appUserId, declared, cancellationToken);
        if (resolution.Error != null)
        {
            _logger.LogWarning("Rejected 31 job start: a previous-run reference was refused. Kind={Kind}", resolution.ErrorKind);
            return new InputFileExtraction(request, null, resolution.Error, null, resolution.ErrorKind);
        }

        request = resolution.Request;
        var formVerification = await VerifyInputFormRefsAsync(request, declared, appUserId, cancellationToken);
        if (formVerification.Error != null)
        {
            _logger.LogWarning("Rejected 31 job start: a form-response reference was refused. Kind={Kind}", formVerification.ErrorKind);
            return new InputFileExtraction(request, null, formVerification.Error, null, formVerification.ErrorKind!.Value);
        }

        request = WithValues(request, formVerification.Values) with { InputFormRefs = null };
        var formFileVerification = VerifyInputFormFiles(request, declared);
        if (formFileVerification.Error != null)
        {
            _logger.LogWarning("Rejected 31 job start: a questionnaire file was refused. Kind={Kind}", formFileVerification.ErrorKind);
            return new InputFileExtraction(request, null, formFileVerification.Error, null, formFileVerification.ErrorKind!.Value);
        }

        request = WithValues(request, formFileVerification.Values) with { InputFormFiles = null };

        // As today's start: a standalone reference and a form-filled id are excluded from the combine; a reference beside
        // typed rows or documents rides in RefGroups and is combined, at its position, by the extraction.
        var refResolvedIds = (resolution.Origins?.Keys ?? Enumerable.Empty<string>())
            .Concat(formVerification.Refs?.Keys ?? Enumerable.Empty<string>())
            .Concat(formFileVerification.FileHashes?.Keys ?? Enumerable.Empty<string>())
            .ToHashSet(StringComparer.Ordinal);

        var ocrGate = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.OcrConfidenceGate, cancellationToken);
        var ocrMin = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.OcrMinConfidence, cancellationToken);
        var sttGate = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.SttConfidenceGate, cancellationToken);
        var sttMin = await _settingsStore.GetAsync(appUserId, AccountSettingKeys.SttMinConfidence, cancellationToken);
        var extraction = await ExtractInputFilesAsync(
            request, manifest, GateWaitFor(origin), _ocr, OcrConfidenceSettings.EffectiveMinConfidence(ocrGate?.Value, ocrMin?.Value), cancellationToken,
            refResolvedIds.Count > 0 ? refResolvedIds : null, resolution.RefGroups,
            speechToText: _speechToText, sttMinConfidence: SttConfidenceSettings.EffectiveMinConfidence(sttGate?.Value, sttMin?.Value));
        if (extraction.Error != null)
        {
            _logger.LogWarning("Rejected 31 job start: attached documents were refused. Kind={Kind}, Outcome={Outcome}", extraction.ErrorKind, extraction.Outcome);
            return extraction;
        }

        return extraction with { Origins = MergeOrigins(resolution.Origins, extraction.Origins, refResolvedIds) };
    }

    /// <summary><paramref name="request"/> with <paramref name="values"/> written into its <c>Inputs</c>, by id.</summary>
    private static ConsultGenerationRequest WithValues(ConsultGenerationRequest request, IReadOnlyDictionary<string, ConsultInputValue>? values)
    {
        if (values is not { Count: > 0 })
            return request;
        var inputs = request.Inputs is { Count: > 0 } given
            ? new Dictionary<string, ConsultInputValue>(given, StringComparer.Ordinal)
            : new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);
        foreach (var (id, value) in values)
            inputs[id] = value;
        return request with { Inputs = inputs };
    }

    /// <summary>
    /// #1509 (specVersion 31, area 12; R2): what a 31 start's references are read against, of one input of the plan: its
    /// id, whether its format is an array of a text format, and whether its channel is <c>form</c> (part 02 § 8.3: an
    /// object). Today's resolvers read these of a <see cref="WorkflowPackageManifest"/>; a 31 plan has no 5–30 declaration.
    /// </summary>
    internal sealed record DeclaredInput31(string Id, bool ArrayOfText, bool FormChannel)
    {
        /// <summary>Each input of <paramref name="manifest"/> (the plan's, as <c>V31JobStarter.ManifestOf</c> makes it), by id.</summary>
        internal static IReadOnlyDictionary<string, DeclaredInput31> Of(WorkflowPackageManifest manifest) =>
            (manifest.Inputs ?? []).ToDictionary(
                input => input.Id,
                input => new DeclaredInput31(
                    input.Id,
                    WorkflowInputTypes.Of(input) == WorkflowInputTypes.Array && WorkflowInputTypes.ElementTypeOf(input) == WorkflowInputTypes.Text,
                    input.ExpectedContent == WorkflowExpectedContent.Form),
                StringComparer.Ordinal);
    }

    /// <summary>
    /// The provenance hash and its definition version for a request under a
    /// package of this specVersion. One function, because the job that is born
    /// Failed (#434) records the same hash the job that runs would have.
    /// </summary>
    internal static (string Hash, int Version) EffectiveInputHashOf(
        int specVersion,
        ConsultGenerationRequest request,
        EffectiveInputsResolution inputs)
    {
        var hash = specVersion switch
        {
            >= 10 => ConsultGenerationProvenance.ComputeNestedInputsHash(inputs.Supplied!),
            >= 9 => ConsultGenerationProvenance.ComputeStructuredInputsHash(inputs.Supplied!),
            >= 8 => ConsultGenerationProvenance.ComputeTypedInputsHash(inputs.Supplied!),
            >= 7 => ConsultGenerationProvenance.ComputeDeclaredInputsHash(
                inputs.Supplied!.ToDictionary(pair => pair.Key, pair => pair.Value.Canonical, StringComparer.Ordinal)),
            _ => ConsultGenerationProvenance.ComputeDraftOnlyHash(request)
        };

        var version = specVersion switch
        {
            >= 10 => ConsultGenerationProvenance.NestedInputsHashVersion,
            >= 9 => ConsultGenerationProvenance.StructuredInputsHashVersion,
            >= 8 => ConsultGenerationProvenance.TypedInputsHashVersion,
            >= 7 => ConsultGenerationProvenance.DeclaredInputsHashVersion,
            _ => 2
        };

        return (hash, version);
    }

    /// <summary>The fire set, decided once: the results that hold, the rest with each condition's sentence, the nodes pruned to the firing closure (#355). v26 (#1154): the branch each if/case node took, by flow node id — null below 26.</summary>
    internal sealed record FireSetDecision(WorkflowPackage Package, List<WorkflowResolvedResult> Firing, List<ConsultSkippedDocument> Skipped, IReadOnlyDictionary<string, string>? Branches = null);

    /// <summary>
    /// The one code path that decides a fire set — at start (v8) or at the
    /// boundary (v10 § 5), over the supplied inputs and, at the boundary, the
    /// classifiers' answers. Pure over its arguments.
    /// </summary>
    internal static FireSetDecision DecideFireSet(
        WorkflowPackage package,
        IReadOnlyDictionary<string, ConsultInputValue>? supplied,
        IReadOnlyDictionary<string, string>? classifications,
        // v25 (#1038): the render scope a 25 when is judged over — required at
        // 25 (the engine never judges a 25 package bare), null below.
        ConsultConditionScope? scope = null)
    {
        if (scope is null && IsAt25(package))
        {
            throw new InvalidOperationException($"Package {package.Ref} is at specVersion 25; its conditions are judged over a render scope, and none was given.");
        }

        var firing = new List<WorkflowResolvedResult>();
        var skipped = new List<ConsultSkippedDocument>();

        // v18 (#822): a node's own when gates it. A gated-out CONTENT node
        // holes every deliverable whose closure reaches it (cascade-skip); a
        // gated-out CHECK simply does not run (dropped from the check roots
        // below) and its deliverable still fires. A classifier never carries a
        // when (the validator refuses it), so `gated` never holds one.
        var nodes = package.Nodes ?? new List<WorkflowNodeSpec>();
        var gated = new HashSet<string>(StringComparer.Ordinal);
        // The reason a gated node's when gives — the ≤24 explainer's sentence, or
        // (#1038) the 25 fixed form — for the cascade below.
        var gatedReason = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var node in nodes)
        {
            if (node.When is null)
            {
                continue;
            }

            if (scope is not null)
            {
                // v25 (#1038): judged over the render scope; a when the validator
                // did not promise is loud, never a silent "no gate".
                if (scope.Holds($"Node '{node.Id}' condition", node.When))
                {
                    continue;
                }

                gated.Add(node.Id);
                gatedReason[node.Id] = ConsultConditionScope.Reason(node.When);
                continue;
            }

            // The stored package was validated at publish, so its when parses;
            // an unparseable one is treated as no gate rather than throwing.
            if (!WorkflowResultConditions.TryParseExpression(node.When, out var when, out _)
                || when is null
                || WorkflowResultConditions.Holds(when, supplied, classifications))
            {
                continue;
            }

            gated.Add(node.Id);
            gatedReason[node.Id] = WorkflowResultConditions.Explain(when, supplied, classifications);
        }

        var gatedContent = new HashSet<string>(
            nodes.Where(node => gated.Contains(node.Id) && !WorkflowNodeRoles.IsCheckOf(node, package))
                .Select(node => node.Id),
            StringComparer.Ordinal);
        // v25 (B3 #1002): a template's reads are edges too — the cascade and
        // the prune below see them through the validator's own walk.
        var derived = DeriveEdges(package);
        var edges = WorkflowNodeClosure.Edges(nodes, derived).ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        // v26 (#1154, design § 1): an if/case node is decided here, where a 25
        // node's when was — at start when its expression reads inputs and run
        // facts, at the boundary when it reads a node's value or the profile
        // (its reads are gating reads, so stage one ran them). The untaken
        // bodies are PRUNED — a set of their own, never `gated`, so the cascade
        // below does not fire on them; the flow node's row stays and carries
        // the branch. A flow node's derived edges are its decision's reads;
        // its bodies join the map here, the taken body only, so the prune keeps
        // what runs and drops what the decision excluded. A loop's body joins
        // whole: a loop is never decided. The record names a pruned node by its
        // flow row's body and branch alone — never a descriptor of its own: the
        // served nodes are the run graph (#1223, provenance v2026.10.9).
        var flows = FlowsOf(package);
        var branches = new Dictionary<string, string>(StringComparer.Ordinal);
        var pruned = new HashSet<string>(StringComparer.Ordinal);
        var skippedFlows = new HashSet<string>(StringComparer.Ordinal);
        foreach (var flow in flows.Flows.Values)
        {
            IEnumerable<string> kept;
            // v27 (#1235, design § 5): an if/case INSIDE a loop is decided once
            // per item by the engine — nothing here: every body kept, no branch,
            // nothing pruned; its edge to its bodies closes the reachable set.
            // v30 (#1342): a while repeats its body; it is never decided here either.
            if (flow.Kind is WorkflowFlowNodes.Kind.For or WorkflowFlowNodes.Kind.While || flows.IsInner(flow.Node.Id))
            {
                kept = flow.BodyNodeIds;
            }
            else
            {
                var outcome = scope!.Decide(flow);
                branches[flow.Node.Id] = outcome.Branch;
                kept = outcome.Taken?.Nodes ?? Array.Empty<string>();
                if (outcome.Skipped)
                {
                    skippedFlows.Add(flow.Node.Id);
                }

                pruned.UnionWith(flow.BodyNodeIds.Except(kept, StringComparer.Ordinal));
            }

            var targets = edges.TryGetValue(flow.Node.Id, out var existing) ? existing : edges[flow.Node.Id] = new HashSet<string>(StringComparer.Ordinal);
            targets.UnionWith(kept);
        }

        // v25 (B8 #1027): a deliverable's placed macros read nodes too — the
        // deliverable's own edges, rooted beside its aggregator. v26 (#1154):
        // rooted at its sources, where it names them.
        var deliverableReads = DeliverableReads(package);
        IEnumerable<string> RootsOf(WorkflowResolvedResult result) =>
            (result.Sources is { Count: > 0 } sources ? sources : new[] { result.NodeId })
                .Concat(deliverableReads?.GetValueOrDefault(result.Id) ?? (IEnumerable<string>)Array.Empty<string>());

        foreach (var result in package.Results ?? new List<WorkflowResolvedResult>())
        {
            // v25 (#1038): a 25 deliverable's when rides as text and is judged over the scope.
            if (scope is not null && result.When is { } resultWhen)
            {
                if (!scope.Holds($"Deliverable '{result.Id}' condition", resultWhen))
                {
                    skipped.Add(new ConsultSkippedDocument(result.Id, result.Label, ConsultConditionScope.Reason(resultWhen)));
                    continue;
                }
            }
            else if (!WorkflowResultConditions.Holds(result.Condition, supplied, classifications))
            {
                skipped.Add(new ConsultSkippedDocument(
                    result.Id,
                    result.Label,
                    WorkflowResultConditions.Explain(result.Condition!, supplied, classifications)));
                continue;
            }

            // v26 (#1154, design § 1.3, § 10): a deliverable whose source took
            // no branch is skipped with the reason naming the branch.
            if (skippedFlows.Count > 0 && result.Sources?.FirstOrDefault(skippedFlows.Contains) is { } noneFlow)
            {
                skipped.Add(new ConsultSkippedDocument(result.Id, result.Label, $"source node.{noneFlow} took no branch"));
                continue;
            }

            // Cascade: a gated content node the deliverable transitively
            // consumes would leave a hole, so the deliverable itself is skipped.
            // Checks are not reachable from a result node (of/in point
            // check→operand), so they never trip this.
            if (gatedContent.Count > 0
                && WorkflowNodeClosure.Reachable(RootsOf(result), edges)
                    .FirstOrDefault(id => gatedContent.Contains(id)) is { } holed)
            {
                skipped.Add(new ConsultSkippedDocument(
                    result.Id,
                    result.Label,
                    $"needs node '{holed}', which {gatedReason[holed]}"));
                continue;
            }

            firing.Add(result);
        }

        if (firing.Count == 0)
        {
            return new FireSetDecision(package, firing, skipped, branches.Count > 0 ? branches : null);
        }

        var narrowed = package with { Results = firing };

        // #355: the fire set decides which NODES run, not only which
        // deliverables assemble. Gated on a skip having happened. With nothing
        // skipped the closure is the identity — the validator requires every
        // node to reach some result — so v5-v7 and every all-firing v8 job
        // keeps a byte-identical durable payload by control flow rather than by
        // an argument, and a package that slipped past that rule still runs its
        // orphan node loudly instead of having it silently pruned away. v10: a
        // classifier reaches no result and is kept — its value was the decision.
        // v18 (#822): also prune when a node was gated even if no deliverable
        // was skipped — a gated check must be dropped, and any node that fed
        // only it becomes an orphan the closure removes.
        if (skipped.Count > 0 || gated.Count > 0 || pruned.Count > 0)
        {
            // v12 #624: a check chain hangs OFF the firing result rather than
            // feeding it (of/in edges point check → operands), so the walk
            // must also root at the checks the FIRING results name — and only
            // those: skip stays skip, and a when-excluded deliverable never
            // runs its check. v18: a gated-out check drops from the roots, so
            // it does not run and the nodes that fed only it prune away.
            var checkRoots = firing
                .Select(result => result.Check)
                .Where(check => check != null)
                .Select(check => ConsultCheckRefs.NodeIdOf(check!))
                .Where(check => !gated.Contains(check));
            // v26 (#1154): the map with the taken bodies attached (above) — a
            // loop's body is reachable through the loop a deliverable sources.
            var reachable = WorkflowNodeClosure.Reachable(firing.SelectMany(RootsOf).Concat(checkRoots), edges);
            var live = narrowed.Nodes!
                .Where(node => (reachable.Contains(node.Id) || WorkflowNodeRoles.IsClassifierOf(node, package)) && !gated.Contains(node.Id) && !pruned.Contains(node.Id))
                .ToList();
            narrowed = narrowed with { Nodes = live };
        }

        return new FireSetDecision(narrowed, firing, skipped, branches.Count > 0 ? branches : null);
    }

    /// <summary>
    /// v25 (B3 #1002, design § 4): every snippet folder, keyed by folder id,
    /// its items settled once by their input-only <c>when</c> — the set a fan
    /// runs over and a template iterates. The stored package was validated at
    /// publish, so a when parses; an unparseable one keeps the item.
    /// </summary>
    internal static Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>> SettledFolders(
        WorkflowPackage package,
        IReadOnlyDictionary<string, ConsultInputValue>? supplied,
        // v25 (#1038): the folder-less scope a 25 item's when (inputs only) is judged over.
        ConsultConditionScope? scope = null)
    {
        // v29 (#1304, design § 3.2): an item whose if reads a node is KEPT here —
        // it has no value to read at start — and decided by the engine once that
        // node completes; the count is kept either way.
        var nodeGated = NodeGatedItems(package);

        return (package.Data?.Collections ?? new Dictionary<string, WorkflowDataCollection>())
            .ToDictionary(
                entry => entry.Key,
                entry => (IReadOnlyList<IReadOnlyDictionary<string, string>>)entry.Value.Items
                    // v26 (#1154, design § 2.1): the gate keyed `if`, judged with
                    // the item in hand (the rule allows inputs and item.id). #1179:
                    // the ONE judgement of an item's gate — the render reads the
                    // settled set, never re-judges (ConsultGatedScope.JudgeSnippets).
                    .Where(item => nodeGated.GetValueOrDefault(entry.Key)?.ContainsKey(item.Id) == true
                        || (item.If is { } gate
                            ? scope!.WithItem(entry.Key, item).Holds($"Snippet folder '{entry.Key}' item '{item.Id}' if", gate)
                            : item.When is null
                            || (scope is not null
                                ? scope.Holds($"Snippet folder '{entry.Key}' item '{item.Id}' condition", item.When)
                                : !WorkflowResultConditions.TryParseExpression(item.When, out var when, out _)
                                    || when is null
                                    || WorkflowResultConditions.Holds(when, supplied))))
                    .Select(item => (IReadOnlyDictionary<string, string>)item.Fields)
                    .ToList(),
                StringComparer.Ordinal);
    }

    /// <summary>
    /// v29 (#1304): the folder items gated on a node — folder → item → the nodes
    /// its if reads; empty below 29 and for a package with none.
    /// </summary>
    internal static IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>> NodeGatedItems(WorkflowPackage package) =>
        package.Manifest.SpecVersion >= 29 && package.SourceFiles is not null
            ? WorkflowDerivedEdges.WalkOf(package.Manifest, package.SourceFiles, package.Formats).NodeGatedItems()
            : new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>(StringComparer.Ordinal);

    /// <summary>The block skeleton and the fans of a resolved (narrowed, pruned) package over the supplied inputs.</summary>
    internal sealed record SkeletonResolution(
        IReadOnlyList<IReadOnlyDictionary<string, string>> Items,
        IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>> CollectionSets,
        IReadOnlyList<ConsultCollectionRoster> CollectionRosters,
        IReadOnlyList<string> EmptyFanLabels,
        // v29 (#1303, design § 1.1): the loops over a node's value — no blocks
        // and no roster yet; each settles once, when its source completes.
        IReadOnlyList<string>? UnresolvedLoops = null);

    internal static SkeletonResolution ResolveSkeleton(WorkflowPackage package, IReadOnlyDictionary<string, ConsultInputValue>? supplied, ConsultConditionScope? scope = null)
    {
        // v9 (#426): a fan over a caller-supplied array. Its items come from
        // the request — one per element, ids the engine mints — keyed by the
        // literal forEach string, which is what the orchestrator's
        // CollectionIdOf already yields for a non-data source and what the
        // rail matches a roster by. The supplied map is the typed one, so an
        // array of objects fans its elements as carriers.
        var inputsById = (package.Manifest.Inputs ?? new List<WorkflowInputSpec>())
            .ToDictionary(input => input.Id, StringComparer.Ordinal);
        // v26 (#1154): a loop over an array input is the fan, keyed by its
        // collection as a 25 forEach spelled it.
        var inputFans = package.Nodes
            .Where(node => WorkflowInputFans.IsInputFan(node.ForEach))
            .Select(node => node.ForEach!)
            .Concat(package.Nodes.Select(node => WorkflowFlowNodes.CollectionOf(node.For)).Where(WorkflowInputFans.IsInputFan).Select(c => c!))
            .Distinct(StringComparer.Ordinal)
            .ToDictionary(
                key => key,
                key => WorkflowInputFans.Items(
                    inputsById[WorkflowInputFans.InputIdOf(key)],
                    supplied?.GetValueOrDefault(WorkflowInputFans.InputIdOf(key))),
                StringComparer.Ordinal);

        var emptyFanLabels = inputFans
            .Where(fan => fan.Value.Count == 0)
            .Select(fan => $"'{inputsById[WorkflowInputFans.InputIdOf(fan.Key)].Label}'")
            .ToList();

        // v25 (B3 #1002): the blocks of a snippet fan are the settled items
        // (below), handed to the block resolver by the fan's literal forEach
        // beside the input fans.
        var at25 = IsAt25(package);
        var settledFans = at25
            ? inputFans.Concat(SettledFolders(package, supplied, scope)
                    .Select(folder => new KeyValuePair<string, IReadOnlyList<IReadOnlyDictionary<string, string>>>(
                        WorkflowFanSources.SnippetPrefix + folder.Key, folder.Value)))
                .ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal)
            : inputFans;

        IReadOnlyList<IReadOnlyDictionary<string, string>> items = emptyFanLabels.Count > 0
            ? Array.Empty<IReadOnlyDictionary<string, string>>()
            : WorkflowPackageBlocks.Resolve(package, settledFans)
                .Select(block => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["id"] = block.Id,
                    ["name"] = block.Name
                })
                .ToList();

        // v25 (B3 #1002, design § 4): EVERY snippet folder is snapshotted —
        // a template iterates a folder it does not fan — and its effective
        // size is settled here, once, from each item's input-only `when`: the
        // fan's item count stays a start-time scalar, and the render iterates
        // the same set the fan ran. Below 25 only the fanned data collections
        // travel, whole.
        var dataSets = at25
            ? SettledFolders(package, supplied, scope)
            : package.Nodes
                .Where(node => node.ForEach != null && !WorkflowInputFans.IsInputFan(node.ForEach))
                .Select(node => node.ForEach![WorkflowNodeBindingSources.DataPrefix.Length..])
                .Distinct(StringComparer.Ordinal)
                .ToDictionary(
                    collectionId => collectionId,
                    collectionId => (IReadOnlyList<IReadOnlyDictionary<string, string>>)(package.Data?.Collections.GetValueOrDefault(collectionId)
                            ?? throw new InvalidOperationException($"Package {package.Ref} has no data collection '{collectionId}'."))
                        .Items
                        .Select(item => (IReadOnlyDictionary<string, string>)item.Fields)
                        .ToList(),
                    StringComparer.Ordinal);

        var collectionSets = dataSets
            .Concat(inputFans)
            .ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);

        // #361: the same rosters, slimmed to what a run rail needs. The
        // orchestrator's copy above carries every field including content —
        // the whole standards text — and none of that belongs on a status
        // response the client polls.
        var collectionRosters = collectionSets
            .Select(entry => new ConsultCollectionRoster(
                entry.Key,
                entry.Value
                    .Select(item => new ConsultCollectionItem(
                        item.GetValueOrDefault("id", string.Empty),
                        // v26 (#1154): a 26 folder item carries its header's label where a 25 item carried name.
                        item.ContainsKey("id") ? WorkflowPackageBlocks.ItemName(item) : string.Empty))
                    .ToList()))
            .ToList();

        // v30 (#1341, design § 2.3): a loop inside a loop is unresolved at start whatever it
        // iterates — its instances settle per outer item, at run time. None below 30.
        var flows = package.Manifest.SpecVersion >= 30 ? FlowsOf(package) : null;
        var unresolvedLoops = package.Nodes
            .Where(node => WorkflowFlowNodes.IsNodeValueCollection(WorkflowFlowNodes.CollectionOf(node.For))
                || (node.For is not null && flows?.LoopOf(node.Id) is not null))
            .Select(node => node.Id)
            .ToList();

        return new SkeletonResolution(items, collectionSets, collectionRosters, emptyFanLabels, unresolvedLoops.Count > 0 ? unresolvedLoops : null);
    }

    /// <summary>Every declared deliverable as not produced by an empty fan, keeping a condition's own reason where one skipped it first.</summary>
    internal static List<ConsultSkippedDocument> NotProducedByEmptyFan(
        IReadOnlyList<WorkflowResolvedResult> declaredResults,
        IReadOnlyList<ConsultSkippedDocument> skipped,
        IReadOnlyList<string> emptyLabels)
    {
        var fanReason = $"is written from {string.Join(" and ", emptyLabels)}, which has no entries";
        var conditionSkipped = skipped.ToDictionary(document => document.ResultId, StringComparer.Ordinal);
        return declaredResults
            .Select(result => conditionSkipped.TryGetValue(result.Id, out var byCondition)
                ? byCondition
                : new ConsultSkippedDocument(result.Id, result.Label, fanReason))
            .ToList();
    }

    internal static string EmptyFanDetail(IReadOnlyList<string> emptyLabels) =>
        "No document applies to these inputs. "
        + string.Join(" ", emptyLabels.Select(label => $"{label} has no entries, and every document this package produces is written from them."));

    internal static string NoneApplyDetail(IReadOnlyList<ConsultSkippedDocument> notProduced) =>
        "No document applies to these inputs. " + string.Join(" ", notProduced.Select(s => $"'{s.Label}' {s.Reason}."));

    /// <summary>v10 (#496): the supplied values as their wire JSON, for the boundary to read back.</summary>
    internal static IReadOnlyDictionary<string, string>? SuppliedCarrier(IReadOnlyDictionary<string, ConsultInputValue>? supplied) =>
        supplied?.ToDictionary(pair => pair.Key, pair => pair.Value.AsJson(), StringComparer.Ordinal);

    /// <summary>
    /// #434: the one refusal that leaves a row. A well-formed, authorized
    /// request met a package whose conditions produced nothing — not a request
    /// problem (those return before a job exists) but a fact about this
    /// package and these inputs, which the operator will be asked about. The
    /// record is born Failed in one entity signal: no orchestration, nothing
    /// spent. It carries the provenance a run would have (package, hash,
    /// catalog, origins, title) and no skeleton — nothing ran. The outcome
    /// carries BOTH the job id and the error, the only kind that does, so
    /// each door keeps its message and gains the pointer.
    /// </summary>
    private async Task<ConsultGenerationJobStartOutcome> RecordNoApplicableDeliverableAsync(
        DurableTaskClient client,
        EntityInstanceId entityId,
        string jobId,
        string appUserId,
        ConsultGenerationRequest request,
        WorkflowPackage package,
        EffectiveInputsResolution inputs,
        ConsultGenerationJobOrigin origin,
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? inputOrigins,
        IReadOnlyList<ConsultSkippedDocument> notProduced,
        string detail,
        IReadOnlyDictionary<string, ConsultMacroChoice>? macroChoices = null)
    {
        var specVersion = package.Manifest.SpecVersion;
        var (effectiveInputHash, effectiveInputHashVersion) = EffectiveInputHashOf(specVersion, request, inputs);

        // #802: a job born Failed still records the short-input overrides it
        // honoured to get this far — the same fact the started path records.
        var acknowledgedShort = InputContent.AcknowledgedBelowFloor(
            request,
            package.Manifest,
            inputs.Supplied,
            InputContent.MinimumCharacters,
            request.AcknowledgedShortInputs);

        var terminology = await _terminology.GetAsync(CancellationToken.None);
        await client.Entities.SignalEntityAsync(
            entityId,
            nameof(ConsultGenerationJobEntity.RecordStartFailure),
            new ConsultGenerationJobStartFailure(
                new ConsultGenerationJobInitialize(
                    jobId,
                    appUserId,
                    Array.Empty<IReadOnlyDictionary<string, string>>(),
                    package.Ref,
                    effectiveInputHash,
                    EffectiveInputHashVersion: effectiveInputHashVersion,
                    // #923 phase 2: the package's own catalog ref (its stamp's), not the global pin.
                    CatalogRef: package.CatalogRef ?? _catalog.ResolvedRef,
                    FormatsRef: package.FormatsRef ?? _formats.ResolvedRef,
                    Source: origin.Source,
                    ScheduledAtUtc: request.ScheduledAtUtc,
                    SkippedDocuments: notProduced,
                    PackageSpecVersion: specVersion,
                    InputDocumentOrigins: inputOrigins,
                    ResolvedInputTypes: inputs.ResolvedInputTypes,
                    AcknowledgedShortInputs: acknowledgedShort.Count > 0 ? acknowledgedShort : null,
                    PackageTitle: package.Manifest.Title,
                    PackageTags: package.Manifest.Tags,
                    PackageFormatRef: EngineAttestation.RefOf(EngineAttestation.PackageFormatRegistry, _engine.PackageFormat),
                    ProvenanceRef: EngineAttestation.RefOf(EngineAttestation.ProvenanceRegistry, _engine.Provenance),
                    Terminology: terminology?.Terminology,
                    TerminologyServerRef: terminology?.ServerRef,
                    TerminologyServerRelease: terminology?.ServerRelease,
                    ApiHost: _engine.ApiHost,
                    EngineCommit: _engine.Commit,
                    EngineRelease: _engine.Release,
                    // v12 #618: the choices are submission provenance, like
                    // the origins — a job born Failed still records them.
                    MacroChoices: macroChoices),
                detail));

        return new ConsultGenerationJobStartOutcome(
            jobId,
            ConsultGenerationJobStartError.NoApplicableDeliverable,
            detail,
            SenderSafeDetail: detail);
    }

    internal const string ConsultDraftInputId = "consult_draft";

    /// <summary>
    /// Resolves the request's inputs against the package declaration
    /// (package-format-v7.md request contract). v5/v6: only a
    /// consult_draft-only Inputs map is acceptable (folded into the draft by
    /// the caller); v7: the supplied map (or the back-filled legacy draft)
    /// must cover every required declared id and name no undeclared ones.
    /// </summary>
    /// <summary>
    /// The result of turning a request's attached documents into text: the
    /// request with those inputs filled and <see cref="ConsultGenerationRequest.InputFiles"/>
    /// cleared, plus what the server observed about each one.
    /// </summary>
    internal sealed record InputFileExtraction(
        ConsultGenerationRequest Request,
        // #428: per document, positionally.
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? Origins,
        string? Error,
        string? Outcome,
        ConsultGenerationJobStartError ErrorKind = ConsultGenerationJobStartError.InputFileUnreadable,
        // Error when it names only a declared id and fixed prose. Null when
        // the id is one the caller made up.
        string? SenderSafeError = null,
        // #1508 (part 08 § 3.1): the dated OCR model version of each document OCR read, by the document's file hash. Only a
        // 31 start reads it (ExtractionSteps), so no 5–30 origin carries it.
        IReadOnlyDictionary<string, string>? OcrModelVersions = null);

    /// <summary>
    /// Reads every attached document and folds its text into the input map
    /// (#238). One refusal fails the whole start: a consult generated from
    /// the inputs that happened to be readable would be a partial referral
    /// presented as a whole one.
    /// </summary>
    /// <summary>
    /// #241: the wait budget depends on which door this came through, and the
    /// asymmetry is deliberate.
    ///
    /// Every start-failure path in EmailIntakeProcessor moves the message to
    /// the Rejected folder, writes a claim and replies to the sender. There is
    /// no "leave it for the next poll" branch. So a transient <c>busy</c> on
    /// that door would permanently reject a referral and tell a clinician
    /// their document could not be read, which would be false. A background
    /// poller can afford to wait; it cannot afford to be wrong.
    ///
    /// #543: the forms door is the same shape — the held row is its
    /// exactly-once claim, so there is no retry branch there either (a form
    /// carries no files today, but the predicate should say what it means).
    /// </summary>
    internal static TimeSpan GateWaitFor(ConsultGenerationJobOrigin origin) =>
        origin.Source is ConsultGenerationJobSources.Email or ConsultGenerationJobSources.Forms
            ? DocumentExtraction.BackgroundGateWait
            : DocumentExtraction.InteractiveGateWait;

    // #874: the elements a previous-run reference resolved to, kept beside
    // their positional origins so a downstream owner can fold them into a
    // mixed array<text> input (typed rows → documents → previous-run) rather
    // than overwriting the input the way a standalone reference does. #1144:
    // each reference's requested Position rides along (null = append).
    internal sealed record RefGroup(
        IReadOnlyList<ConsultInputValue> Elements,
        IReadOnlyList<ConsultInputOrigin> Origins,
        IReadOnlyList<int?> Positions);

    /// <summary>
    /// #1144: one element of a mixed array&lt;text&gt; input before placement —
    /// its value, its origin and the position the request asked for (null:
    /// append in today's order).
    /// </summary>
    internal readonly record struct PlacedElement(ConsultInputValue Element, ConsultInputOrigin Origin, int? Position);

    /// <summary>
    /// #1144: the one placement rule for a mixed array&lt;text&gt; input. The
    /// combined array has typed.Count + placed.Count slots. An entry WITH a
    /// position is placed in ascending position (stable: documents before
    /// previous-run, list order on ties) at the first free slot at or after it
    /// (clamped to the last slot; none free after it → the last free slot). The
    /// typed rows then fill the remaining free slots in order, followed by the
    /// unpositioned documents and the unpositioned previous-run elements — so a
    /// request carrying no positions at all combines exactly as before (#872/
    /// #874: typed → documents → previous-run), and every element's origin
    /// rides with it to its actual index (the record's origins are positional).
    /// </summary>
    /// <summary>#872: a typed row's positional origin — its text digest, nothing else.</summary>
    internal static ConsultInputOrigin TypedOrigin(ConsultInputValue element) =>
        new(ConsultInputOriginKinds.Typed, null, null, false,
            TextSha256: ConsultGenerationProvenance.Sha256Hex(
                CanonicalText.Normalize(element.HasCanonical ? element.Canonical : element.AsJson())));

    internal static (List<ConsultInputValue> Elements, List<ConsultInputOrigin> Origins) PlaceElements(
        IReadOnlyList<ConsultInputValue> typed,
        IReadOnlyList<PlacedElement> placed)
    {
        var count = typed.Count + placed.Count;
        var slots = new PlacedElement?[count];

        var positioned = placed
            .Select((entry, order) => (entry, order))
            .Where(pair => pair.entry.Position is not null)
            .OrderBy(pair => Math.Clamp(pair.entry.Position!.Value, 0, Math.Max(count - 1, 0)))
            .ThenBy(pair => pair.order)
            .ToList();
        foreach (var (entry, _) in positioned)
        {
            var wanted = Math.Clamp(entry.Position!.Value, 0, Math.Max(count - 1, 0));
            var slot = Array.FindIndex(slots, wanted, s => s is null);
            if (slot < 0)
            {
                slot = Array.FindLastIndex(slots, s => s is null);
            }

            slots[slot] = entry;
        }

        var filler = typed.Select(element => new PlacedElement(element, TypedOrigin(element), null))
            .Concat(placed.Where(entry => entry.Position is null))
            .GetEnumerator();
        for (var i = 0; i < count; i++)
        {
            if (slots[i] is null)
            {
                filler.MoveNext();
                slots[i] = filler.Current;
            }
        }

        return (slots.Select(s => s!.Value.Element).ToList(), slots.Select(s => s!.Value.Origin).ToList());
    }

    internal sealed record InputRefResolution(
        ConsultGenerationRequest Request,
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? Origins,
        string? Error = null,
        ConsultGenerationJobStartError ErrorKind = ConsultGenerationJobStartError.InputRefNotFound,
        // #874: references that share an id with typed rows or documents are
        // NOT written into the value map here — they are combined with those
        // other sources by ExtractInputFilesAsync. A ref that stands alone
        // (its id has neither typed value nor file) keeps writing its value
        // and origin directly, exactly as before, and never appears here.
        IReadOnlyDictionary<string, RefGroup>? RefGroups = null);

    /// <summary>
    /// #510: copy each referenced deliverable's text into its input and record
    /// where it came from. The run must be this account's (a foreign or
    /// unknown id is one answer: not found), completed, still holding its
    /// text, and have the deliverable. The reference itself leaves the
    /// request, as the bytes of a document do. #1543 (ruling 9, D17): a run
    /// of record storage 12 (a 31 job) holds its deliverables in its record,
    /// not in <c>AssembledDocuments</c>: see <see cref="DeliverableOf31Async"/>.
    /// </summary>
    internal static async Task<InputRefResolution> ResolveInputRefsAsync(
        DurableEntityClient entities,
        IJobOutputsBlobStore outputsBlobs,
        RecordReads record,
        ConsultGenerationRequest request,
        string appUserId,
        CancellationToken cancellationToken)
    {
        if (request.InputRefs is not { Count: > 0 })
        {
            return new InputRefResolution(request, null);
        }

        var inputs = request.Inputs is { Count: > 0 }
            ? new Dictionary<string, ConsultInputValue>(request.Inputs, StringComparer.Ordinal)
            : new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);
        var origins = new Dictionary<string, IReadOnlyList<ConsultInputOrigin>>(StringComparer.Ordinal);
        // #874: ids whose reference shares the input with typed rows or
        // documents — deferred to ExtractInputFilesAsync's combine.
        var refGroups = new Dictionary<string, RefGroup>(StringComparer.Ordinal);
        var sources = new Dictionary<string, ConsultGenerationJobState?>(StringComparer.Ordinal);

        foreach (var (id, refs) in request.InputRefs)
        {
            var texts = new List<ConsultInputValue>();
            var inputOrigins = new List<ConsultInputOrigin>();
            // #1144: the positions the request asked for, one per reference.
            var positions = new List<int?>();

            foreach (var reference in refs)
            {
                positions.Add(reference.Position);
                if (!sources.TryGetValue(reference.JobId, out var source))
                {
                    var entity = await entities.GetEntityAsync<ConsultGenerationJobState>(
                        new EntityInstanceId(nameof(ConsultGenerationJobEntity), reference.JobId),
                        cancellation: cancellationToken);
                    source = entity?.State;
                    // Someone else's run is not found, not forbidden: a 403
                    // would confirm it exists.
                    if (source != null && !string.Equals(source.AppUserId, appUserId, StringComparison.Ordinal))
                    {
                        source = null;
                    }

                    // #557: a source completed after the migration holds its
                    // text in the outputs blob — hydrate before the reads
                    // below, so the copy and its digest see the real text. A
                    // missing blob leaves the state unhydrated and falls into
                    // the text-deleted refusal, never a silent empty copy.
                    if (source is { OutputsBlob: not null, TextDroppedAtUtc: null })
                    {
                        var payload = await outputsBlobs.ReadAsync(source.OutputsBlob, cancellationToken);
                        if (payload != null)
                        {
                            JobOutputsHydration.Apply(source, payload);
                        }
                    }

                    sources[reference.JobId] = source;
                }

                var run = ShortRunId(reference.JobId);
                if (source == null)
                {
                    return new InputRefResolution(request, null,
                        $"Input '{id}' refers to run {run}, which this account does not have.",
                        ConsultGenerationJobStartError.InputRefNotFound);
                }

                if (!string.Equals(source.Status, ConsultGenerationJobStatuses.Completed, StringComparison.Ordinal))
                {
                    return new InputRefResolution(request, null,
                        $"Input '{id}' refers to run {run}, which did not complete.",
                        ConsultGenerationJobStartError.InputRefNotCompleted);
                }

                // #1543 (D17): only after the account and completion checks above is a 31 run's record read
                var (found, released, text) = source.PackageSpecVersion >= 31
                    ? await DeliverableOf31Async(record, source, reference.JobId, reference.ResultId, cancellationToken)
                    : FromAssembled(source, reference.ResultId);
                if (!found)
                {
                    return new InputRefResolution(request, null,
                        $"Input '{id}' refers to run {run}, which has no deliverable '{reference.ResultId}'.",
                        ConsultGenerationJobStartError.InputRefNotFound);
                }

                if (!released)
                {
                    return new InputRefResolution(request, null,
                        $"Input '{id}' refers to run {run}, whose deliverable '{reference.ResultId}' was not released.",
                        ConsultGenerationJobStartError.InputRefNotFound);
                }

                if (source.TextDroppedAtUtc != null || text == null)
                {
                    var when = source.TextDroppedAtUtc is { } dropped ? $" on {dropped:yyyy-MM-dd}" : string.Empty;
                    return new InputRefResolution(request, null,
                        $"Input '{id}' refers to run {run}, whose produced text was deleted{when} under the retention policy.",
                        ConsultGenerationJobStartError.InputRefTextDeleted);
                }

                texts.Add(ConsultInputValue.OfText(text));
                inputOrigins.Add(new ConsultInputOrigin(
                    ConsultInputOriginKinds.PreviousRun,
                    TextSha256: ConsultGenerationProvenance.Sha256Hex(CanonicalText.Normalize(text)),
                    SourceJobId: reference.JobId,
                    SourceResultId: reference.ResultId));
            }

            // #874: a reference sharing its id with typed rows or documents
            // is combined with them by ExtractInputFilesAsync, the single
            // input-assembly owner — so its value must NOT be written here (that
            // would drop the typed rows the request also carries). Surface the
            // resolved elements + positional origins instead. A reference that
            // stands alone keeps the original behavior: a text input takes one,
            // several become an array, and the declaration is checked
            // downstream, the way it is for files.
            if (request.Inputs?.ContainsKey(id) == true || request.InputFiles?.ContainsKey(id) == true)
            {
                refGroups[id] = new RefGroup(texts, inputOrigins, positions);
            }
            else
            {
                inputs[id] = texts.Count == 1 ? texts[0] : ConsultInputValue.OfArray(texts);
                origins[id] = inputOrigins;
            }
        }

        return new InputRefResolution(
            request with { Inputs = inputs, InputRefs = null },
            origins,
            RefGroups: refGroups.Count > 0 ? refGroups : null);
    }

    /// <summary>
    /// #1509 (specVersion 31, area 12; R2): <see cref="ResolveInputRefsAsync(DurableEntityClient, IJobOutputsBlobStore, RecordReads, ConsultGenerationRequest, string, CancellationToken)"/>
    /// for a 31 plan's <paramref name="declared"/> inputs: the same reads and refusals, and a reference standing alone in an
    /// input whose format is an array of text is a list of one, the value that format takes.
    /// </summary>
    internal static async Task<InputRefResolution> ResolveInputRefsAsync(
        DurableEntityClient entities,
        IJobOutputsBlobStore outputsBlobs,
        RecordReads record,
        ConsultGenerationRequest request,
        string appUserId,
        IReadOnlyDictionary<string, DeclaredInput31> declared,
        CancellationToken cancellationToken)
    {
        var resolution = await ResolveInputRefsAsync(entities, outputsBlobs, record, request, appUserId, cancellationToken);
        if (resolution.Error != null || resolution.Origins is not { Count: > 0 } origins)
            return resolution;

        var inputs = new Dictionary<string, ConsultInputValue>(resolution.Request.Inputs!, StringComparer.Ordinal);
        foreach (var id in origins.Keys)
        {
            if (declared.GetValueOrDefault(id)?.ArrayOfText == true && inputs[id].Kind == ConsultInputKind.Text)
                inputs[id] = ConsultInputValue.OfArray([inputs[id]]);
        }

        return resolution with { Request = resolution.Request with { Inputs = inputs } };
    }

    /// <summary>
    /// #1543 (ruling 9, D17): where a reference reads a 31 run's deliverable from: its record rows and their retained text,
    /// and the account store the text's container is named by. Null stores (a test) read no record, so a 31 run is found
    /// to have no deliverable, as before.
    /// </summary>
    internal sealed record RecordReads(V31.IRecordRowStore? Rows, V31.IRecordBlobStore? Blobs, IAccountStore Accounts);

    /// <summary>A 5–30 run's deliverable <paramref name="resultId"/>: there, and (always) released, with its text if it still holds it.</summary>
    private static (bool Found, bool Released, string? Text) FromAssembled(ConsultGenerationJobState source, string resultId)
    {
        var document = source.AssembledDocuments?.FirstOrDefault(d => string.Equals(d.ResultId, resultId, StringComparison.Ordinal));
        return document == null ? (false, false, null) : (true, true, document.Text);
    }

    /// <summary>
    /// #1543 (ruling 9, D17; part 08 §§ 3.1, 11): a 31 run's deliverable <paramref name="resultId"/>, from its row
    /// <c>deliverable.&lt;resultId&gt;</c>: found when the row is there, released when its <c>state</c> is <c>released</c>.
    /// Only a released row's text is read (a blocked deliverable is refused, not delivered, and its text never reaches an
    /// input), and not when the job's text was dropped; it is the retained <c>content</c> only when it hashes to the row's
    /// <c>composedHash</c>, as <see cref="V31.RecordRoutes.OfferedText"/> offers it, else null (the text-deleted refusal).
    /// </summary>
    private static async Task<(bool Found, bool Released, string? Text)> DeliverableOf31Async(
        RecordReads record, ConsultGenerationJobState source, string jobId, string resultId, CancellationToken cancellationToken)
    {
        if (record.Rows == null || record.Blobs == null)
            return (false, false, null);

        var key = "deliverable." + resultId;
        var row = await record.Rows.ReadAsync(jobId, key, cancellationToken);
        if (row == null || !string.Equals(row.Section, "deliverable", StringComparison.Ordinal)
            || ParsedRow(row.Json) is not JsonObject json)
        {
            return (false, false, null);
        }

        var released = json["state"] is JsonValue state && state.TryGetValue<string>(out var word)
            && string.Equals(word, "released", StringComparison.Ordinal);
        if (!released || source.TextDroppedAtUtc != null)
            return (true, released, null);

        var kind = V31.DurableRecordJobs.KindOfHeldInputs(source) ?? await record.Accounts.GetAccountKindAsync(source.AppUserId, cancellationToken);
        var offered = V31.RecordRoutes.OfferedText(row.Section, json, await record.Blobs.ReadTextAsync(kind, source.AppUserId, jobId, key, cancellationToken));
        return (true, true, offered?["content"] is JsonValue content && content.TryGetValue<string>(out var text) ? text : null);
    }

    /// <summary>
    /// A stored row's JSON, or null when it is not JSON (#1543, the final review, minor b): a corrupt row is no deliverable,
    /// as the record's routes do not read one, and the start is refused with the sentence rather than failed by the parse.
    /// </summary>
    private static JsonNode? ParsedRow(string json)
    {
        try
        {
            return JsonNode.Parse(json);
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static string ShortRunId(string jobId) => jobId.Length > 8 ? jobId[..8] + "…" : jobId;

    /// <summary>
    /// #540: the verified references, or the refusal. Refs come back for the
    /// origin block to record once the effective map exists.
    /// </summary>
    internal sealed record FormRefVerification(
        Dictionary<string, ConsultInputFormRef>? Refs,
        ConsultGenerationJobStartError? ErrorKind = null,
        string? Error = null,
        // #1509 (specVersion 31): the value each verified reference fills its input with; null on today's path.
        Dictionary<string, ConsultInputValue>? Values = null);

    /// <summary>
    /// v12 #618 (design § 3): the optional macros' resolutions, or the
    /// refusal. Resolved is the id → final-value map both descriptor
    /// birthplaces filter with; Entries is the record's richer form (value
    /// plus chosen|default origin). Both null when the package declares no
    /// optional macros — the byte-identical control.
    /// </summary>
    internal sealed record MacroChoiceResolution(
        IReadOnlyDictionary<string, bool>? Resolved,
        IReadOnlyDictionary<string, ConsultMacroChoice>? Entries,
        string? Error = null);

    internal static MacroChoiceResolution ResolveMacroChoices(ConsultGenerationRequest request, WorkflowPackageManifest manifest)
    {
        var declared = (manifest.Macros ?? new List<WorkflowMacroSpec>())
            .ToDictionary(macro => macro.Id, StringComparer.Ordinal);

        foreach (var key in (request.MacroChoices ?? new Dictionary<string, bool>()).Keys)
        {
            if (!declared.TryGetValue(key, out var named))
            {
                return new MacroChoiceResolution(null, null,
                    $"MacroChoices names macro '{key}', which the package does not declare.");
            }

            if (named.Optional != true)
            {
                return new MacroChoiceResolution(null, null,
                    $"MacroChoices names macro '{key}', which is not optional; only optional: true takes a per-run choice.");
            }
        }

        var optional = declared.Values.Where(macro => macro.Optional == true).ToList();
        if (optional.Count == 0)
        {
            return new MacroChoiceResolution(null, null);
        }

        var resolved = new Dictionary<string, bool>(StringComparer.Ordinal);
        var entries = new Dictionary<string, ConsultMacroChoice>(StringComparer.Ordinal);

        foreach (var macro in optional)
        {
            // The validator guarantees a default on every optional macro; the
            // coalesce is for shapes it never passed, and false is the safe
            // side (nothing appended that nobody asked for).
            var value = macro.Default ?? false;
            var chosen = false;

            if (request.MacroChoices != null && request.MacroChoices.TryGetValue(macro.Id, out var choice))
            {
                value = choice;
                chosen = true;
            }

            resolved[macro.Id] = value;
            entries[macro.Id] = new ConsultMacroChoice(
                value,
                chosen ? ConsultMacroChoiceOrigins.Chosen : ConsultMacroChoiceOrigins.Default);
        }

        return new MacroChoiceResolution(resolved, entries);
    }

    /// <summary>
    /// v12 #618: the keep-unless-declined rule at a descriptor's birth — a
    /// macro id leaves only when the resolved map holds it false (required
    /// macros are never in the map). Null map, or a list that empties, keeps
    /// the pre-v12 bytes: null in, same out.
    /// </summary>
    internal static IReadOnlyList<string>? FilterMacros(
        IReadOnlyList<string>? macros,
        IReadOnlyDictionary<string, bool>? resolved)
    {
        if (macros is null || resolved is null)
        {
            return macros;
        }

        var kept = macros.Where(id => !resolved.TryGetValue(id, out var value) || value).ToList();
        return kept.Count == 0 ? null : kept;
    }

    /// <summary>
    /// v25 (B8 #1027, design § 2): each deliverable's reads — its placed
    /// macros' node reads through the validator's own walk — null below 25.
    /// </summary>
    internal static IReadOnlyDictionary<string, IReadOnlySet<string>>? DeliverableReads(WorkflowPackage package) =>
        IsAt25(package) && package.SourceFiles is not null
            ? WorkflowDerivedEdges.DeliverableReads(package.Manifest, package.SourceFiles, package.Formats)
            : null;

    /// <summary>v26 (#1155, design § 3.1): each node's deliverable reads (deliverable.&lt;id&gt;.content, closed as its edges are); null below 26.</summary>
    internal static IReadOnlyDictionary<string, IReadOnlySet<string>>? NodeDeliverableReads(WorkflowPackage package) =>
        IsAt26(package) && package.SourceFiles is not null
            ? WorkflowDerivedEdges.DeliverableReadsByNode(package.Manifest, package.SourceFiles, package.Formats)
            : null;

    /// <summary>v26 (#1155): each deliverable's deliverable reads — its placed macros'; null below 26.</summary>
    internal static IReadOnlyDictionary<string, IReadOnlySet<string>>? DeliverableDeliverableReads(WorkflowPackage package) =>
        IsAt26(package) && package.SourceFiles is not null
            ? WorkflowDerivedEdges.DeliverableReadsByDeliverable(package.Manifest, package.SourceFiles, package.Formats)
            : null;

    /// <summary>v25 (#1038, design § 16): the node ids every gating when reads — the deciding stage's frontier; null below 25.</summary>
    internal static IReadOnlySet<string>? GatingReads(WorkflowPackage package) =>
        IsAt25(package) && package.SourceFiles is not null
            ? WorkflowDerivedEdges.GatingReads(package.Manifest, package.SourceFiles, package.Formats)
            : null;

    /// <summary>v25 (#1038): whether a gating when reads a profile fact — judged at the boundary, where the profile is in hand.</summary>
    internal static bool GatingReadsProfile(WorkflowPackage package) =>
        IsAt25(package) && package.SourceFiles is not null
            && WorkflowDerivedEdges.GatingReadsProfile(package.Manifest, package.SourceFiles, package.Formats);

    /// <summary>
    /// v25 (#1038): the scope a start-time 25 when is judged over — the effective
    /// inputs typed as declared, no node outputs, the folders settled over a
    /// folder-less scope first, the run facts as the start sees them (the date is
    /// the start's, as the boundary's is the orchestrator's), the profile unread
    /// by construction (a profile read decides at the boundary).
    /// </summary>
    internal static ConsultConditionScope StartScope(
        WorkflowPackage package,
        IReadOnlyDictionary<string, string> effective,
        IReadOnlyDictionary<string, ConsultInputValue>? supplied,
        string jobId,
        string? apiHost = null,
        DateTime? utcNow = null)
    {
        var bare = new ConsultConditionScope(
            effective,
            ConsultConditionScope.TypesOf(package),
            new Dictionary<string, string>(StringComparer.Ordinal),
            null,
            ConsultRenderPayload.RunFactsFor(utcNow ?? DateTime.UtcNow, jobId, package.Ref, apiHost),
            ConsultRenderPayload.ProfileFactsFor(null, null),
            package);

        return bare.WithFolders(ConsultRenderPayload.FoldersFor(SettledFolders(package, supplied, bare)));
    }

    /// <summary>
    /// The deliverable's descriptor from its resolved result and what the
    /// gates kept: the choice filter last (v12 #618), placements in lockstep
    /// (v12 #619), the check as written, the reads (B8 #1027). One birthplace
    /// for the starter and the boundary.
    /// </summary>
    internal static ConsultResultDescriptor DescribeResult(
        Workflow.WorkflowResolvedResult result,
        IReadOnlyList<string>? whenKept,
        IReadOnlyList<ConsultMacroPlacement>? whenPlacements,
        IReadOnlyDictionary<string, bool>? choices,
        IReadOnlySet<string>? reads,
        // v26 (#1155): the deliverables its placed macros read.
        IReadOnlySet<string>? deliverableReads = null)
    {
        var kept = FilterMacros(whenKept, choices);
        return new ConsultResultDescriptor(
            result.Id,
            result.NodeId,
            result.Label,
            kept,
            result.Signature,
            FilterPlacements(whenPlacements, kept),
            result.Check,
            Reads: reads is { Count: > 0 } ? reads.Order(StringComparer.Ordinal).ToList() : null,
            // v26 (#1154): the sources, as declared.
            Sources: result.Sources,
            DeliverableReads: deliverableReads is { Count: > 0 } ? deliverableReads.Order(StringComparer.Ordinal).ToList() : null);
    }

    /// <summary>
    /// v25 (B8 #1027): the when-gated entries judged by their identity (id, at)
    /// — a 25 deliverable may place one macro twice, each with its own gate —
    /// so the placements are judged one by one and the kept ids follow; below
    /// 25 (no At on any condition) this is <see cref="DecideMacroWhens"/> with
    /// the placements untouched. Every refused instance is recorded by name.
    /// </summary>
    internal static (IReadOnlyList<string>? Macros, List<ConsultExcludedMacro> Excluded, IReadOnlyList<ConsultMacroPlacement>? Placements) DecidePlacementWhens(
        Workflow.WorkflowResolvedResult result,
        IReadOnlyDictionary<string, ConsultInputValue>? supplied,
        IReadOnlyDictionary<string, string>? classifications,
        // v25 (#1038): the render scope a 25 placement's when is judged over.
        ConsultConditionScope? scope = null)
    {
        var refused = new List<ConsultExcludedMacro>();

        // v26 (#1177, design § 2.2): the macro's own gate first — the source is
        // the ceiling. Judged BEFORE the ≤24 fallback below: a 26 deliverable
        // placing an inert macro with no instance gate at all carries no macro
        // condition, and the fallback would keep it. Below 26 nothing is inert.
        var live = result.MacroPlacements;
        if (scope is not null && live is not null)
        {
            var kept = new List<ConsultMacroPlacement>();
            foreach (var placement in live)
            {
                if (scope.InertReason(placement.Id) is { } inertReason)
                {
                    refused.Add(new ConsultExcludedMacro(result.Id, placement.Id, inertReason));
                    continue;
                }

                kept.Add(placement);
            }

            live = kept;
        }

        var conditions = result.MacroConditions;
        if (live is null || (refused.Count == 0 && (conditions is not { Count: > 0 } || conditions.All(c => c.At is null))))
        {
            var (macros, excluded) = DecideMacroWhens(result, supplied, classifications);
            return (macros, excluded, result.MacroPlacements);
        }

        var keptPlacements = new List<ConsultMacroPlacement>();

        foreach (var placement in live)
        {
            var gate = conditions?.FirstOrDefault(c => string.Equals(c.MacroId, placement.Id, StringComparison.Ordinal) && string.Equals(c.At, placement.At, StringComparison.Ordinal));
            // v26 (#1175): the gate keyed `if`, judged under the 26 subject; a 25 when as it was.
            var gateText = gate?.If ?? gate?.When;

            if (gateText is not null)
            {
                // v25 (#1038): judged over the scope; the fixed reason form.
                if (scope is null)
                {
                    throw new InvalidOperationException($"Deliverable '{result.Id}' macro '{placement.Id}' carries a specVersion 25 condition, and no render scope was given to judge it.");
                }

                if (!scope.Holds($"Deliverable '{result.Id}' macro '{placement.Id}' {(gate!.If is not null ? "if" : "condition")}", gateText))
                {
                    refused.Add(new ConsultExcludedMacro(result.Id, placement.Id, ConsultConditionScope.Reason(gateText)));
                    continue;
                }
            }
            else if (gate is not null && !PackageFormat.WorkflowResultConditions.Holds(gate.Condition, supplied, classifications))
            {
                refused.Add(new ConsultExcludedMacro(
                    result.Id, placement.Id, PackageFormat.WorkflowResultConditions.Explain(gate.Condition!, supplied, classifications)));
                continue;
            }

            keptPlacements.Add(placement);
        }

        var keptIds = (result.Macros ?? Array.Empty<string>())
            .Where(id => keptPlacements.Any(p => string.Equals(p.Id, id, StringComparison.Ordinal)))
            .ToList();

        return (keptIds.Count == 0 ? null : keptIds, refused, keptPlacements.Count == 0 ? null : keptPlacements);
    }

    /// <summary>
    /// v12 #619: placements follow their macros — an entry whose id is not in
    /// the kept list goes with it. Null (never empty) when nothing survives.
    /// </summary>
    internal static IReadOnlyList<ConsultMacroPlacement>? FilterPlacements(
        IReadOnlyList<ConsultMacroPlacement>? placements,
        IReadOnlyList<string>? keptIds)
    {
        if (placements is null)
        {
            return null;
        }

        var kept = placements
            .Where(placement => keptIds?.Contains(placement.Id, StringComparer.Ordinal) == true)
            .ToList();
        return kept.Count == 0 ? null : kept;
    }

    /// <summary>
    /// v12 #631 (§ 14): the when-gated entries of one firing result, judged
    /// with what is in hand — supplied inputs at start, plus the classifier
    /// answers at the boundary. Returns the ids that hold and every excluded
    /// entry with the condition explainer's sentence (its no-PHI guarantee is
    /// inherited, not reimplemented). Evaluated over the DECLARED list,
    /// before the choice filter: the two gates are independent facts and each
    /// is recorded on its own (§ 14.4) — the boundary never sees the request,
    /// and the starter must not pretend it judged differently.
    /// </summary>
    internal static (IReadOnlyList<string>? Macros, List<ConsultExcludedMacro> Excluded) DecideMacroWhens(
        Workflow.WorkflowResolvedResult result,
        IReadOnlyDictionary<string, ConsultInputValue>? supplied,
        IReadOnlyDictionary<string, string>? classifications)
    {
        var excluded = new List<ConsultExcludedMacro>();

        if (result.MacroConditions is not { Count: > 0 } conditions || result.Macros is null)
        {
            return (result.Macros, excluded);
        }

        var gates = conditions.ToDictionary(c => c.MacroId, c => c.Condition, StringComparer.Ordinal);
        var kept = new List<string>();

        foreach (var id in result.Macros)
        {
            if (gates.TryGetValue(id, out var condition)
                && !PackageFormat.WorkflowResultConditions.Holds(condition, supplied, classifications))
            {
                excluded.Add(new ConsultExcludedMacro(
                    result.Id, id, PackageFormat.WorkflowResultConditions.Explain(condition!, supplied, classifications)));
                continue;
            }

            kept.Add(id);
        }

        return (kept.Count == 0 ? null : kept, excluded);
    }

    /// <summary>
    /// v12 #618: the boundary's twin of the starter's descriptor filter —
    /// DecideActivity never sees the request, so the engine applies the
    /// start-resolved map to the descriptors the boundary births. v12 #619:
    /// placements filter in lockstep.
    /// </summary>
    internal static IReadOnlyList<ConsultResultDescriptor> FilterDescriptorMacros(
        IReadOnlyList<ConsultResultDescriptor> results,
        IReadOnlyDictionary<string, bool>? resolved)
    {
        if (resolved is null)
        {
            return results;
        }

        return results
            .Select(result =>
            {
                var kept = FilterMacros(result.Macros, resolved);
                return result with { Macros = kept, MacroPlacements = FilterPlacements(result.MacroPlacements, kept) };
            })
            .ToList();
    }

    /// <summary>
    /// #540: a form reference is an assertion beside a value — the server
    /// reads the held response itself and the submitted value must equal the
    /// held answer coerced by the declaration (the same table the picker
    /// filled with; FormResponseCoercion). Anything else refuses the start
    /// by name: an unverifiable origin is worse than none, because recorded
    /// provenance would then be a claim nobody checked. An edited input
    /// simply carries no reference and no origin.
    /// </summary>
    /// <summary>
    /// #991: the verified questionnaire files as id → SHA-256 over the bytes as
    /// received, or the refusal. Hashes come back for the origin block to record
    /// once the effective map exists (the FormRefVerification shape).
    /// </summary>
    internal sealed record FormFileVerification(
        Dictionary<string, string>? FileHashes,
        ConsultGenerationJobStartError? ErrorKind = null,
        string? Error = null,
        // #1509 (specVersion 31): the value each verified file fills its input with; null on today's path.
        Dictionary<string, ConsultInputValue>? Values = null);

    /// <summary>
    /// #991: a questionnaire file is a bare JSON object keyed by the input's
    /// declared field ids — the input's value as a file. Read as UTF-8 JSON (a
    /// BOM tolerated for parsing; the digest is over the raw bytes), coerced by
    /// the one coercion the held-response verification makes, and required to
    /// equal the submitted value. Synchronous: nothing resolves.
    /// </summary>
    internal static FormFileVerification VerifyInputFormFiles(
        ConsultGenerationRequest request,
        WorkflowPackageManifest manifest)
    {
        if (request.InputFormFiles is not { Count: > 0 })
        {
            return new FormFileVerification(null);
        }

        var declarations = (manifest.Inputs ?? new List<WorkflowInputSpec>())
            .ToDictionary(input => input.Id, StringComparer.Ordinal);
        var verified = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (inputId, file) in request.InputFormFiles)
        {
            if (request.Inputs is null || !request.Inputs.TryGetValue(inputId, out var submitted))
            {
                return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                    $"Input '{inputId}' carries a questionnaire file but no value.");
            }

            if (!declarations.TryGetValue(inputId, out var declaration))
            {
                return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid, NotDeclared(inputId));
            }

            // The door is for one shape only: an object input declared
            // expectedContent: form. A union is not that shape.
            if (WorkflowInputTypes.Of(declaration) != WorkflowInputTypes.Object
                || declaration.Type is { IsUnion: true }
                || declaration.ExpectedContent != WorkflowExpectedContent.Form)
            {
                return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid, TakesNoQuestionnaireFile(inputId));
            }

            var (document, unreadable) = ReadQuestionnaireFile(inputId, file);
            if (unreadable != null)
            {
                return unreadable;
            }

            using (document)
            {
                var root = document!.RootElement;

                // The one coercion the run-at-once door and the held-response
                // verification make, so a file and a held response fill identically.
                var (coerced, misfit) = FormResponseCoercion.CoerceDeclared(declaration, root);
                if (misfit != null)
                {
                    return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                        $"The questionnaire file for input '{inputId}' {misfit}.");
                }

                if (coerced == null)
                {
                    return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                        $"The questionnaire file for input '{inputId}' holds no value.");
                }

                if (System.Text.Json.JsonSerializer.Serialize(coerced) != System.Text.Json.JsonSerializer.Serialize(submitted))
                {
                    return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileMismatch, NotTheFilesValue(inputId));
                }
            }

            verified[inputId] = QuestionnaireFileHash(file);
        }

        return new FormFileVerification(verified);
    }

    /// <summary>
    /// #1509 (specVersion 31, area 12; R2): <see cref="VerifyInputFormFiles(ConsultGenerationRequest, WorkflowPackageManifest)"/>
    /// for a 31 plan's <paramref name="declared"/> inputs. Only an input whose channel is <c>form</c> takes a questionnaire
    /// file. The file's object is the input's value, held to its format by <c>RunInputsBuilder</c> as a typed value is (a 31
    /// format has no 5–30 declaration to coerce by); a value the request sends beside it must equal it. A refusal is
    /// today's, outcome and words.
    /// </summary>
    internal static FormFileVerification VerifyInputFormFiles(
        ConsultGenerationRequest request,
        IReadOnlyDictionary<string, DeclaredInput31> declared)
    {
        if (request.InputFormFiles is not { Count: > 0 })
        {
            return new FormFileVerification(null);
        }

        var verified = new Dictionary<string, string>(StringComparer.Ordinal);
        var values = new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);
        foreach (var (inputId, file) in request.InputFormFiles)
        {
            if (!declared.TryGetValue(inputId, out var declaration))
            {
                return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid, NotDeclared(inputId));
            }

            if (!declaration.FormChannel)
            {
                return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid, TakesNoQuestionnaireFile(inputId));
            }

            var (document, unreadable) = ReadQuestionnaireFile(inputId, file);
            if (unreadable != null)
            {
                return unreadable;
            }

            using (document)
            {
                var root = document!.RootElement;
                if (!root.EnumerateObject().Any())
                {
                    return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                        $"The questionnaire file for input '{inputId}' holds no value.");
                }

                if (request.Inputs?.TryGetValue(inputId, out var submitted) == true && !SameJson(root, submitted))
                {
                    return new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileMismatch, NotTheFilesValue(inputId));
                }

                values[inputId] = ConsultInputValue.FromJson(root.GetRawText());
            }

            verified[inputId] = QuestionnaireFileHash(file);
        }

        return new FormFileVerification(verified, Values: values);
    }

    /// <summary>
    /// #991, shared by the 5–30 and the 31 door (#1509): a questionnaire file read as UTF-8 JSON (a BOM tolerated), which
    /// must be an object; the caller disposes the document. Or the refusal, in the one set of words both doors say.
    /// </summary>
    private static (System.Text.Json.JsonDocument? Document, FormFileVerification? Refusal) ReadQuestionnaireFile(string inputId, InputFilePayload file)
    {
        System.Text.Json.JsonDocument document;
        try
        {
            document = System.Text.Json.JsonDocument.Parse(
                StripUtf8Bom(file.Content),
                new System.Text.Json.JsonDocumentOptions { MaxDepth = ConsultInputValueConverter.MaxDepth + 1 });
        }
        catch (System.Text.Json.JsonException)
        {
            return (null, new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                $"The questionnaire file for input '{inputId}' is not JSON."));
        }

        var kind = document.RootElement.ValueKind;
        if (kind != System.Text.Json.JsonValueKind.Object)
        {
            document.Dispose();
            return (null, new FormFileVerification(null, ConsultGenerationJobStartError.InputFormFileInvalid,
                $"The questionnaire file for input '{inputId}' must be a JSON object; got {JsonKindWord(kind)}."));
        }

        return (document, null);
    }

    /// <summary>A questionnaire file's digest: over the bytes as received — BOM and all — the InputFiles rule.</summary>
    private static string QuestionnaireFileHash(InputFilePayload file) => ConsultGenerationProvenance.Sha256Hex(file.Content);

    private static string NotDeclared(string inputId) => $"Input '{inputId}' is not declared by the package.";

    private static string TakesNoQuestionnaireFile(string inputId) =>
        $"Input '{inputId}' does not take a questionnaire file; only an object input declared expectedContent 'form' does.";

    private static string NotTheFilesValue(string inputId) => $"Input '{inputId}' does not equal the questionnaire file's value.";

    private static string NotTheHeldValue(string inputId) => $"Input '{inputId}' does not equal the held response's value.";

    /// <summary>Whether <paramref name="held"/> and <paramref name="submitted"/> are the same JSON value (members in any order).</summary>
    private static bool SameJson(System.Text.Json.JsonElement held, ConsultInputValue submitted) =>
        JsonNode.DeepEquals(
            JsonNode.Parse(held.GetRawText()),
            JsonNode.Parse(submitted.AsJson()));

    private static ReadOnlyMemory<byte> StripUtf8Bom(byte[] bytes) =>
        bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? bytes.AsMemory(3) : bytes;

    private static string JsonKindWord(System.Text.Json.JsonValueKind kind) => kind switch
    {
        System.Text.Json.JsonValueKind.Array => "a JSON array",
        System.Text.Json.JsonValueKind.String => "a JSON string",
        System.Text.Json.JsonValueKind.Number => "a JSON number",
        System.Text.Json.JsonValueKind.True or System.Text.Json.JsonValueKind.False => "a JSON boolean",
        _ => "JSON null",
    };

    internal async Task<FormRefVerification> VerifyInputFormRefsAsync(
        ConsultGenerationRequest request,
        WorkflowPackageManifest manifest,
        string appUserId,
        CancellationToken cancellationToken)
    {
        if (request.InputFormRefs is not { Count: > 0 })
        {
            return new FormRefVerification(null);
        }

        // Every declared input, not WorkflowVariableDeclarations.For — that
        // helper filters to the typed inputs, and a text input fills too.
        var declarations = (manifest.Inputs ?? new List<WorkflowInputSpec>())
            .ToDictionary(input => input.Id, StringComparer.Ordinal);
        var payloads = new Dictionary<(string FormId, string ResponseId), Forms.FormResponsePayload?>();
        var verified = new Dictionary<string, ConsultInputFormRef>(StringComparer.Ordinal);

        foreach (var (inputId, reference) in request.InputFormRefs)
        {
            if (request.Inputs is null || !request.Inputs.TryGetValue(inputId, out var submitted))
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                    $"Input '{inputId}' carries a form reference but no value.");
            }

            if (!declarations.TryGetValue(inputId, out var declaration))
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch, NotDeclared(inputId));
            }

            var (answer, unread) = await ReadHeldAnswerAsync(inputId, reference, appUserId, payloads, cancellationToken);
            if (unread != null)
            {
                return unread;
            }

            var held = answer!.Value;

            // v25 (B6 #1005): the same coercion the run-at-once door makes —
            // union-aware; a held JSON object fills an object input's declared
            // fields, a missing required field refusing the start by name.
            var (coerced, misfit) = FormResponseCoercion.CoerceDeclared(declaration, held);
            if (misfit != null)
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                    $"The response's answer for input '{inputId}' {misfit}.");
            }

            if (coerced == null)
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                    $"The response holds no value for input '{inputId}'.");
            }

            // The wire form is the arbiter of equality, as the mirror tests'
            // own convention: each value serialized through the converter.
            if (System.Text.Json.JsonSerializer.Serialize(coerced) != System.Text.Json.JsonSerializer.Serialize(submitted))
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch, NotTheHeldValue(inputId));
            }

            verified[inputId] = reference;
        }

        return new FormRefVerification(verified);
    }

    /// <summary>
    /// #1509 (specVersion 31, area 12; R2): <see cref="VerifyInputFormRefsAsync(ConsultGenerationRequest, WorkflowPackageManifest, string, CancellationToken)"/>
    /// for a 31 plan's <paramref name="declared"/> inputs: the held response is read and refused by today's own read
    /// (<see cref="ReadHeldAnswerAsync"/>). Only an input whose channel is <c>form</c> (an object) is filled from one; another
    /// is refused first, before any store read, in today's words for an answer a form cannot fill. The held answer is the input's value, held to its format by
    /// <c>RunInputsBuilder</c> as a typed value is (a 31 format has no 5–30 declaration to coerce by); an answer that is not
    /// an object is refused in today's words for it; a value the request sends beside the reference must equal it.
    /// </summary>
    internal async Task<FormRefVerification> VerifyInputFormRefsAsync(
        ConsultGenerationRequest request,
        IReadOnlyDictionary<string, DeclaredInput31> declared,
        string appUserId,
        CancellationToken cancellationToken)
    {
        if (request.InputFormRefs is not { Count: > 0 })
        {
            return new FormRefVerification(null);
        }

        var payloads = new Dictionary<(string FormId, string ResponseId), Forms.FormResponsePayload?>();
        var verified = new Dictionary<string, ConsultInputFormRef>(StringComparer.Ordinal);
        var values = new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);

        foreach (var (inputId, reference) in request.InputFormRefs)
        {
            if (!declared.TryGetValue(inputId, out var declaration))
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch, NotDeclared(inputId));
            }

            // Answered before any store read: only a form-channel input (an object, part 02 § 8.3) is filled from a response.
            if (!declaration.FormChannel)
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                    $"The response's answer for input '{inputId}' cannot be filled from a form answer.");
            }

            var (answer, unread) = await ReadHeldAnswerAsync(inputId, reference, appUserId, payloads, cancellationToken);
            if (unread != null)
            {
                return unread;
            }

            var held = answer!.Value;

            if (held.ValueKind != System.Text.Json.JsonValueKind.Object || !held.EnumerateObject().Any())
            {
                // Today's coercion of an answer that is no object, against an object input: its words, or none held.
                var (_, misfit) = held.ValueKind == System.Text.Json.JsonValueKind.Object
                    ? (null, null)
                    : FormResponseCoercion.CoerceDeclared(new WorkflowInputSpec(inputId, inputId, false, Type: WorkflowInputTypes.Object), held);
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                    misfit != null
                        ? $"The response's answer for input '{inputId}' {misfit}."
                        : $"The response holds no value for input '{inputId}'.");
            }

            if (request.Inputs?.TryGetValue(inputId, out var submitted) == true && !SameJson(held, submitted))
            {
                return new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch, NotTheHeldValue(inputId));
            }

            verified[inputId] = reference;
            values[inputId] = ConsultInputValue.FromJson(held.GetRawText());
        }

        return new FormRefVerification(verified, Values: values);
    }

    /// <summary>
    /// #540, shared by the 5–30 and the 31 door (#1509): the account's held answer for <paramref name="inputId"/> in the
    /// response <paramref name="reference"/> names (each response's values read once, through <paramref name="payloads"/>), or
    /// the refusal: a response that does not exist (a foreign one is not found, never a 403), one whose values were deleted
    /// (by the row's stamp, or by the sweep between the row read and the blob read), one that does not carry the input.
    /// </summary>
    private async Task<(System.Text.Json.JsonElement? Held, FormRefVerification? Refusal)> ReadHeldAnswerAsync(
        string inputId,
        ConsultInputFormRef reference,
        string appUserId,
        Dictionary<(string FormId, string ResponseId), Forms.FormResponsePayload?> payloads,
        CancellationToken cancellationToken)
    {
        var row = await _formResponses.TryGetAsync(appUserId, reference.FormId, reference.ResponseId, cancellationToken);
        if (row == null)
        {
            // Foreign and absent are one answer, never a 403 — the
            // store is keyed by this account, so a foreign response
            // simply is not found.
            return (null, new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefNotFound,
                $"Input '{inputId}' refers to a held response that does not exist."));
        }

        if (row.DeletedAtUtc is { } deleted)
        {
            return (null, new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefValuesDeleted,
                $"Input '{inputId}' refers to a response whose {Forms.FormsIntake.ValuesDeletedComplaint(deleted)}."));
        }

        var key = (reference.FormId, reference.ResponseId);
        if (!payloads.TryGetValue(key, out var payload))
        {
            payload = await _formResponseBlobs.ReadAsync(
                new Forms.FormResponseBlobPointer(row.BlobContainer, row.BlobName), cancellationToken);
            payloads[key] = payload;
        }

        if (payload == null)
        {
            // The sweep between the row read and this one.
            return (null, new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefValuesDeleted,
                $"Input '{inputId}' refers to a response whose values were deleted."));
        }

        if (!payload.Inputs.TryGetValue(inputId, out var held))
        {
            return (null, new FormRefVerification(null, ConsultGenerationJobStartError.InputFormRefMismatch,
                $"The response does not carry input '{inputId}'."));
        }

        return (held, null);
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? MergeOrigins(
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? first,
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? second,
        // #872 round 1: ids for which a shared key means "the second side
        // fully replaces the first", the pre-#872 overwrite — a previous-run
        // reference ExtractInputFilesAsync also found documents for (round 1
        // descoped combining refs into the array; its inputs[id] already
        // overwrote to documents-only, so the origin record must match).
        // Null/empty preserves the concatenating behaviour below for every
        // other shared id.
        IReadOnlyCollection<string>? overwriteForIds = null)
    {
        if (first is not { Count: > 0 }) return second;
        if (second is not { Count: > 0 }) return first;
        var merged = new Dictionary<string, IReadOnlyList<ConsultInputOrigin>>(first, StringComparer.Ordinal);
        // #872: a shared id's lists are positional (typed rows, then previous
        // runs/documents, in the order they were folded in) — overwriting
        // would drop whichever side merged first, so concatenate instead,
        // except for an id named in overwriteForIds (above).
        foreach (var (id, list) in second)
        {
            merged[id] = merged.TryGetValue(id, out var existing) && overwriteForIds?.Contains(id) != true
                ? existing.Concat(list).ToList()
                : list;
        }
        return merged;
    }

    /// <summary>#872 test seam: MergeOrigins is private; the tests reach it here.</summary>
    internal static IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? MergeOriginsForTest(
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? first,
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? second,
        IReadOnlyCollection<string>? overwriteForIds = null)
        => MergeOrigins(first, second, overwriteForIds);

    /// <summary>
    /// #546: the lineage edges this start creates, from the final origins.
    /// One row per previous-run element (input id + element index, so one
    /// consumer copying twice from one source keeps both rows) and exactly
    /// one row for a replay — never one per rerun input origin, which would
    /// spell one logical edge N times. Deterministic order for the tests:
    /// the rerun edge first, then previous-run edges by input id.
    /// </summary>
    internal static IReadOnlyList<ConsultGenerationLink> LinksFrom(
        string jobId,
        string appUserId,
        IReadOnlyDictionary<string, IReadOnlyList<ConsultInputOrigin>>? origins,
        string? rerunOfJobId,
        DateTimeOffset now)
    {
        var links = new List<ConsultGenerationLink>();

        if (rerunOfJobId != null)
        {
            links.Add(new ConsultGenerationLink(
                rerunOfJobId, jobId, ConsultInputOriginKinds.Rerun, null, null, appUserId, now));
        }

        foreach (var (inputId, inputOrigins) in (origins ?? new Dictionary<string, IReadOnlyList<ConsultInputOrigin>>())
            .OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            for (var index = 0; index < inputOrigins.Count; index++)
            {
                var inputOrigin = inputOrigins[index];
                if (inputOrigin.Kind == ConsultInputOriginKinds.PreviousRun && inputOrigin.SourceJobId != null)
                {
                    links.Add(new ConsultGenerationLink(
                        inputOrigin.SourceJobId, jobId, ConsultInputOriginKinds.PreviousRun,
                        inputId, inputOrigin.SourceResultId, appUserId, now, index));
                }
            }
        }

        return links;
    }

    internal static async Task<InputFileExtraction> ExtractInputFilesAsync(
        ConsultGenerationRequest request,
        WorkflowPackageManifest manifest,
        TimeSpan gateWait,
        IDocumentOcr ocr,
        double? ocrMinConfidence,
        CancellationToken cancellationToken,
        // #872 round 1 / #874: form-ref'd (and rerun-, were it ever to carry
        // files) ids that the frontend keeps in their own mutually-exclusive
        // mode. For a several (array<text>) id, membership here is a REFUSAL
        // (a document alongside a form response is refused by name, below):
        // the form response's written-back value is the value it verified, not
        // a typed row to combine. Previous-run references are NO LONGER named
        // here (#874) — they arrive in refGroups and are combined, not
        // excluded. Passing none (every existing test) is the same as before.
        IReadOnlyCollection<string>? excludeFromCombine = null,
        // #874: previous-run references that share an id with typed rows or
        // documents (ResolveInputRefsAsync surfaced them here rather than
        // writing the input). This method is the single owner that assembles
        // the mixed array<text> input — typed rows → documents → previous-run —
        // for both the file-bearing ids (the loop below) and the ref-only ids
        // (the post-loop after it). Null when nothing combined.
        IReadOnlyDictionary<string, RefGroup>? refGroups = null,
        // #1063: speech-to-text for recordings, with the account's gate; null = unconfigured.
        ISpeechToText? speechToText = null,
        double? sttMinConfidence = null)
    {
        // #874: refGroups can carry ids with NO file (typed + previous-run,
        // no document), so a request with only references still has inputs to
        // assemble here.
        if (request.InputFiles is not { Count: > 0 } && refGroups is not { Count: > 0 })
        {
            return new InputFileExtraction(request, null, null, null);
        }

        var inputs = request.Inputs is { Count: > 0 }
            ? new Dictionary<string, ConsultInputValue>(request.Inputs, StringComparer.Ordinal)
            : new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);
        var origins = new Dictionary<string, IReadOnlyList<ConsultInputOrigin>>(StringComparer.Ordinal);
        var ocrModelVersions = new Dictionary<string, string>(StringComparer.Ordinal);
        // #874: file-bearing ids whose ref group the loop below already folded
        // in — so the ref-only post-loop skips them.
        var combinedRefIds = new HashSet<string>(StringComparer.Ordinal);

        // #872/#874: a positional `typed` origin for a row already sitting in
        // the input, and the raw (pre-normalisation) length the aggregate cap
        // counts — both shared by the file-loop combine and the ref-only
        // post-loop so the two assemble a mixed input identically.
        static int RawLength(ConsultInputValue element) =>
            (element.HasCanonical ? element.Canonical : element.AsJson()).Length;

        // v5/v6 declare nothing: the one implicit input is a text.
        var declared = manifest.SpecVersion >= 7
            ? (manifest.Inputs ?? []).ToDictionary(input => input.Id, StringComparer.Ordinal)
            : new Dictionary<string, WorkflowInputSpec>(StringComparer.Ordinal)
            {
                [ConsultDraftInputId] = new(ConsultDraftInputId, "Consult draft")
            };

        foreach (var (id, documents) in (request.InputFiles ?? new Dictionary<string, List<InputFilePayload>>())
            .OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            // #428: several documents become the elements of an array of text
            // (v9 design § 7). Anything else takes one — a text input because
            // concatenation would have to invent a boundary the request is
            // careful never to carry, every other type because a document is
            // text. Checked before any bytes are parsed, once the declaration
            // is known; a lone document into an undeclared input keeps today's
            // path and is refused by name further on.
            var spec = declared.GetValueOrDefault(id);
            var several = spec != null
                && WorkflowInputTypes.Of(spec) == WorkflowInputTypes.Array
                && WorkflowInputTypes.ElementTypeOf(spec) == WorkflowInputTypes.Text;

            // #872 (task 3.5): the same-id-in-both-maps refusal moved here
            // from the wire door (ConsultGenerationTransport.ValidateRequest),
            // which has no manifest and so cannot tell an array<text> id from
            // a scalar one. A several id in both is the mixed feature's
            // combine (typed rows then documents, below) — allowed. Every
            // other type keeps the door's old, unconditional refusal: nobody
            // needs both, and choosing one would drop the other silently.
            // #874: the previous-run twin of the same rule, relocated from the
            // same wire door for the same reason — a scalar input cannot hold a
            // document AND a reference, but an array<text> one combines them.
            if (!several && request.Inputs?.ContainsKey(id) == true)
            {
                var bothSentence = $"Input '{id}' was supplied as both text and a file.";

                return new InputFileExtraction(
                    request, null, bothSentence, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: bothSentence);
            }

            if (!several && refGroups?.ContainsKey(id) == true)
            {
                var bothSentence = $"Input '{id}' was supplied as both a file and a previous run.";

                return new InputFileExtraction(
                    request, null, bothSentence, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: bothSentence);
            }

            // #872 (review fix, round 1 of task 3.5): a several (array<text>)
            // id that is ALSO form-resolved (excludeFromCombine) cannot be
            // combined — the form response's value is the value it verified,
            // not a typed row, and stamping it `typed` or letting a document
            // overwrite it leaves the origin claiming a FormResponse record for
            // a value that is actually the document's text (an internally-
            // inconsistent record). Form response stays its own mutually-
            // exclusive mode (#874 combines previous-run, not form), so a
            // document alongside one is refused here by name.
            if (several && excludeFromCombine?.Contains(id) == true)
            {
                var collisionSentence = $"Input '{id}' was supplied as both a document and a form response.";

                return new InputFileExtraction(
                    request, null, collisionSentence, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: collisionSentence);
            }

            if (documents.Count > 1 && !several)
            {
                if (spec is null)
                {
                    return new InputFileExtraction(
                        request, null, $"Input '{id}' is not declared by this package and takes no documents.", null,
                        ConsultGenerationJobStartError.InputsMismatch);
                }

                var takesOne = $"Input '{id}' is {DescribeDeclaredType(spec)} and takes one document; declare it an array of text to supply several.";

                return new InputFileExtraction(
                    request, null, takesOne, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: takesOne);
            }

            // #613/#671: an input the caller marked a transcript stamps that
            // origin for every element it holds; every other file is a
            // document. #728: an input the package DECLARES a transcript
            // (expectedContent) stamps it too, so the origin is right whatever
            // client submitted — the declaration is authoritative, the caller
            // flag still serves an undeclared input (the Zoom satellite). Only
            // the label changes — the observed digests, extractor and page
            // count below are computed identically.
            // #673: an ambient-scribe note is the transcript's twin — a package
            // declaration (expectedContent) or a caller flag, same as transcript,
            // but its own origin kind. Transcript is checked first; an input is one
            // or the other, never both.
            var kind = spec?.ExpectedContent == WorkflowExpectedContent.Transcript
                    || request.TranscriptInputs?.Contains(id) == true
                ? ConsultInputOriginKinds.Transcript
                : spec?.ExpectedContent == WorkflowExpectedContent.AmbientNote
                    || request.AmbientNoteInputs?.Contains(id) == true
                    ? ConsultInputOriginKinds.AmbientNote
                    : ConsultInputOriginKinds.Document;

            var texts = new List<ConsultInputValue>(documents.Count);
            var inputOrigins = new List<ConsultInputOrigin>(documents.Count);

            // #872 (final review, finding 1): a several id's typed rows,
            // already sitting in inputs[id] when there's a combine ahead
            // (below), share the same input and the same cap as its
            // documents — so the aggregate total starts from their length
            // rather than zero, or a combined input could carry unbounded
            // typed text behind one small document. Same text as the
            // `typed` origin hashes, so this is exactly what the combine
            // will add.
            var typedElements = several
                    && inputs.TryGetValue(id, out var existingForCap)
                    && existingForCap.Kind == ConsultInputKind.Array
                ? existingForCap.Elements!
                : Array.Empty<ConsultInputValue>();

            var total = typedElements.Sum(element =>
                (element.HasCanonical ? element.Canonical : element.AsJson()).Length);

            for (var index = 0; index < documents.Count; index++)
            {
                // #512: the file's digest, over the bytes as received and before
                // the parser touches them — the one thing the bytes leave on the
                // record, since they are cleared below and never kept.
                var fileSha256 = ConsultGenerationProvenance.Sha256Hex(documents[index].Content);
                var result = await DocumentExtraction.ExtractAsync(documents[index].Content, gateWait, cancellationToken, ocr, ocrMinConfidence, speechToText, sttMinConfidence);

                if (!DocumentExtraction.Succeeded(result))
                {
                    // Positioned — counted from one — only among several, so
                    // a single document's sentence is the preview's.
                    var detail = documents.Count == 1
                        ? DocumentExtractionCopy.For(result.Outcome)
                        : $"Input '{id}' document {index + 1} of {documents.Count}: {DocumentExtractionCopy.For(result.Outcome)}";

                    return new InputFileExtraction(request, null, detail, result.Outcome, SenderSafeError: detail);
                }

                // The aggregate cap (v9 design § 7): each document is bounded
                // by the parser, the input by what an input may carry — the
                // same bound the door holds typed text to, first knowable
                // here. Raw lengths, before normalisation, as the door's are.
                total += result.Text!.Length;

                if (total > ConsultGenerationJobs.MaxInputLength)
                {
                    var detail = $"Input '{id}' exceeds {ConsultGenerationJobs.MaxInputLength / 1024} KB across its {documents.Count} documents.";

                    return new InputFileExtraction(
                        request, null, detail, null, ConsultGenerationJobStartError.InputTooLong, SenderSafeError: detail);
                }

                // A document that read to nothing is still one element and
                // still one origin: the record says which one it was.
                texts.Add(ConsultInputValue.OfText(result.Text!));
                // #512: the reading's digest is over the text as it enters the
                // effective-input map — extraction has already normalised it,
                // and NormalizeInputs below is idempotent over it — so the two
                // hashes the record carries for one document are the file and
                // exactly the bytes the input hash saw for it.
                // #730: an OCR'd image stamps the `image` origin, observed from
                // the bytes — it wins over the input's declaration (image-ness is
                // a server fact). Every other element keeps the input's kind.
                var elementKind = result.FromImage ? ConsultInputOriginKinds.Image : kind;
                if (result.OcrModelVersion is { } ocrModelVersion)
                    ocrModelVersions[fileSha256] = ocrModelVersion;
                inputOrigins.Add(new ConsultInputOrigin(
                    elementKind,
                    result.ExtractorId,
                    result.PageCount,
                    result.TrackedChangesResolved,
                    FileSha256: fileSha256,
                    TextSha256: ConsultGenerationProvenance.Sha256Hex(CanonicalText.Normalize(result.Text!))));
            }

            // #872: for a mixed array<text> input the request may already carry
            // typed rows in inputs[id]; keep them, in order, ahead of the
            // documents, each with a positional `typed` origin. Round 1: an id
            // ResolveInputRefsAsync already resolved (or, per the task 3.5
            // review fix above, a form/rerun-resolved one) never reaches this
            // branch — that combination is refused by name above, before any
            // byte is parsed, rather than silently combined or overwritten.
            // So `several` here is never also an excluded id.
            if (several)
            {
                // #874: a reference sharing this input is the third source —
                // typed rows → documents → previous-run. Its elements are
                // already extracted text, so they add no parse cost, but they
                // count toward the same aggregate cap the typed rows and
                // documents do (checked once, after the document loop's own
                // incremental checks above).
                var refGroup = refGroups?.GetValueOrDefault(id);
                if (refGroup is { Elements.Count: > 0 })
                {
                    total += refGroup.Elements.Sum(RawLength);
                    if (total > ConsultGenerationJobs.MaxInputLength)
                    {
                        var detail = $"Input '{id}' exceeds {ConsultGenerationJobs.MaxInputLength / 1024} KB.";

                        return new InputFileExtraction(
                            request, null, detail, null, ConsultGenerationJobStartError.InputTooLong, SenderSafeError: detail);
                    }
                }

                // typedElements: computed above, ahead of the loop, to seed
                // the aggregate cap with the same rows this combines.
                // #1144: the order is the order sent — each document's and each
                // reference's requested position places it among the typed rows
                // (PlaceElements); no positions, today's typed → documents →
                // previous-run.
                var placed = texts
                    .Select((text, index) => new PlacedElement(text, inputOrigins[index], documents[index].Position))
                    .ToList();
                if (refGroup != null)
                {
                    placed.AddRange(refGroup.Elements.Select((element, index) => new PlacedElement(element, refGroup.Origins[index], refGroup.Positions[index])));
                    combinedRefIds.Add(id);
                }

                var (combined, combinedOrigins) = PlaceElements(typedElements, placed);
                inputs[id] = ConsultInputValue.OfArray(combined);
                origins[id] = combinedOrigins;
            }
            else
            {
                // A single document into a text (non-several) input is the
                // text it always was, so hash definitions 3 and 4 see the
                // same bytes they did — unaffected by the combine above.
                inputs[id] = texts[0];
                origins[id] = inputOrigins;
            }
        }

        // #874: a previous-run reference sharing its id with typed rows but
        // NO document never enters the file loop above (nothing to extract) —
        // assemble it here, the single remaining input-assembly path, in the
        // same typed → previous-run order and under the same aggregate cap. A
        // reference whose id also had documents was already folded in above
        // (combinedRefIds), and a standalone reference wrote its own input in
        // ResolveInputRefsAsync and never reached refGroups at all — so every
        // id left here shares its input with a typed value.
        foreach (var (id, refGroup) in (refGroups ?? new Dictionary<string, RefGroup>())
            .OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (combinedRefIds.Contains(id))
            {
                continue;
            }

            var spec = declared.GetValueOrDefault(id);
            var several = spec != null
                && WorkflowInputTypes.Of(spec) == WorkflowInputTypes.Array
                && WorkflowInputTypes.ElementTypeOf(spec) == WorkflowInputTypes.Text;

            // A form-resolved id (its Inputs value is the value the form
            // response verified, not a typed row) that ALSO carries a
            // previous-run reference cannot combine — form response stays its
            // own mutually-exclusive mode (#874 combines previous-run, not
            // form). The post-loop twin of the file-loop's form+document
            // refusal above: without it, the ref would be combined here and
            // then the FormResponse origin merge in StartAsync would overwrite
            // the whole origin list, leaving a 2-element value against 1 origin
            // and dropping the previous-run lineage. Refused by name for both
            // scalar and array<text>, since form is never combined either way.
            if (excludeFromCombine?.Contains(id) == true)
            {
                var collisionSentence = $"Input '{id}' was supplied as both a form response and a previous run.";

                return new InputFileExtraction(
                    request, null, collisionSentence, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: collisionSentence);
            }

            // A scalar input cannot hold both a typed value and a reference —
            // the manifest-aware twin of ValidateRequest's old text+ref refusal
            // (relocated for #874, exactly as the text+file one was for #872,
            // because only here is a declared array<text> distinguishable from
            // a scalar). An array<text> input combines them below.
            if (!several)
            {
                var bothSentence = $"Input '{id}' was supplied as both text and a previous run.";

                return new InputFileExtraction(
                    request, null, bothSentence, null, ConsultGenerationJobStartError.InputsMismatch, SenderSafeError: bothSentence);
            }

            var typedElements = inputs.TryGetValue(id, out var existing) && existing.Kind == ConsultInputKind.Array
                ? existing.Elements!
                : Array.Empty<ConsultInputValue>();

            var total = typedElements.Sum(RawLength) + refGroup.Elements.Sum(RawLength);
            if (total > ConsultGenerationJobs.MaxInputLength)
            {
                var detail = $"Input '{id}' exceeds {ConsultGenerationJobs.MaxInputLength / 1024} KB.";

                return new InputFileExtraction(
                    request, null, detail, null, ConsultGenerationJobStartError.InputTooLong, SenderSafeError: detail);
            }

            // #1144: the references take their requested positions among the
            // typed rows (PlaceElements); none, appended as before.
            var (combined, combinedOrigins) = PlaceElements(
                typedElements,
                refGroup.Elements.Select((element, index) => new PlacedElement(element, refGroup.Origins[index], refGroup.Positions[index])).ToList());

            inputs[id] = ConsultInputValue.OfArray(combined);
            origins[id] = combinedOrigins;
        }

        // InputFiles cleared here, and this is load-bearing rather than tidy:
        // the request is carried verbatim into the orchestration input, which
        // Durable persists to the storage account and spills to blob past the
        // inline limit. Leaving the bytes on would put every attached document
        // at rest with no retention story, contradicting the promise that
        // extraction keeps them transient (docs/DOCUMENT_INPUT.md § 5).
        // Nothing downstream needs them: the text is in Inputs. #613/#671:
        // TranscriptInputs is cleared for the same reason InputFormRefs is —
        // it has done its work here (the transcript origins are stamped) and
        // must not ride the durable payload a sleeping instance re-reads.
        // #673: AmbientNoteInputs is cleared for the same reason. #991:
        // InputFormFiles is cleared at the start, right after its verification.
        return new InputFileExtraction(
            request with { Inputs = inputs, InputFiles = null, TranscriptInputs = null, AmbientNoteInputs = null },
            origins,
            null,
            null,
            OcrModelVersions: ocrModelVersions.Count > 0 ? ocrModelVersions : null);
    }

    /// <summary>"a text", "an enum", "an array of object" — for a sentence about a declaration.</summary>
    private static string DescribeDeclaredType(WorkflowInputSpec spec) => WorkflowDeclarationNode.Of(spec).Describe();

    /// <summary>
    /// Line endings to LF, trailing whitespace off the end — applied to every
    /// input, typed and extracted alike, before the effective-input hash sees
    /// any of it (#238, docs/DOCUMENT_INPUT.md § 2).
    ///
    /// Nothing here normalised before, so the same referral pasted from a
    /// Windows editor and attached as a file hashed differently for no reason
    /// a reader of the record could see. Normalising only extracted text would
    /// have kept that split, which is the property this milestone exists to
    /// close. The hash *definition* is unchanged — only the text reaching it —
    /// so DeclaredInputsHashVersion stays 3.
    /// </summary>
    internal static ConsultGenerationRequest NormalizeInputs(ConsultGenerationRequest request)
    {
        var draft = CanonicalText.Normalize(request.ConsultDraft);

        if (request.Inputs is not { Count: > 0 })
        {
            return request with { ConsultDraft = draft };
        }

        var normalized = new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);

        foreach (var (id, value) in request.Inputs)
        {
            normalized[id] = NormalizeValue(value);
        }

        return request with { ConsultDraft = draft, Inputs = normalized };
    }

    /// <summary>
    /// Only text carries whitespace worth normalising; a boolean has none,
    /// and normalising it would erase the type. A number is the digits the
    /// caller sent. Structure is rebuilt with every text scalar inside it
    /// normalised — per element, per field — in the order it arrived, which
    /// definition 5 treats as significant (#422, v9 § 8). The "hook
    /// CanonicalText does not have" is this composition rather than a change
    /// to CanonicalText, which stays the one rule applied to one string.
    /// </summary>
    private static ConsultInputValue NormalizeValue(ConsultInputValue value) => value.Kind switch
    {
        ConsultInputKind.Text => ConsultInputValue.OfText(CanonicalText.Normalize(value.Text ?? string.Empty)),
        ConsultInputKind.Object => ConsultInputValue.OfObject(
            value.Fields!.Select(field => new ConsultInputEntry(field.Id, NormalizeValue(field.Value)))),
        ConsultInputKind.Array => ConsultInputValue.OfArray(value.Elements!.Select(NormalizeValue)),
        _ => value
    };

    internal static EffectiveInputsResolution ResolveEffectiveInputs(
        ConsultGenerationRequest request,
        WorkflowPackageManifest manifest)
    {
        if (manifest.SpecVersion < 7)
        {
            if (request.Inputs is { Count: > 0 })
            {
                var foreign = request.Inputs.Keys
                    .Where(id => !string.Equals(id, ConsultDraftInputId, StringComparison.Ordinal))
                    .Order(StringComparer.Ordinal)
                    .ToList();
                if (foreign.Count > 0)
                {
                    return new EffectiveInputsResolution(null, null,
                        $"Inputs names undeclared input(s) {string.Join(", ", foreign.Select(id => $"'{id}'"))}: a specVersion {manifest.SpecVersion} package accepts only consult_draft.");
                }

                // v9 layer 1 (#421): the draft folds into the v5/v6 shape through
                // its canonical string, which structure does not have. Refused
                // here, where the input can be named, rather than thrown at the
                // fold. An authored id and fixed prose, so sender-safe.
                if (request.Inputs.TryGetValue(ConsultDraftInputId, out var draft)
                    && draft.Kind is ConsultInputKind.Number or ConsultInputKind.Object or ConsultInputKind.Array)
                {
                    var legacyDetail = $"Input 'consult_draft' is the consult draft and must be sent as a JSON string; got {draft.Described}.";
                    return new EffectiveInputsResolution(null, null, legacyDetail, legacyDetail);
                }
            }

            return new EffectiveInputsResolution(null, null, null);
        }

        var declared = manifest.Inputs ?? new List<WorkflowInputSpec>();
        var supplied = request.Inputs is { Count: > 0 }
            ? request.Inputs
            : !string.IsNullOrWhiteSpace(request.ConsultDraft)
                ? new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal)
                    { [ConsultDraftInputId] = ConsultInputValue.OfText(request.ConsultDraft) }
                : null;

        if (supplied is null)
        {
            const string noneSupplied = "No inputs were supplied.";
            return new EffectiveInputsResolution(null, null, noneSupplied, noneSupplied);
        }

        var declaredIds = declared.Select(input => input.Id).ToHashSet(StringComparer.Ordinal);
        var unknown = supplied.Keys
            .Where(id => !declaredIds.Contains(id))
            .Order(StringComparer.Ordinal)
            .ToList();
        if (unknown.Count > 0)
        {
            // No SenderSafeError, deliberately: these ids are the CALLER's, and
            // on the email door an input id is an attachment's filename stem —
            // "Smith_John_referral" (EmailAttachmentInputs). Email cannot in
            // fact reach this branch, since it only ever assigns inputs it
            // matched against declared ids, but the guarantee is about the
            // sentence rather than the door that produced it.
            return new EffectiveInputsResolution(null, null,
                $"Unknown input(s) {string.Join(", ", unknown.Select(id => $"'{id}'"))} (declared: {string.Join(", ", declaredIds.Order(StringComparer.Ordinal))}).");
        }

        var missing = declared
            .Where(input => input.Required
                && (!supplied.TryGetValue(input.Id, out var value) || value.IsBlank))
            .Select(input => input.Id)
            .ToList();
        if (missing.Count > 0)
        {
            // Every id here is DECLARED — it is missing from the request, so it
            // was read off the manifest, not out of the caller's message. This
            // is the sentence an emailed refusal most often needs.
            var missingDetail = $"Required input(s) {string.Join(", ", missing.Select(id => $"'{id}'"))} missing.";
            return new EffectiveInputsResolution(null, null, missingDetail, missingDetail);
        }

        // v8: a supplied value must be canonical for its declared type
        // (package-format-v8-design.md § 4). Rejected, never normalised —
        // silently rewriting '2026-8-1' would hash a value nobody sent, and
        // provenance would record input that never arrived. An absent optional
        // is not checked: absence is not a malformed value.
        // #729: a union input's value must match one of its arms; the matched
        // arm (first in declared order) is recorded for provenance.
        var resolvedTypes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var input in declared)
        {
            if (!supplied.TryGetValue(input.Id, out var value) || value.IsBlank)
            {
                continue;
            }

            if (input.Type is { IsUnion: true })
            {
                var (arm, complaint) = MatchUnionArm(input, value);
                if (complaint != null)
                {
                    return new EffectiveInputsResolution(null, null, $"Input '{input.Id}' {complaint}");
                }

                resolvedTypes[input.Id] = arm!;
                continue;
            }

            var expected = CanonicalFormComplaint(input, value);
            if (expected != null)
            {
                // No SenderSafeError: every canonical-form complaint ends in
                // got '<the supplied value>'. A date input's rejected value is a
                // date of service — the plain case for why a refusal reply may
                // not quote what was sent. The web door still shows it.
                return new EffectiveInputsResolution(null, null, $"Input '{input.Id}' {expected}");
            }
        }

        // The resolver map covers every declared id — an absent optional input
        // renders as empty (package-format-v7-design.md § 3 resolution rule).
        var effective = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var input in declared)
        {
            // The resolver map is strings: item:, node: and data: bindings are
            // strings too, and the renderer re-types the declared inputs from
            // VariableTypes rather than carrying a union here. A scalar is its
            // canonical string; structure is its carrier (ResolverForm).
            effective[input.Id] = supplied.TryGetValue(input.Id, out var value)
                ? ResolverForm(value)
                : string.Empty;
        }

        return new EffectiveInputsResolution(
            effective, supplied, null,
            ResolvedInputTypes: resolvedTypes.Count > 0 ? resolvedTypes : null);
    }

    /// <summary>
    /// #729: which arm of a union input the supplied value matches — the first,
    /// in declared order, whose per-arm complaint is null. Reuses the whole
    /// ValueComplaint machinery per arm (the input's one items/fields/values
    /// serves the sub-declaring arm). Returns the matched arm, or a combined
    /// refusal completing "Input '&lt;id&gt;' …" that names every arm.
    /// </summary>
    internal static (string? Arm, string? Complaint) MatchUnionArm(WorkflowInputSpec input, ConsultInputValue value)
    {
        var baseNode = WorkflowDeclarationNode.Of(input);

        foreach (var arm in WorkflowInputTypes.TypesOf(input))
        {
            if (ValueComplaint(baseNode with { Type = arm }, value, where: string.Empty) == null)
            {
                return (arm, null);
            }
        }

        var alternatives = WorkflowInputTypes.TypesOf(input)
            .Select(arm => (baseNode with { Type = arm }).Describe());
        return (null, $"accepts {string.Join(" or ", alternatives)}; got {value.Described}.");
    }

    /// <summary>
    /// The one place shape is decided (v9 § 10, #423): what a supplied value
    /// becomes on the string-map road to the renderer. A scalar is its
    /// canonical string, as v7 and v8 carried it. Structure has none and
    /// travels as its wire JSON instead, reconstructed at the last hop by the
    /// renderer, which is told to by the variable's declared type — the same
    /// mechanism v8 used for a date and a boolean. Lossless, so no second
    /// payload slot is needed and every in-flight job replays untouched: the
    /// maps have the same shape they always had.
    /// </summary>
    internal static string ResolverForm(ConsultInputValue value) =>
        value.HasCanonical ? value.Canonical : value.AsJson();

    /// <summary>
    /// What is wrong with a supplied value for its declared type, or null when
    /// nothing is. Phrased to complete "Input '&lt;id&gt;' …" so the caller
    /// always names the input — a message that says only "invalid date" makes
    /// the author hunt for which field.
    ///
    /// v9 (#424): declaration-aware. A number wants a JSON number; an object
    /// wants exactly its declared fields, each a canonical scalar; an array
    /// wants every element canonical for its items, names the element that
    /// is not, and — required — has at least one. A v8 scalar input still
    /// refuses structure. Messages name kinds, ids and indices, never a
    /// structured value.
    /// </summary>
    internal static string? CanonicalFormComplaint(WorkflowInputSpec input, ConsultInputValue value)
        => ValueComplaint(WorkflowDeclarationNode.Of(input), value, where: string.Empty);

    /// <summary>
    /// v10 (#493): the one rule at every level. A declaration node is an
    /// input, a field or an array's element; the sentence completes "Input
    /// '&lt;id&gt;' " with the path spelled — "element 1 field 'contact' field
    /// 'phone' is a text and …" — and a one-level declaration reads exactly
    /// as it did at v9.
    /// </summary>
    private static string? ValueComplaint(WorkflowDeclarationNode node, ConsultInputValue value, string where) =>
        node.Type switch
        {
            WorkflowInputTypes.Object => ObjectComplaint(node, value, where),
            WorkflowInputTypes.Array => ArrayComplaint(node, value, where),
            _ => ScalarComplaint(node.Type, node.Values, value) is { } scalar ? $"{where}{scalar}" : null
        };

    /// <summary>
    /// The scalar rule, for an input, a field or an array element alike. Shape
    /// first: the JSON kind and the declared type must agree — this is the 422
    /// half of the strictness, a well-formed request whose value disagrees
    /// with the declaration. Then the canonical form: a date's spelling, an
    /// enum's membership.
    /// </summary>
    private static string? ScalarComplaint(string type, IReadOnlyList<string>? values, ConsultInputValue value)
    {
        if (type == WorkflowInputTypes.Number)
        {
            return value.IsNumber ? null : $"is a number and must be sent as a JSON number; got {value.Described}.";
        }

        // A number, an object, an array or a null in an input declared as one of
        // v8's scalars. The message names the kind, never the value.
        if (value.Kind is ConsultInputKind.Number or ConsultInputKind.Object or ConsultInputKind.Array or ConsultInputKind.Null)
        {
            return type == WorkflowInputTypes.Boolean
                ? $"is a boolean and must be sent as JSON true or false; got {value.Described}."
                : $"is a {type} and must be sent as a JSON string; got {value.Described}.";
        }

        if (type == WorkflowInputTypes.Boolean && !value.IsBoolean)
        {
            return $"is a boolean and must be sent as JSON true or false, not a string; got '{value.Canonical}'.";
        }

        if (type != WorkflowInputTypes.Boolean && value.IsBoolean)
        {
            return $"is a {type} and must be sent as a JSON string; got a boolean.";
        }

        return type switch
        {
            WorkflowInputTypes.Date when !DateOnly.TryParseExact(
                value.Canonical, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) =>
                $"is a date and must be written YYYY-MM-DD; got '{value.Canonical}'.",

            WorkflowInputTypes.Enum when values?.Contains(value.Canonical, StringComparer.Ordinal) != true =>
                $"accepts {string.Join(", ", (values ?? new List<string>()).Select(v => $"'{v}'"))}; got '{value.Canonical}'.",

            _ => null
        };
    }

    /// <summary>
    /// An object against its declared fields: exactly the declared keys, every
    /// required one present, no null (absence is spelled by leaving the key
    /// out — v9 § 4, operator's decision), each value canonical for its field.
    /// <paramref name="where"/> is empty for an object input and "element N "
    /// for an element of an array of objects.
    /// </summary>
    private static string? ObjectComplaint(WorkflowDeclarationNode node, ConsultInputValue value, string where)
    {
        if (!value.IsObject)
        {
            return $"{where}is an object and must be sent as a JSON object; got {value.Described}.";
        }

        var fields = node.Fields ?? Array.Empty<WorkflowDeclarationNode>();
        var declared = fields.ToDictionary(field => field.Id, StringComparer.Ordinal);
        var supplied = new HashSet<string>(StringComparer.Ordinal);

        foreach (var entry in value.Fields!)
        {
            if (!declared.TryGetValue(entry.Id, out var field))
            {
                return $"{where}has a field '{entry.Id}' it does not declare (fields: {string.Join(", ", fields.Select(f => f.Id))}).";
            }

            supplied.Add(entry.Id);

            if (entry.Value.IsNull)
            {
                return $"{where}field '{entry.Id}' is null; omit an optional field instead.";
            }

            var complaint = ValueComplaint(field, entry.Value, where: $"{where}field '{entry.Id}' ");
            if (complaint != null)
            {
                return complaint;
            }
        }

        var missing = fields.FirstOrDefault(field => field.Required && !supplied.Contains(field.Id));

        return missing is null ? null : $"{where}is missing required field '{missing.Id}'.";
    }

    /// <summary>
    /// An array against its declared items: a JSON array; not empty when the
    /// input is required (present and empty is not absent, v9 § 4, so the
    /// required check above let it through to be refused here by name); no
    /// null element; each element canonical for the items — a scalar rule, or
    /// the object rule for an array of objects.
    /// </summary>
    private static string? ArrayComplaint(WorkflowDeclarationNode node, ConsultInputValue value, string where)
    {
        if (!value.IsArray)
        {
            return $"{where}is an array and must be sent as a JSON array; got {value.Described}.";
        }

        if (node.Required && value.Elements!.Count == 0)
        {
            return $"{where}is required and has no entries.";
        }

        // The element's declaration: a bare items keeps the v9 reading; an
        // element spec (v10) carries its own shape. Text when undeclared.
        var element = node.Items ?? new WorkflowDeclarationNode(WorkflowInputTypes.Text, node.Label, true, null, null, null);

        for (var index = 0; index < value.Elements!.Count; index++)
        {
            if (value.Elements[index].IsNull)
            {
                return $"{where}element {index} is null.";
            }

            var complaint = ValueComplaint(element, value.Elements[index], where: $"{where}element {index} ");
            if (complaint != null)
            {
                return complaint;
            }
        }

        return null;
    }

    /// <summary>
    /// v25 (B4 #1003; #760 retired): the hash of a 22-24 custom schema, as the
    /// record stamps it - the schema file parsed and re-serialised (formatting
    /// normalised, no key removed: a custom schema may use "title" or
    /// "description" as real property names, which CanonicalizeSchema would
    /// strip), then SHA-256. Null when the node or package does not carry one.
    /// </summary>
    internal static string? CustomSchemaHashOf(WorkflowNodeSpec node, WorkflowPackageManifest? manifest, IReadOnlyDictionary<string, string>? files)
    {
        if (node.Output?.Schema is not { } schemaId
            || manifest?.CustomSchemas?.GetValueOrDefault(schemaId) is not { } file
            || files?.GetValueOrDefault(file) is not { } body)
        {
            return null;
        }

        try
        {
            return ConsultGenerationProvenance.Sha256Hex(JsonNode.Parse(body)!.ToJsonString());
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    internal static ConsultNodeDescriptor DescribeNode(
        WorkflowNodeSpec node,
        IReadOnlyDictionary<string, string>? schemaContracts,
        IReadOnlyDictionary<string, OutputContractEntry>? contractAgents = null,
        IReadOnlyDictionary<string, string>? macroFiles = null,
        IReadOnlyList<WorkflowMacroSpec>? macros = null,
        WorkflowFormatCatalog? formats = null,
        IReadOnlyDictionary<string, WorkflowStampedFormat>? stampedFormats = null,
        IReadOnlySet<string>? reads = null,
        IReadOnlyDictionary<string, string>? effectiveInputs = null,
        WorkflowPackageManifest? manifest = null,
        // v26 (#1154): the flow nodes resolved, and the branch this node took
        // when it is an if/case decided by the fire set.
        WorkflowFlowNodes.Resolved? flows = null,
        string? branch = null,
        // v26 (#1155): the deliverables this node's prompt reads.
        IReadOnlySet<string>? deliverableReads = null,
        // v26 (#1156): the settled collection sets, for a loop row's count.
        IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>>? collectionSets = null)
    {
        // v26 (#1154, design § 1.5): a flow node is structural — no format, no
        // prompt — and its row carries its kind, its bodies and its decision.
        if (flows is not null && flows.Flows.TryGetValue(node.Id, out var flow))
        {
            return DescribeFlowNodeAt26(flow, reads, branch, collectionSets, flows);
        }

        // v30 (#1343, design § 4.2): a let runs as a computed node — no prompt, no model.
        if (node.Let is not null && manifest?.SpecVersion >= 30)
        {
            return DescribeLetAt30(node, formats, stampedFormats, macroFiles, reads, manifest, flows);
        }

        // v25 (B2 #1001, design § 3.7): a node that declares a format is
        // resolved from its package's own stamped formats version — the stamp
        // first (hash, producer, agent or op as recorded at publish), else the
        // catalogue the package loaded against; a package-local format is
        // custom and runs the catalogue's generic agent. Dispatch is B4's; here
        // the identity travels. An aggregator declares no format.
        if (node.Format is { } formatId)
        {
            return DescribeNodeAt25(node, formatId, formats, stampedFormats, macroFiles, macros, reads, effectiveInputs, manifest, flows, deliverableReads);
        }

        // v10 (#495): a classifier's contract is implied by its kind — the one
        // shape no package declares by schema id.
        var outputContract = WorkflowNodeKinds.IsClassifier(node)
            ? OutputContracts.Classification
            : node.Output is null
                ? null
                : schemaContracts?.GetValueOrDefault(node.Output.Schema)
                    ?? throw new InvalidOperationException(
                        $"Node '{node.Id}' declares schema '{node.Output.Schema}' with no resolved output contract.");

        // #923 phase 2: resolve the node's agent pin at job-start and thread it to
        // the activity. A template runs no agent. v25 (B4 #1003, #760 retired): a
        // CUSTOM node runs the formats catalogue's generic agent - its schema goes
        // into the prompt and the engine validates the reply - and records its
        // schema's hash. Every other model node uses its contract's catalog agent
        // (the text default when it declares none).
        string? agentName = null;
        string? agentVersion = null;
        string? customSchemaHash = null;
        if (node.Prompt is not null && !WorkflowNodeKinds.IsTemplate(node))
        {
            if (string.Equals(outputContract, OutputContracts.Custom, StringComparison.Ordinal))
            {
                if (formats is not null)
                {
                    agentName = formats.CustomProducer.AgentName;
                    agentVersion = formats.CustomProducer.AgentVersion.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }

                customSchemaHash = CustomSchemaHashOf(node, manifest, macroFiles);
            }
            else if (contractAgents?.GetValueOrDefault(outputContract ?? OutputContracts.Text) is { } entry)
            {
                agentName = entry.AgentName;
                agentVersion = entry.AgentVersion;
            }
        }

        return new ConsultNodeDescriptor(
            node.Id,
            node.Label,
            node.Prompt,
            node.Bindings?.ToDictionary(
                pair => pair.Key,
                pair => new ConsultNodeBindingDescriptor(pair.Value.From, pair.Value.As),
                StringComparer.Ordinal),
            OutputContract: outputContract,
            FailIfEmpty: node.Output?.FailIfEmpty,
            ForEach: node.ForEach,
            ConceptSource: WorkflowNodeDefaults.WellKnownConceptSources.GetValueOrDefault(node.Id, node.Id),
            Aggregate: node.Aggregate,
            Values: WorkflowNodeKinds.IsClassifier(node) ? node.Values : null,
            // v11 #550: only true or null — an indifferent or pre-v11 node
            // writes the bytes it always wrote.
            Reproducible: node.Reproducible == true ? true : null,
            // v12 #624: the check's whole declaration — the explicit
            // discriminator downstream.
            Check: WorkflowNodeKinds.IsCheck(node)
                ? new ConsultCheckDescriptor(node.Op!, node.Of!, node.In!, node.FailWith!)
                : null,
            // v12 #634: only true or null — every other node writes the
            // bytes it always wrote.
            Template: WorkflowNodeKinds.IsTemplate(node) ? true : null,
            // #923 phase 2: the stamped catalog version's agent for this node;
            // #760: the content-addressed agent for a custom node.
            AgentName: agentName,
            AgentVersion: agentVersion,
            // #760: the custom schema's hash, recorded for provenance on the node.
            CustomSchemaHash: customSchemaHash,
            // v23 #955: the node's macro attachments, snapshotted with their
            // placement and when so the orchestrator resolves them at run time.
            // v24 #957: plus forItem, and the classifiers the macro's text reads
            // (a {{classification:x}} token needs x answered before the macro is
            // expanded — a scheduling dependency the Phase 1 snapshot missed).
            Macros: node.Macros?
                .Select(macro => new ConsultNodeMacroDescriptor(
                    macro.Id, macro.IsAfter, macro.When, macro.ForItem, ClassifiersReadBy(macro.Id, macros, macroFiles), macro.If))
                .ToList());
    }

    /// <summary>
    /// v30 (#1343, design § 4.2): a let's row — producer computed, operation let, its
    /// expression and type; a format type carries the format's id and hash as a
    /// model node's does, a scalar type neither. It fans under its loop as any body
    /// node does, and its reads are the expression's (the walk's edges).
    /// </summary>
    private static ConsultNodeDescriptor DescribeLetAt30(
        WorkflowNodeSpec node,
        WorkflowFormatCatalog? formats,
        IReadOnlyDictionary<string, WorkflowStampedFormat>? stampedFormats,
        IReadOnlyDictionary<string, string>? macroFiles,
        IReadOnlySet<string>? reads,
        WorkflowPackageManifest manifest,
        WorkflowFlowNodes.Resolved? flows)
    {
        var type = node.Type ?? WorkflowLetAt30.Text;
        string? format = null;
        string? formatHash = null;

        if (WorkflowLetAt30.ScalarSpecOf(type) is null)
        {
            format = type;
            formatHash = stampedFormats?.GetValueOrDefault(type)?.FormatHash
                ?? (formats is not null && formats.TryGet(type, out var catalogue) ? WorkflowFormatSpecJson.Sha256Hex(catalogue!.CanonicalJson) : null)
                ?? (FormatSpecFor(type, null, macroFiles, manifest) is { } local ? WorkflowFormatSpecJson.Sha256Hex(WorkflowFormatSpecJson.CanonicalJson(local)) : null);
        }

        return new ConsultNodeDescriptor(
            node.Id,
            node.Label,
            ForEach: node.ForEach ?? (flows?.LoopOf(node.Id) is { } loopId && flows.Flows.TryGetValue(loopId, out var loop) ? loop.Collection : null),
            ConceptSource: WorkflowNodeDefaults.WellKnownConceptSources.GetValueOrDefault(node.Id, node.Id),
            Format: format,
            Producer: WorkflowFormatProducers.Computed,
            FormatHash: formatHash,
            Op: WorkflowLetAt30.Op,
            Reads: reads is { Count: > 0 } ? reads.Order(StringComparer.Ordinal).ToList() : null,
            OnInvalid: node.OnInvalid,
            In: flows?.Owner.GetValueOrDefault(node.Id),
            Let: node.Let,
            LetType: type);
    }

    private static ConsultNodeDescriptor DescribeNodeAt25(
        WorkflowNodeSpec node,
        string formatId,
        WorkflowFormatCatalog? formats,
        IReadOnlyDictionary<string, WorkflowStampedFormat>? stampedFormats,
        IReadOnlyDictionary<string, string>? macroFiles,
        IReadOnlyList<WorkflowMacroSpec>? macros,
        IReadOnlySet<string>? reads,
        IReadOnlyDictionary<string, string>? effectiveInputs,
        WorkflowPackageManifest? manifest,
        WorkflowFlowNodes.Resolved? flows = null,
        IReadOnlySet<string>? deliverableReads = null)
    {
        string? producer = null;
        string? formatHash = null;
        string? op = null;
        string? agentName = null;
        string? agentVersion = null;

        if (stampedFormats?.GetValueOrDefault(formatId) is { } stamped)
        {
            producer = stamped.Producer;
            formatHash = stamped.FormatHash;
            op = stamped.Op;
            agentName = stamped.AgentName;
            agentVersion = stamped.AgentVersion?.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        else if (formats is not null && formats.TryGet(formatId, out var catalogueFormat))
        {
            producer = catalogueFormat!.Spec.Producer;
            formatHash = WorkflowFormatSpecJson.Sha256Hex(catalogueFormat.CanonicalJson);
            op = catalogueFormat.Entry.Op;
            agentName = catalogueFormat.Entry.AgentName;
            agentVersion = catalogueFormat.Entry.AgentVersion?.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        else if (formats is not null)
        {
            // A package-local format with no stamp (a bare fixture): custom, the
            // generic agent; the hash is the local file's own (B4 #1003), so the
            // record and the activity's bytes-sent check hold without a stamp.
            producer = WorkflowFormatProducers.Custom;
            agentName = formats.CustomProducer.AgentName;
            agentVersion = formats.CustomProducer.AgentVersion.ToString(System.Globalization.CultureInfo.InvariantCulture);

            if (FormatSpecFor(formatId, null, macroFiles, manifest) is { } localSpec)
            {
                formatHash = WorkflowFormatSpecJson.Sha256Hex(WorkflowFormatSpecJson.CanonicalJson(localSpec));
            }
        }
        else
        {
            throw new InvalidOperationException(
                $"Node '{node.Id}' declares format '{formatId}', but the package carries no formats catalogue to resolve it against.");
        }

        // v25 (B4 #1003, design § 3.6): the node's with, resolved once here —
        // a values parameter into Values (a list, or an enum input's declared
        // values), a node parameter to the bare node id, a text parameter to
        // its literal or the referenced input's value — and its onInvalid.
        var resolved = ConsultNodeParameters.Resolve(
            node, FormatSpecFor(formatId, formats, macroFiles, manifest)?.Parameters, manifest, effectiveInputs);

        return new ConsultNodeDescriptor(
            node.Id,
            node.Label,
            node.Prompt,
            null,
            OutputContract: null,
            // v25 (B5 #1004, design § 3.6): the sentence lives on the node at 25
            // (output is refused); judged on the reply in the activity.
            FailIfEmpty: node.FailIfEmpty,
            // v26 (#1154, design § 1.4): a body node fans under its loop — the
            // loop's collection is its forEach, so it runs once per item and
            // reads its siblings item-aligned as a 25 fanned node did.
            // v27 (#1235): a branch node of an inner if/case fans under the LOOP
            // two levels up (LoopOf), as a loop's own body node does.
            ForEach: node.ForEach ?? (flows?.LoopOf(node.Id) is { } loopId && flows.Flows.TryGetValue(loopId, out var loop) ? loop.Collection : null),
            ConceptSource: WorkflowNodeDefaults.WellKnownConceptSources.GetValueOrDefault(node.Id, node.Id),
            Aggregate: node.Aggregate,
            // v25 (B8 #1027): an enum format's own answer set when no with
            // parameter supplied one — the closure and the dispatch read it.
            Values: resolved.Values ?? (FormatSpecFor(formatId, formats, macroFiles, manifest) is { Type: WorkflowInputTypes.Enum } enumSpec ? enumSpec.Values : null),
            Reproducible: node.Reproducible == true ? true : null,
            Template: producer == WorkflowFormatProducers.Rendered ? true : null,
            AgentName: agentName,
            AgentVersion: agentVersion,
            // v25 (B4 #1003): a custom producer's stamp hash is its format's.
            CustomSchemaHash: producer == WorkflowFormatProducers.Custom ? formatHash : null,
            Macros: node.Macros?
                .Select(macro => new ConsultNodeMacroDescriptor(
                    macro.Id, macro.IsAfter, macro.When, macro.ForItem, ClassifiersReadBy(macro.Id, macros, macroFiles), macro.If))
                .ToList(),
            Format: formatId,
            Producer: producer,
            FormatHash: formatHash,
            Op: op,
            Reads: reads is { Count: > 0 } ? reads.Order(StringComparer.Ordinal).ToList() : null,
            With: resolved.With,
            OnInvalid: node.OnInvalid,
            In: flows?.Owner.GetValueOrDefault(node.Id),
            // v26 (#1155): the deliverables its prompt reads, sorted.
            DeliverableReads: deliverableReads is { Count: > 0 } ? deliverableReads.Order(StringComparer.Ordinal).ToList() : null,
            // v26 (#1156, record storage 8): the prompt by path on the served row.
            Prompt: manifest?.SpecVersion >= 26 ? node.Prompt : null);
    }

    /// <summary>
    /// v26 (#1154, design § 1.5, § 10): a flow node's row — kind, collection or
    /// expression, body, ret (the taken body's for an if/case, null while
    /// undecided or when none) and the branch taken. Its Reads are what its
    /// decision reads (an if's expression, a case's subject), never its bodies.
    /// </summary>
    internal static ConsultNodeDescriptor DescribeFlowNodeAt26(
        WorkflowFlowNodes.Flow flow,
        IReadOnlySet<string>? reads,
        string? branch,
        IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string>>>? collectionSets = null,
        // v27 (#1235): the flow nodes resolved — an INNER if/case (one listed in a
        // loop's body) carries In (the loop) and the loop's collection as its
        // ForEach, so the engine decides it once per item, item-aligned; its
        // Ret and Branch stay null (per item: the Branches map, written as the
        // items decide).
        WorkflowFlowNodes.Resolved? flows = null)
    {
        var taken = flow.Kind is WorkflowFlowNodes.Kind.For or WorkflowFlowNodes.Kind.While
            ? flow.Bodies.FirstOrDefault()
            : branch is null ? null : flow.Bodies.FirstOrDefault(body => WorkflowFlowDecision.BranchLabel(body) == branch);
        var inner = flows is not null && flows.IsInner(flow.Node.Id);
        var loopOf = inner && flows!.LoopOf(flow.Node.Id) is { } loopId && flows.Flows.TryGetValue(loopId, out var loop) ? loop : null;

        return new ConsultNodeDescriptor(
            flow.Node.Id,
            flow.Node.Label,
            ForEach: loopOf?.Collection,
            ConceptSource: WorkflowNodeDefaults.WellKnownConceptSources.GetValueOrDefault(flow.Node.Id, flow.Node.Id),
            Reads: reads is { Count: > 0 } ? reads.Order(StringComparer.Ordinal).ToList() : null,
            Kind: flow.Kind switch { WorkflowFlowNodes.Kind.For => "for", WorkflowFlowNodes.Kind.If => "if", WorkflowFlowNodes.Kind.While => ConsultNodeFlows.While, _ => "case" },
            Collection: flow.Collection,
            Expression: flow.Expression,
            Body: flow.BodyNodeIds.Distinct(StringComparer.Ordinal).ToList(),
            Ret: taken?.RetNodeId,
            In: inner ? flows!.Owner.GetValueOrDefault(flow.Node.Id) : null,
            Branch: branch,
            // v26 (#1156, record storage 8): a loop row's count — the settled
            // fan's items (the folder after its items' gates, or the array input).
            Count: flow.Kind == WorkflowFlowNodes.Kind.For && flow.Collection is { } collection && collectionSets is not null
                && collectionSets.TryGetValue(WorkflowFanSources.CollectionIdOf(collection), out var items)
                ? items.Count
                : null,
            // v30 (#1342, design § 3): a while's bound, until and checkFirst.
            // v30 (#1342, design § 3.4): and a for's max and until.
            Max: flow.Kind is WorkflowFlowNodes.Kind.While or WorkflowFlowNodes.Kind.For ? flow.Node.Max : null,
            Until: flow.Kind is WorkflowFlowNodes.Kind.While or WorkflowFlowNodes.Kind.For ? flow.Node.Until : null,
            CheckFirst: flow.Kind == WorkflowFlowNodes.Kind.While && flow.Node.CheckFirst == true ? true : null,
            // v30 (#1344, design § 5): the field a for over objects names its items by.
            LabelField: flow.Kind == WorkflowFlowNodes.Kind.For ? flow.Node.LabelField : null);
    }

    /// <summary>v26 (#1154): a package at 26 — its manifest says so (26 keeps formats on its plain nodes, so <see cref="IsAt25"/> holds there too, rightly, for every 25 path).</summary>
    internal static bool IsAt26(WorkflowPackage package) => package.Manifest.SpecVersion >= 26;

    /// <summary>v26 (#1154): the flow nodes resolved as the validator resolved them (its sentences discarded: the package was validated at publish); none below 26.</summary>
    internal static WorkflowFlowNodes.Resolved FlowsOf(WorkflowPackage package)
    {
        if (!IsAt26(package))
        {
            return WorkflowFlowNodes.Resolved.None;
        }

        var inputsById = (package.Manifest.Inputs ?? new List<WorkflowInputSpec>())
            .GroupBy(input => input.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        return WorkflowFlowNodes.Resolve(
            package.Manifest,
            package.Data ?? new WorkflowPackageData(new Dictionary<string, string>(), new Dictionary<string, WorkflowDataCollection>()),
            inputsById,
            new List<string>());
    }

    /// <summary>The per-section step list: the forEach chain in manifest order; v26 (#1154) the loops' body nodes, which fan under their loops.</summary>
    internal static List<ConsultItemStepDescriptor> ChainSteps(WorkflowPackage package)
    {
        var flows = FlowsOf(package);
        return package.Nodes
            // v27 (#1235): a branch node of an inner if/case fans under the loop two levels up; the flow node itself is no step.
            .Where(node => node.ForEach != null || (node.If is null && node.Case is null && flows.LoopOf(node.Id) is not null))
            .Select(node => new ConsultItemStepDescriptor(node.Id, node.Label))
            .ToList();
    }

    /// <summary>The spec of a node's format: a package-local file (via the manifest's formats[] and the source files) or the catalogue's; null when neither resolves.</summary>
    internal static WorkflowFormatSpec? FormatSpecFor(
        string formatId,
        WorkflowFormatCatalog? formats,
        IReadOnlyDictionary<string, string>? files,
        WorkflowPackageManifest? manifest)
    {
        var local = manifest?.Formats?.FirstOrDefault(f => string.Equals(f.Id, formatId, StringComparison.Ordinal));

        if (local?.File is not null
            && files is not null
            && files.TryGetValue(local.File, out var json)
            && WorkflowFormatSpecJson.TryRead(json, $"Format '{formatId}'", new List<string>(), out var spec))
        {
            return spec;
        }

        return formats is not null && formats.TryGet(formatId, out var catalogue) ? catalogue!.Spec : null;
    }

    /// <summary>A package at 25: one that declares formats on its nodes (an aggregator declares none, so any node suffices).</summary>
    internal static bool IsAt25(WorkflowPackage package) => package.Nodes.Any(node => node.Format is not null);

    /// <summary>
    /// v25 (B3 #1002, design § 2): the derived edges of a 25 package, walked
    /// at job start through the validator's own walk — the same function, so
    /// the scheduler and the fire-set prune see the graph the validator saw.
    /// Null below 25.
    /// </summary>
    internal static IReadOnlyDictionary<string, IReadOnlySet<string>>? DeriveEdges(WorkflowPackage package) =>
        IsAt25(package) && package.SourceFiles is not null
            ? WorkflowDerivedEdges.Derive(package.Manifest, package.SourceFiles, package.Formats)
            : null;

    /// <summary>The classifier ids a library macro's text names through {{classification:…}}, or null when it names none (so a v23 payload writes the bytes it wrote).</summary>
    private static IReadOnlyList<string>? ClassifiersReadBy(
        string macroId, IReadOnlyList<WorkflowMacroSpec>? macros, IReadOnlyDictionary<string, string>? files)
    {
        var file = macros?.FirstOrDefault(macro => macro.Id == macroId)?.File;
        if (file is null || files is null || !files.TryGetValue(file, out var template))
        {
            return null;
        }

        var reads = WorkflowMacroPlaceholders.Pattern.Matches(template)
            .Select(match => WorkflowMacroPlaceholders.TokenOf(match))
            .Select(token => WorkflowMacroPlaceholders.TryParse(token, out var ns, out var id) && ns == "classification" ? id : null)
            .Where(id => id != null)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        return reads.Count == 0 ? null : reads!;
    }
}
