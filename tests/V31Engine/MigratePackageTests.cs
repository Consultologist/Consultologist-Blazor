using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Azure;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Jobs;
using Consultologist.Api.Tests.ByteEquivalence;
using Consultologist.Api.Tests.V31Migration;
using Consultologist.Api.Tests.V31Source;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Consultologist.PackageFormat.V31.Harness;
using Consultologist.PackageFormat.V31.Publish;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using PublishedTypeRegistry = Consultologist.Api.V31.PublishedTypeRegistry;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1508 (specVersion 31, area 11, Task 36; part 10 § 1.5; R11, R18, R21; ruled on #1508, comments 5 to 8): the operator's
/// migrate-and-publish of one account package (<see cref="MigratePackage"/>) and its route (<c>Operator/MigratePackage</c>),
/// over substitutes for the accounts, the pins, the stored packages, the registry, the settings and the alerts, with the
/// vendored 30 packages as stored: <c>example-two-documents</c> migrates cleanly, <c>example-problem-list</c> has a hand edit
/// (its fixture's edits make it), <c>example-nested-note</c> passes the instances one job may open (A11-001). A package that
/// cannot be published is <c>not migrated: &lt;sentence&gt;</c> and nothing is written: its 30 version and its pin are as
/// they were. Content is fictional (Dr A. Sample's snapshot profile).
/// </summary>
public class MigratePackageTests
{
    private const string OwnerId = "0123456789abcdef0123456789abcdef";
    private const string OperatorId = "fedcba9876543210fedcba9876543210";
    private const string Name = "acct-0123456789ab-letters";
    private const string Kind = SignInKinds.Organisation;

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 30, 0, TimeSpan.Zero);

    private static readonly Lazy<PublishedTypeRegistry> Types = new(() => new PublishedTypeRegistry(AppContext.BaseDirectory, OutputContractCatalog.ResolveDirectory()));

    /// <summary>The operation over its substitutes: the owner's pin names <see cref="Name"/>, nothing is published yet, every write wins.</summary>
    private sealed class Rig
    {
        public IAccountStore Accounts { get; } = Substitute.For<IAccountStore>();
        public IWorkflowPackagePinResolver Pins { get; } = Substitute.For<IWorkflowPackagePinResolver>();
        public IWorkflowPackageSources Sources { get; } = Substitute.For<IWorkflowPackageSources>();
        public IWorkflowPackageVersions Versions { get; } = Substitute.For<IWorkflowPackageVersions>();
        public IV31RegistryWriter Registry { get; } = Substitute.For<IV31RegistryWriter>();
        public IWorkflowPackageRegistryWriter Writer { get; } = Substitute.For<IWorkflowPackageRegistryWriter>();
        public IAccountSettingsStore Settings { get; } = Substitute.For<IAccountSettingsStore>();
        public IWorkflowPackageOwnership Ownership { get; } = Substitute.For<IWorkflowPackageOwnership>();
        public IOperatorAlerts Alerts { get; } = Substitute.For<IOperatorAlerts>();
        public CapturingLogger<MigratePackage> Log { get; } = new();
        public CapturingLogger<V31PackagePublisher> PublishLog { get; } = new();

        /// <summary>The engine's configured limits; by default its unset settings, the spec's starting values.</summary>
        public EngineLimitSettings Limits { get; init; } = new(new ConfigurationBuilder().Build());

        /// <summary>Stands in for <see cref="PackagePublish.RunAsync"/> when set.</summary>
        public Func<IReadOnlyDictionary<string, byte[]>, PublishOptions, Task<PublishOutcome>>? Pipeline { get; set; }

        /// <summary>#1549 (the final review): the count of the moved reads over the hand edits, when a test replaces it.</summary>
        public Func<Migration31Result, Migration31Result, IEnumerable<string>, TypeRegistry, Migration31Result>? Recount { get; set; }

        /// <summary>What each <see cref="IV31RegistryWriter.WriteAsync"/> was given, in order.</summary>
        public List<(string Version, IReadOnlyList<PublishFile> Files, PublishedStamp Stamp)> Writes { get; } = [];

        /// <summary>The version the name's latest pointer holds: the last one set, null before any (#1549, D13).</summary>
        public string? Latest { get; set; }

        /// <summary>
        /// #1575 (ruling 3, D7): the owner's pin as the table keeps it, read with its ETag and written only while that ETag
        /// holds; by default exactly the stored version. A test's <see cref="Owner"/> is the owner's own write.
        /// </summary>
        public string? StoredPin { get; private set; }

        private int _pinETag;

        /// <summary>Each conditional write of the pin that was made, in order.</summary>
        public List<string> PinWrites { get; } = [];

        /// <summary>Runs once, after the next versioned read of the pin returns: the owner's write in between.</summary>
        public Func<Task>? AfterVersionedRead { get; set; }

        /// <summary>When set, the next conditional write is made and then answers false, as a retry that meets its own 412 does.</summary>
        public bool LoseTheNextWritesAnswer { get; set; }

        /// <summary>When set, the next conditional write throws it and writes nothing: the settings store faulted.</summary>
        public Exception? FaultTheNextWrite { get; set; }

        /// <summary>The owner sets the pin (null: clears it); a new ETag, not recorded as a write of the run.</summary>
        public void Owner(string? pin)
        {
            StoredPin = pin;
            _pinETag++;
        }

        public Rig(string package = "example-two-documents", string version = "v2026.11.3")
        {
            Accounts.GetAccountKindAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(Kind);
            Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef(Name, version));
            Owner($"{Name}@{version}");
            Settings.GetVersionedAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, Arg.Any<CancellationToken>())
                .Returns(async _ =>
                {
                    var read = StoredPin is { } value
                        ? new VersionedAccountSetting(
                            new AccountSetting(WorkflowPackagePinResolver.PackagePinSettingKey, value, "text/plain", Now), $"W/\"{_pinETag}\"")
                        : null;
                    if (AfterVersionedRead is { } after)
                    {
                        AfterVersionedRead = null;
                        await after();
                    }

                    return read;
                });
            Settings.SaveIfUnchangedAsync(
                    OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(call =>
                {
                    if (FaultTheNextWrite is { } fault)
                    {
                        FaultTheNextWrite = null;
                        throw fault;
                    }

                    if (StoredPin is null || (string)call[4] != $"W/\"{_pinETag}\"")
                        return false;
                    Owner((string)call[2]);
                    PinWrites.Add((string)call[2]);
                    if (!LoseTheNextWritesAnswer)
                        return true;
                    LoseTheNextWritesAnswer = false;
                    return false;
                });
            Stored(package, version);
            // #1570 (D12): the version a name's latest pointer names, as the store reads it: the stored one
            Versions.ResolveVersionAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(version);
            // NSubstitute answers "" for an unstubbed string: the name has no latest pointer until one is set
            Writer.ReadLatestVersionAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(_ => Latest);
            Writer.When(w => w.SetLatestPointerAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>()))
                .Do(call => Latest = (string)call[2]);
            Registry.WriteAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<IReadOnlyList<PublishFile>>(),
                    Arg.Any<PublishedStamp>(), Arg.Any<CancellationToken>())
                .Returns(call =>
                {
                    Writes.Add(((string)call[2], (IReadOnlyList<PublishFile>)call[3], (PublishedStamp)call[4]));
                    return true;
                });
            // a version's files are what its write gave, its stamp included; a version never written has none
            Registry.ReadFileAsync(Arg.Any<string?>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(call => Placed.GetValueOrDefault(((string)call[2], (string)call[3])) ?? WrittenFile((string)call[2], (string)call[3]));
        }

        /// <summary>A version's file put in the registry by a test, not by a write (a hand publish, another migration's): by version and path.</summary>
        public Dictionary<(string Version, string Path), string> Placed { get; } = [];

        private string? WrittenFile(string version, string path)
        {
            if (Writes.LastOrDefault(w => w.Version == version) is not { Files: not null } write)
                return null;
            if (path == PublishedStamp.FileName)
                return write.Stamp.ToJson();
            return write.Files.FirstOrDefault(f => f.Path == path) is { } file ? Text(file.Bytes) : null;
        }

        /// <summary>The owner's pinned package, as the store reads it: a vendored 30 package at <paramref name="version"/>.</summary>
        public void Stored(string package, string version)
        {
            var (manifestJson, files) = ByteEquivalenceFixtures.ReadPackage(package);
            Stored(new WorkflowPackageSource($"{Name}@{version}", 30, manifestJson, files, TestFormats.Catalog));
        }

        public void Stored(WorkflowPackageSource source) =>
            Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(source);

        /// <summary>
        /// The owner's profile as the account settings keep it: the signature blocks (<paramref name="signature"/> the chosen
        /// one's text, <paramref name="other"/> a second block's, not chosen) and the closing.
        /// </summary>
        public void Profile(string? signature = null, string? closing = null, string? other = null)
        {
            var blocks = new JsonArray();
            if (signature is not null)
                blocks.Add(Block("clinic-letters", signature));
            if (other is not null)
                blocks.Add(Block("ward-letters", other));
            Settings.GetAsync(OwnerId, AccountSettingKeys.ProfileSignatures, Arg.Any<CancellationToken>()).Returns(new AccountSetting(
                AccountSettingKeys.ProfileSignatures,
                new JsonObject { ["Blocks"] = blocks, ["ChosenId"] = signature is null ? null : "clinic-letters" }.ToJsonString(),
                "application/json", Now));
            if (closing is not null)
            {
                Settings.GetAsync(OwnerId, AccountSettingKeys.ProfileClosing, Arg.Any<CancellationToken>())
                    .Returns(new AccountSetting(AccountSettingKeys.ProfileClosing, closing, "text/plain", Now));
            }
        }

        private static JsonObject Block(string id, string text) =>
            new() { ["Id"] = id, ["Name"] = id, ["Text"] = text, ["UpdatedAtUtc"] = "2026-11-30T12:00:00+00:00" };

        public MigratePackage Operation()
        {
            var publisher = new V31PackagePublisher(
                Registry, Writer, Settings, Ownership, Types.Value, V31Job.Toolchain.Value,
                Limits, Alerts, new FixedTimeProvider(Now), PublishLog,
                new HashSet<string>(StringComparer.Ordinal) { OperatorId })
            {
                Pipeline = (upload, options) => Pipeline?.Invoke(upload, options) ?? PackagePublish.RunAsync(upload, options),
            };
            return new MigratePackage(
                Accounts, Settings, Pins, Sources, Versions, publisher, Types.Value, V31Job.Toolchain.Value, TestFormats.Catalog, OutputContractCatalog.Load(), Limits, Log)
            {
                Recount = Recount ?? Consultologist.PackageFormat.V31.Migration.HandEditedReads.Recount,
            };
        }

        public Task<JsonObject> RunAsync(MigratePackageRequest request) => Operation().RunAsync(request, CancellationToken.None);

        /// <summary>No version written, no pointer set, no pin moved: the 30 version and the pin are as they were.</summary>
        public void AssertNothingWritten()
        {
            Assert.Empty(Writes);
            Registry.DidNotReceiveWithAnyArgs().WriteAsync(default, default!, default!, default!, default!, default);
            Writer.DidNotReceiveWithAnyArgs().SetLatestPointerAsync(default, default!, default!, default);
            Writer.DidNotReceiveWithAnyArgs().UploadFileAsync(default, default!, default!, default!, default!, default);
            Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
            Assert.Empty(PinWrites);
            Ownership.DidNotReceiveWithAnyArgs().RecordAsync(default!, default!, default);
        }
    }

    private static MigratePackageRequest Request(
        JsonObject? options = null, IReadOnlyDictionary<string, string?>? handEdits = null, bool publish = true, string name = Name) =>
        new(OwnerId, name, options, handEdits ?? new Dictionary<string, string?>(), publish);

    /// <summary>The package's <c>options.json</c>, as the operator keeps it beside its hand edits.</summary>
    private static JsonObject OptionsOf(string package) =>
        JsonNode.Parse(ByteEquivalenceFixtures.ReadText(Path.Combine(MigrationFixture.HandEditsOf(package), MigrationOptionsFile.FileName)))!.AsObject();

    /// <summary>The fixture's hand edits as the request carries them: each file's text by its path, a <c>.deleted</c> file as null.</summary>
    private static Dictionary<string, string?> HandEditsOf(string package)
    {
        var folder = MigrationFixture.HandEditsOf(package);
        var edits = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var path in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(folder, path).Replace(Path.DirectorySeparatorChar, '/');
            if (relative is "README.md" or "keys.json" or "strip-nodes.json" or MigrationOptionsFile.FileName)
                continue;
            if (relative.EndsWith(".deleted", StringComparison.Ordinal))
                edits[relative[..^".deleted".Length]] = null;
            else
                edits[relative] = ByteEquivalenceFixtures.ReadText(path);
        }

        return edits;
    }

    private static string[] Strings(JsonNode? node) => [.. node!.AsArray().Select(n => (string)n!)];

    private static string Text(byte[] bytes) => new UTF8Encoding(false, true).GetString(bytes);

    // ---- publish ------------------------------------------------------------------------------------------------------

    [Fact]
    public async Task ACleanPackage_IsPublishedAsTheOwnersNextVersion_RecordedAsAMigration_AndThePinMoves()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal(["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults"], answer.Select(p => p.Key));
        Assert.Equal(OwnerId, (string?)answer["owner"]);
        Assert.Equal(Name, (string?)answer["name"]);
        Assert.Equal("v2026.11.3", (string?)answer["oldVersion"]);
        Assert.Equal("v2026.12.1", (string?)answer["newVersion"]);
        Assert.Empty(Strings(answer["handEditsLeft"]));
        Assert.Contains(MigrationReport.OneMessageEach, Strings(answer["notices"]));

        // the stamp says it was migrated, the report says by whom, the migration report is stored in the version it names
        var (version, files, stamp) = Assert.Single(rig.Writes);
        Assert.Equal("v2026.12.1", version);
        Assert.Equal("v2026.11.3", stamp.MigratedFrom);
        Assert.Equal(V31PackagePublisher.ByOperatorMigration, (string?)answer["report"]!["publishedBy"]);
        Assert.Equal("published", (string?)answer["report"]!["outcome"]);
        var migration = JsonNode.Parse(Text(files.Single(f => f.Path == PackagePublish.MigrationReportFile).Bytes))!;
        Assert.Equal("v2026.11.3", (string?)migration["oldVersion"]);
        Assert.Equal("v2026.12.1", (string?)migration["newVersion"]);
        Assert.Equal(Name, (string?)JsonNode.Parse(Text(files.Single(f => f.Path == "manifest.json").Bytes))!["name"]);

        // the pin moves as the owner's package, with the table's conditional write alone (#1575, the final review)
        await rig.Writer.Received(1).SetLatestPointerAsync(Kind, Name, "v2026.12.1", Arg.Any<CancellationToken>());
        Assert.Equal([$"{Name}@v2026.12.1"], rig.PinWrites);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
        await rig.Ownership.Received(1).RecordAsync(OwnerId, Name, Arg.Any<CancellationToken>());

        // no options.json: the defaults, said
        Assert.Equal(MigrationOptionsFile.Defaults, (string?)answer["defaults"]);
        Assert.Equal("""{"renames":{},"whenEmpty":{},"folderFormats":{}}""", answer["options"]!.ToJsonString());
        Assert.True(JsonNode.DeepEquals(answer["options"], migration["options"]));
    }

    [Fact]
    public async Task NoMemberOrLogLine_CarriesInputOrProfileText()
    {
        var rig = new Rig();

        var answer = (await rig.RunAsync(Request())).ToJsonString();

        Assert.Equal(MigratePackage.Published, (string?)JsonNode.Parse(answer)!["outcome"]);
        foreach (var value in SnapshotTest.Profile.Values.Append("Stub reply"))
        {
            Assert.DoesNotContain(value, answer, StringComparison.Ordinal);
            Assert.DoesNotContain(value, rig.Log.Everything, StringComparison.Ordinal);
            Assert.DoesNotContain(value, rig.PublishLog.Everything, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task ADryRun_WouldPublish_AndWritesNothing()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request(publish: false));

        Assert.Equal(MigratePackage.WouldPublish, (string?)answer["outcome"]);
        Assert.Equal("v2026.12.1", (string?)answer["newVersion"]);
        Assert.Equal("published", (string?)answer["report"]!["outcome"]);
        rig.AssertNothingWritten();
        Assert.Empty(rig.Alerts.ReceivedCalls());
    }

    [Fact]
    public async Task TheOperatorsHandEdits_AreLaidOverTheMigration_AndThePackagePublishes()
    {
        var rig = new Rig("example-problem-list", "v2026.11.2");
        var edits = HandEditsOf("example-problem-list");
        Assert.Contains(edits, e => e.Value is null);

        var answer = await rig.RunAsync(Request(OptionsOf("example-problem-list"), edits));

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Null((string?)answer["defaults"]);
        Assert.Empty(Strings(answer["handEditsLeft"]));
        // the snapshot test is written anew over the edited package, so A10-011 is not said
        Assert.DoesNotContain("No snapshot test was written: hand edits remain.", Strings(answer["notices"]));
        var (_, files, _) = Assert.Single(rig.Writes);
        Assert.Equal(edits["snippets/sections/follow_up_plan.md"], Text(files.Single(f => f.Path == "snippets/sections/follow_up_plan.md").Bytes));
        Assert.DoesNotContain(files, f => f.Path == "nodes/sections/section_draft.md");
        Assert.Contains(files, f => f.Path == SnapshotTest.File);
        var migration = JsonNode.Parse(Text(files.Single(f => f.Path == PackagePublish.MigrationReportFile).Bytes))!;
        Assert.NotEmpty(Strings(migration["handEdits"]));
    }

    // ---- not migrated: nothing written --------------------------------------------------------------------------------

    [Fact]
    public async Task AHandEditLeft_IsNotMigrated_AndNothingIsWritten()
    {
        var rig = new Rig("example-problem-list", "v2026.11.2");

        var answer = await rig.RunAsync(Request(OptionsOf("example-problem-list")));

        var left = Strings(answer["handEditsLeft"]);
        Assert.NotEmpty(left);
        Assert.All(left, edit => Assert.StartsWith("Hand edit needed in ", edit, StringComparison.Ordinal));
        Assert.Equal(MigratePackage.NotMigrated + left[0], (string?)answer["outcome"]);
        Assert.Equal("v2026.11.2", (string?)answer["oldVersion"]);
        Assert.Null((string?)answer["newVersion"]);
        Assert.Null(answer["report"]);
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task APackagePastTheInstancesLimit_IsNotMigrated_WithA11001_ItsVersionAndPinAsTheyWere()
    {
        // B2 and comment 8: no max is guessed. The operator's edits leave the loops as they are, so publish refuses it.
        var rig = new Rig("example-nested-note", "v2026.11.2");
        var options = OptionsOf("example-nested-note");
        var (manifestJson, files) = ByteEquivalenceFixtures.ReadPackage("example-nested-note");
        var migrated = WorkflowPackageMigration30To31.Migrate(manifestJson, files, Migration31Options.FromJson(
            options, Types.Value.Registry, V31Job.Toolchain.Value.Current(), TestFormats.Catalog).Options!);
        var unchanged = new Dictionary<string, string?> { ["nodes/sections/index.json"] = migrated.Files["nodes/sections/index.json"] };

        foreach (var publish in new[] { true, false })
        {
            var answer = await rig.RunAsync(Request(options, unchanged, publish));

            var outcome = (string)answer["outcome"]!;
            Assert.StartsWith(MigratePackage.NotMigrated + "Up to ", outcome, StringComparison.Ordinal);
            V31Contract.AssertSentence(new SourceRefusal("A11-001", outcome[MigratePackage.NotMigrated.Length..], ""));
            Assert.Null((string?)answer["newVersion"]);
        }

        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task AHandEditWhoseFileIsNotAmongTheEdits_IsLeft_AndNothingIsWritten()
    {
        // Fix round 1, ruling (1): edge-unruled-whitespace has two hand edits, in nodes/follow_up_applies.md (the classifier's
        // question) and macros/problem_close.md (the instruction). The operator answers the first only: the second is left.
        const string package = "edge-unruled-whitespace";
        var rig = new Rig(package, "v2026.11.1");
        var options = OptionsOf(package);
        var all = HandEditsOf(package);
        var one = new Dictionary<string, string?> { ["nodes/follow_up_applies.md"] = all["nodes/follow_up_applies.md"] };

        var answer = await rig.RunAsync(Request(options, one));

        var left = Strings(answer["handEditsLeft"]);
        var edit = Assert.Single(left);
        Assert.StartsWith("Hand edit needed in macros/problem_close.md, ", edit, StringComparison.Ordinal);
        Assert.Equal(MigratePackage.NotMigrated + edit, (string?)answer["outcome"]);
        Assert.Null(answer["report"]);
        rig.AssertNothingWritten();

        // every file a hand edit names among the edits: it goes on, and publishes
        var published = await rig.RunAsync(Request(options, all));
        Assert.Equal(MigratePackage.Published, (string?)published["outcome"]);
        Assert.Empty(Strings(published["handEditsLeft"]));
        Assert.Single(rig.Writes);
    }

    [Fact]
    public async Task AFaultCountingTheMovedReadsOverTheHandEdits_IsNotMigrated_AsAMigrationFaultIs()
    {
        // #1549 (the final review): the count runs the checker over the operator's edits; a fault in it is answered, not
        // thrown (a 500 would leave the script's row unknown), with the sentence a fault in the migration gets.
        const string package = "edge-unruled-whitespace";
        var rig = new Rig(package, "v2026.11.1") { Recount = (_, _, _, _) => throw new InvalidOperationException("The checker faulted.") };

        var answer = await rig.RunAsync(Request(OptionsOf(package), HandEditsOf(package)));

        Assert.Equal(MigratePackage.NotMigrated + "The workflow couldn't be published because the engine failed. Tell the operator.", (string?)answer["outcome"]);
        V31Contract.AssertSentence(PackagePublishSentences.EngineFailed());
        Assert.Null((string?)answer["newVersion"]);
        Assert.Null(answer["report"]);
        Assert.Empty(Strings(answer["handEditsLeft"]));
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task AtTheConfiguredLimits_APackageOverTheDefaultButWithinThem_Publishes()
    {
        // Fix round 1, ruling (2): example-nested-note opens 120,814 instances (each loop's items stripped by a node of their
        // own since #1510), past the default 10,000. At a deployment's JobInstances of 200,000 the migration says no hand
        // edit for it, and the package publishes as migrated.
        var rig = new Rig("example-nested-note", "v2026.11.2")
        {
            Limits = new(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ConsultGeneration:JobInstances"] = "200000" })
                .Build()),
        };

        var answer = await rig.RunAsync(Request(OptionsOf("example-nested-note")));

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Empty(Strings(answer["handEditsLeft"]));
        var (_, files, _) = Assert.Single(rig.Writes);
        Assert.Contains(files, f => f.Path == SnapshotTest.File);

        // and with an edit given, the snapshot written anew publishes at the same limits
        var (manifestJson, sources) = ByteEquivalenceFixtures.ReadPackage("example-nested-note");
        var migrated = WorkflowPackageMigration30To31.Migrate(manifestJson, sources, Migration31Options.FromJson(
            OptionsOf("example-nested-note"), Types.Value.Registry, V31Job.Toolchain.Value.Current(), TestFormats.Catalog).Options! with
        {
            Limits = rig.Limits.PublishLimits,
        });
        var edited = await rig.RunAsync(Request(OptionsOf("example-nested-note"),
            new Dictionary<string, string?> { ["nodes/sections/index.json"] = migrated.Files["nodes/sections/index.json"] }));
        Assert.Equal(MigratePackage.Published, (string?)edited["outcome"]);
    }

    [Fact]
    public async Task TheStoredReportsWorstCaseNote_IsAtTheConfiguredLimits()
    {
        var unset = await new Rig().RunAsync(Request());
        Assert.DoesNotContain(Strings(unset["notices"]), n => n.Contains("in the worst case", StringComparison.Ordinal));

        var rig = new Rig
        {
            Limits = new(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConsultGeneration:MaxAgentCallsPerJob"] = "1",
                    ["ConsultGeneration:JobMinutes"] = "1",
                })
                .Build()),
        };

        var answer = await rig.RunAsync(Request());

        Assert.Contains(Strings(answer["notices"]), n => n.EndsWith("minutes in the worst case; this engine stops a job after 1 minutes.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task APublishRefusal_IsNotMigrated_WithItsFirstSentence_AndNothingIsWritten()
    {
        var rig = new Rig
        {
            Pipeline = (_, options) => Task.FromResult(new PublishOutcome(
                new PublishReport(Name, "v2026.12.1", false, null, options.PublishedBy, SourceHash.Of(new Dictionary<string, string>()),
                    null, null, [], [PackagePublishSentences.EngineFailed(nameof(InvalidOperationException))], [], []),
                [], null, null, [])),
        };

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.NotMigrated + PackagePublishSentences.EngineFailed().Sentence, (string?)answer["outcome"]);
        Assert.Equal("refused", (string?)answer["report"]!["outcome"]);
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task APackageAt31Already_IsNotMigrated_WithASentenceSayingSo()
    {
        // an idempotent rerun: the pin names the 31 version the last run published
        var rig = new Rig();
        rig.Stored(new WorkflowPackageSource($"{Name}@v2026.12.1", 31, "{\"specVersion\": 31}", new Dictionary<string, string>(), null));

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.NotMigrated + "The package is already at specVersion 31.", (string?)answer["outcome"]);
        Assert.Equal("v2026.12.1", (string?)answer["oldVersion"]);
        rig.AssertNothingWritten();
    }

    [Theory]
    [InlineData(Name, "acct-0123456789ab-other")]
    [InlineData("general", "general")]
    public async Task APackageThePinDoesNotName_OrNoAccountPackage_IsNotMigrated_AndNothingIsRead(string pinned, string name)
    {
        var rig = new Rig();
        rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef(pinned, "latest"));

        var answer = await rig.RunAsync(Request(name: name));

        var outcome = (string)answer["outcome"]!;
        Assert.Equal(MigratePackage.NotMigrated + PackagePublishSentences.NotTheActivePackage(name), outcome);
        V31Contract.AssertSentence(new SourceRefusal("A11-016", outcome[MigratePackage.NotMigrated.Length..], ""));
        Assert.Empty(rig.Sources.ReceivedCalls());
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task OptionsItCannotRead_AreNotMigrated_WithTheirSentence()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request(new JsonObject { ["renames"] = new JsonObject(), ["whenEmpty"] = new JsonObject() }));

        Assert.Equal(MigratePackage.NotMigrated + "options.json must give folderFormats as an object whose values are text; write {} for none.", (string?)answer["outcome"]);
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task AStoredPackageThatCannotBeRead_IsNotMigrated_TheFaultLoggedByItsType()
    {
        var rig = new Rig();
        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
            .Returns<WorkflowPackageSource>(_ => throw new InvalidOperationException("a blob for Margaret Okafor"));

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.NotMigrated + PackagePublishSentences.EngineFailed().Sentence, (string?)answer["outcome"]);
        Assert.Contains(nameof(InvalidOperationException), rig.Log.Everything, StringComparison.Ordinal);
        Assert.DoesNotContain("Margaret Okafor", rig.Log.Everything, StringComparison.Ordinal);
        rig.AssertNothingWritten();
    }

    // ---- the first publish's pin move (#1575, the final review) ------------------------------------------------------

    [Theory]
    [InlineData("acct-0123456789ab-letters@v2026.11.2")] // the owner picked another version
    [InlineData("acct-0123456789ab-other@v2026.12.1")] // or another package
    [InlineData(null)] // or cleared the pin
    public async Task AFirstPublish_WhosePinChangesWhileItIsPublished_LeavesItAlone_AndSaysPinChanged(string? picked)
    {
        var rig = new Rig();
        // the owner changes the pin just after the run read it with its ETag, before the publish moves it
        rig.AfterVersionedRead = () =>
        {
            rig.Owner(picked);
            return Task.CompletedTask;
        };

        var answer = await rig.RunAsync(Request());

        // the version is published and the latest pointer moved; the pin is left as the owner left it
        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal(
            ["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults", "pin"],
            answer.Select(p => p.Key));
        Assert.Equal("v2026.11.3", (string?)answer["oldVersion"]);
        Assert.Equal("v2026.12.1", (string?)answer["newVersion"]);
        Assert.Equal(picked, (string?)answer["pin"]);
        var (version, _, stamp) = Assert.Single(rig.Writes);
        Assert.Equal("v2026.12.1", version);
        Assert.Equal("v2026.11.3", stamp.MigratedFrom);
        Assert.Equal("v2026.12.1", rig.Latest);
        Assert.Equal(picked, rig.StoredPin);
        Assert.Empty(rig.PinWrites);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
    }

    [Fact]
    public async Task AFirstPublish_WhosePinWriteAnswerWasLost_IsPublished()
    {
        // the write is made, and its answer is a 412 (a retry that met its own write): the pin is read again, found moved
        var rig = new Rig { LoseTheNextWritesAnswer = true };

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal("v2026.12.1", (string?)answer["newVersion"]);
        Assert.False(answer.ContainsKey("pin"));
        Assert.Equal([$"{Name}@v2026.12.1"], rig.PinWrites);
        Assert.Equal($"{Name}@v2026.12.1", rig.StoredPin);
    }

    [Fact]
    public async Task AFirstPublish_ReadsThePinWithItsETag_BeforeItResolvesIt()
    {
        // a change made after the pin was resolved is caught too: the ETag is read first
        var rig = new Rig();
        rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(_ =>
        {
            rig.Owner($"{Name}@v2026.11.2");
            return new WorkflowPackageRef(Name, "v2026.11.3");
        });

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal($"{Name}@v2026.11.2", (string?)answer["pin"]);
        Assert.Equal($"{Name}@v2026.11.2", rig.StoredPin);
        Assert.Empty(rig.PinWrites);
    }

    // ---- a rerun after a fault (#1549, ruling 13, D13) ------------------------------------------------------------------

    private static string Hash(char digit) => "sha256:" + new string(digit, 64);

    /// <summary>
    /// A first run whose pin move faults (#1549, D13): the version is stamped and the latest pointer names it, then the
    /// account settings throw on the pin's write and the call throws (the route's 500, the script's <c>unknown</c> row).
    /// Then the settings store answers again and the calls so far are forgotten. The version published.
    /// </summary>
    private static async Task<string> APublishWhosePinMoveFaults(Rig rig, MigratePackageRequest? request = null)
    {
        rig.FaultTheNextWrite = new RequestFailedException(503, "The account settings could not be written.");

        await Assert.ThrowsAsync<RequestFailedException>(() => rig.RunAsync(request ?? Request()));

        var (version, _, stamp) = Assert.Single(rig.Writes);
        Assert.Equal("v2026.12.1", version);
        Assert.Equal("v2026.11.3", stamp.MigratedFrom);
        Assert.Equal(version, rig.Latest);
        Assert.Empty(rig.PinWrites);
        foreach (var substitute in new object[] { rig.Registry, rig.Writer, rig.Settings, rig.Ownership, rig.Alerts })
            substitute.ClearReceivedCalls();
        return version;
    }

    [Fact]
    public async Task ARerunAfterAPinMoveFault_MovesThePinToTheVersionAlreadyPublished_AndPublishesNothing()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal(["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults"], answer.Select(p => p.Key));
        Assert.Equal("v2026.11.3", (string?)answer["oldVersion"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Empty(Strings(answer["handEditsLeft"]));

        // nothing published again: no write, no new version, the pointer as it was; the pin moves to the version
        Assert.Single(rig.Writes);
        await rig.Registry.DidNotReceiveWithAnyArgs().WriteAsync(default, default!, default!, default!, default!, default);
        await rig.Writer.DidNotReceiveWithAnyArgs().SetLatestPointerAsync(default, default!, default!, default);
        await rig.Ownership.DidNotReceiveWithAnyArgs().RecordAsync(default!, default!, default);
        // #1575 (D7): with the table's conditional write alone
        Assert.Equal([$"{Name}@{version}"], rig.PinWrites);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);

        // the answer is the publish's, as the version stores it: its notices and choices, its publish report
        var (_, files, _) = rig.Writes[0];
        var migration = JsonNode.Parse(Text(files.Single(f => f.Path == PackagePublish.MigrationReportFile).Bytes))!;
        Assert.Contains(MigrationReport.OneMessageEach, Strings(answer["notices"]));
        Assert.Equal(Strings(migration["notices"]), Strings(answer["notices"]));
        Assert.True(JsonNode.DeepEquals(migration["options"], answer["options"]));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(Text(files.Single(f => f.Path == PublishReport.FileName).Bytes)), answer["report"]));
        Assert.Equal(version, (string?)answer["report"]!["package"]!["version"]);
        Assert.Equal(MigrationOptionsFile.Defaults, (string?)answer["defaults"]);
    }

    [Theory]
    [InlineData("v2026.12.1", "v2026.11.2", "v2026.12.2")] // another version's migration
    [InlineData("v2026.12.1", null, "v2026.12.2")] // a hand publish: no migratedFrom
    [InlineData("v2026.11.3", "v2026.11.3", "v2026.12.1")] // the pinned version itself, whatever its stamp says
    public async Task ALatestVersionMigratedFromAnotherVersion_OrPublishedByHand_IsNotTaken(string latest, string? migratedFrom, string published)
    {
        var rig = new Rig { Latest = latest };
        rig.Placed[(latest, PublishedStamp.FileName)] = new PublishedStamp(Hash('a'), Hash('b'), migratedFrom).ToJson();

        var answer = await rig.RunAsync(Request());

        // migrated and published as before, as the next version; the pin moves only to it
        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal(published, (string?)answer["newVersion"]);
        var (version, _, stamp) = Assert.Single(rig.Writes);
        Assert.Equal(published, version);
        Assert.Equal("v2026.11.3", stamp.MigratedFrom);
        await rig.Writer.Received(1).SetLatestPointerAsync(Kind, Name, published, Arg.Any<CancellationToken>());
        Assert.Equal([$"{Name}@{published}"], rig.PinWrites);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
    }

    [Theory]
    [InlineData("{\"specVersion\":30,\"migratedFrom\":\"v2026.11.3\"}")] // a 5–30 stamp that names the pinned version
    [InlineData("{\"specVersion\":31,\"resolveHash\":\"sha256:x\",\"lockHash\":\"sha256:y\",\"migratedFrom\":\"v2026.11.3\"}")] // not a 31 stamp: its hashes are not hashes
    [InlineData(null)] // no stamp: a folder the engine does not load
    public async Task ALatestVersionWithNo31Stamp_IsNotTaken(string? stamp)
    {
        // #1549 (D13; Task C5's review): only a 31 stamp (PublishedStamp.TryRead) is read for migratedFrom
        var rig = new Rig { Latest = "v2026.12.1" };
        if (stamp != null)
            rig.Placed[("v2026.12.1", PublishedStamp.FileName)] = stamp;

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal("v2026.12.2", (string?)answer["newVersion"]);
        var (version, _, written) = Assert.Single(rig.Writes);
        Assert.Equal("v2026.12.2", version);
        Assert.Equal("v2026.11.3", written.MigratedFrom);
        Assert.Equal([$"{Name}@v2026.12.2"], rig.PinWrites);
    }

    // ---- where a read moved to its own paragraph (#1549, ruling 4, D14) ----------------------------------------------

    private const string MovedPackage = "edge-unruled-whitespace";
    private const string MovedFile = "snippets/clinic_line.md";

    /// <summary>The migrated snippet as the migration wrote it: its header, then <c>Seen at: </c>, a blank line and the read.</summary>
    private static string MigratedClinicLine() =>
        ByteEquivalenceFixtures.ReadText(Path.Combine(ByteEquivalenceFixtures.Root, "migrated", MovedPackage, "snippets", "clinic_line.md"));

    [Fact]
    public async Task APackageWhoseReadsMoved_AnswersTheirFiles()
    {
        var rig = new Rig(MovedPackage, "v2026.11.1");
        var options = OptionsOf(MovedPackage);
        var all = HandEditsOf(MovedPackage);

        // a dry run, last member after the others
        var dry = await rig.RunAsync(Request(options, all, publish: false));
        Assert.Equal(MigratePackage.WouldPublish, (string?)dry["outcome"]);
        Assert.Equal("movedReads", dry.Last().Key);
        Assert.Equal([MovedFile], Strings(dry["movedReads"]));

        // a publish
        var published = await rig.RunAsync(Request(options, all));
        Assert.Equal(MigratePackage.Published, (string?)published["outcome"]);
        Assert.Equal([MovedFile], Strings(published["movedReads"]));

        // a hand edit left: not migrated, and the files are still said
        var left = await new Rig(MovedPackage, "v2026.11.1").RunAsync(Request(options, new Dictionary<string, string?> { ["nodes/follow_up_applies.md"] = all["nodes/follow_up_applies.md"] }));
        Assert.StartsWith(MigratePackage.NotMigrated, (string?)left["outcome"], StringComparison.Ordinal);
        Assert.Equal("movedReads", left.Last().Key);
        Assert.Equal([MovedFile], Strings(left["movedReads"]));
    }

    [Fact]
    public async Task AccountNoticesComeBeforeMovedReads()
    {
        var rig = new Rig(MovedPackage, "v2026.11.1");
        rig.Profile(signature: "Dr A. Sample\nSample Oncology Clinic\nMargaret Okafor Unit");

        var answer = await rig.RunAsync(Request(OptionsOf(MovedPackage), HandEditsOf(MovedPackage), publish: false));

        Assert.Equal(["accountNotices", "movedReads"], answer.Select(p => p.Key).TakeLast(2));
    }

    [Fact]
    public async Task APackageWithNoMovedRead_HasNoSuchMember()
    {
        var rig = new Rig();

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.False(answer.ContainsKey("movedReads"));
    }

    [Fact]
    public async Task AFileTheOperatorsHandEditRewrote_IsNamedOnlyIfItsReadIsStillSeparated()
    {
        var options = OptionsOf(MovedPackage);

        // rewritten with its text and its separating blank line as the migration wrote them (an edit of the header only): named
        var kept = HandEditsOf(MovedPackage);
        kept[MovedFile] = MigratedClinicLine().Replace("Clinic line", "Where the patient was seen");
        var keeping = await new Rig(MovedPackage, "v2026.11.1").RunAsync(Request(options, kept, publish: false));
        Assert.Equal(MigratePackage.WouldPublish, (string?)keeping["outcome"]);
        Assert.Equal([MovedFile], Strings(keeping["movedReads"]));

        // rewritten to the read alone: nothing beside it, so nothing moved
        var alone = HandEditsOf(MovedPackage);
        alone[MovedFile] = MigratedClinicLine().Replace("Seen at: \n\n", "");
        Assert.NotEqual(kept[MovedFile], alone[MovedFile]);
        var aloneAnswer = await new Rig(MovedPackage, "v2026.11.1").RunAsync(Request(options, alone, publish: false));
        Assert.Equal(MigratePackage.WouldPublish, (string?)aloneAnswer["outcome"]);
        Assert.False(aloneAnswer.ContainsKey("movedReads"));

        // the file deleted: not named
        var deleted = HandEditsOf(MovedPackage);
        deleted[MovedFile] = null;
        var gone = await new Rig(MovedPackage, "v2026.11.1").RunAsync(Request(options, deleted, publish: false));
        Assert.False(gone.ContainsKey("movedReads"), (string?)gone["outcome"]);
    }

    [Fact]
    public async Task ARerunAfterAPinMoveFault_SaysTheFilesTheStoredNoticesName()
    {
        var rig = new Rig(MovedPackage);
        var request = Request(OptionsOf(MovedPackage), HandEditsOf(MovedPackage));
        await APublishWhosePinMoveFaults(rig, request);

        var answer = await rig.RunAsync(request);

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal([MovedFile], Strings(answer["movedReads"]));
    }

    [Fact]
    public async Task AStorageFaultInThePublish_IsNotCaught()
    {
        // ruling 13: the route answers 500 (the exception reaches the host), so the script records the row unknown
        var writing = new Rig();
        writing.Registry.WriteAsync(default, default!, default!, default!, default!, default)
            .ThrowsAsyncForAnyArgs(new RequestFailedException(503, "The registry could not be written."));
        var reading = new Rig();
        reading.Writer.ReadLatestVersionAsync(default, default!, default).ThrowsAsyncForAnyArgs(new RequestFailedException(503, "The latest pointer could not be read."));

        foreach (var rig in new[] { writing, reading })
        {
            await Assert.ThrowsAsync<RequestFailedException>(() => new Route(rig).PostAsync(Body(publish: true)));
            await rig.Writer.DidNotReceiveWithAnyArgs().SetLatestPointerAsync(default, default!, default!, default);
            await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
        }
    }

    [Fact]
    public async Task ADryRun_OverAPackageAlreadyPublished_SaysWouldPublish_ThatVersion_AndWritesNothing()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);

        var answer = await rig.RunAsync(Request(publish: false));

        Assert.Equal(MigratePackage.WouldPublish, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Equal("published", (string?)answer["report"]!["outcome"]);
        Assert.Single(rig.Writes);
        await rig.Registry.DidNotReceiveWithAnyArgs().WriteAsync(default, default!, default!, default!, default!, default);
        await rig.Writer.DidNotReceiveWithAnyArgs().SetLatestPointerAsync(default, default!, default!, default);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveIfUnchangedAsync(default!, default!, default!, default!, default!, default);
        await rig.Ownership.DidNotReceiveWithAnyArgs().RecordAsync(default!, default!, default);
        Assert.Empty(rig.Alerts.ReceivedCalls());
    }

    // ---- a rerun moves the pin only while it is the version migrated from (#1575, ruling 3, D7) ----------------------

    private const string PinKey = WorkflowPackagePinResolver.PackagePinSettingKey;

    /// <summary>The rerun wrote nothing: the first run's version alone, no pointer set, no pin moved, nothing recorded.</summary>
    private static async Task AssertNothingWrittenByTheRerun(Rig rig)
    {
        Assert.Single(rig.Writes);
        await rig.Registry.DidNotReceiveWithAnyArgs().WriteAsync(default, default!, default!, default!, default!, default);
        await rig.Writer.DidNotReceiveWithAnyArgs().SetLatestPointerAsync(default, default!, default!, default);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
        await rig.Ownership.DidNotReceiveWithAnyArgs().RecordAsync(default!, default!, default);
        Assert.Empty(rig.PinWrites);
    }

    [Fact]
    public async Task ARerun_MovesThePin_OnlyWhileItIsTheVersionMigratedFrom()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        Assert.Equal($"{Name}@v2026.11.3", rig.StoredPin);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.False(answer.ContainsKey("pin"));
        Assert.Equal($"{Name}@{version}", rig.StoredPin);
        Assert.Equal([$"{Name}@{version}"], rig.PinWrites);
        await rig.Settings.Received(1).SaveIfUnchangedAsync(OwnerId, PinKey, $"{Name}@{version}", "text/plain", Arg.Any<string>(), Arg.Any<CancellationToken>());
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveAsync(default!, default!, default!, default!, default);
    }

    [Fact]
    public async Task ARerun_WhosePinTheOwnerChanged_LeavesItAlone_AndSaysPinChanged()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        // the run resolves the pin to the version migrated from; by the conditional read the owner has picked another
        rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(_ =>
        {
            rig.Owner($"{Name}@v2026.11.2");
            return new WorkflowPackageRef(Name, "v2026.11.3");
        });

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal(
            ["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults", "pin"],
            answer.Select(p => p.Key));
        Assert.Equal("v2026.11.3", (string?)answer["oldVersion"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Equal($"{Name}@v2026.11.2", (string?)answer["pin"]);
        Assert.Equal($"{Name}@v2026.11.2", rig.StoredPin);
        await AssertNothingWrittenByTheRerun(rig);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveIfUnchangedAsync(default!, default!, default!, default!, default!, default);
    }

    [Fact]
    public async Task ARerun_WhosePinChangesBetweenTheReadAndTheWrite_LeavesItAlone()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        // the owner picks another package just after the rerun read the pin with its ETag
        rig.AfterVersionedRead = () =>
        {
            rig.Owner("general@latest");
            return Task.CompletedTask;
        };

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Equal("general@latest", (string?)answer["pin"]);
        Assert.Equal("pin", answer.Last().Key);
        Assert.Equal("general@latest", rig.StoredPin);
        await AssertNothingWrittenByTheRerun(rig);
    }

    [Fact]
    public async Task ARerun_WhoseWriteAnswerWasLost_IsPublished()
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        rig.LoseTheNextWritesAnswer = true;

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.False(answer.ContainsKey("pin"));
        Assert.Equal($"{Name}@{version}", rig.StoredPin);
        Assert.Equal([$"{Name}@{version}"], rig.PinWrites);
    }

    [Fact]
    public async Task ADryRunRerun_WritesNothing_AndSaysWhatItWouldDo()
    {
        var exact = new Rig();
        var version = await APublishWhosePinMoveFaults(exact);

        var would = await exact.RunAsync(Request(publish: false));

        Assert.Equal(MigratePackage.WouldPublish, (string?)would["outcome"]);
        Assert.Equal(version, (string?)would["newVersion"]);
        Assert.False(would.ContainsKey("pin"));
        Assert.Equal($"{Name}@v2026.11.3", exact.StoredPin);
        await AssertNothingWrittenByTheRerun(exact);
        await exact.Settings.DidNotReceiveWithAnyArgs().SaveIfUnchangedAsync(default!, default!, default!, default!, default!, default);

        var changed = new Rig();
        await APublishWhosePinMoveFaults(changed);
        changed.Owner($"{Name}@v2026.11.2");

        var left = await changed.RunAsync(Request(publish: false));

        Assert.Equal(MigratePackage.PinChanged, (string?)left["outcome"]);
        Assert.Equal(version, (string?)left["newVersion"]);
        Assert.Equal($"{Name}@v2026.11.2", (string?)left["pin"]);
        Assert.Equal($"{Name}@v2026.11.2", changed.StoredPin);
        await AssertNothingWrittenByTheRerun(changed);
        await changed.Settings.DidNotReceiveWithAnyArgs().SaveIfUnchangedAsync(default!, default!, default!, default!, default!, default);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ARerun_WhosePinIsAlreadyThe31Version_IsPublished_AndNothingIsWritten(bool publish)
    {
        // the run resolves the pin to the version migrated from; by the conditional read it is already the 31 version
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(_ =>
        {
            rig.Owner($"{Name}@{version}");
            return new WorkflowPackageRef(Name, "v2026.11.3");
        });

        var answer = await rig.RunAsync(Request(publish: publish));

        Assert.Equal(publish ? MigratePackage.Published : MigratePackage.WouldPublish, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.False(answer.ContainsKey("pin"));
        Assert.Equal($"{Name}@{version}", rig.StoredPin);
        await AssertNothingWrittenByTheRerun(rig);
        await rig.Settings.DidNotReceiveWithAnyArgs().SaveIfUnchangedAsync(default!, default!, default!, default!, default!, default);
    }

    [Theory]
    [InlineData(false)] // gone by the conditional read
    [InlineData(true)] // deleted between the read and the write
    public async Task ARerun_WhosePinIsGone_LeavesItAlone_AndSaysPinChanged(bool betweenTheReadAndTheWrite)
    {
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        if (betweenTheReadAndTheWrite)
        {
            rig.AfterVersionedRead = () =>
            {
                rig.Owner(null);
                return Task.CompletedTask;
            };
        }
        else
        {
            rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(_ =>
            {
                rig.Owner(null);
                return new WorkflowPackageRef(Name, "v2026.11.3");
            });
        }

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Equal("pin", answer.Last().Key);
        Assert.Null(answer["pin"]);
        Assert.Null(rig.StoredPin);
        await AssertNothingWrittenByTheRerun(rig);
    }

    [Theory]
    [InlineData(Name + "@latest")]
    [InlineData(Name)]
    public async Task TheConditionalMove_LeavesAPinThatIsNotExactAlone(string pin)
    {
        // the conditional move's own rule: a pin that isn't exact is never moved. The full path doesn't bring one here (the
        // resolver is stubbed to the version migrated from): the real resolver reads name@latest through the latest pointer,
        // already the 31 version, so the package reads as already at 31; and a name alone isn't a pin it reads (#1578)
        var rig = new Rig();
        var version = await APublishWhosePinMoveFaults(rig);
        rig.Owner(pin);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.PinChanged, (string?)answer["outcome"]);
        Assert.Equal(version, (string?)answer["newVersion"]);
        Assert.Equal(pin, (string?)answer["pin"]);
        Assert.Equal(pin, rig.StoredPin);
        await AssertNothingWrittenByTheRerun(rig);
    }

    // ---- the owner's account: a signature or a closing of several lines (#1543, ruling 2, D9) --------------------------

    private const string ThreeLines = "Dr A. Sample\nInternal Medicine\nSample Oncology Clinic";

    [Fact]
    public async Task AnOwnerWhoseChosenSignatureHasSeveralLines_IsTold()
    {
        var rig = new Rig();
        rig.Profile(signature: ThreeLines);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.Equal("accountNotices", answer.Last().Key);
        var notice = Assert.Single(Strings(answer["accountNotices"]));
        Assert.Equal("Your signature has 3 lines. From specVersion 31, end each line with \\, or leave a blank line between them.", notice);
        V31Contract.AssertSentence(new SourceRefusal("A11-018", notice, ""));

        // the sentence and its count only: no line of the signature is answered or logged
        foreach (var line in ThreeLines.Split('\n'))
        {
            Assert.DoesNotContain(line, answer.ToJsonString(), StringComparison.Ordinal);
            Assert.DoesNotContain(line, rig.Log.Everything, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task AnOwnerWhoseClosingHasSeveralLines_IsTold()
    {
        var rig = new Rig();
        rig.Profile(signature: ThreeLines, closing: "Kind regards,\nThe Sample Oncology Clinic team");

        var answer = await rig.RunAsync(Request());

        var notices = Strings(answer["accountNotices"]);
        Assert.Equal(2, notices.Length);
        Assert.Equal("Your closing has 2 lines. From specVersion 31, end each line with \\, or leave a blank line between them.", notices[1]);
        V31Contract.AssertSentence(new SourceRefusal("A11-019", notices[1], ""));
        Assert.DoesNotContain("Kind regards", answer.ToJsonString(), StringComparison.Ordinal);
        Assert.DoesNotContain("Kind regards", rig.Log.Everything, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Dr A. Sample")]
    [InlineData("Dr A. Sample\n")]
    [InlineData("Dr A. Sample\n\nInternal Medicine\n\nSample Oncology Clinic")]
    [InlineData("Dr A. Sample\\\nInternal Medicine\\\nSample Oncology Clinic")]
    [InlineData("Dr A. Sample\\\r\nInternal Medicine\\\r\nSample Oncology Clinic\r\n")]
    public async Task ASignatureThatNeedsNoChange_IsNotTold(string text)
    {
        // Review Focus 5: one line, a trailing line ending, blank lines between, a \ at each line's end (\r\n too)
        var rig = new Rig();
        rig.Profile(signature: text, closing: text);

        var answer = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.Published, (string?)answer["outcome"]);
        Assert.False(answer.ContainsKey("accountNotices"));
    }

    [Fact]
    public async Task ABlockThatIsNotTheChosenOne_IsNotCounted()
    {
        var rig = new Rig();
        rig.Profile(signature: "Dr A. Sample", other: ThreeLines);

        Assert.False((await rig.RunAsync(Request())).ContainsKey("accountNotices"));

        rig.Profile(signature: "Dr A. Sample\nInternal Medicine", other: ThreeLines);

        var notice = Assert.Single(Strings((await rig.RunAsync(Request()))["accountNotices"]));
        Assert.StartsWith("Your signature has 2 lines.", notice, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheNotice_IsSaidInADryRunToo()
    {
        var rig = new Rig();
        rig.Profile(signature: ThreeLines);

        var answer = await rig.RunAsync(Request(publish: false));

        Assert.Equal(MigratePackage.WouldPublish, (string?)answer["outcome"]);
        Assert.StartsWith("Your signature has 3 lines.", Assert.Single(Strings(answer["accountNotices"])), StringComparison.Ordinal);
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task TheNotice_IsSaidForEveryAnswer_ThePinsOtherPackageAndAnUnreadablePackageToo()
    {
        // it is about the account, not the package (#1543, the final review, finding 3): the account is read before the pin
        // and the package, so a package left at 30, a pin that names another package (A11-016) and a package that cannot
        // be read (A11-007) are each told it
        var rig = new Rig();
        rig.Profile(signature: ThreeLines);

        var refused = await rig.RunAsync(Request(new JsonObject { ["renames"] = new JsonObject(), ["whenEmpty"] = new JsonObject() }));

        Assert.StartsWith(MigratePackage.NotMigrated, (string)refused["outcome"]!, StringComparison.Ordinal);
        Assert.Single(Strings(refused["accountNotices"]));

        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
            .Returns<WorkflowPackageSource>(_ => throw new InvalidOperationException());

        var failed = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.NotMigrated + PackagePublishSentences.EngineFailed().Sentence, (string?)failed["outcome"]);
        Assert.Equal("accountNotices", failed.Last().Key);
        Assert.StartsWith("Your signature has 3 lines.", Assert.Single(Strings(failed["accountNotices"])), StringComparison.Ordinal);

        rig.Pins.ResolvePinAsync(OwnerId, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef("acct-0123456789ab-other", "v2026.12.1"));

        var other = await rig.RunAsync(Request());

        Assert.Equal(MigratePackage.NotMigrated + PackagePublishSentences.NotTheActivePackage(Name), (string?)other["outcome"]);
        Assert.StartsWith("Your signature has 3 lines.", Assert.Single(Strings(other["accountNotices"])), StringComparison.Ordinal);
        rig.AssertNothingWritten();
    }

    // ---- the list -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task TheList_IsEveryAccountsActiveAccountPackageBelow31()
    {
        var rig = new Rig();
        const string At31 = "11111111111111111111111111111111", OnGeneral = "22222222222222222222222222222222", Unread = "33333333333333333333333333333333";
        rig.Accounts.ListAsync(Arg.Any<CancellationToken>()).Returns(
            [new AccountSummary(OwnerId, "Active"), new AccountSummary(At31, "Active"), new AccountSummary(OnGeneral, "Active"), new AccountSummary(Unread, "Active")]);
        rig.Pins.ResolvePinAsync(At31, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef("acct-111111111111-letters", "v2026.12.1"));
        rig.Pins.ResolvePinAsync(OnGeneral, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef("general", "latest"));
        rig.Pins.ResolvePinAsync(Unread, Arg.Any<CancellationToken>()).Returns<WorkflowPackageRef>(_ => throw new InvalidOperationException());
        var (manifestJson, files) = ByteEquivalenceFixtures.ReadPackage("example-two-documents");
        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(call => ((WorkflowPackageRef)call[0]).Name switch
        {
            Name => new WorkflowPackageSource($"{Name}@v2026.11.3", 30, manifestJson, files, TestFormats.Catalog),
            "general" => new WorkflowPackageSource("general@v2026.11.1", 30, manifestJson, files, TestFormats.Catalog),
            _ => new WorkflowPackageSource("acct-111111111111-letters@v2026.12.1", 31, "{\"specVersion\": 31}", new Dictionary<string, string>(), null),
        });

        var (packages, notRead) = await rig.Operation().ListAsync(CancellationToken.None);

        Assert.Equal([new AccountPackageBelow31(OwnerId, Name, "v2026.11.3", 30, null, "v2026.11.3")], packages);
        Assert.Equal(1, notRead);
    }

    [Fact]
    public async Task TheList_HoldsA5Package_AtItsVersion()
    {
        // #1571: the oldest version the 5–30 reader reads is listed as a 30 one is
        var rig = new Rig(version: "v2026.08.1");
        rig.Accounts.ListAsync(Arg.Any<CancellationToken>()).Returns([new AccountSummary(OwnerId, "Active")]);
        var manifest = V5Fixtures.Manifest();
        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(new WorkflowPackageSource(
            $"{Name}@v2026.08.1", 5, System.Text.Json.JsonSerializer.Serialize(manifest, WorkflowPackageManifestJson.WriteOptions), V5Fixtures.Files(manifest), null));

        var (packages, notRead) = await rig.Operation().ListAsync(CancellationToken.None);

        Assert.Equal([new AccountPackageBelow31(OwnerId, Name, "v2026.08.1", 5, null, "v2026.08.1")], packages);
        Assert.Equal(0, notRead);
    }

    [Fact]
    public async Task TheList_GivesEachRowsPinAndLatest()
    {
        var rig = new Rig();
        const string Exact = "11111111111111111111111111111111", Unset = "22222222222222222222222222222222";
        rig.Accounts.ListAsync(Arg.Any<CancellationToken>()).Returns(
            [new AccountSummary(OwnerId, "Active"), new AccountSummary(Exact, "Active"), new AccountSummary(Unset, "Active")]);
        // three accounts on the one package: one pinned at latest, one at the exact version, one with no setting (the default)
        rig.Pins.ResolvePinAsync(Exact, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef(Name, "v2026.11.2"));
        rig.Pins.ResolvePinAsync(Unset, Arg.Any<CancellationToken>()).Returns(new WorkflowPackageRef(Name, "v2026.11.2"));
        rig.Settings.GetAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, Arg.Any<CancellationToken>())
            .Returns(new AccountSetting(WorkflowPackagePinResolver.PackagePinSettingKey, $"{Name}@latest", "text/plain", Now));
        rig.Settings.GetAsync(Exact, WorkflowPackagePinResolver.PackagePinSettingKey, Arg.Any<CancellationToken>())
            .Returns(new AccountSetting(WorkflowPackagePinResolver.PackagePinSettingKey, $"{Name}@v2026.11.2", "text/plain", Now));
        var (manifestJson, files) = ByteEquivalenceFixtures.ReadPackage("example-two-documents");
        rig.Sources.ReadSourceAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>()).Returns(call =>
            new WorkflowPackageSource(
                $"{Name}@{(((WorkflowPackageRef)call[0]).IsLatest ? "v2026.11.3" : ((WorkflowPackageRef)call[0]).Version)}",
                30, manifestJson, files, TestFormats.Catalog));

        var (packages, notRead) = await rig.Operation().ListAsync(CancellationToken.None);

        Assert.Equal(
            [
                new AccountPackageBelow31(OwnerId, Name, "v2026.11.3", 30, $"{Name}@latest", "v2026.11.3"),
                new AccountPackageBelow31(Exact, Name, "v2026.11.2", 30, $"{Name}@v2026.11.2", "v2026.11.3"),
                new AccountPackageBelow31(Unset, Name, "v2026.11.2", 30, null, "v2026.11.3"),
            ],
            packages);
        Assert.Equal(0, notRead);

        var listed = await new Route(rig).GetAsync();
        var rows = JsonNode.Parse(FakeHttp.TextOf(listed))!["packages"]!.AsArray();
        Assert.Equal(
            $$"""{"owner":"{{OwnerId}}","name":"{{Name}}","version":"v2026.11.3","specVersion":30,"pin":"{{Name}}@latest","latest":"v2026.11.3"}""",
            rows[0]!.ToJsonString());
        // an account with no setting: pin written, as JSON null
        Assert.True(rows[2]!.AsObject().TryGetPropertyValue("pin", out var none) && none is null);
    }

    // ---- the route ----------------------------------------------------------------------------------------------------

    private sealed class Route(Rig rig)
    {
        public AppAccount? SignedIn { get; set; } = AdminDrainTests.Admin.Account(OperatorId);

        private AdminMigratePackage Functions()
        {
            var authorizer = Substitute.For<IAccountAuthorizer>();
            authorizer.AuthorizeAsync(Arg.Any<HttpRequestData>(), Arg.Any<CancellationToken>()).Returns(_ => SignedIn);
            return new AdminMigratePackage(
                authorizer, SpecVersionAdmissionTests.With(null), rig.Operation(), NullLogger<AdminMigratePackage>.Instance,
                new HashSet<string>(StringComparer.Ordinal) { OperatorId });
        }

        public Task<HttpResponseData> PostAsync(string body) =>
            Functions().MigrateAsync(FakeHttp.Request("POST", body, new Uri("https://api.example.test/api/Operator/MigratePackage")));

        public Task<HttpResponseData> GetAsync() =>
            Functions().ListAsync(FakeHttp.Request("GET", null, new Uri("https://api.example.test/api/Operator/MigratePackage")));
    }

    private static string Body(bool publish = false) =>
        new JsonObject { ["owner"] = OwnerId, ["name"] = Name, ["options"] = null, ["handEdits"] = new JsonObject(), ["publish"] = publish }.ToJsonString();

    [Fact]
    public async Task TheRoute_AnswersTheOperatorWithTheOutcome()
    {
        var rig = new Rig();
        rig.Accounts.ListAsync(Arg.Any<CancellationToken>()).Returns([new AccountSummary(OwnerId, "Active")]);
        var route = new Route(rig);

        var posted = await route.PostAsync(Body());
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(MigratePackage.WouldPublish, (string?)JsonNode.Parse(FakeHttp.TextOf(posted))!["outcome"]);
        Assert.Contains("no-store", posted.Headers.GetValues("Cache-Control"));

        var listed = await route.GetAsync();
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(
            $$"""{"packages":[{"owner":"{{OwnerId}}","name":"{{Name}}","version":"v2026.11.3","specVersion":30,"pin":null,"latest":"v2026.11.3"}],"notRead":0}""",
            FakeHttp.TextOf(listed));
        rig.AssertNothingWritten();
    }

    [Fact]
    public async Task ANonOperator_GetsTodaysForbiddenAnswer_AndNothingIsRead()
    {
        var rig = new Rig();
        var route = new Route(rig);

        foreach (var (account, expected) in new[] { (AdminDrainTests.Admin.Account(OwnerId), HttpStatusCode.Forbidden), (null, HttpStatusCode.Unauthorized) })
        {
            route.SignedIn = account;
            Assert.Equal(expected, (await route.PostAsync(Body(publish: true))).StatusCode);
            Assert.Equal(expected, (await route.GetAsync()).StatusCode);
        }

        Assert.Empty(rig.Pins.ReceivedCalls());
        Assert.Empty(rig.Accounts.ReceivedCalls());
        rig.AssertNothingWritten();
    }

    [Theory]
    [InlineData("[]", "The body must be a JSON object, no member written twice.")]
    [InlineData("""{"owner":"a","owner":"b","name":"n"}""", "The body must be a JSON object, no member written twice.")]
    [InlineData("""{"name":"n"}""", "owner must be the account's app user id, as text.")]
    [InlineData("""{"owner":"a","name":"n","options":[]}""", "options must be the package's options.json, an object, or null.")]
    [InlineData("""{"owner":"a","name":"n","handEdits":{"manifest.json":null}}""", "handEdits cannot delete manifest.json.")]
    [InlineData("""{"owner":"a","name":"n","handEdits":{"nodes/a.md":3}}""", "handEdits must give 'nodes/a.md' as text, or null to delete it.")]
    [InlineData("""{"owner":"a","name":"n","publish":"yes"}""", "publish must be true or false.")]
    [InlineData("""{"owner":"a","name":"n","force":true}""", "The body has the member 'force'; its members are owner, name, options, handEdits and publish.")]
    public async Task ABodyItCannotRead_Is400_AndNothingIsRead(string body, string error)
    {
        var rig = new Rig();

        var answer = await new Route(rig).PostAsync(body);

        Assert.Equal(HttpStatusCode.BadRequest, answer.StatusCode);
        Assert.Equal(error, (string?)JsonNode.Parse(FakeHttp.TextOf(answer))!["error"]);
        Assert.Empty(rig.Pins.ReceivedCalls());
    }

    [Fact]
    public void TheRequest_ReadsItsMembers()
    {
        var (request, error) = MigratePackageRequest.Read(
            """{"owner":"a","name":"n","options":{"renames":{},"whenEmpty":{},"folderFormats":{}},"handEdits":{"nodes/a.md":"x","nodes/b.md":null},"publish":true}""");

        Assert.Null(error);
        Assert.Equal("a", request!.Owner);
        Assert.Equal("n", request.Name);
        Assert.NotNull(request.Options);
        Assert.Equal(new Dictionary<string, string?> { ["nodes/a.md"] = "x", ["nodes/b.md"] = null }, request.HandEdits);
        Assert.True(request.Publish);

        var (bare, _) = MigratePackageRequest.Read("""{"owner":"a","name":"n"}""");
        Assert.Null(bare!.Options);
        Assert.Empty(bare.HandEdits);
        Assert.False(bare.Publish);
    }
}
