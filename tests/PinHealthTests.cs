using Azure;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Tests.V31Engine;
using Consultologist.Api.Tests.V31Run;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Consultologist.Api.Tests;

/// <summary>#384: every pin against the loaded catalog, grouped by what it resolved to.</summary>
public class PinHealthTests
{
    private const string Catalog = "output-contracts@v2026.07.2";
    private static readonly DateTimeOffset Now = new(2026, 8, 25, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Assemble_GroupsAccountsByRef_AndNamesThemOnlyWhereARemedyIsNeeded()
    {
        var pins = new List<(string, string)>
        {
            ("user-b", "general@v2026.08.1"),
            ("user-a", "general@v2026.08.1"),
            ("user-c", "acct-1234567890ab@v2026.08.3"),
            ("user-d", "acct-1234567890ab/x@v2026.08.1")
        };
        var outcomes = new Dictionary<string, (string, string?)>(StringComparer.Ordinal)
        {
            ["general@v2026.08.1"] = (PinHealthStatuses.Healthy, null),
            ["acct-1234567890ab@v2026.08.3"] = (PinHealthStatuses.Stranded, "the catalog moved"),
            ["acct-1234567890ab/x@v2026.08.1"] = (PinHealthStatuses.Unreadable, "RequestFailedException")
        };

        var report = PinHealth.Assemble(Catalog, "abc", pins, outcomes, Now);

        Assert.Equal(Catalog, report.Catalog);
        Assert.Equal("abc", report.Engine);
        Assert.Equal(4, report.Accounts);
        Assert.Equal(
            new[] { "acct-1234567890ab/x@v2026.08.1", "acct-1234567890ab@v2026.08.3", "general@v2026.08.1" },
            report.Pins.Select(pin => pin.Ref));

        var healthy = report.Pins.Single(pin => pin.Ref == "general@v2026.08.1");
        Assert.Equal(PinHealthStatuses.Healthy, healthy.Status);
        Assert.Equal(2, healthy.Accounts);
        Assert.Null(healthy.Reason);
        Assert.Null(healthy.AppUserIds);

        var stranded = report.Pins.Single(pin => pin.Ref == "acct-1234567890ab@v2026.08.3");
        Assert.Equal("the catalog moved", stranded.Reason);
        Assert.Equal(new[] { "user-c" }, stranded.AppUserIds);

        var unreadable = report.Pins.Single(pin => pin.Status == PinHealthStatuses.Unreadable);
        Assert.Equal(new[] { "user-d" }, unreadable.AppUserIds);
    }

    [Fact]
    public void Assemble_ARefWithNoOutcome_IsUnreadableNotHealthy()
    {
        var report = PinHealth.Assemble(Catalog, null, new List<(string, string)> { ("u", "general@latest") },
            new Dictionary<string, (string, string?)>(), Now);

        Assert.Equal(PinHealthStatuses.Unreadable, report.Pins.Single().Status);
        Assert.Equal(new[] { "u" }, report.Pins.Single().AppUserIds);
    }

    [Fact]
    public void Classify_AContentRefusal_IsStrandedWithTheStoresOwnSentence()
    {
        var exception = WorkflowPackageContentException.SchemaUnmatched("acct-1234567890ab@v2026.08.3", "concept-list", Catalog);
        var (status, reason) = PinHealth.Classify(exception);

        Assert.Equal(PinHealthStatuses.Stranded, status);
        Assert.Equal(exception.Message, reason);
        Assert.Contains("the catalog moved", reason);

        var spec = new WorkflowPackageSpecVersionException("general@v2026.01.1", 2, new[] { 5, 6 });
        Assert.Equal((PinHealthStatuses.Stranded, spec.Message), PinHealth.Classify(spec));
    }

    [Fact]
    public void Classify_AnythingElse_IsUnreadableNamedByTypeOnly()
    {
        var exception = new RequestFailedException(403, "https://consultjobrecscaeast.blob.core.windows.net/secret-path");
        var (status, reason) = PinHealth.Classify(exception);

        Assert.Equal(PinHealthStatuses.Unreadable, status);
        Assert.Equal("RequestFailedException", reason);
        Assert.DoesNotContain("blob.core", reason);
    }

    [Fact]
    public async Task Reporter_ResolvesEachDistinctRefOnce_ThroughTheStore()
    {
        var accounts = Substitute.For<IAccountStore>();
        accounts.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<AccountSummary>
        {
            new("user-a", AccountStatuses.Active),
            new("user-b", AccountStatuses.Active),
            new("user-c", AccountStatuses.Pending)
        });
        var settings = new FakeSettingsStore();
        await settings.SaveAsync("user-a", WorkflowPackagePinResolver.PackagePinSettingKey, "acct-1234567890ab@v2026.08.3", "text/plain", CancellationToken.None);
        await settings.SaveAsync("user-b", WorkflowPackagePinResolver.PackagePinSettingKey, "acct-1234567890ab@v2026.08.3", "text/plain", CancellationToken.None);
        var ownership = new FakeOwnership();
        ownership.Records.Add(("user-a", "acct-1234567890ab"));
        ownership.Records.Add(("user-b", "acct-1234567890ab"));
        var resolver = new WorkflowPackagePinResolver(settings, ownership, NullLogger<WorkflowPackagePinResolver>.Instance);

        var store = Substitute.For<IWorkflowPackageStore>();
        store.ResolveAsync(Arg.Is<WorkflowPackageRef>(r => r.ToString() == "acct-1234567890ab@v2026.08.3"), Arg.Any<CancellationToken>())
            .Returns<WorkflowPackage>(_ => throw WorkflowPackageContentException.StampedContractUnknown(
                "acct-1234567890ab@v2026.08.3", "concept-list", "concept-list-v2", "output-contracts@v2026.07.1", Catalog));
        var catalog = OutputContractCatalog.Load(Path.Combine(RepoRoot(), "external", "consultologist-agents", "agents"));

        // Neither version has a 31 stamp: the 31 store passes both to the 5 to 30 store.
        var registry = new FakeRegistry();
        registry.Latest["general"] = "v2026.08.1";

        var report = await new PinHealthReporter(accounts, resolver, store, catalog, V31Job.StoreOver(registry), Substitute.For<IWorkflowPackageVersions>(), SpecVersionAdmissionTests.With(null))
            .RunAsync(CancellationToken.None);

        Assert.Equal(3, report.Accounts);
        Assert.Equal(catalog.ResolvedRef, report.Catalog);
        var stranded = report.Pins.Single(pin => pin.Ref == "acct-1234567890ab@v2026.08.3");
        Assert.Equal(PinHealthStatuses.Stranded, stranded.Status);
        Assert.Contains("which " + Catalog + " no longer carries", stranded.Reason);
        Assert.Equal(new[] { "user-a", "user-b" }, stranded.AppUserIds);
        // user-c stored no pin: it lands on the resolver's default, which the store accepted.
        var healthy = report.Pins.Single(pin => pin.Ref != "acct-1234567890ab@v2026.08.3");
        Assert.Equal("general@latest", healthy.Ref);
        Assert.Equal(PinHealthStatuses.Healthy, healthy.Status);
        Assert.Null(healthy.AppUserIds);
        await store.Received(1).ResolveAsync(Arg.Is<WorkflowPackageRef>(r => r.ToString() == "acct-1234567890ab@v2026.08.3"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task APinWhose31LoadFaults_IsClassified_AndTheReportGoesOn()
    {
        var faulting = new WorkflowPackageRef("acct-1234567890ab", "v2026.12.1");
        var healthy = new WorkflowPackageRef("general", "v2026.11.3");
        var accounts = Substitute.For<IAccountStore>();
        accounts.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<AccountSummary>
        {
            new("user-a", AccountStatuses.Active),
            new("user-b", AccountStatuses.Active),
        });
        var pins = Substitute.For<IWorkflowPackagePinResolver>();
        pins.ResolvePinAsync("user-a", Arg.Any<CancellationToken>()).Returns(faulting);
        pins.ResolvePinAsync("user-b", Arg.Any<CancellationToken>()).Returns(healthy);
        var compiled = Substitute.For<ICompiledPackageStore>();
        compiled.TryLoadAsync(faulting, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<CompiledLoad?>(new InvalidOperationException("Sample Oncology Clinic's registry answered oddly.")));
        var store = Substitute.For<IWorkflowPackageStore>();
        store.ResolveAsync(healthy, Arg.Any<CancellationToken>()).Returns(new WorkflowPackage(V7Fixtures.MultiDeliverable()));
        var catalog = OutputContractCatalog.Load(Path.Combine(RepoRoot(), "external", "consultologist-agents", "agents"));
        var reporter = new PinHealthReporter(accounts, pins, store, catalog, compiled, Substitute.For<IWorkflowPackageVersions>(), SpecVersionAdmissionTests.With(null));

        var report = await reporter.RunAsync(CancellationToken.None);

        var faulted = report.Pins.Single(pin => pin.Ref == faulting.ToString());
        Assert.Equal(PinHealthStatuses.Unreadable, faulted.Status);
        Assert.Equal(nameof(InvalidOperationException), faulted.Reason);
        Assert.Equal(PinHealthStatuses.Healthy, report.Pins.Single(pin => pin.Ref == healthy.ToString()).Status);
        await store.DidNotReceive().ResolveAsync(faulting, Arg.Any<CancellationToken>());

        // A cancellation is still not a pin's outcome: it ends the run.
        compiled.TryLoadAsync(faulting, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<CompiledLoad?>(new OperationCanceledException()));
        await Assert.ThrowsAsync<OperationCanceledException>(() => reporter.RunAsync(CancellationToken.None));
    }

    [Fact]
    public async Task A31Pin_ThatLoads_IsHealthy()
    {
        var rig = new Rig31();
        var (packageRef, _) = rig.Registry.Put(RunFixture.Golden("nested-note"));

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Healthy, pin.Status);
        Assert.Null(pin.Reason);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task A31Pin_TheEngineRefuses_IsStranded_WithTheOperatorsDetail()
    {
        var rig = new Rig31();
        var packageRef = rig.Registry.PutChanged(RunFixture.Golden("nested-note"), resolve: r => r["requires"]!["kinds"]!.AsArray().Add("teleport"));
        var load = await V31Job.StoreOver(rig.Registry).TryLoadAsync(packageRef, CancellationToken.None);
        Assert.Equal("S07-004", load!.RefusalId);

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Stranded, pin.Status);
        Assert.Equal(load.OperatorDetail ?? load.Refusal, pin.Reason);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task A31PinWithNoStamp_IsStranded_AsNotPublished()
    {
        // A publish that died before its stamp: the 5 to 30 reader meets the 31 manifest; the version isn't published, and
        // the report never says the engine runs 5 to 30.
        var rig = new Rig31();
        var packageRef = new WorkflowPackageRef("example-nested-note", "v2026.12.1");
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(packageRef));

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Stranded, pin.Status);
        Assert.Equal("Workflow example-nested-note@v2026.12.1 isn't published.", pin.Reason);
        await rig.Versions.DidNotReceiveWithAnyArgs().ResolveVersionAsync(default!, default);
    }

