using Consultologist.Web.Services.Locations;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace Consultologist.Web.Services.Workflow;

public interface IWorkflowEndpointService
{
    Task<WorkflowPackageResponse> GetCurrentPackageAsync();
    /// <summary>The pinned package, or a named one since #411 split editing from pinning.</summary>
    Task<WorkflowPackageContentResponse> GetCurrentPackageContentAsync(string? packageRef = null);
    /// <summary>#1509 (D1): the account checks a start would refuse with, asked before a start (the signature pick, when one is made,
    /// is the one the start will send). A 400 (a package that could not be loaded) throws <see cref="HttpRequestException"/> carrying its
    /// <c>error</c>.</summary>
    Task<WorkflowPackageStartChecksResponse> GetStartChecksAsync(string? packageRef = null, string? signatureBlockId = null);
    Task<WorkflowPublishOutcome> PublishPackageAsync(WorkflowPackagePublishRequest request);
    /// <summary>#858: server-side import — POST the uploaded .zip, get back normalized content and
    /// full catalog-backed findings. Null when the endpoint is unavailable (the editor falls back to
    /// a local unzip); an outcome with Error is a definite "not a package" verdict from the server.</summary>
    Task<WorkflowIngestOutcome?> IngestPackageAsync(byte[] zipBytes);
    Task<PublicChainView?> GetPublicChainAsync();
    /// <summary>#402: what the deployed engine attests (Public/Engine) — the versions History links a record's numbers to.</summary>
    Task<EngineView?> GetEngineAsync();
    /// <summary>#447: every package the account owns — a set, since an account holds many.</summary>
    Task<IReadOnlyList<PublicPackageView>?> GetMyPackagesAsync();
    Task<Dictionary<string, PublicCatalogEntry>?> GetCatalogAsync(string version);
    /// <summary>#852: the latest catalog's output-contract schemas (contractId -> schema JSON), for
    /// validating an imported package client-side the way the server does. Null when unavailable.</summary>
    Task<IReadOnlyDictionary<string, string>?> GetCatalogSchemasAsync();
    /// <summary>v25 (C1 #1007): the engine's pinned formats catalogue (design § 3.8) — what the
    /// node pane's format picker offers and the Formats pane lists read-only. Null when the
    /// endpoint is unavailable; cached for the service's lifetime.</summary>
    Task<WorkflowFormatsView?> GetFormatsAsync();
    Task<IReadOnlyList<string>?> GetLineageAsync(string packageRef);
    Task<string?> GetCurrentDiagramAsync(string? packageRef = null);
    Task<string?> GetDiagramForManifestAsync(JsonElement manifest);
}

/// <summary>The deployed engine's attestation, the three refs History resolves numbers through.</summary>
public record EngineView(string? Commit, string? PackageFormat, string? Provenance, string? ApiHost = null, string? Release = null,
    // #1063: the deployment's capabilities (Public/Engine `features`); null from a build before.
    EngineFeaturesView? Features = null,
    // #1549 (ruling 5, D15): the versions the engine accepts and the preview versions it admits beside them
    // (Public/Engine `acceptedSpecVersions`, `previewSpecVersions`); null from a build before.
    IReadOnlyList<int>? AcceptedSpecVersions = null,
    IReadOnlyList<int>? PreviewSpecVersions = null)
{
    /// <summary>Whether the engine admits the specVersion: its accepted or its preview versions hold it.</summary>
    public bool Admits(int specVersion) =>
        AcceptedSpecVersions?.Contains(specVersion) == true || PreviewSpecVersions?.Contains(specVersion) == true;
}

/// <summary>#1063: mirrors the Api's EngineFeatures — today whether recordings are transcribed.</summary>
public record EngineFeaturesView(bool SpeechToText);

/// <summary>
/// v25 (C1 #1007): the formats catalogue as GET WorkflowFormats describes it — its
/// version and ref, every format with the facts the picker, the node pane and the
/// Formats pane's detail line need, and the custom producer's agent. Mirrors the
/// server's WorkflowFormatsResponse (PascalCase wire; ReadFromJsonAsync binds
/// case-insensitively).
/// </summary>
public record WorkflowFormatsView(
    string? Version,
    string? Ref,
    IReadOnlyList<WorkflowFormatEntryView>? Formats,
    WorkflowFormatCustomView? Custom);

