using System.Collections.Concurrent;
using System.Text.Json;
using Azure;
using Azure.Storage.Blobs;
using Consultologist.Api.Agents;
using Consultologist.Api.Models;
using Microsoft.Extensions.Logging;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Workflow;

public interface IWorkflowPackageStore
{
    Task<WorkflowPackage> ResolveAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken);
}

/// <summary>
/// #1503 (specVersion 31, area 06; part 09 § 1.2 step 1): the version a ref names, as the 5–30 load resolves it: a
/// <c>latest</c> ref through <c>{name}/latest.json</c> and its 60-second cache, any other as written. The 31 load
/// shares the store's pointer and its cache rather than keeping its own.
/// </summary>
public interface IWorkflowPackageVersions
{
    Task<string> ResolveVersionAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken);
}

/// <summary>
/// #1507 (specVersion 31, area 10; R11, D22): a package as it is stored, for the migration to read (part 10 § 1.1): the
/// stored <c>manifest.json</c> as its text, never the parsed model written again, and the files a load gathers as published.
/// </summary>
public interface IWorkflowPackageSources
{
    /// <summary>
    /// The package <paramref name="packageRef"/> names (a <c>latest</c> ref at the version its pointer names). Below 31, at a
    /// version this engine loads, its files are <see cref="WorkflowPackage.SourceFiles"/> and its formats catalogue the
    /// load's; otherwise (31 or past it, below 5, a version that does not read) the manifest's text alone. A blob that
    /// cannot be read, or a package the load refuses, throws as <see cref="IWorkflowPackageStore.ResolveAsync"/> does.
    /// </summary>
    Task<WorkflowPackageSource> ReadSourceAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken);
}

/// <summary>
/// #1507 (D22): a stored package: <paramref name="Ref"/> at its resolved version, its <c>specVersion</c> (null when the
/// manifest does not read), the stored <c>manifest.json</c> text, its other files (empty when it was not loaded) and the
/// formats catalogue its load resolved (null when none).
/// </summary>
public sealed record WorkflowPackageSource(
    string Ref,
    int? SpecVersion,
    string ManifestJson,
    IReadOnlyDictionary<string, string> Files,
    WorkflowFormatCatalog? Formats);

public sealed class WorkflowPackageStore : IWorkflowPackageStore, IWorkflowPackageVersions, IWorkflowPackageSources
{
    /// <summary>
    /// What the engine admits at load, which is what the attestation states (a manifest declares the rule set it was
    /// validated under: package-format-v6-design.md § 9). The versions the 5–30 store reads and materialises are
    /// <see cref="WorkflowPackageManifestJson.ReaderSpecVersions"/>.
    /// </summary>
    // v12 (#623): the engine runs twelve — the last rung of the v12 ladder
    // (package-format-v12-design.md § 12), after the format registry
    // published the v12 document, schema and conformance suite as one
    // version.
    // v13 (#728): declarable input content channels — transcript and form.
    // v18 (#822): a node's own when — condition-gated node inclusion, cascade.
    // v20 (#863): inline macro slots — a section may emit [[slot:id]], filled at assembly.
    // v21 (#923): schemaRefs — an output schema may reference a catalog contract by name.
    // v22 (#760): customSchemas — an inline user-defined output shape; since B4
    // (#1003) run by the formats catalogue's generic custom agent with the
    // schema in the prompt, the reply validated by the engine (unattested).
    // v23 (#955): node macros — a library macro composed into a node's prompt,
    // before/after, gated by the node-level when; a classifier-gated one waits
    // for its classifier (scheduling dependency).
    // v24 (#957): the per-item layer — a node macro on a data: fan may anchor
    // to one item (forItem), gate on item:id, and carry {{item:…}} tokens.
    // v25 (#1018): object templates — the template is the source of truth:
    // formats (local and catalogue), snippets, deliverables, inline macros, the
    // reply is a template; every id snake_case, every reference an object read.
    // v26 (#1149): the manifest is a program — flow nodes (for, if, case) with
    // a required ret, gates keyed if, a deliverable's sources[] and
    // deliverable.<id>.content, the prompt by path, the JSON header, the
    // macros map, the pipe operand; record storage 8.
    // v27 (#1237): a flow node inside a for — an if or case in a loop's body,
    // decided per item at item readiness, a skipped item a named block state;
    // record storage 9. A version raise from 26, nothing rewritten.
    // v28 (#1286, package-format-v28-design.md): a file's name is its id — no
    // prompt key (each node's prompt implied from its file), the tables as id
    // lists, the folder index { label?, items }; record storage 9 unchanged.
    // The 27 → 28 migration renames every file to its id.
    // v29 (#1307, package-format-v29-design.md): the dynamic half — a for over a
    // node's value (its count settles when the node completes: per-loop totals,
    // ResolveLoop, count-resolved), a folder item's if reading a scalar node
    // (kept, decided when it completes), a deliverable's row at composition and
    // "produced" meaning released; record storage 10. A version raise from 28.
    // v31 (#1571): admitted beside the reader's list; a 31 package is loaded by the 31 store, never materialised here.
    public static readonly IReadOnlyList<int> SupportedSpecVersions = [.. WorkflowPackageManifestJson.ReaderSpecVersions, 31];
    private static readonly TimeSpan LatestPointerCacheDuration = TimeSpan.FromSeconds(60);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly WorkflowPackageBlobContainerFactory _containers;
    private readonly OutputContractCatalog _catalog;
    private readonly CatalogResolver _catalogResolver;
    private readonly WorkflowFormatCatalog _formats;
    private readonly FormatCatalogResolver _formatsResolver;
    private readonly ILogger<WorkflowPackageStore> _logger;

