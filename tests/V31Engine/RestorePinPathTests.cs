using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Jobs;
using Consultologist.Api.Models;
using Consultologist.Api.Tests.ByteEquivalence;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using PublishedTypeRegistry = Consultologist.Api.V31.PublishedTypeRegistry;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1570 (ruling 5, "Moving forward again"): the whole path of a pin the bulk publish moved, through the engine's own
/// operations over one account settings store (<see cref="FakeSettingsStore"/>, an ETag per write) and one registry
/// (<see cref="FakeRegistry"/>: the 31 versions' blobs through the real <see cref="V31RegistryWriter"/>, the latest pointers,
/// and the 31 store the job start reads): the bulk publish (<see cref="MigratePackage"/>), the restore
/// (<see cref="RestorePin"/>), a job start (<see cref="V31JobStartTests.Start"/>, the real starter) and the bulk publish
/// again. The 5–30 reads of the account's 30 version (its source and its load) are substitutes that answer the vendored
/// <c>example-two-documents</c> at <see cref="At30"/>. Content is fictional (Dr A. Sample).
/// </summary>
public class RestorePinPathTests
{
    // the job start rig's account
    private const string OwnerId = "user-1";
    private const string Name = "acct-0123456789ab-letters";
    private const string At30 = "v2026.11.3";
    private const string At31 = "v2026.12.1";
    private const string PinKey = WorkflowPackagePinResolver.PackagePinSettingKey;

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 30, 0, TimeSpan.Zero);

    private static readonly Lazy<PublishedTypeRegistry> Types = new(() => new PublishedTypeRegistry(AppContext.BaseDirectory, OutputContractCatalog.ResolveDirectory()));

    [Fact]
    public async Task MigrateRestoreRunA30JobAndMoveForward()
    {
        var ct = CancellationToken.None;
        var settings = new FakeSettingsStore();
        var registry = new FakeRegistry();
        registry.Latest[Name] = At30;
        await settings.SaveAsync(OwnerId, PinKey, $"{Name}@{At30}", "text/plain", ct);

        var accounts = Substitute.For<IAccountStore>();
        accounts.ListAsync(Arg.Any<CancellationToken>()).Returns([new AccountSummary(OwnerId, AccountStatuses.Active)]);
        accounts.TryGetStatusAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(AccountStatuses.Active);
        accounts.GetAccountKindAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(SignInKinds.Organisation);
        var ownership = Substitute.For<IWorkflowPackageOwnership>();
        ownership.CanAccessAsync(Name, OwnerId, Arg.Any<CancellationToken>()).Returns(true);
        ownership.OwnsAsync(OwnerId, Name, Arg.Any<CancellationToken>()).Returns(true);
        var pins = new WorkflowPackagePinResolver(settings, ownership, NullLogger<WorkflowPackagePinResolver>.Instance);

        // the 5–30 reads: the 30 version's source and load; a 31 version is read as its manifest alone, as the store reads one
        var (manifestJson, files) = ByteEquivalenceFixtures.ReadPackage("example-two-documents");
        var sources = Substitute.For<IWorkflowPackageSources>();
        sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            var asked = (WorkflowPackageRef)call[0];
            var version = asked.IsLatest ? registry.Latest[asked.Name] : asked.Version;
            return version == At30
                ? new WorkflowPackageSource($"{Name}@{At30}", 30, manifestJson, files, TestFormats.Catalog)
                : new WorkflowPackageSource($"{Name}@{version}", 31, "{\"specVersion\": 31}", new Dictionary<string, string>(), null);
        });
        var package30 = ByteEquivalenceFixtures.Load("example-two-documents");
        var packages30 = Substitute.For<IWorkflowPackageStore>();
        packages30.ResolveAsync(new WorkflowPackageRef(Name, At30), Arg.Any<CancellationToken>()).Returns(package30);

        // the registry's latest pointer, as the 5–30 writer keeps it, in the same registry
        var pointer = Substitute.For<IWorkflowPackageRegistryWriter>();
        pointer.ReadLatestVersionAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => registry.Latest.GetValueOrDefault((string)call[1]));
        pointer.When(w => w.SetLatestPointerAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>()))
            .Do(call => registry.Latest[(string)call[1]] = (string)call[2]);

        var limits = new EngineLimitSettings(new ConfigurationBuilder().Build());
        var publisher = new V31PackagePublisher(
            new V31RegistryWriter(registry), pointer, settings, ownership, Types.Value, V31Job.Toolchain.Value, limits,
            Substitute.For<IOperatorAlerts>(), new FixedTimeProvider(Now), NullLogger<V31PackagePublisher>.Instance);
        var migrate = new MigratePackage(
            accounts, settings, pins, sources, registry, publisher, Types.Value, V31Job.Toolchain.Value, TestFormats.Catalog,
            OutputContractCatalog.Load(), limits, NullLogger<MigratePackage>.Instance);
        var restore = new RestorePin(accounts, settings, ownership, sources, packages30, publisher, NullLogger<RestorePin>.Instance);
        var publish = new MigratePackageRequest(OwnerId, Name, null, new Dictionary<string, string?>(), Publish: true);

        async Task<string?> PinAsync() => (await settings.GetAsync(OwnerId, PinKey, ct))?.Value;
        List<string> Stamps() => [.. registry.Blobs.Keys.Where(p => p.EndsWith("/" + PublishedStamp.FileName, StringComparison.Ordinal)).Order(StringComparer.Ordinal)];

        // 1. the bulk publish of the account's package at 30: a 31 version is written, latest and the pin move to it
        var (listed, _) = await migrate.ListAsync(ct);
        Assert.Equal(new AccountPackageBelow31(OwnerId, Name, At30, 30, $"{Name}@{At30}", At30), Assert.Single(listed));
        var first = await migrate.RunAsync(publish, ct);
        Assert.Equal(MigratePackage.Published, (string?)first["outcome"]);
        Assert.Equal(At31, (string?)first["newVersion"]);
        Assert.Equal([$"{Name}/{At31}/{PublishedStamp.FileName}"], Stamps());
        Assert.Equal(At31, registry.Latest[Name]);
        Assert.Equal($"{Name}@{At31}", await PinAsync());

        // 2. the restore, with write: the pin is the exact 30 version; latest is still the 31 version
        var changes = registry.Changes.Count;
        var restored = await restore.RunAsync(new RestorePinRequest(OwnerId, Name, At31, At30, Write: true), ct);
        Assert.Equal(RestorePin.Restored, (string?)restored["outcome"]);
        Assert.Equal($"{Name}@{At30}", await PinAsync());
        Assert.Equal(At31, registry.Latest[Name]);
        Assert.Equal(changes, registry.Changes.Count);

        // 3. a job started for the account, with no package named: its pin resolves the 30 version, which has no 31 stamp in
        // the registry, so it takes the 5–30 path and schedules ConsultGenerationOrchestrator
        var start = new V31JobStartTests.Start(preview: "31", pins: pins, accountSettings: settings, registry: registry);
        start.PackageStore.ResolveAsync(new WorkflowPackageRef(Name, At30), Arg.Any<CancellationToken>()).Returns(package30);
        registry.ClearReads();
        var started = await start.RunAsync(new ConsultGenerationRequest(null, null, Inputs: new Dictionary<string, ConsultInputValue>(StringComparer.Ordinal)
        {
            ["consult_draft"] = ConsultInputValue.OfText("Dr A. Sample saw the patient in clinic today. (Fictional.)"),
        }));
        Assert.Null(started.Error);
        Assert.Equal(nameof(ConsultGenerationOrchestrator), Assert.Single(start.Scheduled).Name);
        await start.PackageStore.Received(1).ResolveAsync(new WorkflowPackageRef(Name, At30), Arg.Any<CancellationToken>());
        Assert.Equal([FakeRegistry.PathOf(new WorkflowPackageRef(Name, At30), PublishedStamp.FileName)], registry.Reads);
        Assert.Equal(1, start.Store.Calls);

        // 4. the bulk publish again: the package is listed at 30 again, and published with the same 31 version; the pin moves
        // to it (#1575, D7: with the conditional write, the pin being exactly the restored version), and no second version
        // is written
        (listed, _) = await migrate.ListAsync(ct);
        Assert.Equal(new AccountPackageBelow31(OwnerId, Name, At30, 30, $"{Name}@{At30}", At31), Assert.Single(listed));
        changes = registry.Changes.Count;
        var again = await migrate.RunAsync(publish, ct);
        Assert.Equal(MigratePackage.Published, (string?)again["outcome"]);
        Assert.Equal(At31, (string?)again["newVersion"]);
        Assert.Equal($"{Name}@{At31}", await PinAsync());
        Assert.Equal(At31, registry.Latest[Name]);
        Assert.Equal(changes, registry.Changes.Count);
        Assert.Equal([$"{Name}/{At31}/{PublishedStamp.FileName}"], Stamps());
    }
}