/// <summary>One catalogue format: id, description, type, producer, what the node pane renders
/// (outputMacros, values, parameters), its schema, file and hash, and the detail line's facts.</summary>
public record WorkflowFormatEntryView(
    string Id,
    string? Description,
    string? Type,
    string? Producer,
    bool OutputMacros,
    IReadOnlyList<string>? Values,
    Dictionary<string, WorkflowFormatParameterView>? Parameters,
    JsonElement? Schema,
    string? File,
    string? FormatHash,
    string? AgentName,
    int? AgentVersion,
    string? Op,
    bool Attested);

public record WorkflowFormatParameterView(string? Kind, string? Format);

/// <summary>The generic agent every custom format runs on — name and version.</summary>
public record WorkflowFormatCustomView(string? AgentName, int? AgentVersion);

/// <summary>One entry of a specific catalog version's document (public registry blob).</summary>
public record PublicCatalogEntry(string? AgentName, string? AgentVersion, string? SchemaFile = null);

/// <summary>
/// Minimal mirror of the anonymous Public/Chain document: the repo-owned
/// package listings (the selector's public half, #134) and the catalog's
/// contract → agent mapping (History's agent-name decoration — the job record
/// stores contract → version only; names are catalog metadata).
/// </summary>
public record PublicChainView(
    IReadOnlyList<PublicPackageView>? Packages,
    PublicCatalogView? OutputContracts,
    IReadOnlyList<PublicAgentView>? AgentDefinitions = null);

/// <summary>One published agent definition's listing (the chain's third link).</summary>
public record PublicAgentView(string? Name, string? Latest, List<string>? Versions);

/// <summary>One package's registry listing (public repo package or the caller's fork).</summary>
public record PublicPackageView(
    string? Name,
    string? Latest,
    List<string>? Versions,
    Dictionary<string, int>? SpecVersions = null,
    // v9 § 4 (#432): per-version titles; absent means untitled.
    Dictionary<string, string>? Titles = null,
    // #453: per-version tags, for versions that declare the section (v9+).
    Dictionary<string, List<string>>? Tags = null);

public record PublicCatalogView(Dictionary<string, PublicContractView>? Contracts, string? Latest = null);

public record PublicContractView(string? AgentName);

public record WorkflowPackageBlockResponse(string Id, string Name);

/// <summary>One declared input — the setup form renders a field per entry.</summary>
public record WorkflowPackageInputResponse(
    string Id,
    string Label,
    bool Required,
    // v8: the declared type and, for an enum, its values — what the setup form
    // renders a control from. Null on v5-v7 packages.
    string? Type = null,
    IReadOnlyList<string>? Values = null,
    // v9 (#424): an array's element and an object's fields. Null before 9.
    // v10 (#497): the element is a resolved spec carrying its own fields and
    // values at every depth. Mirrors the server's record, which is what the
    // response deserialises into.
    WorkflowPackageElementResponse? Items = null,
    IReadOnlyList<WorkflowPackageFieldResponse>? Fields = null,
    // v13 (#728): the declared content channel — transcript or form. Null before 13.
    string? ExpectedContent = null,
    // v14 (#729): a union input's accepted types, in try order (Type is the
    // primary/first arm the setup form renders). Null for a single-type input.
    IReadOnlyList<string>? Types = null,
    // #1509 (specVersion 31, area 12; part 09 § 4.3): the input's format as a
    // self-contained schema, and its channel. Null below 31.
    JsonElement? Format = null,
    string? Channel = null);

/// <summary>Mirrors Consultologist.Api.Workflow.WorkflowPackageFieldResponse.</summary>
public record WorkflowPackageFieldResponse(
    string Id,
    string Label,
    bool Required,
    string? Type = null,
    IReadOnlyList<string>? Values = null,
    WorkflowPackageElementResponse? Items = null,
    IReadOnlyList<WorkflowPackageFieldResponse>? Fields = null);

/// <summary>Mirrors Consultologist.Api.Workflow.WorkflowPackageElementResponse (v10, #497).</summary>
public record WorkflowPackageElementResponse(
    string Type,
    WorkflowPackageElementResponse? Items = null,
    IReadOnlyList<WorkflowPackageFieldResponse>? Fields = null,
    IReadOnlyList<string>? Values = null);

/// <summary>Mirrors Consultologist.Api.Workflow.WorkflowInputTypes.</summary>
public static class WorkflowInputTypes
{
    public const string Text = "text";
    public const string Date = "date";
    public const string Enum = "enum";
    public const string Boolean = "boolean";

    // v9 (#424): a number, an object of scalar fields, an array of elements.
    public const string Number = "number";
    public const string Object = "object";
    public const string Array = "array";

