using System.Reflection;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;

namespace Consultologist.Api.Workflow;

/// <summary>
/// Runs the #384 report: every account's effective pin (the resolver's own
/// answer, fallbacks included), each distinct ref resolved once through the
/// store exactly as a consult would. Reads only; nothing is changed by
/// running it.
///
/// #1571 (D4): as a job start does, the 31 store is asked first. A loaded plan
/// is Healthy; a refusal is Stranded with the operator's detail (else the
/// sentence). A version with no 31 stamp, or a registry the 31 store could
/// not read, is the 5 to 30 store's, as before, except a 31 manifest there:
/// Unreadable with the 31 store's operator detail (the failure's type and
/// status, never its message) when it could not read the registry, else
/// Stranded as not published.
/// </summary>
public sealed class PinHealthReporter
{
    private readonly IAccountStore _accounts;
    private readonly IWorkflowPackagePinResolver _pins;
    private readonly IWorkflowPackageStore _store;
    private readonly OutputContractCatalog _catalog;
    private readonly V31.ICompiledPackageStore _compiled;
    private readonly IWorkflowPackageVersions _versions;
    private readonly SpecVersionAdmission _admission;

    public PinHealthReporter(
        IAccountStore accounts,
        IWorkflowPackagePinResolver pins,
        IWorkflowPackageStore store,
        OutputContractCatalog catalog,
        V31.ICompiledPackageStore compiled,
        IWorkflowPackageVersions versions,
        SpecVersionAdmission admission)
    {
        _accounts = accounts;
        _pins = pins;
        _store = store;
        _catalog = catalog;
        _compiled = compiled;
        _versions = versions;
        _admission = admission;
    }

    public async Task<PinHealthResponse> RunAsync(CancellationToken cancellationToken)
    {
        var pins = new List<(string AppUserId, string Ref)>();
        var outcomes = new Dictionary<string, (string Status, string? Reason)>(StringComparer.Ordinal);
        var refs = new Dictionary<string, PackageFormat.WorkflowPackageRef>(StringComparer.Ordinal);

        foreach (var account in await _accounts.ListAsync(cancellationToken))
        {
            try
            {
                var pin = await _pins.ResolvePinAsync(account.AppUserId, cancellationToken);
                pins.Add((account.AppUserId, pin.ToString()));
                refs.TryAdd(pin.ToString(), pin);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                pins.Add((account.AppUserId, PinHealth.UnresolvedRef));
                outcomes[PinHealth.UnresolvedRef] = PinHealth.Classify(ex);
            }
        }

        foreach (var (value, packageRef) in refs)
        {
            V31.CompiledLoad? load = null;
            try
            {
                // Inside the pin's try: a fault of the 31 load is this pin's outcome, as any other is.
                load = await _compiled.TryLoadAsync(packageRef, cancellationToken);
                if (load is { Unreadable: false })
                {
                    outcomes[value] = load.Plan != null
                        ? (PinHealthStatuses.Healthy, null)
                        : (PinHealthStatuses.Stranded, load.OperatorDetail ?? load.Refusal);
                    continue;
                }

                await _store.ResolveAsync(packageRef, cancellationToken);
                outcomes[value] = (PinHealthStatuses.Healthy, null);
            }
            catch (PackageFormat.WorkflowPackageSpecVersionException ex) when (ex.SpecVersion == PackageFormat.V31.PublishedStamp.SpecVersion)
            {
                // As WorkflowPackages/Current answers it: S09-001 where 31 is not admitted; else the 31 store's unreadable
                // registry, or no stamp.
                if (!_admission.Runs31)
                {
                    outcomes[value] = (PinHealthStatuses.Stranded, _admission.NotSupported(ex.SpecVersion));
                }
                else if (load is { Unreadable: true })
                {
                    outcomes[value] = (PinHealthStatuses.Unreadable, load.OperatorDetail);
                }
                else
                {
                    // A latest pin is worded at the version its pointer names, as the reader's refusal was for it; an exact pin reads nothing.
                    try
                    {
                        var version = packageRef.IsLatest
                            ? await _versions.ResolveVersionAsync(packageRef, cancellationToken)
                            : packageRef.Version;
                        outcomes[value] = (PinHealthStatuses.Stranded, V31.CompiledPackageStore.NotPublished(packageRef.Name, version));
                    }
                    catch (Exception resolveFault) when (resolveFault is not OperationCanceledException)
                    {
                        outcomes[value] = PinHealth.Classify(resolveFault);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                outcomes[value] = PinHealth.Classify(ex);
            }
        }

        return PinHealth.Assemble(
            _catalog.ResolvedRef,
            EngineAttestation.CommitOf(typeof(PinHealthReporter).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion),
            pins,
            outcomes,
            DateTimeOffset.UtcNow);
    }
}
