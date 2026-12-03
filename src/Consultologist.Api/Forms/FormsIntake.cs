using System.Globalization;
using System.Net;
using System.Text.Json;
using Consultologist.Api.Auth;
using Consultologist.Api.Jobs;
using Consultologist.Api.Models;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace Consultologist.Api.Forms;

/// <summary>
/// #539 (forms-intake-spike.md § 4.1, § 6 E4): the held-responses door — a
/// Power Automate flow pushes a form response and the API holds it for the
/// account the token resolves; the body names no account. Organisation
/// sign-in required (#517's rule); every status answers JSON (E4: the
/// connector reports any non-JSON body as an error, so the shared body-less
/// 401/403 helpers are not used here). Values are kept as the strings sent
/// and never logged — logs carry ids, counts, lengths and outcomes only.
/// </summary>
public sealed class FormsIntake
{
    internal const int MaxIdLength = 128;
    internal const int MaxInputs = 64;
    internal const int MaxValueLength = 256 * 1024;

    /// <summary>
    /// #1571 (D9): run-at-once's answer at a published 31 pin. At 31 only a form-channel input is filled from a response,
    /// and its object is taken as held, so this door's 5–30 coercion does not apply; the response is held for the picker.
    /// </summary>
    internal const string HeldAt31 = "A specVersion 31 workflow doesn't run at once from a form response; the response is held for the picker.";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IAccountAuthorizer _authorizer;
    private readonly IAccountStore _accounts;
    private readonly IFormResponseBlobStore _blobs;
    private readonly IFormResponseStore _rows;
    private readonly IAccountSettingsStore _settings;
    private readonly IConsultGenerationJobStarter _starter;
    private readonly IWorkflowPackagePinResolver _pinResolver;
    private readonly IWorkflowPackageStore _packageStore;
    private readonly V31.ICompiledPackageStore _compiledStore;
    private readonly ILogger<FormsIntake> _logger;

    public FormsIntake(
        IAccountAuthorizer authorizer,
        IAccountStore accounts,
        IFormResponseBlobStore blobs,
        IFormResponseStore rows,
        IAccountSettingsStore settings,
        IConsultGenerationJobStarter starter,
        IWorkflowPackagePinResolver pinResolver,
        IWorkflowPackageStore packageStore,
        V31.ICompiledPackageStore compiledStore,
        ILogger<FormsIntake> logger)
    {
        _authorizer = authorizer;
        _accounts = accounts;
        _blobs = blobs;
        _rows = rows;
        _settings = settings;
        _starter = starter;
        _pinResolver = pinResolver;
        _packageStore = packageStore;
        _compiledStore = compiledStore;
        _logger = logger;
    }

    /// <summary>
    /// The wire body. ResponseId rides as JSON so 17 and "17" both land (the
    /// flow sends a number). v25 (B6 #1005): an input's value is any JSON
    /// value — a string as ever, or a number, a boolean, an array, or the
    /// object that fills an object form input (payload version 2).
    /// </summary>
    public sealed record FormResponseSubmission(
        string? FormId,
        JsonElement? ResponseId,
        DateTimeOffset? SubmittedAtUtc,
        Dictionary<string, JsonElement>? Inputs);