    /// <summary>Every type the format has — pinned against the server's in SpecVersionMirrorTests.</summary>
    public static readonly IReadOnlyList<string> All = new[] { Text, Date, Enum, Boolean, Number, Object, Array };

    /// <summary>The types a field may be. Mirrors the server's; pinned.</summary>
    public static readonly IReadOnlyList<string> Scalars = new[] { Text, Date, Enum, Boolean, Number };

    /// <summary>What an array may hold: a scalar, or a one-level object. Mirrors the server's; pinned.</summary>
    public static readonly IReadOnlyList<string> ElementTypes = new[] { Text, Date, Enum, Boolean, Number, Object };

    public static string Of(WorkflowPackageInputResponse input) => input.Type ?? Text;

    /// <summary>The same default for the editor's view of a declaration.</summary>
    public static string Of(WorkflowManifestReader.InputView input) => input.Type ?? Text;

    public static string Of(WorkflowManifestReader.FieldView field) => field.Type ?? Text;

    /// <summary>An object, or an array of objects — the declarations that carry fields.</summary>
    public static bool DeclaresObject(WorkflowManifestReader.InputView input) =>
        Of(input) == Object || (Of(input) == Array && input.Items?.Type == Object);

    /// <summary>An enum, or an array of enums — the declarations that carry values.</summary>
    public static bool DeclaresValues(WorkflowManifestReader.InputView input) =>
        Of(input) == Enum || (Of(input) == Array && input.Items?.Type == Enum);

    /// <summary>v10 (#498): a field that is an object, or an array of objects — the fields editor recurses beneath it.</summary>
    public static bool DeclaresObject(WorkflowManifestReader.FieldView field) =>
        Of(field) == Object || (Of(field) == Array && field.Items?.Type == Object);

    /// <summary>An enum field, or an array-of-enum field — the ones that carry values.</summary>
    public static bool DeclaresValues(WorkflowManifestReader.FieldView field) =>
        Of(field) == Enum || (Of(field) == Array && field.Items?.Type == Enum);

    /// <summary>The shapes v9 added (#424); below 9 any of them is refused by name.</summary>
    public static bool RequiresV9(WorkflowManifestReader.InputView input) =>
        Of(input) is Number or Object or Array || input.Items != null || input.Fields != null;

    /// <summary>
    /// The shapes v10 added (#492): an element spec for items, a field that
    /// is itself structured or carries items or fields. Below 10 each is
    /// refused by name.
    /// </summary>
    public static bool RequiresV10(WorkflowManifestReader.InputView input) =>
        (input.Items is { } element && (element.Type == Array || !element.IsBare))
        || (input.Fields?.Any(HasStructure) ?? false);

    /// <summary>A field that is structure, or carries some: the server's "deeper than one level".</summary>
    public static bool HasStructure(WorkflowManifestReader.FieldView field) =>
        Of(field) is Object or Array || field.Items != null || field.Fields != null;

    /// <summary>The types a field may be, keyed by version (v10 lifts the one-level bound). Mirrors the server's; pinned.</summary>
    public static IReadOnlyList<string> ScalarsFor(int specVersion) => specVersion >= 10 ? All : Scalars;

    /// <summary>What an array may hold, keyed by version. Mirrors the server's; pinned.</summary>
    public static IReadOnlyList<string> ElementTypesFor(int specVersion) => specVersion >= 10 ? All : ElementTypes;
}

/// <summary>
/// Mirrors Consultologist.PackageFormat.WorkflowExpectedContent (v13, #728):
/// the declared content channel an input expects. Pinned against the server's in
/// SpecVersionMirrorTests.
/// </summary>
public static class WorkflowExpectedContent
{
    public const string Transcript = "transcript";
    public const string Form = "form";
    // v16 (#730): the image channel.
    public const string Image = "image";
    // v17 (#673): the ambient-scribe note channel.
    public const string AmbientNote = "ambient-note";

    /// <summary>Every content channel the format has. Mirrors the server's; pinned.</summary>
    public static readonly IReadOnlyList<string> All = new[] { Transcript, Form, Image, AmbientNote };

    private static readonly IReadOnlyList<string> V13Channels = new[] { Transcript, Form };
    private static readonly IReadOnlyList<string> V16Channels = new[] { Transcript, Form, Image };

    /// <summary>The channels one specVersion admits — none before 13, image at 16, ambient-note at 17. Mirrors the server's; pinned.</summary>
    public static IReadOnlyList<string> ForSpecVersion(int specVersion) =>
        specVersion >= 17 ? All : specVersion >= 16 ? V16Channels : specVersion >= 13 ? V13Channels : Array.Empty<string>();

