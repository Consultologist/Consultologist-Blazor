using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Azure;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Jobs;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using PublishedTypeRegistry = Consultologist.Api.V31.PublishedTypeRegistry;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1570 (ruling 5, the engine's side; D13, D14): the restore of one account's pin after the bulk publish
/// (<see cref="RestorePin"/>) and its route (<c>Operator/RestorePin</c>), over substitutes for the accounts, the ownership and
/// the stored packages, and a settings store that gives each write its own ETag. The bulk publish moved the owner's pin to
/// <c>v2026.12.1</c> (31); the restore moves it back to <c>v2026.11.3</c> (30) only while it is still exactly that.
/// #1575 (ruling 3, D5, D6): a write that worked but whose answer was lost is <c>restored</c>; <c>from</c> must be a 31
/// version of the package that the migration published from <c>to</c>, as its stamp in the 31 registry says.
/// </summary>
public class RestorePinTests
{
    private const string OwnerId = "0123456789abcdef0123456789abcdef";
    private const string OperatorId = "fedcba9876543210fedcba9876543210";
    private const string Name = "acct-0123456789ab-letters";
    private const string At31 = "v2026.12.1";
    private const string At30 = "v2026.11.3";
    private const string PinKey = WorkflowPackagePinResolver.PackagePinSettingKey;

    /// <summary>The settings, as the table keeps them (an ETag per write), with every write recorded and a hook after a versioned read.</summary>
    private sealed class Settings : IAccountSettingsStore
    {
        private readonly FakeSettingsStore _inner = new();

        /// <summary>Each write made through the store under test, by account and key.</summary>
        public List<(string AppUserId, string Key, string Value)> Writes { get; } = [];

        /// <summary>Runs once, after the next versioned read returns: someone else's write in between.</summary>
        public Func<Task>? AfterVersionedRead { get; set; }

        /// <summary>How many times a setting was read with its ETag.</summary>
        public int VersionedReads { get; private set; }

        /// <summary>
        /// #1575 (ruling 3, D5): when set, the next conditional write is made and then answers false, as a retry that meets
        /// the 412 of its own first try does.
        /// </summary>
        public bool LoseTheNextWritesAnswer { get; set; }

        /// <summary>A value put there before the call (the bulk publish's, the owner's), not recorded as the restore's write.</summary>
        public Task PlaceAsync(string appUserId, string key, string value) =>
            _inner.SaveAsync(appUserId, key, value, "text/plain", CancellationToken.None);

        public async Task<string?> ValueAsync(string appUserId, string key) =>
            (await _inner.GetAsync(appUserId, key, CancellationToken.None))?.Value;

        public Task<AccountSetting?> GetAsync(string appUserId, string key, CancellationToken cancellationToken) =>
            _inner.GetAsync(appUserId, key, cancellationToken);

        public Task SaveAsync(string appUserId, string key, string value, string contentType, CancellationToken cancellationToken)
        {
            Writes.Add((appUserId, key, value));
            return _inner.SaveAsync(appUserId, key, value, contentType, cancellationToken);
        }

        public Task DeleteAsync(string appUserId, string key, CancellationToken cancellationToken)
        {
            Writes.Add((appUserId, key, "(deleted)"));
            return _inner.DeleteAsync(appUserId, key, cancellationToken);
        }

        public Task<int> DeleteAllAsync(string appUserId, CancellationToken cancellationToken)
        {
            Writes.Add((appUserId, "*", "(deleted)"));
            return _inner.DeleteAllAsync(appUserId, cancellationToken);
        }

        public async Task<VersionedAccountSetting?> GetVersionedAsync(string appUserId, string key, CancellationToken cancellationToken)
        {
            VersionedReads++;
            var read = await _inner.GetVersionedAsync(appUserId, key, cancellationToken);
            if (AfterVersionedRead is { } after)
            {
                AfterVersionedRead = null;
                await after();
            }

            return read;
        }

        public async Task<bool> SaveIfUnchangedAsync(string appUserId, string key, string value, string contentType, string etag, CancellationToken cancellationToken)
        {
            var saved = await _inner.SaveIfUnchangedAsync(appUserId, key, value, contentType, etag, cancellationToken);
            if (saved)
                Writes.Add((appUserId, key, value));
            if (saved && LoseTheNextWritesAnswer)
            {
                LoseTheNextWritesAnswer = false;
                return false;
            }

            return saved;
        }
    }

    /// <summary>A 31 version published by hand: a 31 stamp with no <c>migratedFrom</c> (#1575, D6).</summary>
    private const string ByHand31 = "v2026.12.2";

    /// <summary>A 31 version the migration published from <c>v2026.11.2</c>, not from <see cref="At30"/> (#1575, D6).</summary>
    private const string FromAnother31 = "v2026.12.3";

    /// <summary>#1571: a 5 version of the package, and the 31 version the migration published from it.</summary>
    private const string At5 = "v2026.08.1";
    private const string From5 = "v2026.12.4";

    private static readonly Lazy<PublishedTypeRegistry> Types = new(() => new PublishedTypeRegistry(AppContext.BaseDirectory, OutputContractCatalog.ResolveDirectory()));

    private static string Hash(char digit) => "sha256:" + new string(digit, 64);

    /// <summary>
    /// The operation over its substitutes: the owner exists and owns <see cref="Name"/>, whose pin names <see cref="At31"/>;
    /// <see cref="At30"/> and <c>v2026.11.1</c> are 30 (the second one the load refuses), <see cref="At31"/> is 31, and any
    /// other version does not exist. #1575 (ruling 3, D6): the 31 registry the publisher reads holds <see cref="At31"/>'s
    /// stamp, migrated from <see cref="At30"/>, <see cref="ByHand31"/>'s (no <c>migratedFrom</c>) and
    /// <see cref="FromAnother31"/>'s (migrated from <c>v2026.11.2</c>).
    /// </summary>
    private sealed class Rig
    {
        public IAccountStore Accounts { get; } = Substitute.For<IAccountStore>();
        public IWorkflowPackageOwnership Ownership { get; } = Substitute.For<IWorkflowPackageOwnership>();
        public IWorkflowPackageSources Sources { get; } = Substitute.For<IWorkflowPackageSources>();
        public IWorkflowPackageStore Packages { get; } = Substitute.For<IWorkflowPackageStore>();
        public Settings Settings { get; } = new();
        public FakeRegistry Registry { get; } = new();
        public IWorkflowPackageRegistryWriter Pointer { get; } = Substitute.For<IWorkflowPackageRegistryWriter>();

        public Rig()
        {
            Accounts.TryGetStatusAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(AccountStatuses.Active);
            Accounts.GetAccountKindAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(SignInKinds.Organisation);
            Published(At31, At30);
            Published(ByHand31, null);
            Published(FromAnother31, "v2026.11.2");
            Published(From5, At5);
            Ownership.OwnsAsync(OwnerId, Name, Arg.Any<CancellationToken>()).Returns(true);
            Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(call =>
            {
                var asked = (WorkflowPackageRef)call[0];
                return asked.Version switch
                {
                    At30 or "v2026.11.1" => new WorkflowPackageSource(asked.ToString(), 30, "{\"specVersion\": 30}", new Dictionary<string, string>(), null),
                    At5 => new WorkflowPackageSource(asked.ToString(), 5, "{\"specVersion\": 5}", new Dictionary<string, string>(), null),
                    At31 => new WorkflowPackageSource(asked.ToString(), 31, "{\"specVersion\": 31}", new Dictionary<string, string>(), null),
                    _ => throw new InvalidOperationException(
                        $"Workflow package blob '{asked.Name}/{asked.Version}/manifest.json' was not found.", new RequestFailedException(404, "Not Found")),
                };
            });
            Packages.ResolveAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(call =>
            {
                var asked = (WorkflowPackageRef)call[0];
                return asked.Version == "v2026.11.1"
                    ? throw new WorkflowPackageContentException($"Workflow package {asked} failed specVersion-30 validation.")
                    : new WorkflowPackage(new WorkflowPackageManifest(asked.Name, asked.Version, asked.Version == At5 ? 5 : 30));
            });
            Settings.PlaceAsync(OwnerId, PinKey, $"{Name}@{At31}").GetAwaiter().GetResult();
        }

        /// <summary>A 31 version's stamp in the registry, as its publish leaves it.</summary>
        private void Published(string version, string? migratedFrom) =>
            Registry.Blobs[$"{Name}/{version}/{PublishedStamp.FileName}"] =
                Encoding.UTF8.GetBytes(new PublishedStamp(Hash('a'), Hash('b'), migratedFrom).ToJson());

        public V31PackagePublisher Publisher() => new(
            new V31RegistryWriter(Registry), Pointer, Settings, Ownership, Types.Value, V31Job.Toolchain.Value,
            new EngineLimitSettings(new ConfigurationBuilder().Build()), Substitute.For<IOperatorAlerts>(),
            new FixedTimeProvider(new DateTimeOffset(2026, 12, 1, 9, 30, 0, TimeSpan.Zero)), NullLogger<V31PackagePublisher>.Instance);

        public RestorePin Operation() =>
            new(Accounts, Settings, Ownership, Sources, Packages, Publisher(), NullLogger<RestorePin>.Instance);

        public Task<JsonObject> RunAsync(RestorePinRequest request) => Operation().RunAsync(request, CancellationToken.None);

        public async Task<string?> PinAsync() => await Settings.ValueAsync(OwnerId, PinKey);
    }

    private static RestorePinRequest Request(bool write = true, string owner = OwnerId, string name = Name, string from = At31, string to = At30) =>
        new(owner, name, from, to, write);

    [Fact]
    public async Task APinStillAtThe31Version_IsRestored_ToTheExactVersion()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request());

        Assert.Equal(
            $$"""{"owner":"{{OwnerId}}","name":"{{Name}}","from":"{{At31}}","to":"{{At30}}","outcome":"restored","pin":"{{Name}}@{{At30}}"}""",
            answer.ToJsonString());
        Assert.Equal($"{Name}@{At30}", await rig.PinAsync());
        Assert.Equal([(OwnerId, PinKey, $"{Name}@{At30}")], rig.Settings.Writes);
    }

    [Fact]
    public async Task APinAtThe31VersionMigratedFromA5Version_IsRestored_ToThat5Version()
    {
        // #1571: the oldest version the 5–30 reader reads is restored to as a 30 one is
        var rig = new Rig();
        await rig.Settings.PlaceAsync(OwnerId, PinKey, $"{Name}@{From5}");

        var answer = await rig.RunAsync(Request(from: From5, to: At5));

        Assert.Equal(RestorePin.Restored, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@{At5}", await rig.PinAsync());
        Assert.Equal([(OwnerId, PinKey, $"{Name}@{At5}")], rig.Settings.Writes);
    }

    [Fact]
    public async Task APreview_WritesNothing_AndSaysWouldRestore()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request(write: false));

        Assert.Equal(RestorePin.WouldRestore, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@{At31}", (string?)answer["pin"]);
        Assert.Equal($"{Name}@{At31}", await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
    }

    [Theory]
    [InlineData("general@latest")]
    [InlineData(Name + "@latest")]
    [InlineData(Name + "@v2026.12.2")]
    public async Task APinChangedByItsOwner_IsLeftAlone_AndReported(string owners)
    {
        var rig = new Rig();
        await rig.Settings.PlaceAsync(OwnerId, PinKey, owners);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.Changed, (string?)answer["outcome"]);
        Assert.Equal(owners, (string?)answer["pin"]);
        Assert.Equal(owners, await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
    }

    [Fact]
    public async Task APinChangedBetweenTheReadAndTheWrite_IsNotOverwritten()
    {
        var rig = new Rig();
        // the owner picks another package just after the restore read the pin
        rig.Settings.AfterVersionedRead = () => rig.Settings.PlaceAsync(OwnerId, PinKey, "general@latest");

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.Changed, (string?)answer["outcome"]);
        Assert.Equal("general@latest", (string?)answer["pin"]);
        Assert.Equal("general@latest", await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
    }

    [Fact]
    public async Task AWriteThatWorkedButWhoseAnswerWasLost_IsRestored()
    {
        // #1575 (ruling 3, D5): the write is made, then answers false, as a retry that meets its own first try's 412 does
        var rig = new Rig();
        rig.Settings.LoseTheNextWritesAnswer = true;

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.Restored, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@{At30}", (string?)answer["pin"]);
        Assert.Equal($"{Name}@{At30}", await rig.PinAsync());
        Assert.Equal([(OwnerId, PinKey, $"{Name}@{At30}")], rig.Settings.Writes);
    }

    [Fact]
    public async Task APinDeletedBetweenTheReadAndTheWrite_IsChanged_AndNothingIsWritten()
    {
        var rig = new Rig();
        // the owner clears the pin just after the restore read it
        rig.Settings.AfterVersionedRead = () => rig.Settings.DeleteAsync(OwnerId, PinKey, CancellationToken.None);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.Changed, (string?)answer["outcome"]);
        Assert.True(answer.TryGetPropertyValue("pin", out var pin) && pin is null);
        Assert.Null(await rig.PinAsync());
        // the owner's delete alone: the restore wrote nothing
        Assert.Equal([(OwnerId, PinKey, "(deleted)")], rig.Settings.Writes);
    }

    [Fact]
    public async Task APinAlreadyRestored_IsRestored_AndNothingIsWritten()
    {
        var rig = new Rig();
        await rig.Settings.PlaceAsync(OwnerId, PinKey, $"{Name}@{At30}");

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.Restored, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@{At30}", (string?)answer["pin"]);
        Assert.Empty(rig.Settings.Writes);
    }

    [Fact]
    public async Task AnAccountWithNoPin_IsNotRestored()
    {
        var rig = new Rig();
        await rig.Settings.DeleteAsync(OwnerId, PinKey, CancellationToken.None);
        rig.Settings.Writes.Clear();

        var answer = await rig.RunAsync(Request());

        Assert.Equal(RestorePin.NotRestoredPrefix + "the account has no pin.", (string?)answer["outcome"]);
        Assert.True(answer.TryGetPropertyValue("pin", out var pin) && pin is null);
        Assert.Null(await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
    }

    [Theory]
    [InlineData(OwnerId, Name, At31, "latest", "from and to must each be an exact version (vYYYY.MM.N).")]
    [InlineData(OwnerId, Name, "latest", At30, "from and to must each be an exact version (vYYYY.MM.N).")]
    [InlineData(OwnerId, Name, At31, Name, "from and to must each be an exact version (vYYYY.MM.N).")]
    [InlineData(OwnerId, Name, At31, " v2026.11.3", "from and to must each be an exact version (vYYYY.MM.N).")]
    [InlineData(OwnerId, Name, At31, At31, "the version is not specVersion 5 to 30.")]
    [InlineData(OwnerId, Name, At31, "v2026.10.9", "the version does not exist.")]
    [InlineData(OwnerId, Name, At31, "v2026.11.1", "the version does not load.")]
    [InlineData(OwnerId, "acct-111111111111-letters", At31, At30, "the package is not the account's.")]
    [InlineData(OwnerId, "general", At31, At30, "the package is not an account package.")]
    [InlineData("33333333333333333333333333333333", Name, At31, At30, "the account does not exist.")]
    // #1575 (ruling 3, D6): from must be a 31 version of the package that the migration published from to
    [InlineData(OwnerId, Name, "v2026.11.1", At30, "from is not a published specVersion 31 version of the package.")] // a 5–30 version
    [InlineData(OwnerId, Name, "v2026.10.9", At30, "from is not a published specVersion 31 version of the package.")] // no such version
    [InlineData(OwnerId, Name, ByHand31, At30, "from was not migrated from to.")] // published by hand: no migratedFrom
    [InlineData(OwnerId, Name, FromAnother31, At30, "from was not migrated from to.")] // migrated from v2026.11.2
    public async Task ARestoreThatIsNotAnExact5To30VersionOfTheAccountsPackage_IsRefused(string owner, string name, string from, string to, string reason)
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request(owner: owner, name: name, from: from, to: to));

        Assert.Equal(RestorePin.NotRestoredPrefix + reason, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@{At31}", await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
        // refused before the pin is read with its ETag
        Assert.Equal(0, rig.Settings.VersionedReads);
    }

    [Fact]
    public async Task AStorageFault_IsNotCaught()
    {
        var rig = new Rig();
        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).ThrowsAsync(new RequestFailedException(503, "Unavailable"));

        await Assert.ThrowsAsync<RequestFailedException>(() => rig.RunAsync(Request()));
        Assert.Empty(rig.Settings.Writes);

        // #1575 (D6): a fault reading from's stamp too
        var stamp = new Rig();
        stamp.Registry.ReadFailure = new RequestFailedException(503, "Unavailable");

        await Assert.ThrowsAsync<RequestFailedException>(() => stamp.RunAsync(Request()));
        Assert.Empty(stamp.Settings.Writes);
        Assert.Equal(0, stamp.Settings.VersionedReads);
    }

    [Fact]
    public async Task ARestore_TouchesNothingElse()
    {
        var rig = new Rig();
        await rig.Settings.PlaceAsync(OwnerId, AccountSettingKeys.ProfileClosing, "Kind regards");

        Assert.Equal(RestorePin.Restored, (string?)(await rig.RunAsync(Request()))["outcome"]);

        // one write, the pin's; the other settings as they were
        Assert.Equal([(OwnerId, PinKey, $"{Name}@{At30}")], rig.Settings.Writes);
        Assert.Equal("Kind regards", await rig.Settings.ValueAsync(OwnerId, AccountSettingKeys.ProfileClosing));
        // it holds no latest-pointer or registry writer and no job starter; the publisher (#1575, D6) only for from's stamp
        var held = typeof(RestorePin).GetConstructors().Single().GetParameters().Select(p => p.ParameterType).ToList();
        Assert.Equal(
            [typeof(IAccountStore), typeof(IAccountSettingsStore), typeof(IWorkflowPackageOwnership), typeof(IWorkflowPackageSources),
                typeof(IWorkflowPackageStore), typeof(V31PackagePublisher), typeof(Microsoft.Extensions.Logging.ILogger<RestorePin>)],
            held);
        // and the reads only: the account's status and kind, the package's ownership, its source and its load, from's stamp
        Assert.All(rig.Accounts.ReceivedCalls(), call => Assert.Contains(
            call.GetMethodInfo().Name, new[] { nameof(IAccountStore.TryGetStatusAsync), nameof(IAccountStore.GetAccountKindAsync) }));
        Assert.All(rig.Ownership.ReceivedCalls(), call => Assert.Equal(nameof(IWorkflowPackageOwnership.OwnsAsync), call.GetMethodInfo().Name));
        Assert.Equal([$"{Name}/{At31}/{PublishedStamp.FileName}"], rig.Registry.Reads);
        Assert.Empty(rig.Registry.Changes);
        Assert.Empty(rig.Pointer.ReceivedCalls());
    }

    // ---- the route ----------------------------------------------------------------------------------------------------

    private sealed class Route(Rig rig)
    {
        public AppAccount? SignedIn { get; set; } = AdminDrainTests.Admin.Account(OperatorId);

        public Task<HttpResponseData> PostAsync(string body)
        {
            var authorizer = Substitute.For<IAccountAuthorizer>();
            authorizer.AuthorizeAsync(Arg.Any<HttpRequestData>(), Arg.Any<CancellationToken>()).Returns(_ => SignedIn);
            var functions = new AdminRestorePin(
                authorizer, rig.Operation(), NullLogger<AdminRestorePin>.Instance, new HashSet<string>(StringComparer.Ordinal) { OperatorId });
            return functions.RestoreAsync(FakeHttp.Request("POST", body, new Uri("https://api.example.test/api/Operator/RestorePin")));
        }
    }

    private static string Body(bool write) =>
        new JsonObject { ["owner"] = OwnerId, ["name"] = Name, ["from"] = At31, ["to"] = At30, ["write"] = write }.ToJsonString();

    [Fact]
    public async Task TheRoute_AnswersTheOperatorWithTheOutcome()
    {
        var rig = new Rig();

        var answer = await new Route(rig).PostAsync(Body(write: true));

        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        Assert.Contains("no-store", answer.Headers.GetValues("Cache-Control"));
        Assert.Equal(
            $$"""{"owner":"{{OwnerId}}","name":"{{Name}}","from":"{{At31}}","to":"{{At30}}","outcome":"restored","pin":"{{Name}}@{{At30}}"}""",
            FakeHttp.TextOf(answer));
    }

    [Fact]
    public async Task ANonOperator_GetsTodaysForbiddenAnswer_AndNothingIsRead()
    {
        var rig = new Rig();
        var route = new Route(rig);

        foreach (var (account, expected) in new[] { (AdminDrainTests.Admin.Account(OwnerId), HttpStatusCode.Forbidden), (null, HttpStatusCode.Unauthorized) })
        {
            route.SignedIn = account;
            Assert.Equal(expected, (await route.PostAsync(Body(write: true))).StatusCode);
        }

        Assert.Empty(rig.Accounts.ReceivedCalls());
        Assert.Empty(rig.Sources.ReceivedCalls());
        Assert.Equal($"{Name}@{At31}", await rig.PinAsync());
        Assert.Empty(rig.Settings.Writes);
    }

    [Theory]
    [InlineData("[]", "The body must be a JSON object, no member written twice.")]
    [InlineData("""{"owner":"a","owner":"b","name":"n","from":"v2026.12.1","to":"v2026.11.3"}""", "The body must be a JSON object, no member written twice.")]
    [InlineData("""{"name":"n","from":"v2026.12.1","to":"v2026.11.3"}""", "owner must be the account's app user id, as text.")]
    [InlineData("""{"owner":"a","from":"v2026.12.1","to":"v2026.11.3"}""", "name must be the account's package, as text.")]
    [InlineData("""{"owner":"a","name":"n","to":"v2026.11.3"}""", "from must be the version the pin names now, as text.")]
    [InlineData("""{"owner":"a","name":"n","from":"v2026.12.1","to":3}""", "to must be the version to restore, as text.")]
    [InlineData("""{"owner":"a","name":"n","from":"v2026.12.1","to":"v2026.11.3","write":"yes"}""", "write must be true or false.")]
    [InlineData("""{"owner":"a","name":"n","from":"v2026.12.1","to":"v2026.11.3","force":true}""", "The body has the member 'force'; its members are owner, name, from, to and write.")]
    public async Task ABodyItCannotRead_Is400_AndNothingIsRead(string body, string error)
    {
        var rig = new Rig();

        var answer = await new Route(rig).PostAsync(body);

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        Assert.Contains("no-store", answer.Headers.GetValues("Cache-Control"));
        Assert.Equal(error, (string?)JsonNode.Parse(FakeHttp.TextOf(answer))!["error"]);
        Assert.Empty(rig.Accounts.ReceivedCalls());
        Assert.Empty(rig.Settings.Writes);
    }

    [Fact]
    public void TheRequest_IsAPreviewUnlessWriteIsTrue()
    {
        var (request, error) = RestorePinRequest.Read("""{"owner":"a","name":"n","from":"v2026.12.1","to":"v2026.11.3"}""");

        Assert.Null(error);
        Assert.Equal(new RestorePinRequest("a", "n", "v2026.12.1", "v2026.11.3", false), request);
        Assert.True(RestorePinRequest.Read("""{"owner":"a","name":"n","from":"v2026.12.1","to":"v2026.11.3","write":true}""").Request!.Write);
    }
}
