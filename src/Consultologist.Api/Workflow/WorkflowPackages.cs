using System.Net;
using System.Text.Json;
using Azure;
using Consultologist.Api.Auth;
using Consultologist.Api.V31;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Workflow;

public sealed class WorkflowPackages
{
    // Fork manifests are immutable; what is read off one holds for the process
    // lifetime (the Mine endpoint's per-version reads): the spec version and,
    // from v9, the title (#432) and tags (#453).
    // #1508: an unstamped 31 version is never cached here (AccountPackageListing.SummarizeAsync)
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int? SpecVersion, string? Title, IReadOnlyList<string>? Tags)> ListingCache = new(StringComparer.Ordinal);

    private readonly IWorkflowPackageStore _packageStore;
    private readonly IWorkflowPackagePinResolver _pinResolver;
    private readonly WorkflowPackagePublisher _publisher;
    private readonly WorkflowPackageIngestor _ingestor;
    private readonly WorkflowPackageLineageResolver _lineage;
    private readonly WorkflowPackageBlobContainerFactory _containerFactory;
    private readonly IAccountAuthorizer _authorizer;
    private readonly IWorkflowPackageOwnership _ownership;
    private readonly ILogger<WorkflowPackages> _logger;
    private readonly ICompiledPackageStore? _compiled;
    private readonly SpecVersionAdmission? _admission;
    private readonly IRegistryFiles? _registry;

    public WorkflowPackages(
        IWorkflowPackageStore packageStore,
        IWorkflowPackagePinResolver pinResolver,
        WorkflowPackagePublisher publisher,
        WorkflowPackageIngestor ingestor,
        WorkflowPackageLineageResolver lineage,
        WorkflowPackageBlobContainerFactory containerFactory,
        IAccountAuthorizer authorizer,
        IWorkflowPackageOwnership ownership,
        ILogger<WorkflowPackages> logger,
        // #1508 (specVersion 31, area 11): the 31 load and the gate on it; null (a test) is today's path alone.
        ICompiledPackageStore? compiled = null,
        SpecVersionAdmission? admission = null,
        // #1508 (Task 19): the registry's blobs, which Current/Content serves a stamped 31 version from.
        IRegistryFiles? registry = null)
    {
        _registry = registry;
        _compiled = compiled;
        _admission = admission;
        _ownership = ownership;
        _packageStore = packageStore;
        _pinResolver = pinResolver;
        _publisher = publisher;
        _ingestor = ingestor;
        _lineage = lineage;
        _containerFactory = containerFactory;
        _authorizer = authorizer;
        _logger = logger;
    }

    [Function("WorkflowPackageCurrent")]
    public async Task<HttpResponseData> GetCurrentAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/Current")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        var packageRef = await _pinResolver.ResolvePinAsync(account.AppUserId, cancellationToken);

        // #1508 (specVersion 31, area 11; part 09 §§ 1.2, 4): a version stamped 31 is described from its resolve.json, on a
        // deployment that runs 31 (the load reads nothing otherwise); a refusal of the load is its sentence. A version with
        // no 31 stamp, or a registry that could not be read, is today's path's, which answers as it does with 31 off.
        var load = _compiled != null ? await _compiled.TryLoadAsync(packageRef, cancellationToken) : null;
        if (load is { Unreadable: false })
        {
            if (load.Plan is { } plan)
            {
                return await CreateJsonResponseAsync(req, HttpStatusCode.OK, V31PackageDescription.Describe(plan), cancellationToken);
            }

            _logger.LogWarning(
                "Workflow package could not be loaded at 31. Pin={Pin}, RefusalId={RefusalId}, Detail={Detail}",
                packageRef, load.RefusalId, load.OperatorDetail ?? load.Refusal);
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { error = load.Refusal }, cancellationToken);
        }

        WorkflowPackage package;
        try
        {
            package = await _packageStore.ResolveAsync(packageRef, cancellationToken);
        }
        catch (WorkflowPackageSpecVersionException ex) when (ex.SpecVersion == Consultologist.PackageFormat.V31.PublishedStamp.SpecVersion && _admission != null)
        {
            return await NotLoadedAt31Async(req, packageRef, load, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Workflow package resolution failed. Pin={Pin}", packageRef);
            var errorResponse = req.CreateResponse(HttpStatusCode.ServiceUnavailable);
            FunctionCors.Apply(req, errorResponse);
            await errorResponse.WriteAsJsonAsync(new { error = "Workflow package registry is unavailable." }, cancellationToken);
            return errorResponse;
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        FunctionCors.Apply(req, response);
        await response.WriteAsJsonAsync(Describe(package), cancellationToken);

        return response;
    }

    /// <summary>
    /// #1508 (Review Focus 4): a 31 version that today's path met, on a read endpoint. Where the engine does not admit
    /// 31 (this build always admits it) it is S09-001. Admitted, and the compiled <paramref name="load"/> could not read the registry: nothing
    /// is known of the version, which may well be stamped, so the registry is unavailable, as today's path says it.
    /// Admitted, and the load found no stamp: the version isn't published (A06-004).
    /// </summary>
    private async Task<HttpResponseData> NotLoadedAt31Async(
        HttpRequestData req, WorkflowPackageRef packageRef, CompiledLoad? load, CancellationToken cancellationToken)
    {
        var (status, error) = NotLoadedAt31(_admission!, packageRef, load, _logger);
        return await CreateJsonResponseAsync(req, status, new { error }, cancellationToken);
    }

    /// <summary>
    /// The answer of <see cref="NotLoadedAt31Async"/> as a status and its <c>error</c>, shared with every read endpoint that
    /// answers a 31 version today's path met (#1509: <c>Current/StartChecks</c> too), so the sentences and the Unreadable rule
    /// are written once.
    /// </summary>
    internal static (HttpStatusCode Status, string Error) NotLoadedAt31(
        SpecVersionAdmission admission, WorkflowPackageRef packageRef, CompiledLoad? load, ILogger logger)
    {
        if (admission.Runs31 && load is { Unreadable: true })
        {
            logger.LogError("Workflow package resolution failed at 31. Pin={Pin}, Detail={Detail}", packageRef, load.OperatorDetail);
            return (HttpStatusCode.ServiceUnavailable, "Workflow package registry is unavailable.");
        }

        logger.LogWarning("Workflow package is specVersion 31 and was not loaded at 31. Pin={Pin}, Admitted={Admitted}", packageRef, admission.Runs31);
        return (
            HttpStatusCode.BadRequest,
            admission.Runs31
                ? CompiledPackageStore.NotPublished(packageRef.Name, packageRef.Version)
                : admission.NotSupported(Consultologist.PackageFormat.V31.PublishedStamp.SpecVersion));
    }

    /// <summary>
    /// The current-package projection the consult setup form runs on: blocks
    /// (the sections it will generate) plus, for v7 packages, the declared
    /// inputs to render fields for and the deliverables to group by. Inputs and
    /// Results are null on v5/v6 — the client's frozen single-draft path.
    /// </summary>
    internal static WorkflowPackageResponse Describe(WorkflowPackage package) =>
        new(
            package.Manifest.Name,
            package.Manifest.Version,
            package.Manifest.SpecVersion,
            WorkflowPackageBlocks.Resolve(package)
                .Select(block => new WorkflowPackageBlockResponse(block.Id, block.Name))
                .ToList(),
            package.Manifest.Inputs?
                .Select(input => new WorkflowPackageInputResponse(
                    input.Id,
                    input.Label,
                    input.Required,
                    // Only a declared type travels: text is the default, so a
                    // v7 package's response is byte-identical to before. For a
                    // union (#729) this is the primary arm; Types carries all.
                    input.Type is null ? null : WorkflowInputTypes.Of(input),
                    input.Values,
                    // v10 (#497): the element and the fields as the
                    // declaration node resolves them, to any depth.
                    ElementResponse(WorkflowDeclarationNode.Of(input).Items),
                    FieldResponses(input.Fields),
                    // v13 (#728): the declared content channel travels as-is.
                    input.ExpectedContent,
                    // v14 (#729): the union arms, in try order; null for a single type.
                    input.Type is { IsUnion: true } union ? union.Types : null))
                .ToList(),
            package.Results?
                .Select(result => new WorkflowPackageResultResponse(result.Id, result.Label))
                .ToList(),
            package.Manifest.Title,
            // v12 § 3 (#621): only the optional macros travel — a
            // non-optional macro is not a per-run choice, and the starter
            // refuses one named in macroChoices by name.
            // v26 (#1157): optional, default and label are the header's at 26.
            package.EffectiveManifest.Macros?.Where(m => m.Optional == true)
                .Select(m => new WorkflowPackageMacroResponse(m.Id, m.Label ?? m.Id, m.Default ?? false))
                .ToList() is { Count: > 0 } optionalMacros ? optionalMacros : null);

    private static WorkflowPackageElementResponse? ElementResponse(WorkflowDeclarationNode? element) =>
        element is null
            ? null
            : new WorkflowPackageElementResponse(element.Type, ElementResponse(element.Items), FieldResponses(element.Fields), element.Values);

    private static IReadOnlyList<WorkflowPackageFieldResponse>? FieldResponses(IReadOnlyList<WorkflowFieldSpec>? fields) =>
        fields?.Select(field => new WorkflowPackageFieldResponse(
            field.Id, field.Label, field.Required, field.Type, field.Values,
            ElementResponse(WorkflowDeclarationNode.Of(field).Items), FieldResponses(field.Fields))).ToList();

    private static IReadOnlyList<WorkflowPackageFieldResponse>? FieldResponses(IReadOnlyList<WorkflowDeclarationNode>? fields) =>
        fields?.Select(field => new WorkflowPackageFieldResponse(
            field.Id, field.Label, field.Required, field.Type, field.Values, ElementResponse(field.Items), FieldResponses(field.Fields))).ToList();

    [Function("WorkflowPackageMine")]
    public async Task<HttpResponseData> GetMineAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/Mine")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        // The selector's "My fork" group, as every client before #447 reads it:
        // the account's FIRST package — the derived name — and its versions.
        // MinePackages below is the set; this stays until that client retires.
        var name = WorkflowPackageNaming.ForAccount(account.AppUserId);
        var listed = await ListAccountPackagesAsync(account.AccountKind, name, new HashSet<string>(StringComparer.Ordinal) { name }, cancellationToken);

        if (listed.Error != null)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable, new { error = listed.Error }, cancellationToken);
        }

        return await CreateJsonResponseAsync(
            req,
            HttpStatusCode.OK,
            listed.Packages.FirstOrDefault() ?? AccountPackageListing.Build(name, Array.Empty<string>(), null),
            cancellationToken);
    }

    /// <summary>
    /// #447: every package the account owns, each with its versions, titles and
    /// tags — one blob listing under the account's root, which every one of
    /// its packages shares, restricted to the names ownership records (and
    /// the derived first name, recorded or not).
    /// </summary>
    [Function("WorkflowPackageMinePackages")]
    public async Task<HttpResponseData> GetMinePackagesAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/MinePackages")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        var root = WorkflowPackageNaming.ForAccount(account.AppUserId);
        var owned = new HashSet<string>(await _ownership.ListAsync(account.AppUserId, cancellationToken), StringComparer.Ordinal) { root };
        var listed = await ListAccountPackagesAsync(account.AccountKind, root, owned, cancellationToken);

        if (listed.Error != null)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable, new { error = listed.Error }, cancellationToken);
        }

        return await CreateJsonResponseAsync(req, HttpStatusCode.OK, new AccountPackagesResponse(listed.Packages), cancellationToken);
    }

    private readonly record struct AccountListing(IReadOnlyList<PublicPackageSummary> Packages, string? Error);

    /// <summary>
    /// Lists the private registry under <paramref name="prefix"/> and builds a
    /// summary per owned name that has a manifest there, in ordinal order.
    /// Per-version spec, title and tags are one read each, cached for the
    /// process lifetime (versions are immutable). #1508: a 31 version is listed
    /// only once stamped, and not cached before (AccountPackageListing.SummarizeAsync).
    /// </summary>
    private async Task<AccountListing> ListAccountPackagesAsync(
        string? accountKind,
        string prefix,
        IReadOnlySet<string> ownedNames,
        CancellationToken cancellationToken)
    {
        // #602: the account's forks live in its kind's container.
        var container = _containerFactory.GetContainer(accountKind);
        var blobNames = new List<string>();
        var packages = new List<PublicPackageSummary>();

        try
        {
            await foreach (var blob in container.GetBlobsAsync(prefix: prefix, cancellationToken: cancellationToken))
            {
                blobNames.Add(blob.Name);
            }

            // #1508: a set, for the stamp of each 31 version (AccountPackageListing.IsUnstamped31)
            var listed = new HashSet<string>(blobNames, StringComparer.Ordinal);

            foreach (var name in AccountPackageListing.NamesIn(blobNames).Where(ownedNames.Contains))
            {
                string? latestPointerJson = null;
                var latestPath = $"{name}/latest.json";
                if (listed.Contains(latestPath))
                {
                    var download = await container.GetBlobClient(latestPath).DownloadContentAsync(cancellationToken);
                    latestPointerJson = download.Value.Content.ToString();
                }

                var summary = await AccountPackageListing.SummarizeAsync(
                    name,
                    listed,
                    latestPointerJson,
                    async manifestPath => (await container.GetBlobClient(manifestPath).DownloadContentAsync(cancellationToken)).Value.Content.ToString(),
                    ListingCache);

                if (summary != null)
                {
                    packages.Add(summary);
                }
            }
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            // No container yet: no packages, a normal answer.
            return new AccountListing(Array.Empty<PublicPackageSummary>(), null);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Account package listing failed. Prefix={Prefix}", prefix);
            return new AccountListing(Array.Empty<PublicPackageSummary>(), "Workflow package registry is unavailable.");
        }

        return new AccountListing(packages, null);
    }

    [Function("WorkflowPackageContent")]
    public async Task<HttpResponseData> GetCurrentContentAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/Current/Content")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        var requested = ParseRequestedPackage(req.Url, account.AppUserId);

        if (requested.Kind == RequestedPackageKind.Malformed)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = "ref must be a package reference (name@vYYYY.MM.N or name@latest)." }, cancellationToken);
        }

        if (requested.Kind == RequestedPackageKind.AccountPackage
            && !await _ownership.CanAccessAsync(requested.Ref!.Name, account.AppUserId, cancellationToken))
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.Forbidden,
                new { error = "Workflow package is not accessible from this account." }, cancellationToken);
        }

        var packageRef = requested.Ref
            ?? await _pinResolver.ResolvePinAsync(account.AppUserId, cancellationToken);

        // #1508 (specVersion 31, area 11; part 09 § 8.2; part 07 § 6; D14): a version stamped 31 is served from its folder,
        // on a deployment that runs 31 (the load reads nothing otherwise), after the access check above, whenever its pair
        // verifies against the stamp, whether or not this engine can run it (a requires refusal still serves: the author
        // starts the next version from it). A pair absent or not matching the stamp is the load's sentence. A version with
        // no 31 stamp, or a registry that could not be read, is today's path's, as at Current.
        var load = _compiled != null && _registry != null ? await _compiled.TryLoadAsync(packageRef, cancellationToken) : null;
        if (load is { Unreadable: false })
        {
            if (!CompiledPackageStore.IsIntegrityRefusal(load.RefusalId) && load.Version is { } version)
            {
                if (load.Plan == null)
                {
                    _logger.LogInformation(
                        "Workflow package content served at 31 though this engine will not run it. Ref={Ref}, RefusalId={RefusalId}",
                        packageRef, load.RefusalId);
                }

                WorkflowPackageContentResponse? content;
                try
                {
                    content = await V31PackageContent.ReadAsync(_registry!, packageRef.Name, version, cancellationToken, _logger);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // The failure's type and status, never its message (which can carry a URI), as the 31 load logs it.
                    _logger.LogError(
                        "Workflow package content could not be read at 31. Ref={Ref}, Failure={Failure}, Status={Status}",
                        packageRef, ex.GetType().Name, (ex as RequestFailedException)?.Status);
                    return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable,
                        new { error = "Workflow package registry is unavailable." }, cancellationToken);
                }

                return content != null
                    ? await CreateJsonResponseAsync(req, HttpStatusCode.OK, content, cancellationToken)
                    : await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                        new { error = CompiledPackageStore.NotPublished(packageRef.Name, version) }, cancellationToken);
            }

            _logger.LogWarning(
                "Workflow package content could not be loaded at 31. Ref={Ref}, RefusalId={RefusalId}, Detail={Detail}",
                packageRef, load.RefusalId, load.OperatorDetail ?? load.Refusal);
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { error = load.Refusal }, cancellationToken);
        }

        WorkflowPackage package;
        try
        {
            package = await _packageStore.ResolveAsync(packageRef, cancellationToken);
        }
        catch (WorkflowPackageSpecVersionException ex) when (ex.SpecVersion == Consultologist.PackageFormat.V31.PublishedStamp.SpecVersion && _admission != null)
        {
            return await NotLoadedAt31Async(req, packageRef, load, cancellationToken);
        }
        // A package that is not there is not an outage. Asking for a pruned or
        // mistyped version used to answer "the registry is unavailable", which
        // sends a reader to check infrastructure that is fine.
        catch (InvalidOperationException ex) when (ex.Message.Contains("was not found", StringComparison.Ordinal))
        {
            _logger.LogWarning(ex, "Workflow package content not found. Ref={Ref}", packageRef);
            return await CreateJsonResponseAsync(req, HttpStatusCode.NotFound,
                new { error = $"Workflow package {packageRef} was not found." }, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Workflow package content resolution failed. Ref={Ref}", packageRef);
            return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable,
                new { error = "Workflow package registry is unavailable." }, cancellationToken);
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        FunctionCors.Apply(req, response);
        await response.WriteAsJsonAsync(
            WorkflowPackageContentResponse.For(
                package.Manifest,
                package.SourceFiles ?? new Dictionary<string, string>(StringComparer.Ordinal)),
            cancellationToken);

        return response;
    }

    [Function("WorkflowPackageDiagram")]
    public async Task<HttpResponseData> GetDiagramAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/Current/Diagram")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        var requested = ParseRequestedPackage(req.Url, account.AppUserId);

        if (requested.Kind == RequestedPackageKind.Malformed)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = "ref must be a package reference (name@vYYYY.MM.N or name@latest)." }, cancellationToken);
        }

        if (requested.Kind == RequestedPackageKind.AccountPackage
            && !await _ownership.CanAccessAsync(requested.Ref!.Name, account.AppUserId, cancellationToken))
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.Forbidden,
                new { error = "Workflow package is not accessible from this account." }, cancellationToken);
        }

        var packageRef = requested.Ref
            ?? await _pinResolver.ResolvePinAsync(account.AppUserId, cancellationToken);

        // #1510 (specVersion 31, area 13; part 09 § 10.1; D14): a version stamped 31 is drawn from its stored resolve.json
        // by the library's one drawing, the text the Editor's 31 view draws (the stored dag.mmd is the same bytes for a
        // version published since D13, and a version published before has none). It is answered as Current/Content serves
        // the version: on a deployment that runs 31 (the load reads nothing otherwise), after the access check above,
        // whenever its pair verifies against the stamp; a pair absent or not matching is the load's sentence. A version with
        // no 31 stamp, or a registry that could not be read, is today's path's.
        var load = _compiled != null && _registry != null ? await _compiled.TryLoadAsync(packageRef, cancellationToken) : null;
        if (load is { Unreadable: false })
        {
            if (!CompiledPackageStore.IsIntegrityRefusal(load.RefusalId) && load.Version is { } version)
            {
                byte[]? resolve;
                try
                {
                    resolve = await _registry!.TryReadAsync(
                        packageRef.Name, $"{packageRef.Name}/{version}/{Consultologist.PackageFormat.V31.CompiledPackage.ResolveFile}", cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // The failure's type and status, never its message (which can carry a URI), as the 31 load logs it.
                    _logger.LogError(
                        "Workflow package diagram could not be read at 31. Ref={Ref}, Failure={Failure}, Status={Status}",
                        packageRef, ex.GetType().Name, (ex as RequestFailedException)?.Status);
                    return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable,
                        new { error = "Workflow package registry is unavailable." }, cancellationToken);
                }

                return resolve != null
                    ? await CreateJsonResponseAsync(req, HttpStatusCode.OK,
                        new { diagram = Consultologist.PackageFormat.V31.Diagram.PackageDiagram.Generate(System.Text.Encoding.UTF8.GetString(resolve)) },
                        cancellationToken)
                    : await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                        new { error = CompiledPackageStore.NotPublished(packageRef.Name, version) }, cancellationToken);
            }

            _logger.LogWarning(
                "Workflow package diagram could not be loaded at 31. Ref={Ref}, RefusalId={RefusalId}, Detail={Detail}",
                packageRef, load.RefusalId, load.OperatorDetail ?? load.Refusal);
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { error = load.Refusal }, cancellationToken);
        }

        WorkflowPackage package;
        try
        {
            package = await _packageStore.ResolveAsync(packageRef, cancellationToken);
        }
        catch (WorkflowPackageSpecVersionException ex) when (ex.SpecVersion == Consultologist.PackageFormat.V31.PublishedStamp.SpecVersion && _admission != null)
        {
            return await NotLoadedAt31Async(req, packageRef, load, cancellationToken);
        }
        // A package that is not there is not an outage. Asking for a pruned or
        // mistyped version used to answer "the registry is unavailable", which
        // sends a reader to check infrastructure that is fine.
        catch (InvalidOperationException ex) when (ex.Message.Contains("was not found", StringComparison.Ordinal))
        {
            _logger.LogWarning(ex, "Workflow package diagram not found. Ref={Ref}", packageRef);
            return await CreateJsonResponseAsync(req, HttpStatusCode.NotFound,
                new { error = $"Workflow package {packageRef} was not found." }, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Workflow package diagram resolution failed. Ref={Ref}", packageRef);
            return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable,
                new { error = "Workflow package registry is unavailable." }, cancellationToken);
        }

        // The same generator that produces the checked-in dag.mmd (pinned by
        // WorkflowDagDiagramTests) — a read-only projection of the manifest and,
        // from 25 (#1227), of the reads its templates make: the walk the job
        // starter runs, over the package's own files and formats. A walk that
        // cannot be made leaves the declarations alone.
        WorkflowDerivedEdges.Walk? walk = null;
        if (package.Manifest.SpecVersion >= 25 && package.SourceFiles is { } files)
        {
            try
            {
                walk = WorkflowDerivedEdges.WalkOf(package.Manifest, files, package.Formats);
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or NotSupportedException or System.Text.Json.JsonException)
            {
                _logger.LogWarning(ex, "Workflow package diagram walk failed; drawing declarations alone. Ref={Ref}", packageRef);
            }
        }

        return await CreateJsonResponseAsync(req, HttpStatusCode.OK,
            new { diagram = WorkflowDagDiagram.Generate(package.Manifest, walk) }, cancellationToken);
    }

    [Function("WorkflowPackageDiagramPreview")]
    public async Task<HttpResponseData> PostDiagramPreviewAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "WorkflowPackages/Diagram")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        // Pure compute over the caller's own posted manifest — the editor's
        // effective-graph preview (#144). No storage access; the diagram stays
        // single-sourced in WorkflowDagDiagram.
        string body;

        using (var reader = new StreamReader(req.Body))
        {
            body = await reader.ReadToEndAsync(cancellationToken);
        }

        WorkflowPackageManifest? manifest;

        try
        {
            manifest = JsonSerializer.Deserialize<WorkflowPackageManifest>(body, WorkflowPackageManifestJson.ReadOptions);
        }
        catch (JsonException ex)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = $"Malformed manifest: {ex.Message}" }, cancellationToken);
        }

        if (manifest == null)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = "A manifest document is required." }, cancellationToken);
        }

        try
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.OK,
                new { diagram = WorkflowDagDiagram.Generate(manifest) }, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = ex.Message }, cancellationToken);
        }
    }

    [Function("WorkflowPackageLineage")]
    public async Task<HttpResponseData> GetLineageAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "WorkflowPackages/Lineage")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        var rawRef = System.Web.HttpUtility.ParseQueryString(req.Url.Query)["ref"];

        if (!WorkflowPackageRef.TryParse(rawRef, out var packageRef) || packageRef!.IsLatest)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                new { error = "ref must be a concrete package reference (name@vYYYY.MM.N)." }, cancellationToken);
        }

        if (!await _ownership.CanAccessAsync(packageRef.Name, account.AppUserId, cancellationToken))
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.Forbidden,
                new { error = "Workflow package is not accessible from this account." }, cancellationToken);
        }

        IReadOnlyList<string> chain;
        try
        {
            chain = await _lineage.GetLineageAsync(packageRef, cancellationToken);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("was not found", StringComparison.Ordinal))
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.NotFound,
                new { error = ex.Message }, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            // #463: a cycle or an unparseable derivedFrom is a defect in
            // published content — said as such, not as a server fault.
            _logger.LogError(ex, "Workflow package lineage could not be walked. Ref={Ref}", packageRef);
            return await CreateJsonResponseAsync(req, HttpStatusCode.UnprocessableEntity,
                new { error = ex.Message }, cancellationToken);
        }

        // The acct-* rule on every hop — unreachable by construction (publish
        // stamping validates sources), enforced anyway.
        var crosses = false;
        foreach (var hop in chain)
        {
            if (WorkflowPackageRef.TryParse(hop, out var hopRef)
                && !await _ownership.CanAccessAsync(hopRef!.Name, account.AppUserId, cancellationToken))
            {
                crosses = true;
                break;
            }
        }

        if (crosses)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.Forbidden,
                new { error = "Workflow package lineage crosses another account's package." }, cancellationToken);
        }

        return await CreateJsonResponseAsync(req, HttpStatusCode.OK, new WorkflowPackageLineageResponse(chain), cancellationToken);
    }

    [Function("WorkflowPackagePublish")]
    public async Task<HttpResponseData> PublishAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "WorkflowPackages/Publish")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        WorkflowPackagePublishRequest? publishRequest = null;
        var requestBody = await req.ReadAsStringAsync() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(requestBody))
        {
            try
            {
                publishRequest = JsonSerializer.Deserialize<WorkflowPackagePublishRequest>(requestBody, WorkflowPackageManifestJson.ReadOptions);
            }
            catch (JsonException ex)
            {
                // The property, not just "malformed": this list renders one line
                // per error in the editor, and "Malformed JSON request body"
                // told an author nothing about which field to remove (#416).
                _logger.LogWarning(ex, "Invalid WorkflowPackagePublish request. Path={Path}", ex.Path);
                return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                    new { errors = new[] { WorkflowPackageManifestJson.Describe(ex) } }, cancellationToken);
            }
        }

        if (publishRequest is null)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { errors = new[] { "A publish request body is required." } }, cancellationToken);
        }

        WorkflowPackagePublishResult result;
        try
        {
            // #602: the kind picks the fork's private container; AppAccount
            // already carries it — no extra read.
            result = await _publisher.PublishAsync(account.AppUserId, account.AccountKind, publishRequest, cancellationToken);
        }
        catch (Azure.RequestFailedException ex)
        {
            _logger.LogError(ex, "Workflow package publish failed against the registry. AppUserId={AppUserId}", account.AppUserId);
            return await CreateJsonResponseAsync(req, HttpStatusCode.ServiceUnavailable, new { errors = new[] { "Workflow package registry is unavailable." } }, cancellationToken);
        }

        if (result.Forbidden)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.Forbidden, new { errors = result.Errors }, cancellationToken);
        }

        if (!result.Succeeded)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, RefusalBody(result), cancellationToken);
        }

        return await CreateJsonResponseAsync(req, HttpStatusCode.OK, result.Response!, cancellationToken);
    }

    /// <summary>
    /// A refused publish's 400 body: <c>{ errors }</c>, as ever; #1508 (specVersion 31, area 11; D3) a refused 31 publish adds
    /// <c>error</c> (the first sentence) and <c>report</c> (the publish report in full), <c>errors</c> kept beside them for
    /// the clients that read it.
    /// </summary>
    internal static object RefusalBody(WorkflowPackagePublishResult result) =>
        result.Report is { } report && result.Errors.Count > 0
            ? new { errors = result.Errors, error = result.Errors[0], report }
            : (object)new { errors = result.Errors };

    // #858: the import ingest cap on the raw upload — matches the client's own
    // import guard; the unzip enforces the per-file/total caps once decompressed.
    private const int MaxUploadBytes = 4 * 1024 * 1024;

    /// <summary>
    /// #858: accept an uploaded package .zip, validate it in full server-side
    /// (the same content checks publish runs, against the real catalog), and return
    /// the normalized content plus advisory findings. The editor calls this instead
    /// of unzipping in the browser; it does not publish/store anything.
    /// </summary>
    [Function("WorkflowPackageIngest")]
    public async Task<HttpResponseData> IngestAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "WorkflowPackages/Ingest")] HttpRequestData req)
    {
        var cancellationToken = req.FunctionContext.CancellationToken;

        if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            var optionsResponse = req.CreateResponse(HttpStatusCode.OK);
            FunctionCors.Apply(req, optionsResponse);
            return optionsResponse;
        }

        var account = await _authorizer.AuthorizeAsync(req, cancellationToken);

        if (account == null)
        {
            return AccountAuthorizer.CreateUnauthorizedResponse(req);
        }

        if (!AccountAuthorizer.CanUseApp(account))
        {
            return AccountAuthorizer.CreateForbiddenResponse(req);
        }

        // The uploaded .zip is the raw request body (like DocumentExtractions —
        // no multipart, no filename).
        using var buffer = new MemoryStream();
        await req.Body.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();

        if (bytes.Length == 0)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { error = "An uploaded .zip is required." }, cancellationToken);
        }

        if (bytes.Length > MaxUploadBytes)
        {
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest, new { error = $"That file is larger than {MaxUploadBytes / (1024 * 1024)} MB." }, cancellationToken);
        }

        var result = _ingestor.Ingest(bytes);

        if (!result.Parsed)
        {
            // The bytes are not a readable package (bad zip, no manifest.json,
            // unreadable manifest). Advisory content findings are NOT an error —
            // those come back with a 200 for the editor to show.
            // #1508 (specVersion 31, area 11; D15): a 31 source refusal carries every sentence as errors, the first as error.
            return await CreateJsonResponseAsync(req, HttpStatusCode.BadRequest,
                result.Errors is { } errors ? new { error = result.Error, errors } : (object)new { error = result.Error }, cancellationToken);
        }

        return await CreateJsonResponseAsync(req, HttpStatusCode.OK,
            new WorkflowPackageIngestResponse(result.Content!, result.Findings), cancellationToken);
    }

    /// <summary>
    /// Which package a read endpoint should serve. The editor asks for one by
    /// <c>ref</c> since #411 split "what I am editing" from "what my consults
    /// run"; everything else, and every older client, sends nothing and gets
    /// the pin.
    /// </summary>
    internal enum RequestedPackageKind
    {
        /// <summary>No ref asked for — resolve the account's pin, as before.</summary>
        Pin,
        Resolved,
        Malformed,
        /// <summary>An acct-* ref: parsed, and owed the ownership check the endpoint makes (#447).</summary>
        AccountPackage
    }

    internal readonly record struct RequestedPackage(RequestedPackageKind Kind, WorkflowPackageRef? Ref);

    /// <summary>
    /// Reads an optional <c>ref</c>; an acct-* ref is handed back for the
    /// ownership check (#447), which the endpoint makes before serving —
    /// a foreign account package is refused rather than resolved.
    ///
    /// Unlike the lineage endpoint, <c>@latest</c> is accepted: the picker
    /// offers it, the pin permits it, and the store resolves it. The response
    /// reports the resolved manifest's name and version either way, so what the
    /// client holds is always concrete.
    ///
    /// A static over Uri and the account id on purpose: no HttpRequestData
    /// harness exists in this repo, so this is the only shape in which the rule
    /// can be tested (Account.ParseJobsQueryParams sets the precedent).
    /// </summary>
    internal static RequestedPackage ParseRequestedPackage(Uri url, string appUserId)
    {
        var rawRef = System.Web.HttpUtility.ParseQueryString(url.Query)["ref"];

        if (string.IsNullOrWhiteSpace(rawRef))
        {
            return new RequestedPackage(RequestedPackageKind.Pin, null);
        }

        if (!WorkflowPackageRef.TryParse(rawRef, out var packageRef))
        {
            return new RequestedPackage(RequestedPackageKind.Malformed, null);
        }

        // #447: ownership is a record, read asynchronously by the endpoint.
        // This static says only whether the check is owed.
        return WorkflowPackageNaming.IsAccountPackage(packageRef!.Name)
            ? new RequestedPackage(RequestedPackageKind.AccountPackage, packageRef)
            : new RequestedPackage(RequestedPackageKind.Resolved, packageRef);
    }

    private static async Task<HttpResponseData> CreateJsonResponseAsync<T>(
        HttpRequestData req,
        HttpStatusCode statusCode,
        T payload,
        CancellationToken cancellationToken)
    {
        var response = req.CreateResponse(statusCode);
        FunctionCors.Apply(req, response);
        await response.WriteAsJsonAsync(payload, cancellationToken);
        return response;
    }
}