    /// <summary>
    /// v25 C5 (#1011): the channels one input may declare — the validator's
    /// channel/type rule (WorkflowPackageValidator.ValidateInput) as the list the
    /// editor offers. A union input takes none; text and an array of text take
    /// every channel of the version; a scalar (enum, boolean, number, date)
    /// takes form; an object takes form from 25 (§ 9: a form input may be an
    /// object with declared fields); an array of anything else takes none.
    /// </summary>
    public static IReadOnlyList<string> ChannelsFor(WorkflowManifestReader.InputView input, int specVersion)
    {
        var channels = ForSpecVersion(specVersion);

        if (channels.Count == 0 || input.Types is { Count: > 1 })
        {
            return Array.Empty<string>();
        }

        var type = WorkflowInputTypes.Of(input);
        var elementType = type == WorkflowInputTypes.Array ? input.Items?.Type ?? WorkflowInputTypes.Text : null;

        if (type == WorkflowInputTypes.Text || elementType == WorkflowInputTypes.Text)
        {
            return channels;
        }

        if (type == WorkflowInputTypes.Array)
        {
            return Array.Empty<string>();
        }

        if (type == WorkflowInputTypes.Object)
        {
            return specVersion >= 25 ? new[] { Form } : Array.Empty<string>();
        }

        return new[] { Form };
    }

    /// <summary>Whether this input, at this version, may declare the channel.</summary>
    public static bool TakesChannel(WorkflowManifestReader.InputView input, string? channel, int specVersion) =>
        string.IsNullOrEmpty(channel) || ChannelsFor(input, specVersion).Contains(channel, StringComparer.Ordinal);
}

