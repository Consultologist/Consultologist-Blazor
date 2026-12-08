using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Tests.ByteEquivalence;
using Consultologist.Api.Tests.V31Resolve;
using Consultologist.Api.Tests.V31Source;
using Consultologist.Api.V31;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Consultologist.PackageFormat.V31.Diagram;
using Consultologist.PackageFormat.V31.Publish;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using PublishedTypeRegistry = Consultologist.Api.V31.PublishedTypeRegistry;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1508 (specVersion 31, area 11, Task 19; part 09 § 8.2; part 07 §§ 6, 7; D5, D14, D15; Review Focus 4):
/// <c>WorkflowPackages/Current/Content</c> serves a stamped 31 version from its folder (every source file by path, the
/// manifest as stored, <c>resolve.json</c>, <c>lock.json</c> and the publish report parsed from the stored bytes, and
/// <c>MigratedFrom</c> from the stamp), after today's access check. <c>WorkflowPackages/Ingest</c> reads a 31 zip read-only: steps 0 to 2 in memory, a refusal as the 400's
/// sentences, S07-016 once when the zip held <c>resolve.json</c> or <c>lock.json</c>. A 5–30 package is answered as before.
/// #1510 (area 13, D14): <c>WorkflowPackages/Current/Diagram</c> answers a stamped 31 version with the drawing of its stored
/// <c>resolve.json</c>, behind the same admission and load.
/// A version is put in place by the real publish and the real writer over the in-memory registry. Content is fictional.
/// </summary>
public class V31PackageContentTests
{
    private const string AppUserId = "0123456789abcdef0123456789abcdef";
    private const string Kind = SignInKinds.Organisation;
    private const string MigrationReport = """{"newVersion":"v2026.12.1","oldVersion":"v2026.11.1"}""";

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 30, 0, TimeSpan.Zero);

    private static readonly UTF8Encoding Utf8NoBom = new(false);

    private static readonly Lazy<EngineCapabilities> ThisEngine = new(() => V31Job.Factory().Current());

    private static readonly PublishedTypeRegistry Types = new(AppContext.BaseDirectory, OutputContractCatalog.ResolveDirectory());

    /// <summary>The engine's limits, its instances raised past the nested note's worst case (R1), as the publisher's tests do.</summary>
    private static readonly EngineLimitSettings Limits = new(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["ConsultGeneration:JobInstances"] = "100000" })
        .Build());

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    /// <summary>What a publish stored: the ref, the files written in order and the stamp.</summary>
    private sealed record Stored(WorkflowPackageRef Ref, IReadOnlyList<PublishFile> Files, PublishedStamp Stamp)
    {
        public string Text(string path) => Utf8NoBom.GetString(Files.Single(f => f.Path == path).Bytes);
    }

    /// <summary>
    /// The nested note published by <see cref="PackagePublish.RunAsync"/> (a diagram given, and the operator's migration
    /// report when <paramref name="migrated"/>) and written by <see cref="V31RegistryWriter"/> into <paramref name="registry"/>.
    /// </summary>
    private static async Task<Stored> PublishAsync(FakeRegistry registry, bool migrated = false, string? name = null)
    {
        var upload = ResolveFixture.NestedNote();
        if (name != null)
        {
            // D2: the registry's name written into manifest.json, as the publisher writes it.
            var manifest = JsonNode.Parse(SourceFixture.Text(upload, "manifest.json"))!.AsObject();
            manifest["name"] = name;
            upload["manifest.json"] = Utf8NoBom.GetBytes(manifest.ToJsonString());
        }

        var options = new PublishOptions(
            Types.Registry, V31Job.Toolchain.Value.Current(), Limits.PublishLimits, V31PackagePublisher.ByApi, new FixedClock(Now),
            Diagram: _ => "flowchart TD\n  plan --> refine\n",
            MigrationReport: migrated ? MigrationReport : null,
            MigratedFrom: migrated ? "v2026.11.1" : null);
        var outcome = await PackagePublish.RunAsync(upload, options);
        Assert.True(outcome.Published, string.Join("\n", outcome.Report.Refusals.Select(r => r.Sentence)));

        var package = JsonNode.Parse(outcome.Compiled!.Resolve)!["package"]!;
        var packageRef = new WorkflowPackageRef((string)package["name"]!, (string)package["version"]!);
        Assert.True(await new V31RegistryWriter(registry).WriteAsync(Kind, packageRef.Name, packageRef.Version, outcome.Files, outcome.Stamp!, CancellationToken.None));
        return new Stored(packageRef, outcome.Files, outcome.Stamp!);
    }

    private static string Canonical(JsonElement element) => CanonicalJson.Write(JsonNode.Parse(element.GetRawText()));

    private static string Canonical(string text) => CanonicalJson.Write(JsonNode.Parse(text));

    private static JsonNode Body(HttpResponseData response) => JsonNode.Parse(FakeHttp.TextOf(response))!;

    private static WorkflowPackageContentResponse ContentOf(HttpResponseData response) =>
        JsonSerializer.Deserialize<WorkflowPackageContentResponse>(FakeHttp.TextOf(response))!;

    // ---- Current/Content ------------------------------------------------------------------------------------------------

    [Fact]
    public async Task Content_ServesAStamped31Version_FromItsFolder()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = ContentOf(response);
        Assert.Equal((stored.Ref.Name, stored.Ref.Version, 31), (content.Name, content.Version, content.SpecVersion));

        // D14: every stored source file by path, and dag.mmd; never manifest.json (it is Manifest), the evidence or the lease.
        var expected = stored.Files
            .Where(f => f.Path != "manifest.json" && (SourceHash.IsSource(f.Path) || f.Path == PackagePublish.DiagramFile))
            .Select(f => f.Path)
            .Order(StringComparer.Ordinal);
        Assert.Equal(expected, content.Files.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("nodes/plan.md", content.Files.Keys);
        Assert.Contains(PackagePublish.DiagramFile, content.Files.Keys);
        foreach (var (path, text) in content.Files)
            Assert.Equal(stored.Text(path), text);
        Assert.True(rig.Registry.Blobs.ContainsKey(V31RegistryWriter.LeasePath(stored.Ref.Name, stored.Ref.Version)));

        // The manifest member for member, as stored: the null the author wrote is there, nothing is added.
        Assert.Equal(Canonical(stored.Text("manifest.json")), Canonical(content.Manifest));
        Assert.Equal(JsonValueKind.Null, content.Manifest.GetProperty("derivedFrom").ValueKind);

        // The evidence parsed from the stored bytes; resolve.json's canonical text hashes to the stamp's resolveHash.
        Assert.Equal(stored.Text(CompiledPackage.ResolveFile), Canonical(content.Resolve!.Value));
        Assert.Equal(stored.Stamp.ResolveHash, CanonicalJson.HashText(Canonical(content.Resolve.Value)));
        Assert.Equal(stored.Text(ResolveCompiler.LockFile), Canonical(content.Lock!.Value));
        Assert.Equal(stored.Stamp.LockHash, CanonicalJson.HashText(Canonical(content.Lock.Value)));
        Assert.Equal(Canonical(stored.Text(PublishReport.FileName)), Canonical(content.PublishReport!.Value));
        Assert.Null(content.MigratedFrom);
        Assert.Null(content.Notices);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task Content_OfAVersionTheOperatorMigrated_SaysWhichVersionItCameFrom()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry, migrated: true);
        Assert.Contains(stored.Files, f => f.Path == PackagePublish.MigrationReportFile);

        var content = ContentOf(await rig.ContentAsync(stored.Ref));

        Assert.Equal("v2026.11.1", content.MigratedFrom);
        Assert.DoesNotContain(PackagePublish.MigrationReportFile, content.Files.Keys);
    }

    [Fact]
    public async Task Content_OfAnotherAccountsPackage_IsTodaysForbiddenAnswer_AndReadsNothing()
    {
        var rig = new Rig();
        var foreign = new WorkflowPackageRef("acct-fedcba987654", "v2026.12.1");
        rig.Ownership.OwnsAsync(AppUserId, foreign.Name, Arg.Any<CancellationToken>()).Returns(false);

        var response = await rig.ContentAsync(foreign);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("Workflow package is not accessible from this account.", (string)Body(response)["error"]!);
        Assert.Empty(rig.Registry.Reads);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task Content_OfTheAccountsOwnPrivatePackage_IsServed()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry, name: "acct-0123456789ab");
        rig.Ownership.OwnsAsync(AppUserId, stored.Ref.Name, Arg.Any<CancellationToken>()).Returns(true);

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = ContentOf(response);
        Assert.Equal(("acct-0123456789ab", 31), (content.Name, content.SpecVersion));
        Assert.Equal(stored.Text("nodes/plan.md"), content.Files["nodes/plan.md"]);
        Assert.Equal(stored.Stamp.ResolveHash, CanonicalJson.HashText(Canonical(content.Resolve!.Value)));
        await rig.Ownership.Received().OwnsAsync(AppUserId, stored.Ref.Name, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Content_OfAVersionThisEngineWillNotRun_IsStillServed()
    {
        // A version published under a toolchain this engine no longer runs: its pair verifies against the stamp, so it is
        // published, and the read-only Editor and History show it (part 09 § 8.2, part 07 § 6); only a start refuses it.
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        var resolvePath = FakeRegistry.PathOf(stored.Ref, CompiledPackage.ResolveFile);
        var lockPath = FakeRegistry.PathOf(stored.Ref, ResolveCompiler.LockFile);
        var resolve = JsonNode.Parse(rig.Registry.Blobs[resolvePath])!.AsObject();
        resolve["requires"]!["kinds"]!.AsArray().Add("teleport");
        var resolveText = CanonicalJson.Write(resolve);
        var @lock = JsonNode.Parse(rig.Registry.Blobs[lockPath])!.AsObject();
        @lock["resolve"]!["hash"] = CanonicalJson.HashText(resolveText);
        var lockText = CanonicalJson.Write(@lock);
        rig.Registry.Blobs[resolvePath] = Utf8NoBom.GetBytes(resolveText);
        rig.Registry.Blobs[lockPath] = Utf8NoBom.GetBytes(lockText);
        rig.Registry.Blobs[FakeRegistry.PathOf(stored.Ref, PublishedStamp.FileName)] =
            Utf8NoBom.GetBytes(new PublishedStamp(CanonicalJson.HashText(resolveText), CanonicalJson.HashText(lockText)).ToJson());
        var load = await rig.Compiled.TryLoadAsync(stored.Ref, CancellationToken.None);
        Assert.Equal("S07-004", load!.RefusalId);

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = ContentOf(response);
        Assert.Equal(resolveText, Canonical(content.Resolve!.Value));
        Assert.Equal(lockText, Canonical(content.Lock!.Value));
        Assert.Equal(stored.Text("nodes/plan.md"), content.Files["nodes/plan.md"]);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task Content_OfAVersionWhoseLockDoesNotMatch_IsS09014_As400()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        var lockPath = FakeRegistry.PathOf(stored.Ref, ResolveCompiler.LockFile);
        var @lock = JsonNode.Parse(rig.Registry.Blobs[lockPath])!.AsObject();
        @lock["resolve"]!["hash"] = CanonicalJson.HashText("{}");
        var lockText = CanonicalJson.Write(@lock);
        rig.Registry.Blobs[lockPath] = Utf8NoBom.GetBytes(lockText);
        rig.Registry.Blobs[FakeRegistry.PathOf(stored.Ref, PublishedStamp.FileName)] =
            Utf8NoBom.GetBytes(new PublishedStamp(stored.Stamp.ResolveHash, CanonicalJson.HashText(lockText)).ToJson());

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CompiledPackageStore.LockMismatch(stored.Ref.Name, stored.Ref.Version), (string)Body(response)["error"]!);
        Assert.Null(Body(response)["Files"]);
    }

    [Fact]
    public async Task Content_OfAnUnstampedFolder_IsNotServed()
    {
        // A publish that died before its stamp: the folder does not exist for any reader. The compiled load passes it to
        // today's path, whose reader refuses 31; with 31 admitted that is A06-004.
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        rig.Registry.Blobs.TryRemove(FakeRegistry.PathOf(stored.Ref, PublishedStamp.FileName), out _);
        rig.Store.ResolveAsync(stored.Ref, Arg.Any<CancellationToken>())
            .ThrowsAsync(new WorkflowPackageSpecVersionException(stored.Ref.ToString(), 31, WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageValidator.AcceptedSpecVersions));

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CompiledPackageStore.NotPublished(stored.Ref.Name, stored.Ref.Version), (string)Body(response)["error"]!);
        Assert.Null(Body(response)["Files"]);
    }

    [Fact]
    public async Task Content_AnswersALoadRefusal_WithItsSentence_As400()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        var path = FakeRegistry.PathOf(stored.Ref, CompiledPackage.ResolveFile);
        rig.Registry.Blobs[path] = Utf8NoBom.GetBytes(Utf8NoBom.GetString(rig.Registry.Blobs[path]).Replace("Sections", "Sectionz", StringComparison.Ordinal));

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CompiledPackageStore.HashMismatch(stored.Ref.Name, stored.Ref.Version), (string)Body(response)["error"]!);
    }

    [Fact]
    public async Task Content_AnswersA31VersionWhoseStampCouldNotBeRead_503()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        rig.Registry.ReadFailure = new Azure.RequestFailedException(503, "unavailable");
        rig.Store.ResolveAsync(stored.Ref, Arg.Any<CancellationToken>())
            .ThrowsAsync(new WorkflowPackageSpecVersionException(stored.Ref.ToString(), 31, WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageValidator.AcceptedSpecVersions));

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Workflow package registry is unavailable.", (string)Body(response)["error"]!);
    }

    [Fact]
    public async Task Content_Below31_IsAsBefore_ButForTheNewNullMembers()
    {
        var rig = new Rig();
        var packageRef = new WorkflowPackageRef("general", "v2026.08.1");
        var manifest = V7Fixtures.Minimal();
        var files = V6Fixtures.Files(manifest);
        var data = WorkflowDataResolver.Resolve(manifest, files, new List<string>());
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).Returns(new WorkflowPackage(
            manifest, Nodes: manifest.Nodes, Data: data, ResultNodeId: "assemble-note", Results: [new("consult", "assemble-note", "Assemble note")],
            SourceFiles: files));

        var response = await rig.ContentAsync(packageRef);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = Body(response).AsObject();
        Assert.Equal(
            ["Name", "Version", "SpecVersion", "Manifest", "Files", "Resolve", "Lock", "PublishReport", "MigratedFrom", "Notices"],
            body.Select(member => member.Key));
        Assert.All(["Resolve", "Lock", "PublishReport", "MigratedFrom", "Notices"], name => Assert.Null(body[name]));
        // #1509 (final review A2): area 12's trailing MigrationReport is not written when null
        Assert.False(body.ContainsKey("MigrationReport"));
        var before = JsonNode.Parse(JsonSerializer.Serialize(WorkflowPackageContentResponse.For(manifest, files)))!.AsObject();
        foreach (var name in new[] { "Name", "Version", "SpecVersion", "Manifest", "Files" })
            Assert.True(JsonNode.DeepEquals(before[name], body[name]), name);
        Assert.Equal([FakeRegistry.PathOf(packageRef, PublishedStamp.FileName)], rig.Registry.Reads);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public async Task Content_OfA5Or30Version_IsTodaysContent(int specVersion)
    {
        // #1571: each end of the 5–30 reader's list, with no preview setting: the 31 load reads the stamp alone, finds none,
        // and the version is served as today's path serves it
        var rig = new Rig();
        var package = ReaderPackages.At(specVersion);
        var packageRef = new WorkflowPackageRef(package.Manifest.Name, package.Manifest.Version);
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).Returns(package);

        var response = await rig.ContentAsync(packageRef);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(specVersion, ContentOf(response).SpecVersion);
        var today = JsonNode.Parse(JsonSerializer.Serialize(WorkflowPackageContentResponse.For(package.Manifest, package.SourceFiles!)));
        Assert.True(JsonNode.DeepEquals(today, Body(response)), FakeHttp.TextOf(response));
        Assert.Equal([FakeRegistry.PathOf(packageRef, PublishedStamp.FileName)], rig.Registry.Reads);
    }

    // ---- Current/Diagram (#1510, area 13, D14) ----------------------------------------------------------------------------

    [Fact]
    public async Task TheDiagramRoute_AnswersThe31Drawing()
    {
        // The drawing of the stored resolve.json, the text the Editor's 31 view draws, whatever dag.mmd the folder holds
        // (here a stand-in, as a version published before publish drew one holds none).
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);

        var response = await rig.DiagramAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var diagram = (string)Body(response)["diagram"]!;
        Assert.Equal(PackageDiagram.Generate(stored.Text(CompiledPackage.ResolveFile)), diagram);
        Assert.NotEqual(stored.Text(PackagePublish.DiagramFile), diagram);
        await rig.Store.DidNotReceiveWithAnyArgs().ResolveAsync(default!, default);
    }

    [Fact]
    public async Task TheDiagramRoute_AnswersALoadRefusal_WithItsSentence_As400()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        var path = FakeRegistry.PathOf(stored.Ref, CompiledPackage.ResolveFile);
        rig.Registry.Blobs[path] = Utf8NoBom.GetBytes(Utf8NoBom.GetString(rig.Registry.Blobs[path]).Replace("Sections", "Sectionz", StringComparison.Ordinal));

        var response = await rig.DiagramAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CompiledPackageStore.HashMismatch(stored.Ref.Name, stored.Ref.Version), (string)Body(response)["error"]!);
        Assert.Null(Body(response)["diagram"]);
    }

    [Fact]
    public async Task TheDiagramRoute_OfAVersionWhoseResolveIsMissing_IsA06004_As400()
    {
        // The load refuses a folder without its resolve.json (A06-004, an integrity refusal), and the route's own read of
        // it, after a load that holds the version's plan, answers the same sentence.
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        var path = FakeRegistry.PathOf(stored.Ref, CompiledPackage.ResolveFile);
        rig.Registry.Blobs.TryRemove(path, out _);

        var refused = await rig.DiagramAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        var error = (string)Body(refused)["error"]!;
        Assert.Equal(CompiledPackageStore.NotPublished(stored.Ref.Name, stored.Ref.Version), error);
        V31Contract.AssertSentence(new SourceRefusal("A06-004", error, ""));
        Assert.Null(Body(refused)["diagram"]);

        var cached = new Rig();
        var again = await PublishAsync(cached.Registry);
        Assert.Equal(HttpStatusCode.OK, (await cached.DiagramAsync(again.Ref)).StatusCode);
        cached.Registry.Blobs.TryRemove(FakeRegistry.PathOf(again.Ref, CompiledPackage.ResolveFile), out _);

        var missing = await cached.DiagramAsync(again.Ref);

        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.Equal(CompiledPackageStore.NotPublished(again.Ref.Name, again.Ref.Version), (string)Body(missing)["error"]!);
        Assert.Null(Body(missing)["diagram"]);
    }

    [Fact]
    public async Task TheDiagramRoute_WhenTheRegistryCannotBeRead_Is503()
    {
        // The version's plan is held from a first load, so the load reads nothing; the route's read of resolve.json fails.
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);
        Assert.Equal(HttpStatusCode.OK, (await rig.DiagramAsync(stored.Ref)).StatusCode);
        rig.Registry.ReadFailure = new Azure.RequestFailedException(503, "unavailable https://registry.example.test/secret");

        var response = await rig.DiagramAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Workflow package registry is unavailable.", (string)Body(response)["error"]!);
        Assert.Null(Body(response)["diagram"]);
        Assert.Contains(rig.Log.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Error && e.Message.Contains("could not be read at 31", StringComparison.Ordinal));
        Assert.DoesNotContain("registry.example.test", rig.Log.Everything, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public async Task TheDiagramRoute_DrawsA5Or30Version_AsTodaysPathDrawsIt(int specVersion)
    {
        // #1571: the 31 load reads the stamp alone and finds none; the drawing is the manifest's, and from 25 the reads its
        // templates make
        var rig = new Rig();
        var package = ReaderPackages.At(specVersion);
        var packageRef = new WorkflowPackageRef(package.Manifest.Name, package.Manifest.Version);
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).Returns(package);

        var response = await rig.DiagramAsync(packageRef);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var walk = specVersion >= 25 ? WorkflowDerivedEdges.WalkOf(package.Manifest, package.SourceFiles!, package.Formats) : null;
        Assert.Equal(WorkflowDagDiagram.Generate(package.Manifest, walk), (string)Body(response)["diagram"]!);
        Assert.Equal([FakeRegistry.PathOf(packageRef, PublishedStamp.FileName)], rig.Registry.Reads);
    }

    // ---- The migration report (D10) -------------------------------------------------------------------------------------

    [Fact]
    public async Task AMigratedVersion_ServesItsMigrationReport_ParsedFromTheStoredBytes()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry, migrated: true);

        var content = ContentOf(await rig.ContentAsync(stored.Ref));

        Assert.Equal(Canonical(stored.Text(PackagePublish.MigrationReportFile)), Canonical(content.MigrationReport!.Value));
        Assert.Equal("v2026.11.1", content.MigrationReport.Value.GetProperty("oldVersion").GetString());
    }

    [Fact]
    public async Task AMigrationReportThatIsNotJson_IsServedAsNull()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry, migrated: true);
        rig.Registry.Blobs[$"{stored.Ref.Name}/{stored.Ref.Version}/{PackagePublish.MigrationReportFile}"] = Utf8NoBom.GetBytes("{ not json SECRET-BODY");

        var response = await rig.ContentAsync(stored.Ref);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = ContentOf(response);
        Assert.Null(content.MigrationReport);
        Assert.Equal("v2026.11.1", content.MigratedFrom);
        var warning = Assert.Single(rig.Log.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning);
        Assert.Contains(stored.Ref.Name, warning.Message);
        Assert.Contains(stored.Ref.Version, warning.Message);
        Assert.DoesNotContain("SECRET-BODY", rig.Log.Everything);
    }

    [Fact]
    public async Task AVersionThatWasNotMigrated_ServesNull()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry);

        Assert.Null(ContentOf(await rig.ContentAsync(stored.Ref)).MigrationReport);
    }

    [Fact]
    public async Task AnImport_ServesNull()
    {
        var rig = new Rig();
        var content = await rig.IngestContentAsync(Zip(ResolveFixture.NestedNote()));

        Assert.Null(content!.MigrationReport);
    }

    [Fact]
    public async Task APackageBelow31_ServesNull()
    {
        var rig = new Rig();
        var packageRef = new WorkflowPackageRef("general", "v2026.08.1");
        var manifest = V7Fixtures.Minimal();
        var files = V6Fixtures.Files(manifest);
        rig.Store.ResolveAsync(packageRef, Arg.Any<CancellationToken>()).Returns(new WorkflowPackage(
            manifest, Nodes: manifest.Nodes, Data: WorkflowDataResolver.Resolve(manifest, files, new List<string>()),
            ResultNodeId: "assemble-note", Results: [new("consult", "assemble-note", "Assemble note")], SourceFiles: files));

        Assert.Null(ContentOf(await rig.ContentAsync(packageRef)).MigrationReport);
    }

    [Fact]
    public async Task Files_StillHoldNoMigrationReport()
    {
        var rig = new Rig();
        var stored = await PublishAsync(rig.Registry, migrated: true);

        var content = ContentOf(await rig.ContentAsync(stored.Ref));

        Assert.DoesNotContain(PackagePublish.MigrationReportFile, content.Files.Keys);
        Assert.NotNull(content.MigrationReport);
    }

    // ---- Ingest -----------------------------------------------------------------------------------------------------------

    private static byte[] Zip(IReadOnlyDictionary<string, byte[]> files)
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (path, bytes) in files.OrderBy(f => f.Key, StringComparer.Ordinal))
            {
                using var entry = archive.CreateEntry(path).Open();
                entry.Write(bytes);
            }
        }

        return buffer.ToArray();
    }

    [Fact]
    public async Task Ingest_ReadsA31Zip_ReadOnly()
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote();

        var response = await rig.IngestAsync(Zip(upload));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ingested = JsonSerializer.Deserialize<WorkflowPackageIngestResponse>(FakeHttp.TextOf(response))!;
        var content = ingested.Content;
        Assert.Equal(31, content.SpecVersion);
        var manifest = SourceFixture.Text(upload, "manifest.json");
        Assert.Equal((string)JsonNode.Parse(manifest)!["name"]!, content.Name);
        Assert.Equal(Canonical(manifest), Canonical(content.Manifest));
        Assert.Equal(upload.Keys.Where(p => p != "manifest.json").Order(StringComparer.Ordinal), content.Files.Keys.Order(StringComparer.Ordinal));
        foreach (var (path, text) in content.Files)
            Assert.Equal(SourceFixture.Text(upload, path), text);
        Assert.Null(content.Resolve);
        Assert.Null(content.Lock);
        Assert.Null(content.PublishReport);
        Assert.Null(content.MigratedFrom);
        Assert.Null(content.Notices);
        Assert.Empty(ingested.Findings);
        Assert.Empty(rig.Registry.Changes);
    }

    [Fact]
    public async Task A31PackageWrittenWithSpecVersion_TakesThe31Branch_AtImport()
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote();
        var manifest = SourceFixture.Text(upload, "manifest.json");
        var renamed = manifest.Replace("\"specVersion\"", "\"SpecVersion\"", StringComparison.Ordinal);
        Assert.NotEqual(manifest, renamed);
        upload.With("manifest.json", renamed);

        var response = await rig.IngestAsync(Zip(upload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = Body(response);
        Assert.Equal(
            [
                "The manifest is missing 'specVersion'; every member is written, and null means none.",
                "The manifest in 'manifest.json' declares unknown member 'SpecVersion'. Did you mean 'specVersion'?",
            ],
            body["errors"]!.AsArray().Select(e => (string)e!));
        Assert.Equal("The manifest is missing 'specVersion'; every member is written, and null means none.", (string)body["error"]!);
        Assert.Empty(rig.Registry.Changes);
    }

    public static TheoryData<string[]> Evidence() => [["resolve.json"], ["lock.json"], ["resolve.json", "lock.json", "publish-report.json", "publish.json"]];

    [Theory]
    [MemberData(nameof(Evidence))]
    public async Task Ingest_OfA31ZipHoldingResolveOrLock_SaysS07016Once_AndDropsThem(string[] evidence)
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote();
        foreach (var path in evidence)
            upload.With(path, """{"forged":true}""");

        var content = (await rig.IngestContentAsync(Zip(upload)))!;

        var notice = Assert.Single(content.Notices!);
        Assert.Equal("This package's resolve.json and lock.json were ignored; publishing writes new ones.", notice);
        V31Contract.AssertSentence(new SourceRefusal("S07-016", notice, ""));
        Assert.All(evidence, path => Assert.DoesNotContain(path, content.Files.Keys));
        Assert.Null(content.Resolve);
        Assert.Null(content.Lock);
        Assert.Null(content.PublishReport);
    }

    [Theory]
    [InlineData("publish-report.json")]
    [InlineData("publish.json")]
    [InlineData("dag.mmd")]
    public async Task Ingest_OfA31ZipHoldingOtherEvidenceOrTheDiagram_SaysNothing_AndKeepsNoneOfIt(string path)
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote().With(path, path == "dag.mmd" ? "flowchart TD\n" : """{"forged":true}""");

        var content = (await rig.IngestContentAsync(Zip(upload)))!;

        Assert.Null(content.Notices);
        Assert.DoesNotContain(path, content.Files.Keys);
        Assert.Null(content.PublishReport);
    }

    [Fact]
    public async Task Ingest_OfA31ZipTheSourceCheckRefuses_Is400_WithItsSentences()
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote().Without("nodes/plan.md");
        var expected = SourceCheck.Run(upload, Types.Registry).Refusals.Select(r => r.Sentence).ToList();
        Assert.NotEmpty(expected);

        var response = await rig.IngestAsync(Zip(upload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = Body(response);
        Assert.Equal(expected, body["errors"]!.AsArray().Select(e => (string)e!));
        Assert.Equal(expected[0], (string)body["error"]!);
    }

    [Fact]
    public async Task Ingest_OfA31ZipWithAnEntryThatIsNotUtf8_IsIntakesSentence()
    {
        var rig = new Rig();
        var upload = ResolveFixture.NestedNote();
        upload["nodes/plan.md"] = [0x2D, 0x2D, 0x2D, 0xFF, 0xFE, 0x0A];

        var response = await rig.IngestAsync(Zip(upload));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("File 'nodes/plan.md' is not valid UTF-8; save it as UTF-8.", (string)Body(response)["error"]!);
    }

    [Fact]
    public async Task Ingest_OfA5To30Zip_IsUnchanged()
    {
        var manifest = V7Fixtures.Minimal();
        var files = new Dictionary<string, string>(V6Fixtures.Files(manifest), StringComparer.Ordinal)
        {
            ["manifest.json"] = JsonSerializer.Serialize(manifest, WorkflowPackageManifestJson.WriteOptions),
        };
        var zip = WorkflowPackageArchive.Zip(files);

        var today = new WorkflowPackageIngestor(OutputContractCatalog.Load(), Types).Ingest(zip);
        var response = await new Rig().IngestAsync(zip);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = JsonNode.Parse(JsonSerializer.Serialize(new WorkflowPackageIngestResponse(today.Content!, today.Findings)));
        Assert.True(JsonNode.DeepEquals(expected, Body(response)), FakeHttp.TextOf(response));
        Assert.Equal(manifest.SpecVersion, (int)Body(response)["Content"]!["SpecVersion"]!);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public async Task Ingest_OfA5Or30Zip_IsReadAsBefore(int specVersion)
    {
        // #1571: each end of the 5–30 reader's list
        var (manifestJson, files) = specVersion == 5
            ? (JsonSerializer.Serialize(V5Fixtures.Manifest(), WorkflowPackageManifestJson.WriteOptions), V5Fixtures.Files(V5Fixtures.Manifest()))
            : ByteEquivalenceFixtures.ReadPackage("general");
        var zip = WorkflowPackageArchive.Zip(new Dictionary<string, string>(files, StringComparer.Ordinal) { ["manifest.json"] = manifestJson });

        var response = await new Rig().IngestAsync(zip);

        // the content as the reader reads the fixture, independent of the ingestor (its findings are advisory, and not this
        // test's question)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(specVersion, (int)Body(response)["Content"]!["SpecVersion"]!);
        var manifest = WorkflowPackageManifestJson.Read(manifestJson, "the fixture", WorkflowPackageManifestJson.ReaderSpecVersions);
        var expected = JsonNode.Parse(JsonSerializer.Serialize(WorkflowPackageContentResponse.For(manifest, files)));
        Assert.True(JsonNode.DeepEquals(expected, Body(response)["Content"]), FakeHttp.TextOf(response));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(32)]
    public async Task Ingest_OfAZipAtAVersionTheEngineDoesNotAdmit_IsS09001_ListingTheVersionsTo31(int specVersion)
    {
        var manifest = V5Fixtures.Manifest() with { SpecVersion = specVersion };
        var zip = WorkflowPackageArchive.Zip(new Dictionary<string, string>(V5Fixtures.Files(V5Fixtures.Manifest()), StringComparer.Ordinal)
        {
            ["manifest.json"] = JsonSerializer.Serialize(manifest, WorkflowPackageManifestJson.WriteOptions),
        });

        var response = await new Rig().IngestAsync(zip);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = (string)Body(response)["error"]!;
        Assert.Equal(SpecVersionAdmissionTests.With(null).NotSupported(specVersion), error);
        Assert.EndsWith(", 29, 30 or 31 (pre-v5 packages are archived; see registry-operations.md).", error, StringComparison.Ordinal);
    }

    /// <summary>The endpoints over the in-memory registry, the real compiled store and ingestor, and a substituted 5–30 store.</summary>
    private sealed class Rig
    {
        public Rig()
        {
            var admission = SpecVersionAdmissionTests.With(null);
            Compiled = new CompiledPackageStore(Registry, Registry, ThisEngine, admission, new EngineLimitSettings(new ConfigurationBuilder().Build()));
            var authorizer = Substitute.For<IAccountAuthorizer>();
            authorizer.AuthorizeAsync(Arg.Any<HttpRequestData>(), Arg.Any<CancellationToken>()).Returns(AdminDrainTests.Admin.Account(AppUserId));
            Functions = new WorkflowPackages(
                Store, Substitute.For<IWorkflowPackagePinResolver>(), publisher: null!,
                new WorkflowPackageIngestor(OutputContractCatalog.Load(), Types, admission), lineage: null!, containerFactory: null!,
                authorizer, Ownership, Log, Compiled, admission, Registry);
        }

        public CapturingLogger<WorkflowPackages> Log { get; } = new();

        public FakeRegistry Registry { get; } = new();

        public CompiledPackageStore Compiled { get; }

        public IWorkflowPackageStore Store { get; } = Substitute.For<IWorkflowPackageStore>();

        public IWorkflowPackageOwnership Ownership { get; } = Substitute.For<IWorkflowPackageOwnership>();

        public WorkflowPackages Functions { get; }

        public async Task<HttpResponseData> ContentAsync(WorkflowPackageRef packageRef)
        {
            Registry.ClearReads();
            return await Functions.GetCurrentContentAsync(FakeHttp.Request(
                "GET", null, new Uri($"https://api.example.test/api/WorkflowPackages/Current/Content?ref={packageRef}")));
        }

        public async Task<HttpResponseData> DiagramAsync(WorkflowPackageRef packageRef)
        {
            Registry.ClearReads();
            return await Functions.GetDiagramAsync(FakeHttp.Request(
                "GET", null, new Uri($"https://api.example.test/api/WorkflowPackages/Current/Diagram?ref={packageRef}")));
        }

        public Task<HttpResponseData> IngestAsync(byte[] zip) =>
            Functions.IngestAsync(FakeHttp.RequestWithBytes("POST", zip, new Uri("https://api.example.test/api/WorkflowPackages/Ingest")));

        public async Task<WorkflowPackageContentResponse?> IngestContentAsync(byte[] zip)
        {
            var response = await IngestAsync(zip);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return JsonSerializer.Deserialize<WorkflowPackageIngestResponse>(FakeHttp.TextOf(response))?.Content;
        }
    }
}
