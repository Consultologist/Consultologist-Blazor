using System.Collections.Concurrent;
using System.Text.Json;
using Azure;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Workflow;

/// <summary>
/// Walks a package's derivedFrom chain to the root (#89). Reads manifests only —
/// never full package resolution — so lineage displays even for chain members the
/// engine wouldn't execute, and each hop is one small blob read. Published
/// versions are immutable, so resolved derivedFrom values cache forever.
/// </summary>
public sealed class WorkflowPackageLineageResolver
{
    private readonly WorkflowPackageBlobContainerFactory _containers;
    private readonly ConcurrentDictionary<string, string?> _derivedFromCache = new(StringComparer.Ordinal);

    public WorkflowPackageLineageResolver(WorkflowPackageBlobContainerFactory containers)
    {
        _containers = containers;
    }

    /// <summary>
    /// The ordered chain, start → root, as concrete refs. The start ref must be
    /// concrete (job records and the content endpoint always are).
    /// </summary>
    public Task<IReadOnlyList<string>> GetLineageAsync(WorkflowPackageRef start, CancellationToken cancellationToken)
        => WalkAsync(start, reference => ReadDerivedFromAsync(reference, cancellationToken));

    /// <summary>The pure chain walk over a derivedFrom reader — the unit-tested core.</summary>
    internal static async Task<IReadOnlyList<string>> WalkAsync(
        WorkflowPackageRef start,
        Func<WorkflowPackageRef, Task<string?>> readDerivedFrom)
    {
        if (start.IsLatest)
        {
            throw new ArgumentException($"Lineage requires a concrete ref; '{start}' is a latest pointer.", nameof(start));
        }

        var chain = new List<string>();
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var current = start;

        while (true)
        {
            var currentRef = current.ToString();

            if (!visited.Add(currentRef))
            {
                throw new InvalidOperationException($"Workflow package lineage of '{start}' contains a cycle at '{currentRef}'.");
            }

            // No depth cap (#463): every republish derives from its predecessor,
            // so a chain grows by one per version and a cap of ten fired on the
            // operator's own package. The visited set is what terminates the
            // walk; a chain is as long as a package's history, and that is the
            // point of showing it.
            chain.Add(currentRef);

            var derivedFrom = await readDerivedFrom(current);

            if (derivedFrom is null)
            {
                return chain;
            }

            if (!WorkflowPackageRef.TryParse(derivedFrom, out var parent) || parent!.IsLatest)
            {
                throw new InvalidOperationException(
                    $"Workflow package '{currentRef}' declares an invalid derivedFrom '{derivedFrom}' (a concrete ref is required).");
            }

            current = parent;
        }
    }

    private async Task<string?> ReadDerivedFromAsync(WorkflowPackageRef reference, CancellationToken cancellationToken)
    {
        var cacheKey = reference.ToString();

        if (_derivedFromCache.TryGetValue(cacheKey, out var cached))
        {
            return cached;
        }

        // #602: forks resolve from the private pair — try in order, first hit
        // is the only hit.
        string? manifestJson = null;
        RequestFailedException? lastMiss = null;
        foreach (var container in _containers.GetContainersFor(reference.Name))
        {
            try
            {
                var blob = container.GetBlobClient($"{reference.Name}/{reference.Version}/manifest.json");
                var response = await blob.DownloadContentAsync(cancellationToken);
                manifestJson = response.Value.Content.ToString();
                break;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                lastMiss = ex;
            }
        }

        if (manifestJson == null)
        {
            throw new InvalidOperationException($"Workflow package '{cacheKey}' was not found in the registry.", lastMiss);
        }

        var derivedFrom = DerivedFromOf(manifestJson, cacheKey);
        _derivedFromCache.TryAdd(cacheKey, derivedFrom);
        return derivedFrom;
    }

    /// <summary>
    /// The <c>derivedFrom</c> of a stored <c>manifest.json</c>, read alone (#1571), so a manifest at any spec version, 31
    /// included, gives it: the member matched by name without regard to case, the last one when it is written twice, as
    /// the typed 5 to 30 manifest read it.
    ///
    /// Permissive on purpose, unlike the load and publish paths (#416). Lineage
    /// walks backwards through history, and history contains manifests this
    /// engine would refuse to run — general@v2026.07.4 still carries the retired
    /// sectionSteps vocabulary. Refusing an ancestor would break the chain
    /// display for every descendant, over a package nobody is trying to execute.
    ///
    /// Tighten where a manifest is about to be used; stay permissive where one
    /// is only being traversed.
    /// </summary>
    /// <exception cref="JsonException">The text is not JSON, not an object, or its <c>derivedFrom</c> is not a string or null.</exception>
    /// <exception cref="InvalidOperationException">The text is the JSON <c>null</c>.</exception>
    internal static string? DerivedFromOf(string manifestJson, string packageRef)
    {
        using var document = JsonDocument.Parse(manifestJson);
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Null)
            throw new InvalidOperationException($"Workflow package manifest for '{packageRef}' is empty or malformed.");
        if (root.ValueKind != JsonValueKind.Object)
            throw new JsonException($"Workflow package manifest for '{packageRef}' is not a JSON object.");

        string? derivedFrom = null;
        foreach (var member in root.EnumerateObject())
        {
            if (!string.Equals(member.Name, "derivedFrom", StringComparison.OrdinalIgnoreCase))
                continue;

            derivedFrom = member.Value.ValueKind switch
            {
                JsonValueKind.String => member.Value.GetString(),
                JsonValueKind.Null => null,
                _ => throw new JsonException($"Workflow package manifest for '{packageRef}' has a derivedFrom that is not a string."),
            };
        }

        return derivedFrom;
    }
}

public sealed record WorkflowPackageLineageResponse(IReadOnlyList<string> Chain);