/// <summary>
/// The engine catalog's declarable output contracts, bundled here because the
/// client (unlike the server) has no runtime catalog and the Schemas pane (#759)
/// must write a canonical body when it adds one. The server validator stays the
/// authority — it canonically matches the published body against the catalog.
/// Only concept-list is declarable today (classification is implied by a
/// classifier's kind and refused when declared; text is the no-output default).
/// Pinned against the catalog in SchemaCatalogMirrorTests.
/// </summary>
public static class WorkflowOutputContracts
{
    /// <summary>The concept-list contract body — canonically equal to the catalog's (key order and title/description do not matter).</summary>
    public const string ConceptListBody = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["concepts"],
          "properties": {
            "concepts": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["term", "type", "id", "isSnomedConcept", "isActive", "support"],
                "properties": {
                  "term": { "type": "string" },
                  "type": { "type": "string" },
                  "id": { "type": ["string", "null"] },
                  "isSnomedConcept": { "type": "boolean" },
                  "isActive": { "type": "boolean" },
                  "support": { "type": ["string", "null"] }
                }
              }
            }
          }
        }
        """;

    /// <summary>Declarable contract id → canonical body. Mirrors the catalog's declarable set; pinned.</summary>
    public static readonly IReadOnlyDictionary<string, string> Declarable =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Consultologist.PackageFormat.WorkflowNodeDefaults.ConceptListSchemaId] = ConceptListBody,
        };

    /// <summary>
    /// #827: contracts a model ANSWERS from a value set rather than a
    /// prompt/template PRODUCES — so a template (which renders, it does not
    /// answer) may not declare them. Mirrors the engine's template refusal
    /// (WorkflowPackageValidator.CheckTemplateNode → DeclaresClassification):
    /// these are filtered out of a template node's output options. None is
    /// declarable today, so the filter is a no-op until the catalog grows.
    /// </summary>
    public static readonly IReadOnlySet<string> AnswerOnly =
        new HashSet<string>(StringComparer.Ordinal)
        {
            Consultologist.PackageFormat.WorkflowNodeDefaults.ClassificationSchemaId,
        };
}

/// <summary>One declared deliverable — blocks and result tabs group by these.</summary>
public record WorkflowPackageResultResponse(string Id, string Label);

public record WorkflowPackageResponse(
    string Name,
    string Version,
    int SpecVersion,
    IReadOnlyList<WorkflowPackageBlockResponse>? Blocks = null,
    // v7 only; null on v5/v6, whose single input is the consult_draft
    // convention and whose single deliverable needs no grouping.
    IReadOnlyList<WorkflowPackageInputResponse>? Inputs = null,
    IReadOnlyList<WorkflowPackageResultResponse>? Results = null,
    // v9 § 4 (#432): the title, or null — the ref is the stated fallback.
    string? Title = null,
    // v12 § 3 (#621): the optional macros — the setup form's choices.
    IReadOnlyList<WorkflowPackageMacroResponse>? Macros = null)
{
    public string Ref => $"{Name}@{Version}";
}

/// <summary>Mirrors Consultologist.Api.Workflow.WorkflowPackageMacroResponse (v12 § 3).</summary>
public record WorkflowPackageMacroResponse(string Id, string Label, bool Default);

/// <summary>#1509 (D1): mirrors the Api's WorkflowPackageStartChecksResponse: the sentences a start would be refused with, and <c>needs.profile</c>.</summary>
public record WorkflowPackageStartChecksResponse(IReadOnlyList<string> Refusals, IReadOnlyList<string> NeedsProfile);

/// <summary>
/// The editor's load half. The manifest rides as an opaque JsonElement: the
/// texts-only editor never modifies it, and round-tripping it verbatim to the
/// publish endpoint avoids mirroring the server's typed manifest (and its
/// binding-value converter) in the client.
/// </summary>
public record WorkflowPackageContentResponse(
    string Name,
    string Version,
    int SpecVersion,
    JsonElement Manifest,
    Dictionary<string, string> Files,
    // #1508 (specVersion 31, area 11): mirrors the Api's trailing members; the Editor and History read them (Tasks 16, 23).
    JsonElement? Resolve = null,
    JsonElement? Lock = null,
    JsonElement? PublishReport = null,
    string? MigratedFrom = null,
    IReadOnlyList<string>? Notices = null,
    // #1509 (area 12; D10): the migrated version's stored migration-report.json; the Editor and History read it (Tasks 16, 24).
    JsonElement? MigrationReport = null)
{
    public string Ref => $"{Name}@{Version}";
}

public record WorkflowPackagePublishRequest(
    string Source,
    JsonElement Manifest,
    Dictionary<string, string> Files,
    // #447: where it goes. Target = a new version of one of my packages;
    // NewPackageSlug = a package I do not have yet; both null = my first,
    // derived package (every older client). Mirrors the Api's record.
    string? Target = null,
    string? NewPackageSlug = null,
    // #851: the content came from an uploaded .zip — publish it as a new root
    // without requiring an accessible fork-source. Omitted when false so an
    // older engine (whose deserializer disallows unmapped members) never sees
    // it: only an import publish carries it, and imports need the new engine.
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    bool FromUpload = false);

/// <summary>#447: mirrors the Api's AccountPackagesResponse.</summary>
public record AccountPackagesView(List<PublicPackageView>? Packages);

public record WorkflowPackagePublishResponse(
    string Name,
    string Version,
    string Ref,
    List<string>? Warnings = null,
    // #1509 (specVersion 31, area 12): the publish report in full; null below 31.
    JsonElement? Report = null);

/// <summary>Success carries the response; failure carries the endpoint's error list for inline display.</summary>
public record WorkflowPublishOutcome(
    WorkflowPackagePublishResponse? Response,
    IReadOnlyList<string> Errors,
    // #1509 (Task 24; D11): a 31 publish's report, published or refused (a 400 carries it beside its errors); null below 31.
    JsonElement? Report = null)
{
    public bool Succeeded => Response != null;
}

/// <summary>
/// #858: the server ingest result. Content+Findings on a parseable package (the
/// editor loads it and shows Findings); Error set on a definite "not a package"
/// (400) verdict (show it, don't fall back). The method returns null (not this)
/// when the endpoint is unavailable, so the editor falls back to a local unzip.
/// </summary>
public record WorkflowIngestOutcome(
    WorkflowPackageContentResponse? Content,
    IReadOnlyList<string> Findings,
    string? Error,
    // #1509 (area 12, Task 23; D14): a refused 31 import's every sentence (the Api's `errors`); null when it sent none.
    IReadOnlyList<string>? Errors = null)
{
    public bool Parsed => Content != null;
}

public sealed class WorkflowEndpointService : IWorkflowEndpointService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IApiLocations _locations;
    private readonly IAccessTokenProvider _accessTokenProvider;
    private readonly NavigationManager _navigation;
    private readonly ILogger<WorkflowEndpointService> _logger;

    public WorkflowEndpointService(
        HttpClient httpClient,
        IConfiguration configuration,
        IApiLocations locations,
        IAccessTokenProvider accessTokenProvider,
        NavigationManager navigation,
        ILogger<WorkflowEndpointService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _locations = locations;
        _accessTokenProvider = accessTokenProvider;
        _navigation = navigation;
        _logger = logger;
    }

    public async Task<WorkflowPackageResponse> GetCurrentPackageAsync()
    {
        var packageUrl = _locations.Url(ApiRoutes.WorkflowPackageCurrent);
        using var request = new HttpRequestMessage(HttpMethod.Get, packageUrl);
        await AddAuthorizationAsync(request);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError(
                "Workflow package endpoint failed with status {StatusCode}: {Error}",
                response.StatusCode,
                errorContent);

            // #1509 (Task 11): a 400 is a 31 load refusal (requires, lock, S09-001); its sentence is the message, said as written.
            if (response.StatusCode == HttpStatusCode.BadRequest && ErrorOf(errorContent) is { } refusal)
            {
                throw new HttpRequestException(refusal, null, response.StatusCode);
            }

            throw new HttpRequestException($"Workflow package endpoint failed: {response.StatusCode}");
        }

        return await response.Content.ReadFromJsonAsync<WorkflowPackageResponse>()
            ?? throw new InvalidOperationException("Failed to deserialize workflow package response.");
    }

    public async Task<WorkflowPackageContentResponse> GetCurrentPackageContentAsync(string? packageRef = null)
    {
        var contentUrl = _locations.Url(ApiRoutes.WorkflowPackageContent);
        using var request = new HttpRequestMessage(HttpMethod.Get, WithPackageRef(contentUrl, packageRef));
        await AddAuthorizationAsync(request);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError(
                "Workflow package content endpoint failed with status {StatusCode}: {Error}",
                response.StatusCode,
                errorContent);

            throw new HttpRequestException($"Workflow package content endpoint failed: {response.StatusCode}");
        }

        return await response.Content.ReadFromJsonAsync<WorkflowPackageContentResponse>()
            ?? throw new InvalidOperationException("Failed to deserialize workflow package content response.");
    }

    public async Task<WorkflowPackageStartChecksResponse> GetStartChecksAsync(string? packageRef = null, string? signatureBlockId = null)
    {
        var url = WithPackageRef(_locations.Url(ApiRoutes.WorkflowPackageStartChecks), packageRef);
        if (!string.IsNullOrWhiteSpace(signatureBlockId))
        {
            url += (url.Contains('?', StringComparison.Ordinal) ? '&' : '?') + $"signatureBlockId={Uri.EscapeDataString(signatureBlockId)}";
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        await AddAuthorizationAsync(request);

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogError(
                "Workflow package start checks endpoint failed with status {StatusCode}: {Error}",
                response.StatusCode,
                errorContent);

            var error = response.StatusCode == HttpStatusCode.BadRequest ? ErrorOf(errorContent) : null;
            throw new HttpRequestException(
                error ?? $"Workflow package start checks endpoint failed: {response.StatusCode}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<WorkflowPackageStartChecksResponse>()
            ?? throw new InvalidOperationException("Failed to deserialize workflow package start checks response.");
    }

    /// <summary>The <c>error</c> of a <c>{ error }</c> body, or null when it is not one.</summary>
    private static string? ErrorOf(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.String
                ? error.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task<WorkflowPublishOutcome> PublishPackageAsync(WorkflowPackagePublishRequest request)
    {
        var publishUrl = _locations.Url(ApiRoutes.WorkflowPackagePublish);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, publishUrl)
        {
            Content = JsonContent.Create(request)
        };
        await AddAuthorizationAsync(httpRequest);

        using var response = await _httpClient.SendAsync(httpRequest);

        if (response.IsSuccessStatusCode)
        {
            var published = await response.Content.ReadFromJsonAsync<WorkflowPackagePublishResponse>()
                ?? throw new InvalidOperationException("Failed to deserialize publish response.");
            return new WorkflowPublishOutcome(published, Array.Empty<string>(), published.Report);
        }

        // 400/403 carry { errors: [...] } for inline display; anything else is a
        // transport-level failure.
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Forbidden)
        {
            var payload = await response.Content.ReadFromJsonAsync<PublishErrorPayload>();
            return new WorkflowPublishOutcome(
                null,
                payload?.Errors is { Count: > 0 } ? payload.Errors : new List<string> { $"Publish failed: {response.StatusCode}" },
                payload?.Report);
        }

        var errorContent = await response.Content.ReadAsStringAsync();
        _logger.LogError(
            "Workflow package publish endpoint failed with status {StatusCode}: {Error}",
            response.StatusCode,
            errorContent);

        throw new HttpRequestException($"Workflow package publish endpoint failed: {response.StatusCode}");
    }

    public async Task<PublicChainView?> GetPublicChainAsync()
    {
        var chainUrl = _locations.Url(ApiRoutes.PublicChain);
        try
        {
            // Anonymous endpoint — no bearer token; a failure only costs the
            // display decoration, never the page.
            return await _httpClient.GetFromJsonAsync<PublicChainView>(chainUrl);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Public chain view unavailable; agent names will not be decorated.");
            return null;
        }
    }

    public async Task<EngineView?> GetEngineAsync()
    {
        var engineUrl = _locations.Url(ApiRoutes.PublicEngine);
        try
        {
            // Anonymous endpoint — no bearer token; a failure only costs the
            // links, never the page: a number History cannot resolve stays a number.
            return await _httpClient.GetFromJsonAsync<EngineView>(engineUrl);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Engine attestation unavailable; provenance numbers will not link.");
            return null;
        }
    }

    public async Task<IReadOnlyList<PublicPackageView>?> GetMyPackagesAsync()
    {
        var mineUrl = _locations.Url(ApiRoutes.WorkflowPackageMinePackages);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, mineUrl);
            await AddAuthorizationAsync(request);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Account package listing failed with status {StatusCode}.", response.StatusCode);
                return null;
            }

            var view = await response.Content.ReadFromJsonAsync<AccountPackagesView>();
            return view?.Packages;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Account package listing unavailable; the selector shows public packages only.");
            return null;
        }
    }

    public async Task<Dictionary<string, PublicCatalogEntry>?> GetCatalogAsync(string version)
    {
        var baseUrl = _configuration["AzureFunction:PublicRegistryBaseUrl"];

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return null;
        }

        try
        {
            // Anonymous, immutable, CORS-open registry blob: the exact catalog
            // document a job's catalogRef names — historically exact agent
            // identities, one cacheable fetch per version.
            var document = await _httpClient.GetFromJsonAsync<CatalogDocument>(
                $"{baseUrl.TrimEnd('/')}/output-contracts/{Uri.EscapeDataString(version)}/output-contracts.json");
            return document?.Contracts;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Catalog document {Version} unavailable; agent display falls back.", version);
            return null;
        }
    }

    private WorkflowFormatsView? _formatsCache;

    public async Task<WorkflowFormatsView?> GetFormatsAsync()
    {
        if (_formatsCache is not null)
        {
            return _formatsCache;
        }

        var formatsUrl = _locations.Url(ApiRoutes.WorkflowFormats);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, formatsUrl);
            await AddAuthorizationAsync(request);

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Formats catalogue request failed with status {StatusCode}.", response.StatusCode);
                return null;
            }

            var view = await response.Content.ReadFromJsonAsync<WorkflowFormatsView>();
            if (view?.Formats is null)
            {
                return null;
            }

            _formatsCache = view;
            return view;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Formats catalogue unavailable; the editor offers the package's own formats only.");
            return null;
        }
    }

    private IReadOnlyDictionary<string, string>? _catalogSchemasCache;

    public async Task<IReadOnlyDictionary<string, string>?> GetCatalogSchemasAsync()
    {
        if (_catalogSchemasCache is not null)
        {
            return _catalogSchemasCache;
        }

        var baseUrl = _configuration["AzureFunction:PublicRegistryBaseUrl"]?.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return null;
        }

        try
        {
            // Anonymous, immutable, CORS-open registry blobs — the same catalog the
            // server validates against. Latest pointer -> catalog index (each contract
            // names a schemaFile) -> the schema documents themselves.
            var pointer = await _httpClient.GetFromJsonAsync<CatalogPointer>($"{baseUrl}/output-contracts/latest.json");

            if (string.IsNullOrWhiteSpace(pointer?.Version))
            {
                return null;
            }

            var version = Uri.EscapeDataString(pointer.Version);
            var catalog = await _httpClient.GetFromJsonAsync<CatalogDocument>(
                $"{baseUrl}/output-contracts/{version}/output-contracts.json");

            if (catalog?.Contracts is null)
            {
                return null;
            }

            var schemas = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var (contractId, entry) in catalog.Contracts)
            {
                if (string.IsNullOrWhiteSpace(entry.SchemaFile))
                {
                    continue; // an unstructured contract (e.g. text) declares no schema.
                }

                // schemaFile is a controlled relative path (e.g. schemas/concept-list.json);
                // its slash is a path separator, so it is not escaped.
                schemas[contractId] = await _httpClient.GetStringAsync(
                    $"{baseUrl}/output-contracts/{version}/{entry.SchemaFile}");
            }

            _catalogSchemasCache = schemas;
            return schemas;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Output-contract catalog schemas unavailable; import schema validation falls back.");
            return null;
        }
    }

    public async Task<IReadOnlyList<string>?> GetLineageAsync(string packageRef)
    {
        var lineageUrl = _locations.Url(ApiRoutes.WorkflowPackageLineage);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{lineageUrl}?ref={Uri.EscapeDataString(packageRef)}");
            await AddAuthorizationAsync(request);
            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<LineagePayload>();
            return payload?.Chain;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Lineage unavailable for {PackageRef}.", packageRef);
            return null;
        }
    }

    public async Task<string?> GetCurrentDiagramAsync(string? packageRef = null)
    {
        var diagramUrl = _locations.Url(ApiRoutes.WorkflowPackageDiagram);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, WithPackageRef(diagramUrl, packageRef));
            await AddAuthorizationAsync(request);
            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<DiagramPayload>();
            return payload?.Diagram;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Workflow diagram unavailable.");
            return null;
        }
    }

    // The effective-graph preview (#144): the composed pending manifest goes
    // to the server's generator, so the diagram stays single-sourced.
    public async Task<string?> GetDiagramForManifestAsync(JsonElement manifest)
    {
        var previewUrl = _locations.Url(ApiRoutes.WorkflowPackageDiagramPreview);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, previewUrl)
            {
                Content = JsonContent.Create(manifest)
            };
            await AddAuthorizationAsync(request);
            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Diagram preview failed with status {StatusCode}.", response.StatusCode);
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<DiagramPayload>();
            return payload?.Diagram;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Diagram preview unavailable.");
            return null;
        }
    }

    public async Task<WorkflowIngestOutcome?> IngestPackageAsync(byte[] zipBytes)
    {
        var url = _locations.Url(ApiRoutes.WorkflowPackageIngest);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new ByteArrayContent(zipBytes)
            };
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
            await AddAuthorizationAsync(request);
            using var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var payload = await response.Content.ReadFromJsonAsync<IngestPayload>();

                // A 200 with no content is not something this endpoint returns;
                // treat it as unavailable so the caller falls back locally.
                return payload?.Content is null
                    ? null
                    : new WorkflowIngestOutcome(payload.Content, payload.Findings ?? new List<string>(), null);
            }

            // A 400 is the server's definite "these bytes are not a package"
            // verdict — surface it; a local unzip would only fail the same way.
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var error = await response.Content.ReadFromJsonAsync<IngestErrorPayload>();
                return new WorkflowIngestOutcome(null, new List<string>(), error?.Error ?? "That file could not be imported.", error?.Errors);
            }

            // Anything else (endpoint not deployed yet, 5xx, auth-shape issues):
            // unavailable → fall back to the local unzip.
            _logger.LogWarning("Package ingest failed with status {StatusCode}; falling back to local import.", response.StatusCode);
            return null;
        }
        catch (AccessTokenNotAvailableException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Package ingest unavailable; falling back to local import.");
            return null;
        }
    }

    private sealed record IngestPayload(WorkflowPackageContentResponse? Content, List<string>? Findings);

    private sealed record IngestErrorPayload(string? Error, List<string>? Errors = null);

    private sealed record DiagramPayload(string? Diagram);

    private sealed record LineagePayload(List<string>? Chain);

    private sealed record CatalogDocument(Dictionary<string, PublicCatalogEntry>? Contracts);

    private sealed record CatalogPointer(string? Version);

    private sealed record PublishErrorPayload(List<string>? Errors, string? Error = null, JsonElement? Report = null);

    /// <summary>
    /// Appends the package ref the caller wants, or leaves the URL alone. Null
    /// means "the pin", which is what every call meant before #411 split
    /// editing from pinning — so the endpoints keep their old behaviour for any
    /// caller that does not ask.
    /// </summary>
    private static string WithPackageRef(string url, string? packageRef)
    {
        if (string.IsNullOrWhiteSpace(packageRef))
        {
            return url;
        }

        var separator = url.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return $"{url}{separator}ref={Uri.EscapeDataString(packageRef)}";
    }

    private async Task AddAuthorizationAsync(HttpRequestMessage request)
    {
        var apiScope = _configuration["AzureFunction:ApiScope"];

        if (string.IsNullOrWhiteSpace(apiScope))
        {
            throw new InvalidOperationException("AzureFunction:ApiScope is not configured.");
        }

        var tokenResult = await _accessTokenProvider.RequestAccessToken(new AccessTokenRequestOptions
        {
            Scopes = new[] { apiScope }
        });

        if (!tokenResult.TryGetToken(out var token))
        {
            throw new AccessTokenNotAvailableException(_navigation, tokenResult, new[] { apiScope });
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
    }
}