    [Fact]
    public async Task A31PinAtLatest_WithNoStamp_NamesTheVersionItResolvedTo()
    {
        var rig = new Rig31();
        var latest = new WorkflowPackageRef("example-nested-note", "latest");
        var resolved = new WorkflowPackageRef("example-nested-note", "v2026.12.1");
        rig.Registry.Latest["example-nested-note"] = "v2026.12.1";
        rig.Versions.ResolveVersionAsync(latest, Arg.Any<CancellationToken>()).Returns("v2026.12.1");
        rig.Store.ResolveAsync(latest, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(resolved));

        var pin = await rig.RunAsync(latest);

        Assert.Equal(PinHealthStatuses.Stranded, pin.Status);
        Assert.Equal("Workflow example-nested-note@v2026.12.1 isn't published.", pin.Reason);
    }

    [Fact]
    public async Task A31PinAtLatest_WhoseVersionCannotBeResolvedAgain_IsClassifiedAsThatFault()
    {
        var rig = new Rig31();
        var latest = new WorkflowPackageRef("example-nested-note", "latest");
        var other = new WorkflowPackageRef("other-note", "latest");
        var fault = new InvalidOperationException("The pointer vanished.");
        rig.Registry.Latest["example-nested-note"] = "v2026.12.1";
        rig.Registry.Latest["other-note"] = "v2026.12.2";
        rig.Versions.ResolveVersionAsync(latest, Arg.Any<CancellationToken>()).Returns(Task.FromException<string>(fault));
        rig.Versions.ResolveVersionAsync(other, Arg.Any<CancellationToken>()).Returns("v2026.12.2");
        rig.Store.ResolveAsync(latest, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(latest));
        rig.Store.ResolveAsync(other, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(other));

        var report = await rig.RunAllAsync(latest, other);

        var faulted = report.Pins.Single(pin => pin.Ref == latest.ToString());
        Assert.Equal(PinHealth.Classify(fault), (faulted.Status, faulted.Reason));
        var second = report.Pins.Single(pin => pin.Ref == other.ToString());
        Assert.Equal((PinHealthStatuses.Stranded, "Workflow other-note@v2026.12.2 isn't published."), (second.Status, second.Reason));
    }

