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
/// sentence); a registry it could not read is Unreadable with the operator's
/// detail (the failure's type and status, never its message). A version with
/// no 31 stamp is the 5 to 30 store's, as before, except a 31 manifest there:
/// a 31 version with no stamp, Stranded as not published.
/// </summary>
public sealed class PinHealthReporter
{
    private readonly IAccountStore _accounts;
    private readonly IWorkflowPackagePinResolver _pins;
    private readonly IWorkflowPackageStore _store;
    private readonly OutputContractCatalog _catalog;
    private readonly V31.ICompiledPackageStore _compiled;
    private readonly SpecVersionAdmission _admission;

    public PinHealthReporter(
        IAccountStore accounts,
        IWorkflowPackagePinResolver pins,
        IWorkflowPackageStore store,
        OutputContractCatalog catalog,
        V31.ICompiledPackageStore compiled,
        SpecVersionAdmission admission)
    {
        _accounts = accounts;
        _pins = pins;
        _store = store;
        _catalog = catalog;
        _compiled = compiled;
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
            if (await _compiled.TryLoadAsync(packageRef, cancellationToken) is { } load)
            {
                outcomes[value] = load switch
                {
                    { Plan: not null } => (PinHealthStatuses.Healthy, null),
                    { Unreadable: true } => (PinHealthStatuses.Unreadable, load.OperatorDetail),
                    _ => (PinHealthStatuses.Stranded, load.OperatorDetail ?? load.Refusal),
                };
                continue;
            }

            try
            {
                await _store.ResolveAsync(packageRef, cancellationToken);
                outcomes[value] = (PinHealthStatuses.Healthy, null);
            }
            catch (PackageFormat.WorkflowPackageSpecVersionException ex) when (ex.SpecVersion == PackageFormat.V31.PublishedStamp.SpecVersion)
            {
                // As WorkflowPackages/Current answers it: S09-001 where 31 is not admitted, else no stamp.
                outcomes[value] = (PinHealthStatuses.Stranded, _admission.Runs31
                    ? V31.CompiledPackageStore.NotPublished(packageRef.Name, packageRef.Version)
                    : _admission.NotSupported(ex.SpecVersion));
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