    /// <summary>
    /// One function for both verbs: the Functions host does not route two
    /// functions sharing a template by method — the second silently loses
    /// and answers the host's bare 404, the exact E4 failure. Found live.
    /// </summary>
    [Function("FormsIntakeResponses")]
    public async Task<HttpResponseData> ResponsesAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "get", "options", Route = "Intake/Forms/Responses")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var options = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, options);
            return options;
        }

        var (account, refusal) = await AuthorizeOrganisationAsync(req, cancellationToken);
        if (refusal != null)
        {
            return refusal;
        }

        if (string.Equals(req.Method, "GET", StringComparison.OrdinalIgnoreCase))
        {
            var rows = await _rows.ListAsync(account!.AppUserId, cancellationToken);
            var list = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, list);
            await list.WriteAsJsonAsync(new { responses = rows.Select(ResponseOf).ToList() }, cancellationToken);
            return list;
        }

        FormResponseSubmission? submission;
        try
        {
            submission = JsonSerializer.Deserialize<FormResponseSubmission>(
                await new StreamReader(req.Body).ReadToEndAsync(cancellationToken), JsonOptions);
        }
        catch (JsonException)
        {
            return await ErrorAsync(req, HttpStatusCode.BadRequest, "Request body is not valid JSON.", cancellationToken);
        }

        var responseId = NormalizeResponseId(submission?.ResponseId);
        if (ValidateSubmission(submission, responseId) is { } validationError)
        {
            return await ErrorAsync(req, HttpStatusCode.BadRequest, validationError, cancellationToken);
        }

        var formId = submission!.FormId!;

        // Idempotent: the flow may retry, and a row — held or already
        // swept — means this response was taken. Swept values are never
        // resurrected by a late retry.
        var existing = await _rows.TryGetAsync(account!.AppUserId, formId, responseId!, cancellationToken);
        if (existing != null)
        {
            _logger.LogInformation(
                "Form response already held. FormId={FormId}, ResponseId={ResponseId}, Deleted={Deleted}",
                formId, responseId, existing.DeletedAtUtc != null);
            return NoContent(req);
        }

        var payload = new FormResponsePayload(
            FormResponsePayload.CurrentVersion, formId, responseId!, submission.SubmittedAtUtc!.Value,
            submission.Inputs!);

        // The write is the point: a blob failure refuses (JSON, per E4) and
        // writes no row, so the flow's retry is clean.
        FormResponseBlobPointer pointer;
        try
        {
            var accountKind = await _accounts.GetAccountKindAsync(account.AppUserId, cancellationToken);
            pointer = await _blobs.WriteAsync(accountKind, account.AppUserId, payload, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Form response could not be held. FormId={FormId}, ResponseId={ResponseId}", formId, responseId);
            return await ErrorAsync(req, HttpStatusCode.InternalServerError, "The response could not be held; please retry.", cancellationToken);
        }

        await _rows.UpsertAsync(new FormResponseRow(
            account.AppUserId, formId, responseId!, submission.SubmittedAtUtc.Value,
            submission.Inputs!.Keys.OrderBy(id => id, StringComparer.Ordinal).ToList(),
            pointer.Container, pointer.Name, DeletedAtUtc: null), cancellationToken);

        _logger.LogInformation(
            "Form response held. FormId={FormId}, ResponseId={ResponseId}, InputCount={InputCount}, TotalLength={TotalLength}",
            formId, responseId, submission.Inputs!.Count, submission.Inputs.Values.Sum(v => (long)v.GetRawText().Length));

        // #543: the account's word decides — only runAtOnce starts anything,
        // strictly AFTER the row (the exactly-once claim: a retried push hit
        // the 204 branch above and never gets here). A start failure of any
        // kind never fails the hold: the response stays held for the picker
        // and the flow's run shows the refusal.
        object? run = null;
        var mode = FormResponseModes.Of(
            (await _settings.GetAsync(account.AppUserId, AccountSettingKeys.FormResponseMode, cancellationToken))?.Value);
        if (mode == FormResponseModes.RunAtOnce)
        {
            try
            {
                run = await StartRunAsync(client, account.AppUserId, formId, responseId!, submission.Inputs!, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Forms run-at-once start faulted; the response stays held. FormId={FormId}, ResponseId={ResponseId}", formId, responseId);
                run = new { error = "The run could not be started; the response is held for the picker." };
            }
        }

        var created = req.CreateResponse(HttpStatusCode.Created);
        FunctionCors.Apply(req, created);
        await created.WriteAsJsonAsync(
            run == null
                ? new { formId, responseId, submittedAtUtc = submission.SubmittedAtUtc.Value }
                : (object)new { formId, responseId, submittedAtUtc = submission.SubmittedAtUtc.Value, run },
            cancellationToken);
        return created;
    }

    /// <summary>
    /// #543: hold-and-run. The pinned package's declarations are the email
    /// door's convenience read — the starter re-resolves and stays the
    /// authority, and the store caches, so it is a cache hit by the time the
    /// starter asks again. The request carries Inputs (coerced) beside
    /// InputFormRefs, so the starter's #540 verification records the
    /// form-response origins; the origin is APP-shaped — the account's
    /// confirmed address and its #518 choice, never the respondent.
    /// </summary>
    // Internal for the tests: there is no HttpRequestData harness in this
    // repo, so the run half is tested here directly and the HTTP shell above
    // stays the named gap every door has.
    internal async Task<object> StartRunAsync(
        DurableTaskClient client,
        string appUserId,
        string formId,
        string responseId,
        IReadOnlyDictionary<string, JsonElement> heldInputs,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<WorkflowInputSpec>? declarations;
        try
        {
            var pin = await _pinResolver.ResolvePinAsync(appUserId, cancellationToken);

            // #1571 (D9): the 31 store first, as the job start asks it. A published 31 version (a plan, or a refusal) is held
            // for the picker; no stamp, or a registry the 31 store could not read, is today's path, unchanged.
            var load = await _compiledStore.TryLoadAsync(pin, cancellationToken);
            if (load is { Unreadable: false })
            {
                _logger.LogInformation(
                    "Forms run-at-once: the pinned package is specVersion 31; the response stays held. FormId={FormId}, ResponseId={ResponseId}",
                    formId, responseId);
                return new { error = HeldAt31 };
            }

            var package = await _packageStore.ResolveAsync(pin, cancellationToken);
            declarations = package.Manifest.Inputs;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Forms run-at-once: the pinned package could not be read; the response stays held.");
            return new { error = "The pinned package could not be read; the response is held for the picker." };
        }

        var (request, refusal) = BuildRunRequest(declarations ?? new List<WorkflowInputSpec>(), heldInputs, formId, responseId);
        if (request == null)
        {
            _logger.LogInformation(
                "Forms run-at-once refused before start. FormId={FormId}, ResponseId={ResponseId}", formId, responseId);
            return new { error = refusal };
        }

        var deliveryAddress = (await _settings.GetAsync(appUserId, AccountSettingKeys.DeliveryAddress, cancellationToken))?.Value;
        var emailPdf = (await _settings.GetAsync(appUserId, AccountSettingKeys.EmailPdf, cancellationToken))?.Value;

        var outcome = await _starter.StartAsync(
            client,
            request,
            appUserId,
            new ConsultGenerationJobOrigin(
                ConsultGenerationJobSources.Forms,
                ConsultGenerationJobs.ReplyAddressFor(deliveryAddress),
                // The default-true trap: forgetting this would email every
                // run regardless of the account's #518 choice.
                EmailRequested: ConsultGenerationJobs.EmailRequestedFor(emailPdf)),
            cancellationToken);

        if (outcome.Error != null)
        {
            _logger.LogWarning(
                "Forms run-at-once start refused. FormId={FormId}, ResponseId={ResponseId}, Kind={Kind}",
                formId, responseId, outcome.Error);
            // The account's own authenticated flow — the app door's
            // disclosure rule, not email's sender-safe one.
            return outcome.JobId == null
                ? new { error = outcome.ErrorDetail ?? outcome.Error.ToString() }
                : (object)new { error = outcome.ErrorDetail ?? outcome.Error.ToString(), jobId = outcome.JobId };
        }

        _logger.LogInformation(
            "Forms run-at-once started. FormId={FormId}, ResponseId={ResponseId}, JobId={JobId}",
            formId, responseId, outcome.JobId);
        return new { jobId = outcome.JobId };
    }

    /// <summary>
    /// #543 (spike § 4.5): every declared input the response carries, coerced
    /// by its declaration — a misfit refuses the WHOLE start by name (no
    /// partial fill), a blank answer is omitted, undeclared answer ids are
    /// ignored (the picker's converse). InputFormRefs covers every included
    /// id, so the starter's verification records the origins. A response
    /// answering none of the declared inputs is refused by name too — the
    /// starter would only say "no inputs" less usefully.
    /// </summary>
    internal static (ConsultGenerationRequest? Request, string? Refusal) BuildRunRequest(
        IReadOnlyList<WorkflowInputSpec> declarations,
        IReadOnlyDictionary<string, JsonElement> heldInputs,
        string formId,
        string responseId)
    {
        var inputs = new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal);
        var refs = new Dictionary<string, ConsultInputFormRef>(StringComparer.Ordinal);

        foreach (var declaration in declarations)
        {
            if (!heldInputs.TryGetValue(declaration.Id, out var held))
            {
                continue;
            }

            // v25 (B6 #1005): the one coercion the starter's verification
            // makes too — union-aware, a JSON object filling an object input's
            // declared fields with a missing required field named.
            var (value, misfit) = FormResponseCoercion.CoerceDeclared(declaration, held);
            if (misfit != null)
            {
                return (null, $"The response's answer for input '{declaration.Id}' {misfit}.");
            }

            if (value == null)
            {
                continue;
            }

            inputs[declaration.Id] = value;
            refs[declaration.Id] = new ConsultInputFormRef(formId, responseId);
        }

        return inputs.Count == 0
            ? (null, "The response answers none of the package's declared inputs.")
            : (new ConsultGenerationRequest(null, Inputs: inputs, InputFormRefs: refs), null);
    }

    // #540: GET joined DELETE on this template — the host routes by template
    // alone (the #539 collision lesson above), so the one-resource reads and
    // the discard share one function branching on method, as AccountMe does.
    [Function("FormsIntakeResponse")]
    public async Task<HttpResponseData> ResponseAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "delete", "options", Route = "Intake/Forms/Responses/{formId}/{responseId}")] HttpRequestData req,
        string formId,
        string responseId)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var options = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, options);
            return options;
        }

        var (account, refusal) = await AuthorizeOrganisationAsync(req, cancellationToken);
        if (refusal != null)
        {
            return refusal;
        }

        var row = await _rows.TryGetAsync(account!.AppUserId, formId, responseId, cancellationToken);
        if (row == null)
        {
            return await ErrorAsync(req, HttpStatusCode.NotFound, "No such held response.", cancellationToken);
        }

        if (string.Equals(req.Method, "GET", StringComparison.OrdinalIgnoreCase))
        {
            // The picker's read (#540): the values, for the account that
            // holds them. A discarded response answers by the day its
            // values went — the wording the picker shows.
            if (row.DeletedAtUtc is { } deleted)
            {
                return await ErrorAsync(req, HttpStatusCode.Gone, ValuesDeletedComplaint(deleted), cancellationToken);
            }

            var payload = await _blobs.ReadAsync(new FormResponseBlobPointer(row.BlobContainer, row.BlobName), cancellationToken);
            if (payload == null)
            {
                // The sweep between the row read and this one; the row will
                // say so shortly. Named, never an empty fill.
                return await ErrorAsync(req, HttpStatusCode.Gone, ValuesDeletedComplaint(DateTimeOffset.UtcNow), cancellationToken);
            }

            _logger.LogInformation(
                "Form response values read. FormId={FormId}, ResponseId={ResponseId}, InputCount={InputCount}",
                formId, responseId, payload.Inputs.Count);

            var ok = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, ok);
            await ok.WriteAsJsonAsync(ValuesOf(row, payload), cancellationToken);
            return ok;
        }

        if (row.DeletedAtUtc != null)
        {
            return NoContent(req);
        }

        // The sweep's own order: blob first, then the stamp — a failure
        // persists nothing and the discard can be retried.
        await _blobs.DeleteAsync(new FormResponseBlobPointer(row.BlobContainer, row.BlobName), cancellationToken);
        await _rows.MarkDeletedAsync(account.AppUserId, formId, responseId, DateTimeOffset.UtcNow, cancellationToken);

        _logger.LogInformation("Form response discarded. FormId={FormId}, ResponseId={ResponseId}", formId, responseId);
        return NoContent(req);
    }

    /// <summary>The list row on the wire — ids and days, never a value.</summary>
    internal static object ResponseOf(FormResponseRow row) => new
    {
        formId = row.FormId,
        responseId = row.ResponseId,
        submittedAtUtc = row.SubmittedAtUtc,
        inputIds = row.InputIds,
        deletedAtUtc = row.DeletedAtUtc
    };

    /// <summary>
    /// #540: the one-response read — the held values as sent, beside the ids;
    /// the pointer and the account never reach the wire (the list's rule).
    /// </summary>
    internal static object ValuesOf(FormResponseRow row, FormResponsePayload payload) => new
    {
        formId = row.FormId,
        responseId = row.ResponseId,
        submittedAtUtc = row.SubmittedAtUtc,
        // v25 (B6 #1005): a version-2 value flattened to the string the
        // picker always read — the Create page's table is untouched.
        inputs = payload.Inputs.ToDictionary(pair => pair.Key, pair => FormResponseText.Of(pair.Value), StringComparer.Ordinal)
    };

    /// <summary>The picker's wording, spike § 4.2: "values deleted Sep 8, 2026".</summary>
    internal static string ValuesDeletedComplaint(DateTimeOffset deletedAtUtc) =>
        $"values deleted {deletedAtUtc.UtcDateTime.ToString("MMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture)}";

    /// <summary>17 and "17" both land; anything else is null and refused by name.</summary>
    internal static string? NormalizeResponseId(JsonElement? responseId) => responseId switch
    {
        { ValueKind: JsonValueKind.String } element => element.GetString(),
        { ValueKind: JsonValueKind.Number } element => element.GetRawText(),
        _ => null
    };

    /// <summary>Every refusal names the field and the rule. Extracted so it can be asserted directly.</summary>
    internal static string? ValidateSubmission(FormResponseSubmission? submission, string? responseId)
    {
        if (submission == null)
        {
            return "Request body is required.";
        }

        if (IdError("formId", submission.FormId) is { } formIdError)
        {
            return formIdError;
        }

        if (IdError("responseId", responseId) is { } responseIdError)
        {
            return responseIdError;
        }

        if (submission.SubmittedAtUtc == null)
        {
            return "submittedAtUtc is required, as an ISO-8601 instant.";
        }

        if (submission.Inputs is not { Count: > 0 })
        {
            return "inputs is required and must carry at least one value.";
        }

        if (submission.Inputs.Count > MaxInputs)
        {
            return $"inputs may carry at most {MaxInputs} values.";
        }

        foreach (var (id, value) in submission.Inputs)
        {
            if (IdError("an input id", id) is { } inputIdError)
            {
                return inputIdError;
            }

            if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            {
                return $"input '{id}' carries no value — a JSON value is required.";
            }

            if (value.GetRawText().Length > MaxValueLength)
            {
                // Refused, never truncated — the #428 rule; the cap is over
                // the value's JSON text whatever its kind.
                return $"input '{id}' is longer than {MaxValueLength} characters.";
            }
        }

        return null;
    }

    private static string? IdError(string field, string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return $"{field} is required.";
        }

        if (id.Length > MaxIdLength)
        {
            return $"{field} is longer than {MaxIdLength} characters.";
        }

        // Row-key- and blob-name-safe; anything else is refused by name.
        return id.All(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-')
            ? null
            : $"{field} may carry letters, digits, '.', '_' and '-' only.";
    }

    private async Task<(AppAccount? Account, HttpResponseData? Refusal)> AuthorizeOrganisationAsync(
        HttpRequestData req, CancellationToken cancellationToken)
    {
        var authorized = await _authorizer.AuthorizeWithUserAsync(req, cancellationToken);

        if (authorized == null)
        {
            // E4: JSON on every status — the shared 401 helper writes no body.
            var unauthorized = req.CreateResponse(HttpStatusCode.Unauthorized);
            FunctionCors.Apply(req, unauthorized);
            unauthorized.Headers.Add("WWW-Authenticate", "Bearer");
            await unauthorized.WriteAsJsonAsync(new { error = "unauthorized" }, cancellationToken);
            return (null, unauthorized);
        }

        if (RefusalWordFor(authorized.Account, authorized.User) is { } word)
        {
            return (null, await ErrorAsync(req, HttpStatusCode.Forbidden, word, cancellationToken));
        }

        return (authorized.Account, null);
    }

    /// <summary>
    /// The door's 403 word, or null when the caller may hold. #517's rule:
    /// an organisation's sign-in vouches for the mailbox the flow runs as;
    /// a personal token is refused by its word. Extracted so it can be
    /// asserted directly.
    /// </summary>
    internal static string? RefusalWordFor(AppAccount account, AuthenticatedUser user) =>
        !AccountAuthorizer.CanUseApp(account) ? "account-not-active"
        : !DeliveryAddress.IsOrganisation(user) ? "personal-account"
        : null;

    private static HttpResponseData NoContent(HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.NoContent);
        FunctionCors.Apply(req, response);
        return response;
    }

    private static async Task<HttpResponseData> ErrorAsync(
        HttpRequestData req, HttpStatusCode statusCode, string error, CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(statusCode);
        FunctionCors.Apply(req, response);
        await response.WriteAsJsonAsync(new { error }, cancellationToken);
        return response;
    }
}