    [Fact]
    public async Task A31PinAtLatest_WhoseResolveIsCancelled_EndsTheRun()
    {
        var rig = new Rig31();
        var latest = new WorkflowPackageRef("example-nested-note", "latest");
        rig.Registry.Latest["example-nested-note"] = "v2026.12.1";
        rig.Versions.ResolveVersionAsync(latest, Arg.Any<CancellationToken>()).Returns(Task.FromException<string>(new OperationCanceledException()));
        rig.Store.ResolveAsync(latest, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(latest));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => rig.RunAllAsync(latest));
    }

    [Fact]
    public async Task A32PinWithNoStamp_IsStranded_ListingTheVersionsTheEngineRuns()
    {
        // #1571: the 5 to 30 store's reader refuses 32 with the versions the engine admits and runs, 5 to 31
        var rig = new Rig31();
        var packageRef = new WorkflowPackageRef("example-nested-note", "v2026.12.5");
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).ThrowsAsync(Assert.Throws<WorkflowPackageSpecVersionException>(() =>
            WorkflowPackageManifestJson.Read("""{"specVersion":32}""", packageRef.ToString(), WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageStore.SupportedSpecVersions)));

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Stranded, pin.Status);
        Assert.StartsWith("Workflow package example-nested-note@v2026.12.5 is specVersion 32; this engine runs specVersion 5 or 6 or ", pin.Reason, StringComparison.Ordinal);
        Assert.EndsWith(" or 29 or 30 or 31. Pre-v5 packages are archived and not executable.", pin.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A31Pin_WhenTheRegistryCouldNotBeRead_IsUnreadable()
    {
        // The 31 store could not read the stamp, so the 5 to 30 store answers, as at a job start; it meets the 31 manifest,
        // and the answer is the 31 store's: Unreadable with the operator's detail, never "isn't published".
        var rig = new Rig31();
        var (packageRef, _) = rig.Registry.Put(RunFixture.Golden("nested-note"));
        rig.Registry.ReadFailure = new RequestFailedException(503, "The server is busy.");
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).ThrowsAsync(ReaderRefuses31(packageRef));
        var load = await V31Job.StoreOver(rig.Registry).TryLoadAsync(packageRef, CancellationToken.None);
        Assert.True(load!.Unreadable);

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Unreadable, pin.Status);
        Assert.Equal(load.OperatorDetail, pin.Reason);
        Assert.DoesNotContain("busy", pin.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A30Pin_WhenTheRegistryCouldNotBeRead_IsUnreadable_AsBefore()
    {
        var rig = new Rig31();
        var packageRef = new WorkflowPackageRef("general", "v2026.08.1");
        rig.Registry.ReadFailure = new RequestFailedException(503, "The server is busy.");
        var failure = new RequestFailedException(503, "The server is busy.");
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).ThrowsAsync(failure);

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealth.Classify(failure), (pin.Status, pin.Reason));
        Assert.Equal((PinHealthStatuses.Unreadable, "RequestFailedException"), (pin.Status, pin.Reason));
    }

    [Fact]
    public async Task A30Pin_IsReadAsBefore()
    {
        var rig = new Rig31();
        var healthy = new WorkflowPackageRef("general", "v2026.08.1");
        var stranded = new WorkflowPackageRef("acct-1234567890ab", "v2026.08.3");
        var refusal = WorkflowPackageContentException.SchemaUnmatched(stranded.ToString(), "concept-list", Catalog);
        rig.Store.ResolveAsync(stranded, Arg.Any<CancellationToken>()).ThrowsAsync(refusal);

        Assert.Equal(PinHealthStatuses.Healthy, (await rig.RunAsync(healthy)).Status);
        var pin = await rig.RunAsync(stranded);

        Assert.Equal(PinHealthStatuses.Stranded, pin.Status);
        Assert.Equal(refusal.Message, pin.Reason);
        await rig.Store.Received(1).ResolveAsync(healthy, Arg.Any<CancellationToken>());
        await rig.Store.Received(1).ResolveAsync(stranded, Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public async Task A5Or30Pin_ThatLoads_IsHealthy(int specVersion)
    {
        // #1571: with no preview setting, the 31 store finds no stamp and the 5 to 30 store loads the version
        var rig = new Rig31();
        var package = ReaderPackages.At(specVersion);
        var packageRef = new WorkflowPackageRef(package.Manifest.Name, package.Manifest.Version);
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).Returns(package);

        var pin = await rig.RunAsync(packageRef);

        Assert.Equal(PinHealthStatuses.Healthy, pin.Status);
        Assert.Null(pin.Reason);
        await rig.Store.Received(1).ResolveAsync(packageRef, Arg.Any<CancellationToken>());
    }

    [Fact]
    public void TheResponse_CarriesExactlyTheReportFields()
    {
        Assert.Equal(
            new[] { "Accounts", "Catalog", "Engine", "GeneratedAtUtc", "Pins" },
            typeof(PinHealthResponse).GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(
            new[] { "Accounts", "AppUserIds", "Reason", "Ref", "Status" },
            typeof(PinHealthEntry).GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// The reporter over one account pinned to the ref a test runs, the real 31 store over a <see cref="FakeRegistry"/>
    /// (31 admitted) and a substituted 5 to 30 store.
    /// </summary>
    private sealed class Rig31
    {
        public FakeRegistry Registry { get; } = new();

        public IWorkflowPackageStore Store { get; } = Substitute.For<IWorkflowPackageStore>();

        /// <summary>Answers an exact ref's own version, as the store does; a test overrides it for a <c>latest</c> ref.</summary>
        public IWorkflowPackageVersions Versions { get; } = DefaultVersions();

        private static IWorkflowPackageVersions DefaultVersions()
        {
            var versions = Substitute.For<IWorkflowPackageVersions>();
            versions.ResolveVersionAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<WorkflowPackageRef>().Version);
            return versions;
        }

        public async Task<PinHealthEntry> RunAsync(WorkflowPackageRef packageRef) =>
            Assert.Single((await RunAllAsync(packageRef)).Pins);

        /// <summary>One account per ref, in order.</summary>
        public async Task<PinHealthResponse> RunAllAsync(params WorkflowPackageRef[] packageRefs)
        {
            var accounts = Substitute.For<IAccountStore>();
            var pins = Substitute.For<IWorkflowPackagePinResolver>();
            var list = new List<AccountSummary>();
            for (var i = 0; i < packageRefs.Length; i++)
            {
                var user = "user-" + i;
                list.Add(new(user, AccountStatuses.Active));
                pins.ResolvePinAsync(user, Arg.Any<CancellationToken>()).Returns(packageRefs[i]);
            }

            accounts.ListAsync(Arg.Any<CancellationToken>()).Returns(list);
            var catalog = OutputContractCatalog.Load(Path.Combine(RepoRoot(), "external", "consultologist-agents", "agents"));

            return await new PinHealthReporter(accounts, pins, Store, catalog, CompiledStore(), Versions, SpecVersionAdmissionTests.With(null))
                .RunAsync(CancellationToken.None);
        }

        private CompiledPackageStore CompiledStore() =>
            new(Registry, Registry, new Lazy<Consultologist.PackageFormat.V31.EngineCapabilities>(() => V31Job.Factory().Current()),
                SpecVersionAdmissionTests.With(null), new EngineLimitSettings(new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build()));
    }

    /// <summary>What the 5 to 30 reader throws for <paramref name="packageRef"/>'s 31 manifest.</summary>
    private static WorkflowPackageSpecVersionException ReaderRefuses31(WorkflowPackageRef packageRef) =>
        Assert.Throws<WorkflowPackageSpecVersionException>(() => WorkflowPackageManifestJson.Read(
            """{"specVersion":31}""", packageRef.ToString(), WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageValidator.AcceptedSpecVersions));

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Consultologist.sln")))
        {
            dir = dir.Parent;
        }

        return dir!.FullName;
    }
}