    // Published package versions are immutable, so resolved packages cache forever;
    // only the mutable latest-pointers expire.
    private readonly ConcurrentDictionary<string, WorkflowPackage> _packageCache = new();
    private readonly ConcurrentDictionary<string, (string Version, DateTimeOffset FetchedAt)> _latestCache = new();

    public WorkflowPackageStore(
        WorkflowPackageBlobContainerFactory containerFactory,
        OutputContractCatalog catalog,
        CatalogResolver catalogResolver,
        ILogger<WorkflowPackageStore> logger,
        WorkflowFormatCatalog formats,
        FormatCatalogResolver formatsResolver)
    {
        _catalog = catalog;
        _catalogResolver = catalogResolver;
        _formats = formats;
        _formatsResolver = formatsResolver;
        _logger = logger;
        _containers = containerFactory;
    }

    public async Task<WorkflowPackage> ResolveAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken)
    {
        var version = packageRef.IsLatest
            ? await ResolveLatestVersionAsync(packageRef.Name, cancellationToken)
            : packageRef.Version;

        var cacheKey = $"{packageRef.Name}@{version}";
        if (_packageCache.TryGetValue(cacheKey, out var cached))
        {
            return cached;
        }

        var manifestJson = await DownloadTextAsync(packageRef.Name, $"{packageRef.Name}/{version}/manifest.json", cancellationToken);

        var manifest = ReadManifest(manifestJson, cacheKey);

        var loaded = await LoadPromptsAsync(packageRef.Name, version, manifest, cancellationToken);
        var package = PackageOf(loaded);

        _packageCache.TryAdd(cacheKey, package);
        _logger.LogInformation("Workflow package resolved. Package={Package}, SpecVersion={SpecVersion}, Prompts={PromptCount}", cacheKey, manifest.SpecVersion, package.Prompts?.Count ?? 0);
        return package;
    }

    /// <summary>
    /// The load's read of a stored manifest: version first, then shape (#416, the rule in
    /// <see cref="WorkflowPackageManifestJson.Read"/>). The gate is what the 5–30 reader reads; a refused version is told
    /// what this engine admits (<see cref="SupportedSpecVersions"/>): 31 that the 5–30 reader does not read it, any other
    /// version the versions the engine runs (#1571).
    /// </summary>
    internal static WorkflowPackageManifest ReadManifest(string manifestJson, string cacheKey) =>
        WorkflowPackageManifestJson.Read(manifestJson, cacheKey, WorkflowPackageManifestJson.ReaderSpecVersions, SupportedSpecVersions);

    /// <inheritdoc />
    public Task<string> ResolveVersionAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken) =>
        packageRef.IsLatest ? ResolveLatestVersionAsync(packageRef.Name, cancellationToken) : Task.FromResult(packageRef.Version);

    /// <inheritdoc />
    public Task<WorkflowPackageSource> ReadSourceAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken) =>
        ReadSource(packageRef, ResolveVersionAsync, DownloadTextAsync, ResolveAsync, cancellationToken);

    /// <summary>
    /// #1507 (D22): <see cref="ReadSourceAsync"/> over its three reads: the version, a blob's text, and the load (which
    /// gives the files as published, cached as every load is). Only a version this engine loads is loaded.
    /// </summary>
    internal static async Task<WorkflowPackageSource> ReadSource(
        WorkflowPackageRef packageRef,
        Func<WorkflowPackageRef, CancellationToken, Task<string>> resolveVersion,
        Func<string, string, CancellationToken, Task<string>> download,
        Func<WorkflowPackageRef, CancellationToken, Task<WorkflowPackage>> resolve,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(packageRef);
        var version = await resolveVersion(packageRef, cancellationToken);
        var exact = new WorkflowPackageRef(packageRef.Name, version);
        var manifestJson = await download(exact.Name, $"{exact.Name}/{version}/{WorkflowPackageRef.ManifestFileName}", cancellationToken);
        int? specVersion = WorkflowPackageMigrationChain.TryReadVersion(manifestJson, out _, out var read) ? read : null;
        if (specVersion is not { } at || !WorkflowPackageManifestJson.ReaderSpecVersions.Contains(at))
        {
            return new WorkflowPackageSource(exact.ToString(), specVersion, manifestJson, new Dictionary<string, string>(StringComparer.Ordinal), null);
        }

        var package = await resolve(exact, cancellationToken);
        return new WorkflowPackageSource(
            exact.ToString(), at, manifestJson, package.SourceFiles ?? new Dictionary<string, string>(StringComparer.Ordinal), package.Formats);
    }

    /// <summary>
    /// The package a load hands the run path, built from what <see cref="Materialise"/>
    /// returned — one construction, shared by tests. v28 (#1284, design § 6): its
    /// manifest is the materialised one, each node's prompt implied at 28 (the
    /// content response strips it again, <see cref="WorkflowPackageContentResponse.For"/>).
    /// </summary>
    internal static WorkflowPackage PackageOf(LoadedPackage loaded)
    {
        var manifest = loaded.Manifest;
        var results = ResolveResultSet(manifest);
        var resultNodeId = results is null
            ? manifest.Result![WorkflowNodeBindingSources.NodePrefix.Length..]
            : results.Count == 1 ? results[0].NodeId : null;

        return new WorkflowPackage(manifest, loaded.Prompts, manifest.Nodes, loaded.SchemaContracts, loaded.Data, resultNodeId, loaded.Files, results, loaded.Stamp, loaded.ContractAgents, loaded.CatalogRef, loaded.Formats, loaded.FormatsRef, Texts: loaded.Texts, MacroFolders: loaded.MacroFolders);
    }

    /// <summary>
    /// The v7 result set: declared entries, or the string result as one-entry
    /// sugar (id "consult" keeps single-result delivery filenames identical to
    /// v6's, package-format-v7.md § 3). v5/v6 resolve null — ResultNodeId is
    /// their contract. Runs after validation, so the declarations are
    /// well-formed; ResultNodeId is populated only for a single-entry set, so
    /// a not-yet-migrated consumer fails loud on multi-deliverable packages.
    /// </summary>
    internal static IReadOnlyList<WorkflowResolvedResult>? ResolveResultSet(WorkflowPackageManifest manifest)
    {
        if (manifest.SpecVersion < 7)
        {
            return null;
        }

        // v25 (B8 #1027, design § 11): deliverables[] — the same resolved shape
        // as results[] with the 25 placement (at: prepend | append) on every
        // entry, an identity of (id, at) for its when, and the check spelled
        // node.<id> passed through as written (the engine reads either spelling).
        // #1038: a 25 when rides as TEXT (judged over the render scope), never
        // as the ≤24 tree — a when beyond that tree used to be dropped here.
        if (manifest.Deliverables is { Count: > 0 })
        {
            return manifest.Deliverables
                .Select(deliverable => new WorkflowResolvedResult(
                    deliverable.Id,
                    // #1155: at 26 the deliverable composes its sources; the resolved
                    // result's node is the ≤25 aggregator and empty until then.
                    TemplateObjectReference.NodeIdOf(deliverable.Node) ?? deliverable.Node ?? string.Empty,
                    deliverable.Label,
                    null,
                    deliverable.Macros?.Select(entry => entry.Id).Distinct(StringComparer.Ordinal).ToList(),
                    deliverable.Signature,
                    PlacementsAt25(deliverable.Macros),
                    deliverable.Check,
                    MacroConditionsAt25(deliverable.Macros),
                    // #1154: at 26 the gate is keyed `if` (`when` is retired); either
                    // rides as the one text the boundary judges.
                    When: !string.IsNullOrWhiteSpace(deliverable.If) ? deliverable.If
                        : string.IsNullOrWhiteSpace(deliverable.When) ? null : deliverable.When,
                    // #1154 (v26 design § 3): the sources as bare ids, declared order.
                    Sources: deliverable.Sources is { Count: > 0 } sources
                        ? sources.Select(source => TemplateObjectReference.NodeIdOf(source) ?? source).ToList()
                        : null))
                .ToList();
        }

        if (manifest.Results is { Count: > 0 })
        {
            return manifest.Results
                .Select(result => new WorkflowResolvedResult(
                    result.Id,
                    result.Node[WorkflowNodeBindingSources.NodePrefix.Length..],
                    result.Label,
                    // Parsed once here; the engine evaluates the structure.
                    // No `when` fails to parse and lands as null, which is
                    // exactly right: a deliverable without a condition always
                    // fires. Anything malformed was refused at publish, so a
                    // parse failure here means an unconditional deliverable
                    // either way.
                    WorkflowResultConditions.TryParseExpression(result.When, out var condition, out _)
                        ? condition
                        : null,
                    // v12 #619: ids in declared order for the append set, and
                    // the placed entries' anchors beside them — null when
                    // every entry is the bare v11 form, the control's bytes.
                    result.Macros?.Select(entry => entry.Id).ToList(),
                    result.Signature,
                    PlacementsOf(result.Macros),
                    result.Check,
                    MacroConditionsOf(result.Macros)))
                .ToList();
        }

        if (manifest.Result is null)
        {
            // Nothing to resolve: the validator refused the manifest already,
            // and a null-forgiven read would throw a bare reference error.
            return null;
        }

        var nodeId = manifest.Result[WorkflowNodeBindingSources.NodePrefix.Length..];
        var label = manifest.Nodes?.FirstOrDefault(node => node.Id == nodeId)?.Label ?? nodeId;
        return new List<WorkflowResolvedResult> { new("consult", nodeId, label) };
    }

    /// <summary>B8 #1027: every 25 entry is placed — prepend or append — so every entry is a placement, keyed (id, at).</summary>
    private static IReadOnlyList<ConsultMacroPlacement>? PlacementsAt25(IReadOnlyList<WorkflowDeliverableMacroSpec>? entries)
    {
        var placed = entries?
            .Select(entry => new ConsultMacroPlacement(entry.Id, At: entry.At ?? WorkflowDeliverableMacroSpec.Append))
            .ToList();
        return placed is { Count: > 0 } ? placed : null;
    }

    /// <summary>B8 #1027: a 25 entry's when, keyed by its identity (id, at) — two gates on one id are two instances.</summary>
    private static IReadOnlyList<WorkflowResolvedMacroCondition>? MacroConditionsAt25(IReadOnlyList<WorkflowDeliverableMacroSpec>? macros)
    {
        // v26 (#1175): the gate keyed `if` rides beside the 25 `when`.
        var conditions = (macros ?? Array.Empty<WorkflowDeliverableMacroSpec>())
            .Where(entry => entry.When != null || entry.If != null)
            .Select(entry => new WorkflowResolvedMacroCondition(entry.Id, null, entry.At ?? WorkflowDeliverableMacroSpec.Append, When: entry.When, If: entry.If))
            .ToList();
        return conditions.Count == 0 ? null : conditions;
    }

    /// <summary>
    /// Downloads and validates the files of a specVersion-2+ package, and resolves
    /// declared schemas to catalog contract ids. Data gathering is two-stage: the
    /// manifest's data table names scalar files and collection index.json files, and
    /// each index names its item files. Missing data blobs are omitted (the validator
    /// reports them coherently); everything else fails loud on 404. Validation
    /// failures throw — the engine's fail-loud enforcement point.
    /// </summary>
    /// <summary>What a load holds beside the manifest — the blob half's result, materialised by <see cref="Materialise"/>.</summary>
    internal sealed record LoadedPackage(
        Dictionary<string, WorkflowPromptTemplate> Prompts,
        Dictionary<string, string> SchemaContracts,
        WorkflowPackageData? Data,
        Dictionary<string, string> Files,
        WorkflowPackageStamp? Stamp,
        IReadOnlyDictionary<string, OutputContractEntry> ContractAgents,
        string CatalogRef,
        WorkflowFormatCatalog Formats,
        string FormatsRef,
        // v26 (#1157): the header split, once; null below 26.
        WorkflowResolvedTexts? Texts,
        // v26 (#1182): the macro folders resolved through the headers; null below 26 and when none.
        WorkflowPackageData? MacroFolders,
        // v28 (#1284, design § 6): the manifest the run path reads — the one given,
        // with each node's prompt implied from the files at 28 (the same object below).
        WorkflowPackageManifest Manifest);

    /// <summary>v26 (#1182): the macro entries that are folders (a path ending in '/'), as a snippet-shaped table — id → directory.</summary>
    internal static IReadOnlyDictionary<string, string>? MacroFolderTableOf(WorkflowPackageManifest manifest)
    {
        var folders = (manifest.Macros ?? new List<WorkflowMacroSpec>())
            .Where(macro => macro.File.EndsWith('/'))
            .GroupBy(macro => macro.Id, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().File, StringComparer.Ordinal);
        return folders.Count == 0 ? null : folders;
    }

    /// <summary>
    /// The root files a manifest names, to download one by one (a miss is
    /// loud: the publish closure referenced each). v26 (#1157, design § 4): a
    /// node names its prompt file; a macro entry ending in '/' is a FOLDER,
    /// gathered by its index as a snippet folder is (#1182), never a blob.
    /// </summary>
    internal static IEnumerable<string> RootFilesOf(WorkflowPackageManifest manifest) =>
        (manifest.Prompts ?? new List<WorkflowPromptSpec>()).Select(p => p.File)
            .Concat((manifest.Preludes ?? new Dictionary<string, string>()).Values)
            .Concat((manifest.Schemas ?? new Dictionary<string, string>()).Values)
            // v22 #760: a custom schema's inline body is a package file like a
            // schema — it must be downloaded so the load-time validator finds it
            // and the starter can snapshot it into SourceFiles for the content-
            // addressed agent. (schemaRefs name a catalog contract, no file.)
            .Concat((manifest.CustomSchemas ?? new Dictionary<string, string>()).Values)
            // v11 #513: macro templates are package files like prompts — they
            // must be in SourceFiles for the starter to snapshot.
            .Concat((manifest.Macros ?? new List<WorkflowMacroSpec>()).Select(m => m.File).Where(file => !file.EndsWith('/')))
            // v25 (B2 #1001): a package-local format file is a package file like
            // a custom schema — the load-time validator reads it, the starter
            // snapshots it.
            .Concat((manifest.Formats ?? new List<WorkflowFormatReference>()).Select(f => f.File))
            // v26 (#1157, design § 4): the nodes' prompt files.
            .Concat(manifest.SpecVersion >= 26
                ? (manifest.Nodes ?? new List<WorkflowNodeSpec>()).Select(n => n.Prompt).OfType<string>()
                : Enumerable.Empty<string>())
            .Distinct(StringComparer.Ordinal);

    private async Task<LoadedPackage> LoadPromptsAsync(
        string name,
        string version,
        WorkflowPackageManifest manifest,
        CancellationToken cancellationToken)
    {
        var packageRef = $"{name}@{version}";
        var files = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var path in RootFilesOf(manifest))
        {
            files[path] = await DownloadTextAsync(name, $"{name}/{version}/{path}", cancellationToken);
        }

        // v28 (#1284, design § 6): a node's prompt is implied by its id when the file
        // exists — fetched optionally (a computed node has none; a missing one is the
        // validator's sentence in Materialise).
        foreach (var path in WorkflowImpliedPaths.CandidatePrompts(manifest))
        {
            await TryAddBlobAsync(files, name, version, path, cancellationToken);
        }

        await GatherDataFilesAsync(name, version, manifest.Data, files, manifest.SpecVersion, cancellationToken);
        // v25 (B2 #1001): snippets are the same table shape as data.
        await GatherDataFilesAsync(name, version, manifest.Snippets, files, manifest.SpecVersion, cancellationToken);
        // v26 (#1182, design § 5.3): a macro folder is gathered as a snippet folder is — its index and its items.
        await GatherDataFilesAsync(name, version, MacroFolderTableOf(manifest), files, manifest.SpecVersion, cancellationToken, "Macro");

        // #433: the publication stamp, when the version has one — every version
        // published before it has none, and those keep re-matching as they
        // did. Held here and on the package, NEVER in `files`: that map is
        // SourceFiles, which the editor round-trips into its next publish, and
        // the publisher refuses a root-level file by path.
        var stampJson = await TryDownloadTextAsync(name, $"{name}/{version}/{WorkflowPackageStamp.FileName}", cancellationToken);
        var stamp = stampJson is null ? null : WorkflowPackageStamp.Read(stampJson, packageRef);

        // #923 phase 2: a stamped package resolves against the catalog version
        // its stamp names (immutable, fetchable forever) — so a global pin bump
        // can never strand it, and it reproducibly runs that version's agents.
        // Unstamped (pre-#433) packages keep re-matching the global catalog.
        var catalog = stamp is null
            ? _catalog
            : await _catalogResolver.GetAsync(stamp.CatalogRef, cancellationToken);

        // v25 (B2 #1001): the formats catalogue likewise — the stamped version
        // when the stamp names one (a 25 publish), else the global pin.
        var formats = stamp?.FormatsRef is { } formatsRef
            ? await _formatsResolver.GetAsync(formatsRef, cancellationToken)
            : _formats;

        return Materialise(packageRef, manifest, files, stamp, catalog, formats, WorkflowPackageManifestJson.ReaderSpecVersions, _logger);
    }

    /// <summary>
    /// The pure half of a load, after the blobs: validate, then the prompts,
    /// the contracts, the data. v26 (#1157, design § 4, § 5): at 26 the header
    /// split is done HERE, once — the texts ride the package beside the raw
    /// files (see <see cref="WorkflowPackage.Texts"/>), the data resolves
    /// through the headers (an item's label and gate), and a node's prompt is
    /// keyed by its PATH, so the activity's lookup is the one it was.
    /// </summary>
    internal static LoadedPackage Materialise(
        string packageRef,
        WorkflowPackageManifest manifest,
        Dictionary<string, string> files,
        WorkflowPackageStamp? stamp,
        OutputContractCatalog catalog,
        WorkflowFormatCatalog formats,
        IReadOnlyCollection<int> accepted,
        ILogger? logger = null)
    {
        var catalogSchemas = catalog.Entries.Values
            .Where(entry => entry.SchemaJson != null)
            .ToDictionary(entry => entry.ContractId, entry => entry.SchemaJson!, StringComparer.Ordinal);

        var result = WorkflowPackageValidator.Validate(manifest, files, catalogSchemas, stamp?.Contracts, formats, accepted);

        foreach (var warning in result.Warnings)
        {
            logger?.LogWarning("Workflow package {Package}: {Warning}", packageRef, warning);
        }

        if (!result.IsValid)
        {
            throw new WorkflowPackageContentException(
                $"Workflow package {packageRef} failed specVersion-{manifest.SpecVersion} validation: {string.Join(" | ", result.Errors)}");
        }

        // v28 (#1284, design § 6): validated as received (an explicit prompt key is
        // refused at 28); from here the run path reads each node's implied prompt.
        manifest = WorkflowImpliedPaths.WithImpliedPrompts(manifest, files);

        // v26 (#1157): the one split. The validator ran the same resolution and
        // accepted the package, so a sentence here is an engine fault, said loud.
        WorkflowResolvedTexts? texts = null;
        if (manifest.SpecVersion >= 26)
        {
            var headerErrors = new List<string>();
            texts = WorkflowTextHeaders.Resolve(manifest, files, headerErrors);
            if (headerErrors.Count > 0)
            {
                throw new WorkflowPackageContentException(
                    $"Workflow package {packageRef} failed its header read after validation: {string.Join(" | ", headerErrors)}");
            }
        }

        var prompts = texts is null
            ? manifest.Prompts!.ToDictionary(
                prompt => prompt.Id,
                prompt => new WorkflowPromptTemplate(
                    prompt.Id,
                    files[prompt.File],
                    prompt.Variables,
                    prompt.Prelude is null ? null : files[manifest.Preludes![prompt.Prelude]],
                    // v15 (#731): a raw prompt renders verbatim.
                    prompt.Raw == true),
                StringComparer.Ordinal)
            // v26 (#1157, design § 4): a node names its prompt file — one template
            // per distinct path, keyed by it (two nodes may name one file); no
            // variables, no prelude, never raw at 26.
            : (manifest.Nodes ?? new List<WorkflowNodeSpec>())
                .Select(node => node.Prompt)
                .OfType<string>()
                .Distinct(StringComparer.Ordinal)
                .ToDictionary(
                    path => path,
                    path => new WorkflowPromptTemplate(path, texts.Files[path], Array.Empty<string>(), null, false),
                    StringComparer.Ordinal);

        var schemaContracts = ResolveContracts(packageRef, manifest, files, stamp, catalog);

        if (manifest.Schemas is { Count: > 0 } || manifest.CustomSchemas is { Count: > 0 })
        {
            logger?.LogInformation(
                "Workflow package {Package} contracts resolved from {Source}.",
                packageRef,
                stamp is null ? $"schema match against {catalog.ResolvedRef}" : $"publication stamp ({stamp.CatalogRef})");
        }

        // Post-validation resolve: the validator has already guaranteed integrity,
        // so this collects no errors. v26: through the headers — an item's label
        // and gate on the item, the bodies as content.
        // v26 (#1182, design § 5.3): the macro folders — each item's header on the
        // item, the body as content — resolved as the snippet folders are.
        WorkflowPackageData? macroFolders = null;
        if (texts is not null)
        {
            var folderErrors = new List<string>();
            macroFolders = WorkflowTextHeaders.ResolveMacroFolders(manifest, texts, folderErrors);
            if (folderErrors.Count > 0)
            {
                throw new WorkflowPackageContentException(
                    $"Workflow package {packageRef} failed its macro folder read after validation: {string.Join(" | ", folderErrors)}");
            }
        }

        var data = texts is null
            ? WorkflowDataResolver.ResolveContent(manifest, files, new List<string>())
            : WorkflowDataResolver.ResolveContent(texts.Manifest, texts, new List<string>());

        return new LoadedPackage(prompts, schemaContracts, data, files, stamp, catalog.Entries, catalog.ResolvedRef, formats, formats.ResolvedRef, texts, macroFolders, manifest);
    }

    /// <summary>
    /// What each declared schema runs as (#433). Unstamped — every version
    /// published before the stamp existed — re-matches the embedded schema
    /// against the running catalog, and is stranded when it moved. Stamped, the
    /// match was made once at publish under the catalog the stamp names; what
    /// is checked here is only that each stamped contract still exists, so the
    /// activity's lookup cannot fail later. A stamp entry for a schema the
    /// manifest does not declare is inert: the manifest is the declaration.
    /// </summary>
    public static Dictionary<string, string> ResolveContracts(
        string packageRef,
        WorkflowPackageManifest manifest,
        IReadOnlyDictionary<string, string> files,
        WorkflowPackageStamp? stamp,
        OutputContractCatalog catalog)
    {
        var schemaContracts = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (schemaId, path) in manifest.Schemas ?? new Dictionary<string, string>())
        {
            if (stamp is null)
            {
                if (!catalog.TryResolveContract(System.Text.Json.Nodes.JsonNode.Parse(files[path]), out var matched))
                {
                    throw WorkflowPackageContentException.SchemaUnmatched(packageRef, schemaId, catalog.ResolvedRef);
                }

                schemaContracts[schemaId] = matched;
                continue;
            }

            if (!stamp.Contracts.TryGetValue(schemaId, out var stampedId))
            {
                throw WorkflowPackageContentException.StampIncomplete(packageRef, schemaId, stamp.CatalogRef);
            }

            if (!catalog.Entries.ContainsKey(stampedId))
            {
                throw WorkflowPackageContentException.StampedContractUnknown(
                    packageRef, schemaId, stampedId, stamp.CatalogRef, catalog.ResolvedRef);
            }

            schemaContracts[schemaId] = stampedId;
        }

        // v21 (#923): a referenced schema names its catalog contract directly —
        // resolved by id, not by matching an embedded body. Phase 1 (#923)
        // resolves against the running catalog, checking only that the named
        // contract still exists (as the stamped path does); per-package pinning
        // is phase 2. The manifest is the declaration, so the ref is read from
        // it (the stamp records the same id→contract, but is not re-read here).
        foreach (var (schemaId, contractId) in manifest.SchemaRefs ?? new Dictionary<string, string>())
        {
            if (!catalog.Entries.ContainsKey(contractId))
            {
                throw WorkflowPackageContentException.StampedContractUnknown(
                    packageRef, schemaId, contractId, stamp?.CatalogRef ?? catalog.ResolvedRef, catalog.ResolvedRef);
            }

            schemaContracts[schemaId] = contractId;
        }

        // v22 (#760): a custom schema resolves to the reserved `custom` contract —
        // a routing marker, NOT a catalog entry (custom has no catalog agent; the
        // agent is content-addressed and provisioned per run). So there is no
        // catalog existence check here, unlike the stamped/referenced paths.
        foreach (var (schemaId, _) in manifest.CustomSchemas ?? new Dictionary<string, string>())
        {
            schemaContracts[schemaId] = OutputContracts.Custom;
        }

        return schemaContracts;
    }

    /// <summary>
    /// Stage one: the data table's scalar files and collection indexes; stage two:
    /// each parseable index's item files. Unparseable indexes and missing blobs are
    /// left to the validator.
    /// </summary>
    private async Task GatherDataFilesAsync(
        string name,
        string version,
        IReadOnlyDictionary<string, string>? table,
        Dictionary<string, string> files,
        int specVersion,
        CancellationToken cancellationToken,
        string noun = "Snippet")
    {
        foreach (var (folderId, path) in table ?? new Dictionary<string, string>())
        {
            if (!path.EndsWith('/'))
            {
                await TryAddBlobAsync(files, name, version, path, cancellationToken);
                continue;
            }

            var indexPath = path + WorkflowDataResolver.IndexFileName;

            if (!await TryAddBlobAsync(files, name, version, indexPath, cancellationToken))
            {
                continue;
            }

            foreach (var file in ItemFilesOf(files[indexPath], folderId, specVersion, noun))
            {
                await TryAddBlobAsync(files, name, version, path + file, cancellationToken);
            }
        }
    }

    /// <summary>
    /// The item files a folder's index names, in its version's shape: the
    /// ≤25 object (<c>{ fields, items: [{ id, name, file, when? }] }</c>) or
    /// the 26 ordered list (<c>[{ id, file }]</c>, #1157 — design § 5.2). An
    /// index that is neither names nothing; the validator says why.
    /// </summary>
    internal static IReadOnlyList<string> ItemFilesOf(string indexJson, string folderId, int specVersion, string noun = "Snippet")
    {
        if (specVersion >= 26)
        {
            // v28 (#1283): the index read for the version — the 28 object's ids imply their files.
            return WorkflowTextHeaders.ReadIndex(indexJson, folderId, noun, specVersion, new List<string>())?.Items
                .Select(item => item.File)
                .Where(file => !string.IsNullOrWhiteSpace(file))
                .ToList()
                ?? new List<string>();
        }

        try
        {
            return (JsonSerializer.Deserialize<WorkflowDataIndexFile>(indexJson, JsonOptions)?.Items ?? new List<WorkflowDataIndexItem>())
                .Select(item => item.File)
                .Where(file => !string.IsNullOrWhiteSpace(file))
                .Select(file => file!)
                .ToList();
        }
        catch (JsonException)
        {
            return new List<string>();
        }
    }

    private async Task<bool> TryAddBlobAsync(
        Dictionary<string, string> files,
        string name,
        string version,
        string path,
        CancellationToken cancellationToken)
    {
        var content = await TryDownloadTextAsync(name, $"{name}/{version}/{path}", cancellationToken);

        if (content is null)
        {
            return false;
        }

        files[path] = content;
        return true;
    }

    /// <summary>A blob that may legitimately be absent: null on 404, everything else as DownloadTextAsync.</summary>
    private async Task<string?> TryDownloadTextAsync(string packageName, string blobPath, CancellationToken cancellationToken)
    {
        try
        {
            return await DownloadTextAsync(packageName, blobPath, cancellationToken);
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    private async Task<string> ResolveLatestVersionAsync(string name, CancellationToken cancellationToken)
    {
        if (_latestCache.TryGetValue(name, out var cached)
            && DateTimeOffset.UtcNow - cached.FetchedAt < LatestPointerCacheDuration)
        {
            return cached.Version;
        }

        var pointerJson = await DownloadTextAsync(name, $"{name}/latest.json", cancellationToken);
        var pointer = JsonSerializer.Deserialize<LatestPointer>(pointerJson, JsonOptions);

        if (pointer is null || !CalVerVersion.TryParse(pointer.Version, out _))
        {
            throw new InvalidOperationException($"Latest pointer for workflow package '{name}' is missing or holds an invalid version.");
        }

        _latestCache[name] = (pointer.Version, DateTimeOffset.UtcNow);
        return pointer.Version;
    }

    /// <summary>
    /// v12 #619: the placed entries only — a bare id carries no anchor and no
    /// entry here. Null (never empty) when nothing is placed.
    /// </summary>

    /// <summary>
    /// v12 #631 (§ 14): the when-gated entries, parsed once — null when no
    /// entry carries when, the control's bytes. A clause that fails to parse
    /// was refused at publish; here it resolves to no gate, the same
    /// always-fires reading the result Condition takes.
    /// </summary>
    private static IReadOnlyList<WorkflowResolvedMacroCondition>? MacroConditionsOf(
        IReadOnlyList<WorkflowDeliverableMacroSpec>? macros)
    {
        var conditions = (macros ?? Array.Empty<WorkflowDeliverableMacroSpec>())
            .Where(entry => entry.When != null)
            .Select(entry => WorkflowResultConditions.TryParseExpression(entry.When, out var condition, out _)
                ? new WorkflowResolvedMacroCondition(entry.Id, condition!)
                : null)
            .Where(entry => entry != null)
            .Select(entry => entry!)
            .ToList();
        return conditions.Count == 0 ? null : conditions;
    }

    private static IReadOnlyList<ConsultMacroPlacement>? PlacementsOf(IReadOnlyList<WorkflowDeliverableMacroSpec>? entries)
    {
        // An anchor, not the object form, is what makes a placement: a
        // when-only entry (§ 14) is an object and IsBare said "placed", so
        // the composer counted its id as placed, matched its null anchor
        // against nothing, and the held arm silently left the document
        // (#623's demo caught it live). Gated-and-appended stays the § 14
        // contract: when alone appends after the sections like the bare form.
        //
        // #863 (v20): a slot entry (Slot == true, no anchor) also carries a
        // placement — the slot filler needs to know which macros this
        // deliverable authorized for inline [[slot:<id>]] filling. It is not
        // "placed" in the composer's sense (Compose skips it); it rides here
        // only to reach the assembly-time filler.
        var placed = entries?
            .Where(entry => entry.Before != null || entry.After != null || entry.Slot == true)
            .Select(entry => new ConsultMacroPlacement(entry.Id, entry.Before, entry.After, entry.ForItem, entry.Slot == true ? true : null))
            .ToList();
        return placed is { Count: > 0 } ? placed : null;
    }

    private async Task<string> DownloadTextAsync(string packageName, string blobPath, CancellationToken cancellationToken)
    {
        // Ownership split: repo-owned names resolve from the public container,
        // acct-* forks from the private pair (#92, #602) — a fork lives in
        // exactly one of the pair, so the first hit is the only hit.
        var candidates = _containers.GetContainersFor(packageName);
        RequestFailedException? lastMiss = null;

        foreach (var container in candidates)
        {
            try
            {
                var response = await container.GetBlobClient(blobPath).DownloadContentAsync(cancellationToken);
                return response.Value.Content.ToString();
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                lastMiss = ex;
            }
        }

        throw new InvalidOperationException(
            $"Workflow package blob '{blobPath}' was not found in {string.Join(", ", candidates.Select(c => $"container '{c.Name}'"))}.", lastMiss);
    }

    private sealed record LatestPointer(string Version);
}
