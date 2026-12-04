using Consultologist.Api.Agents;
using Consultologist.Api.Auth;
using Consultologist.Api.Workflow;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Tests;

/// <summary>
/// The publish slice of the in-app editor (#57): CalVer assignment, acct-*
/// naming and the owner-only access rule, and the publisher pipeline against
/// in-memory fakes — stamping, structural guards, validator wiring, the
/// conditional-create retry, activation, and the content→publish round trip.
/// </summary>
public class CalVerAssignNextTests
{
    private static DateTimeOffset At(int year, int month) => new(year, month, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void FirstPublish_OpensTheCurrentMonth()
    {
        Assert.Equal("v2026.07.1", CalVerVersion.AssignNext(null, At(2026, 7)).ToString());
    }

    [Fact]
    public void SameMonth_IncrementsTheCounter()
    {
        CalVerVersion.TryParse("v2026.07.3", out var latest);
        Assert.Equal("v2026.07.4", CalVerVersion.AssignNext(latest, At(2026, 7)).ToString());
    }

    [Fact]
    public void NewMonth_RestartsTheCounter()
    {
        CalVerVersion.TryParse("v2026.06.9", out var latest);
        Assert.Equal("v2026.07.1", CalVerVersion.AssignNext(latest, At(2026, 7)).ToString());
    }

    [Fact]
    public void YearRollover_RestartsTheCounter()
    {
        CalVerVersion.TryParse("v2025.12.5", out var latest);
        Assert.Equal("v2026.01.1", CalVerVersion.AssignNext(latest, At(2026, 1)).ToString());
    }

    [Fact]
    public void LatestAheadOfClock_KeepsItsMonth_NeverMovesBackwards()
    {
        CalVerVersion.TryParse("v2026.08.2", out var latest);
        Assert.Equal("v2026.08.3", CalVerVersion.AssignNext(latest, At(2026, 7)).ToString());
    }
}

public class WorkflowPackageNamingTests
{
    private const string OwnerId = "0123456789abcdef0123456789abcdef";

    [Fact]
    public void ForAccount_TakesTwelveHex_Lowercased()
    {
        Assert.Equal("acct-0123456789ab", WorkflowPackageNaming.ForAccount(OwnerId));
        Assert.Equal("acct-0123456789ab", WorkflowPackageNaming.ForAccount(OwnerId.ToUpperInvariant()));
    }

    [Fact]
    public void ForAccount_RejectsShortIds()
    {
        Assert.Throws<ArgumentException>(() => WorkflowPackageNaming.ForAccount("abc"));
    }

    [Theory]
    [InlineData("acct-0123456789ab", true)]
    [InlineData("general", false)]
    [InlineData("account-x", false)]
    public void IsAccountPackage_ByPrefix(string name, bool expected)
    {
        Assert.Equal(expected, WorkflowPackageNaming.IsAccountPackage(name));
    }
}

public class ForeignPinFallbackTests
{
    private const string OwnerId = "0123456789abcdef0123456789abcdef";

    [Fact]
    public async Task ForeignAccountPin_FallsThroughToDefault()
    {
        var settings = new FakeSettingsStore();
        await settings.SaveAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, "acct-999999999999@v2026.07.1", "text/plain", CancellationToken.None);
        var resolver = new WorkflowPackagePinResolver(settings, new FakeOwnership(), NullLogger<WorkflowPackagePinResolver>.Instance);

        var resolved = await resolver.ResolvePinAsync(OwnerId, CancellationToken.None);

        Assert.Equal("general", resolved.Name);
    }

    [Fact]
    public async Task OwnAccountPin_Resolves()
    {
        var settings = new FakeSettingsStore();
        await settings.SaveAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, "acct-0123456789ab@v2026.07.1", "text/plain", CancellationToken.None);
        // #462: owned by record, as every package is now.
        var ownership = new FakeOwnership();
        ownership.Records.Add((OwnerId, "acct-0123456789ab"));
        var resolver = new WorkflowPackagePinResolver(settings, ownership, NullLogger<WorkflowPackagePinResolver>.Instance);

        var resolved = await resolver.ResolvePinAsync(OwnerId, CancellationToken.None);

        Assert.Equal("acct-0123456789ab@v2026.07.1", resolved.ToString());
    }
}

public class WorkflowPackagePublisherTests
{
    private const string OwnerId = "0123456789abcdef0123456789abcdef";
    private const string AccountName = "acct-0123456789ab";
    private const string SourceRef = "general@v2026.08.1";

    private static readonly OutputContractCatalog Catalog = LoadCatalog();

    private static OutputContractCatalog LoadCatalog()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "external", "consultologist-agents", "agents", "output-contracts.json")))
        {
            dir = dir.Parent;
        }

        return OutputContractCatalog.Load(Path.Combine(dir!.FullName, "external", "consultologist-agents", "agents"));
    }

    private static (WorkflowPackagePublisher Publisher, FakeRegistryWriter Writer, FakeSettingsStore Settings) CreatePublisher(
        DateTimeOffset? nowUtc = null,
        FakeRegistryWriter? writer = null,
        WorkflowPackageManifest? parentManifest = null,
        Dictionary<string, string>? parentFiles = null,
        string sourceRef = SourceRef,
        FakeOwnership? ownership = null)
    {
        writer ??= new FakeRegistryWriter();
        var settings = new FakeSettingsStore();
        var store = new FakePackageStore(sourceRef, parentManifest, parentFiles);
        var publisher = new WorkflowPackagePublisher(
            store,
            writer,
            settings,
            Catalog,
            new FixedTimeProvider(nowUtc ?? new DateTimeOffset(2026, 7, 16, 12, 0, 0, TimeSpan.Zero)),
            NullLogger<WorkflowPackagePublisher>.Instance,
            ownership ?? new FakeOwnership(),
            TestFormats.Catalog);
        return (publisher, writer, settings);
    }

    private static WorkflowPackagePublishRequest Request(
        string? source = SourceRef,
        WorkflowPackageManifest? manifest = null,
        Dictionary<string, string>? files = null)
    {
        manifest ??= V5Fixtures.Manifest();
        files ??= V5Fixtures.Files(manifest);
        return new WorkflowPackagePublishRequest(source, manifest, files);
    }

    [Fact]
    public async Task Publish_CarriesTheAccountKind_OnEveryWrite()
    {
        // #602: the kind picks which of the private pair the fork lives in, so
        // every write — files, stamp, manifest, and the latest pointer — must
        // carry it; one kindless write would strand a blob in the wrong
        // container. Where the kind maps to a container is the factory
        // theory's job (TheKind_NamesThePrivateContainer).
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();

        var result = await publisher.PublishAsync(OwnerId, SignInKinds.Organisation, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.NotEmpty(writer.KindByPath);
        Assert.All(writer.KindByPath, pair => Assert.Equal(SignInKinds.Organisation, pair.Value));
        Assert.Contains($"{AccountName}/latest.json", writer.KindByPath.Keys);
    }

    [Fact]
    public async Task Publish_StampsNameVersionAndLineage_UploadsAndActivates()
    {
        var (publisher, writer, settings) = CreatePublisher();
        // The client's name/version/derivedFrom are hostile on purpose.
        var manifest = V5Fixtures.Manifest() with { Name = "general", Version = "v9999.01.1", DerivedFrom = "evil@v2020.01.1" };

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal(AccountName, result.Response!.Name);
        Assert.Equal("v2026.07.1", result.Response.Version);
        Assert.Equal($"{AccountName}@v2026.07.1", result.Response.Ref);

        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Equal(AccountName, stored.Name);
        Assert.Equal("v2026.07.1", stored.Version);
        Assert.Equal(SourceRef, stored.DerivedFrom);

        Assert.Equal("v2026.07.1", writer.LatestPointers[AccountName]);
        var pin = await settings.GetAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, CancellationToken.None);
        Assert.Equal($"{AccountName}@v2026.07.1", pin!.Value);
    }

    [Fact]
    public async Task Publish_RoundTrips_EveryFileByteIdentical_AndManifestRevalidates()
    {
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));

        foreach (var (path, content) in files)
        {
            Assert.Equal(content, writer.Blobs[$"{AccountName}/v2026.07.1/{path}"]);
        }

        // The stored manifest deserializes and passes the same validator again —
        // the registry copy is as valid as the request was.
        var reparsed = writer.ReadManifest(AccountName, "v2026.07.1");
        var revalidated = V5Fixtures.Validate(reparsed, files);
        Assert.True(revalidated.IsValid, string.Join(" | ", revalidated.Errors));
    }

    [Fact]
    public async Task Publish_AcceptsEditedNodeFields_TheEditorShape()
    {
        // Node editing (#117): a relabeled node and a node whose output
        // contract was dropped (its binding uses no concept renderer, so
        // nothing else must change) publish and round-trip.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var nodes = manifest.Nodes!.Select(node => node.Id switch
        {
            "extract-patient-concepts" => node with { Label = "Reading the draft" },
            "create-typical-trajectory" => node with { Output = null },
            _ => node
        }).ToList();
        manifest = manifest with { Nodes = nodes };

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Equal("Reading the draft", stored.Nodes!.Single(n => n.Id == "extract-patient-concepts").Label);
        Assert.Null(stored.Nodes!.Single(n => n.Id == "create-typical-trajectory").Output);
    }

    [Fact]
    public async Task Publish_AcceptsAggregateEditAndFlippedResult_TheEditorShape()
    {
        // Aggregator authoring (#117), v6: a second aggregator over reordered
        // sources becomes the deliverable; the old result aggregator joins its
        // sources so reachability holds.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V6Fixtures.MultiCollection();
        manifest = manifest with
        {
            Nodes = manifest.Nodes!
                .Append(new WorkflowNodeSpec("assemble-alt", "Alternate assembly",
                    Aggregate: new List<string> { "node:contextualize", "node:assemble-note" }))
                .ToList(),
            Result = "node:assemble-alt"
        };

        var result = await publisher.PublishAsync(OwnerId, null, new WorkflowPackagePublishRequest(SourceRef, manifest, V6Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Equal("node:assemble-alt", stored.Result);
        Assert.Equal(
            new[] { "node:contextualize", "node:assemble-note" },
            stored.Nodes!.Single(n => n.Id == "assemble-alt").Aggregate);
    }

    [Fact]
    public async Task Publish_AcceptsAnAddedNodeWithItsPrompt_TheEditorShape()
    {
        // Node authoring (#117): a new forEach node born with its 1:1 prompt
        // (same id, prompts/{id}.md, bindings matching the declared
        // variables) publishes and round-trips.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        manifest = manifest with
        {
            Prompts = manifest.Prompts!
                .Append(new WorkflowPromptSpec("summarize-standards", "prompts/summarize-standards.md",
                    new List<string> { "section_name" }))
                .ToList(),
            Nodes = manifest.Nodes!
                .Append(new WorkflowNodeSpec("summarize-standards", "Summarizing standards",
                    Prompt: "summarize-standards",
                    Bindings: new Dictionary<string, WorkflowBindingValue>(StringComparer.Ordinal)
                    {
                        ["section_name"] = new("item:name")
                    },
                    ForEach: "data:standards"))
                .ToList()
        };

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Equal("data:standards", stored.Nodes!.Single(n => n.Id == "summarize-standards").ForEach);
        Assert.Contains(stored.Prompts!, p => p.Id == "summarize-standards");
        Assert.Contains($"{AccountName}/v2026.07.1/prompts/summarize-standards.md", writer.Blobs.Keys);
    }

    [Fact]
    public async Task Publish_AcceptsAnAddedSecondCollection_TheEditorShape()
    {
        // The "+ data folder" contract (#154): a fork adds one data-map entry,
        // a freshly composed index.json, and the first item's file — inert
        // (no node reads it) but valid, on v5 as well as v6.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        manifest = manifest with
        {
            Data = new Dictionary<string, string>(manifest.Data!) { ["guidelines"] = "data/guidelines/" }
        };
        var files = V5Fixtures.Files(manifest);
        files["data/guidelines/index.json"] = """
            {
              "fields": ["id", "name", "content"],
              "items": [
                { "id": "neutropenic-fever", "name": "Neutropenic Fever", "file": "neutropenic-fever.md" }
              ]
            }
            """;
        files["data/guidelines/neutropenic-fever.md"] = "Assess for neutropenic fever risk.";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal("data/guidelines/", writer.ReadManifest(AccountName, "v2026.07.1").Data!["guidelines"]);
        Assert.Equal(
            files["data/guidelines/neutropenic-fever.md"],
            writer.Blobs[$"{AccountName}/v2026.07.1/data/guidelines/neutropenic-fever.md"]);
    }

    // #310: values name the note a package produces; the knowledge is in the
    // collections. A fork relabelled without its content changed says
    // "cardiology" over oncology standards — coherent English, wrong at the
    // source. Warned, not blocked: relabelling first and replacing standards
    // next is legitimate staged authoring, and versions are immutable.

    /// <summary>A parent and a child differing only as the test states.</summary>
    private static (WorkflowPackageManifest Manifest, Dictionary<string, string> Files) WithValue(string? text)
    {
        var manifest = V5Fixtures.Manifest();
        manifest = manifest with
        {
            Data = new Dictionary<string, string>(manifest.Data!) { ["specialty"] = "data/specialty.txt" }
        };
        var files = V5Fixtures.Files(manifest);

        if (text != null)
        {
            files["data/specialty.txt"] = text;
        }

        return (manifest, files);
    }

    [Fact]
    public async Task Publish_WarnsWhenAValueIsRelabelledButNoCollectionChanged()
    {
        var (parentManifest, parentFiles) = WithValue("oncology");
        var (childManifest, childFiles) = WithValue("cardiology");
        var (publisher, _, _) = CreatePublisher(parentManifest: parentManifest, parentFiles: parentFiles);

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: childManifest, files: childFiles), CancellationToken.None);

        // A warning, never a rejection.
        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Contains(result.Response!.Warnings!, w => w.Contains("'specialty'") && w.Contains("no data collection did"));
    }

    [Fact]
    public async Task Publish_DoesNotWarnWhenAValueIsAdded()
    {
        // Measured against acct-1234567890ab@v2026.08.3: adding note_type left
        // the standards untouched, and the rule as first written would have
        // warned. A warning that fires on ordinary authoring is ignored.
        var parentManifest = V5Fixtures.Manifest();
        var (childManifest, childFiles) = WithValue("oncology");
        var (publisher, _, _) = CreatePublisher(
            parentManifest: parentManifest, parentFiles: V5Fixtures.Files(parentManifest));

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: childManifest, files: childFiles), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.DoesNotContain(result.Response!.Warnings ?? new List<string>(), w => w.Contains("no data collection did"));
    }

    [Fact]
    public async Task Publish_DoesNotWarnWhenAnEmptyValueIsFilledIn()
    {
        // acct-1234567890ab@v2026.08.4: note_type went from "" to real text.
        // A blank prior is not a label being changed.
        var (parentManifest, parentFiles) = WithValue(string.Empty);
        var (childManifest, childFiles) = WithValue("oncology");
        var (publisher, _, _) = CreatePublisher(parentManifest: parentManifest, parentFiles: parentFiles);

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: childManifest, files: childFiles), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.DoesNotContain(result.Response!.Warnings ?? new List<string>(), w => w.Contains("no data collection did"));
    }

    [Fact]
    public async Task Publish_DoesNotWarnWhenTheContentChangedToo()
    {
        // The whole point: relabel plus new standards is a real re-specialisation.
        var (parentManifest, parentFiles) = WithValue("oncology");
        var (childManifest, childFiles) = WithValue("cardiology");
        var standard = childFiles.Keys.First(k => k.StartsWith("data/standards/") && k.EndsWith(".md"));
        childFiles[standard] = "Cardiology-specific guidance for this section.";

        var (publisher, _, _) = CreatePublisher(parentManifest: parentManifest, parentFiles: parentFiles);

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: childManifest, files: childFiles), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.DoesNotContain(result.Response!.Warnings ?? new List<string>(), w => w.Contains("no data collection did"));
    }

    [Fact]
    public async Task Publish_AcceptsASingleValueDataEntry()
    {
        // #318: a data path with no directory segment is a value —
        // WorkflowDataResolver reads it as a scalar and nodes bind it as
        // data:<id>. This door refused it, so a fork could never publish one
        // while repo packages could, because the content repo's publish script
        // has no path allowlist. Underscore included on purpose: note_type is
        // published and running.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        manifest = manifest with
        {
            Data = new Dictionary<string, string>(manifest.Data!) { ["note_type"] = "data/note_type.txt" }
        };
        var files = V5Fixtures.Files(manifest);
        files["data/note_type.txt"] = "consult note";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));

        // No trailing slash survives the round trip — that one character is
        // the whole discriminator between a value and a collection.
        Assert.Equal("data/note_type.txt", writer.ReadManifest(AccountName, "v2026.07.1").Data!["note_type"]);
        Assert.Equal("consult note", writer.Blobs[$"{AccountName}/v2026.07.1/data/note_type.txt"]);
    }

    [Fact]
    public async Task Publish_SecondVersion_IncrementsFromLatest()
    {
        var (publisher, writer, _) = CreatePublisher();
        Assert.True((await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None)).Succeeded);

        var second = await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None);

        Assert.True(second.Succeeded);
        Assert.Equal("v2026.07.2", second.Response!.Version);
        Assert.Equal("v2026.07.2", writer.LatestPointers[AccountName]);
    }

    // ----- #432: a fork across names starts with no title ------------------

    private static WorkflowPackageManifest Titled() => V9Fixtures.Minimal() with
    {
        Title = "Breast oncology consults",
        Description = "Referral triage and consult notes for the breast clinic.",
        // #453: tags ride along, and are cleared on the same rule.
        Tags = new List<string> { "oncology", "breast" }
    };

    [Fact]
    public async Task Publish_AForkAcrossNames_ClearsTitleAndDescription()
    {
        // The parent's words about the parent: inherited, they would name a
        // diverging package after something it no longer is.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = Titled();

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Null(stored.Title);
        Assert.Null(stored.Description);
        var raw = writer.Blobs[$"{AccountName}/v2026.07.1/manifest.json"];
        Assert.DoesNotContain("\"title\"", raw);
        Assert.DoesNotContain("\"description\"", raw);

        // #453: the tags are cleared to the EMPTY SET, not removed — a v9
        // manifest must state them, and the bytes say "tags": [].
        Assert.NotNull(stored.Tags);
        Assert.Empty(stored.Tags!);
        Assert.Contains("\"tags\": []", raw);
    }

    // ----- #851: an imported package publishes without an accessible source ----

    private const string ForeignSource = "acct-ffffffffffff/test/general@v2026.09.5";

    [Fact]
    public async Task Publish_FromUpload_SkipsSourceAccessAndResolve_StampingNoDerivedFrom()
    {
        // A .zip from another account: its source is neither accessible nor in
        // this registry, yet it publishes as a new root under the caller's account.
        var (publisher, writer, _) = CreatePublisher(sourceRef: ForeignSource);
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);

        var request = new WorkflowPackagePublishRequest(ForeignSource, manifest, files, NewPackageSlug: "test/general", FromUpload: true);
        var result = await publisher.PublishAsync(OwnerId, null, request, CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.StartsWith(AccountName, result.Response!.Name);
        var stored = writer.ReadManifest(result.Response.Name, result.Response.Version);
        Assert.Null(stored.DerivedFrom); // a new root, not the unverifiable foreign origin
    }

    [Fact]
    public async Task Publish_WithoutFromUpload_StillRefusesAnInaccessibleSource()
    {
        var (publisher, _, _) = CreatePublisher(sourceRef: ForeignSource);
        var manifest = V5Fixtures.Manifest();

        var request = new WorkflowPackagePublishRequest(ForeignSource, manifest, V5Fixtures.Files(manifest), NewPackageSlug: "test/general");
        var result = await publisher.PublishAsync(OwnerId, null, request, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.Forbidden);
        Assert.Contains(result.Errors, e => e.Contains("not accessible from this account"));
    }

    [Fact]
    public async Task Publish_FromUpload_KeepsTheUploadedTitleDescriptionAndTags()
    {
        // An import is a complete package the author is saving — its own metadata
        // is kept, unlike a cross-name fork which clears the parent's words.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = Titled();

        var request = Request(manifest: manifest, files: V5Fixtures.Files(manifest)) with { FromUpload = true };
        var result = await publisher.PublishAsync(OwnerId, null, request, CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.1");
        Assert.Equal("Breast oncology consults", stored.Title);
        Assert.Equal("Referral triage and consult notes for the breast clinic.", stored.Description);
        Assert.Equal(new[] { "oncology", "breast" }, stored.Tags);
        Assert.Null(stored.DerivedFrom);
    }

    [Fact]
    public async Task Publish_AForkAcrossNames_OfAPreV9Package_LeavesTagsAbsent()
    {
        // A v8 source has no tags section; clearing must not invent one,
        // which the validator would refuse below 9.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V8Fixtures.Typed();

        var result = await publisher.PublishAsync(
            OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Null(writer.ReadManifest(AccountName, "v2026.07.1").Tags);
        Assert.DoesNotContain("\"tags\"", writer.Blobs[$"{AccountName}/v2026.07.1/manifest.json"]);
    }

    [Fact]
    public async Task Publish_ARepublishOfTheSamePackage_KeepsTitleAndDescription()
    {
        // The source is the account's own package: no name is crossed.
        var writer = new FakeRegistryWriter();
        await writer.CreateManifestAsync(null, AccountName, "v2026.07.1", "{}", CancellationToken.None);
        var ownership = new FakeOwnership();
        ownership.Records.Add((OwnerId, AccountName));
        var (publisher, _, _) = CreatePublisher(writer: writer, sourceRef: $"{AccountName}@v2026.07.1", ownership: ownership);
        var manifest = Titled();

        var result = await publisher.PublishAsync(
            OwnerId,
            null,
            Request(source: $"{AccountName}@v2026.07.1", manifest: manifest, files: V5Fixtures.Files(manifest)),
            CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stored = writer.ReadManifest(AccountName, "v2026.07.2");
        Assert.Equal("Breast oncology consults", stored.Title);
        Assert.Equal("Referral triage and consult notes for the breast clinic.", stored.Description);
        Assert.Equal(new[] { "oncology", "breast" }, stored.Tags);
    }

    // ----- #447: where a publish goes ----------------------------------------

    [Fact]
    public async Task Publish_WithNoTarget_GoesToTheDerivedName_AndRecordsIt()
    {
        // Every client before #447: the account's first package. Now recorded.
        var ownership = new FakeOwnership();
        var (publisher, _, _) = CreatePublisher(ownership: ownership);

        var result = await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal(AccountName, result.Response!.Name);
        Assert.Contains((OwnerId, AccountName), ownership.Records);
    }

    [Fact]
    public async Task Publish_AsANewPackage_MintsTheSluggedName_ClearsMetadata_RecordsAndPins()
    {
        var ownership = new FakeOwnership();
        var (publisher, writer, settings) = CreatePublisher(ownership: ownership);
        var manifest = Titled();

        var result = await publisher.PublishAsync(
            OwnerId,
            null,
            Request(manifest: manifest, files: V5Fixtures.Files(manifest)) with { NewPackageSlug = "breast-oncology" },
            CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        // #448: the root, then the path.
        Assert.Equal("acct-0123456789ab/breast-oncology", result.Response!.Name);
        Assert.Equal("v2026.07.1", result.Response.Version);
        var stored = writer.ReadManifest("acct-0123456789ab/breast-oncology", "v2026.07.1");
        Assert.Equal(SourceRef, stored.DerivedFrom);
        // A fork across names: the parent's words about the parent are cleared.
        Assert.Null(stored.Title);
        Assert.Empty(stored.Tags!);
        Assert.Contains((OwnerId, "acct-0123456789ab/breast-oncology"), ownership.Records);
        var pin = await settings.GetAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, CancellationToken.None);
        Assert.Equal("acct-0123456789ab/breast-oncology@v2026.07.1", pin!.Value);
    }

    [Fact]
    public async Task Publish_AsANewPackage_InAFolder_MintsTheNestedName()
    {
        // #448: the path is the identity — the registry address, the pin,
        // the recorded ref.
        var ownership = new FakeOwnership();
        var (publisher, writer, settings) = CreatePublisher(ownership: ownership);

        var result = await publisher.PublishAsync(OwnerId, null, Request() with { NewPackageSlug = "oncology/breast" }, CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal("acct-0123456789ab/oncology/breast@v2026.07.1", result.Response!.Ref);
        Assert.True(writer.Blobs.ContainsKey("acct-0123456789ab/oncology/breast/v2026.07.1/manifest.json"));
        Assert.Equal("v2026.07.1", writer.LatestPointers["acct-0123456789ab/oncology/breast"]);
        Assert.Contains((OwnerId, "acct-0123456789ab/oncology/breast"), ownership.Records);
        Assert.Equal("acct-0123456789ab/oncology/breast@v2026.07.1", (await settings.GetAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, CancellationToken.None))!.Value);
    }

    [Fact]
    public async Task Publish_ToATarget_RepublishesThatPackage_WhenRecorded()
    {
        var ownership = new FakeOwnership();
        ownership.Records.Add((OwnerId, "acct-0123456789ab-breast-oncology"));
        var writer = new FakeRegistryWriter();
        await writer.CreateManifestAsync(null, "acct-0123456789ab-breast-oncology", "v2026.07.1", "{}", CancellationToken.None);
        var (publisher, _, _) = CreatePublisher(writer: writer, ownership: ownership, sourceRef: "acct-0123456789ab-breast-oncology@v2026.07.1");
        var manifest = Titled();

        var result = await publisher.PublishAsync(
            OwnerId,
            null,
            Request(source: "acct-0123456789ab-breast-oncology@v2026.07.1", manifest: manifest, files: V5Fixtures.Files(manifest))
                with { Target = "acct-0123456789ab-breast-oncology" },
            CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal("acct-0123456789ab-breast-oncology@v2026.07.2", result.Response!.Ref);
        // A republish of the same package keeps its metadata.
        Assert.Equal("Breast oncology consults", writer.ReadManifest("acct-0123456789ab-breast-oncology", "v2026.07.2").Title);
    }

    [Fact]
    public async Task Publish_ToATargetNotOwned_IsForbidden()
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request() with { Target = "acct-999999999999" }, CancellationToken.None);

        Assert.True(result.Forbidden);
        Assert.Contains("Target package is not owned by this account.", result.Errors);

        // And a slugged name of one's own root with no record is nobody's yet.
        var unrecorded = await publisher.PublishAsync(OwnerId, null, Request() with { Target = "acct-0123456789ab-breast-oncology" }, CancellationToken.None);
        Assert.True(unrecorded.Forbidden);
    }

    [Theory]
    [InlineData("general", "Target must be one of this account's packages.")]
    [InlineData("not a name", "Target must be one of this account's packages.")]
    public async Task Publish_ToATargetThatIsNotAnAccountPackage_IsRefused(string target, string expected)
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request() with { Target = target }, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(expected, result.Errors);
    }

    [Theory]
    [InlineData("Breast")]
    [InlineData("breast-")]
    [InlineData("")]
    public async Task Publish_AsANewPackage_WithABadSlug_IsRefused(string slug)
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request() with { NewPackageSlug = slug }, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.StartsWith("NewPackageSlug must be", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_AsANewPackage_WhoseNameExists_IsRefused()
    {
        var writer = new FakeRegistryWriter();
        await writer.CreateManifestAsync(null, "acct-0123456789ab/breast-oncology", "v2026.07.1", "{}", CancellationToken.None);
        await writer.SetLatestPointerAsync(null, "acct-0123456789ab/breast-oncology", "v2026.07.1", CancellationToken.None);
        var (publisher, _, _) = CreatePublisher(writer: writer);

        var result = await publisher.PublishAsync(OwnerId, null, Request() with { NewPackageSlug = "breast-oncology" }, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains("A package named acct-0123456789ab/breast-oncology already exists; choose another slug, or publish a new version of it.", result.Errors);
    }

    [Fact]
    public async Task Publish_WithBothTargetAndSlug_IsRefused()
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(
            OwnerId, null, Request() with { Target = AccountName, NewPackageSlug = "x" }, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.StartsWith("Target and NewPackageSlug are exclusive", StringComparison.Ordinal));
    }

    // ----- v25 (B2 #1001): the formats catalogue at the publish desk ---------

    [Fact]
    public async Task A25Publish_Succeeds_AndStampsTheFormatsItResolvedAgainst()
    {
        // A5 (#1018): the gate accepts 25, so the publisher's B2 wiring is
        // reachable — the loaded formats catalogue goes into the validator and
        // the stamp names it; the snippets and macro files ride along.
        var (publisher, writer, _) = CreatePublisher();
        var (manifest, files) = V25Package.Minimal();

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stamp = WorkflowPackageStamp.Read(writer.Blobs[StampBlob("v2026.07.1")], "x@v1");
        Assert.Equal(TestFormats.Catalog.ResolvedRef, stamp.FormatsRef);
        Assert.Equal(
            files.Keys.Append("manifest.json").Append(WorkflowPackageStamp.FileName).Select(path => $"{AccountName}/v2026.07.1/{path}").Order(StringComparer.Ordinal),
            writer.Blobs.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task A24Publish_StampsTheSameBytes_WithTheFormatsCatalogueLoaded()
    {
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stamp = writer.Blobs[StampBlob("v2026.07.1")];
        Assert.Equal(WorkflowPackageStamp.Compute(manifest, files, Catalog, new List<string>()).ToJson(), stamp);
        Assert.DoesNotContain("formats", stamp);
    }

    // ----- #433: the publication stamp -------------------------------------

    private static string StampBlob(string version) => $"{AccountName}/{version}/{WorkflowPackageStamp.FileName}";

    [Fact]
    public async Task Publish_WritesTheStamp_WithTheCatalogRefAndEveryResolvedContract()
    {
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var expected = WorkflowPackageStamp.Compute(manifest, files, Catalog, new List<string>());
        Assert.Equal(expected.ToJson(), writer.Blobs[StampBlob("v2026.07.1")]);
        Assert.Equal(Catalog.ResolvedRef, WorkflowPackageStamp.Read(writer.Blobs[StampBlob("v2026.07.1")], "x@v1").CatalogRef);
        Assert.Equal("concept-list", expected.Contracts["concept-list"]);

        // Exactly the request's files, the manifest and the stamp — nothing else.
        Assert.Equal(
            files.Keys.Append("manifest.json").Append(WorkflowPackageStamp.FileName).Select(path => $"{AccountName}/v2026.07.1/{path}").Order(StringComparer.Ordinal),
            writer.Blobs.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Publish_NoSchemas_StampsAnEmptyContractsMap()
    {
        var (publisher, writer, _) = CreatePublisher();
        // Every fixture declares concept-list; a package with no schemas is one
        // whose prompt nodes are all text.
        var typed = V9Fixtures.Minimal();
        var manifest = typed with
        {
            Schemas = null,
            Nodes = typed.Nodes!.Select(node => node with
            {
                Output = null,
                // A concept renderer needs a concept-list output; plain text does not.
                Bindings = node.Bindings?.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value with { As = null },
                    StringComparer.Ordinal)
            }).ToList()
        };
        var files = V5Fixtures.Files(manifest).Where(pair => !pair.Key.StartsWith("schemas/", StringComparison.Ordinal))
            .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        var stamp = WorkflowPackageStamp.Read(writer.Blobs[StampBlob("v2026.07.1")], "x@v1");
        Assert.Equal(Catalog.ResolvedRef, stamp.CatalogRef);
        Assert.Empty(stamp.Contracts);
    }

    [Fact]
    public async Task Publish_UploadsTheStampBeforeTheManifest()
    {
        // The manifest is the commit marker: a version is never reachable
        // without its stamp.
        var (publisher, writer, _) = CreatePublisher();

        await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None);

        var stampAt = writer.Writes.IndexOf(StampBlob("v2026.07.1"));
        var manifestAt = writer.Writes.IndexOf($"{AccountName}/v2026.07.1/manifest.json");
        Assert.True(stampAt >= 0 && stampAt < manifestAt, string.Join(", ", writer.Writes));
        Assert.All(writer.Writes.Take(stampAt), path => Assert.DoesNotContain("manifest.json", path));
    }

    [Fact]
    public async Task Publish_VersionConflict_StampsTheFinalVersion()
    {
        var writer = new FakeRegistryWriter();
        await writer.CreateManifestAsync(null, AccountName, "v2026.07.1", "{}", CancellationToken.None);
        var (publisher, _, _) = CreatePublisher(writer: writer);

        var result = await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None);

        Assert.Equal("v2026.07.2", result.Response!.Version);
        Assert.Contains(StampBlob("v2026.07.2"), writer.Blobs.Keys);
        // The conflicted candidate's stamp is orphaned with its files — the
        // same unreachable orphan the loop's comment already describes.
        Assert.Equal(writer.Blobs[StampBlob("v2026.07.1")], writer.Blobs[StampBlob("v2026.07.2")]);
    }

    [Fact]
    public async Task Publish_RejectsPublishJsonInTheRequest_ByPath()
    {
        // The stamp is the publisher's to write. A client-supplied one is a
        // root-level file, which the path rule already refuses.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);
        files[WorkflowPackageStamp.FileName] = "{}";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(
            "File path 'publish.json' is not allowed: expected prompts/<file>, schemas/<file>, macros/<file>, macros/<folder>/<file>, formats/<file>, data/<collection>/<file>, data/<file>, snippets/<folder>/<file>, or snippets/<file>.",
            result.Errors);
        Assert.Empty(writer.Blobs);
    }

    [Fact]
    public async Task Publish_ADeclaredSchemaMatchingNothing_IsRefusedAtTheDesk_AndWritesNothing()
    {
        // Unreferenced, so the validator's closure never saw it; it used to
        // publish and strand at load.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        manifest = manifest with { Schemas = new Dictionary<string, string>(manifest.Schemas!) { ["extra"] = "schemas/extra.json" } };
        var files = V5Fixtures.Files(manifest);
        files["schemas/extra.json"] = TestOutputContracts.ConceptListSchema.TrimEnd().TrimEnd('}') + ", \"x-drift\": true }";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains($"Schema 'extra' matches no contract in {Catalog.ResolvedRef}.", result.Errors);
        Assert.Empty(writer.Blobs);
    }

    [Fact]
    public async Task Publish_VersionConflict_RereadsBumpsAndRetries()
    {
        // A manifest already exists at the candidate version but the latest
        // pointer lags behind (stale pointer) — the retry must bump past the
        // collision, not re-collide.
        var writer = new FakeRegistryWriter();
        await writer.CreateManifestAsync(null, AccountName, "v2026.07.1", "{}", CancellationToken.None);
        var (publisher, _, _) = CreatePublisher(writer: writer);

        var result = await publisher.PublishAsync(OwnerId, null, Request(), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal("v2026.07.2", result.Response!.Version);
        Assert.Equal("v2026.07.2", writer.LatestPointers[AccountName]);
    }

    [Fact]
    public async Task Publish_ForeignSource_IsForbidden()
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request(source: "acct-999999999999@v2026.07.1"), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.True(result.Forbidden);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not a ref")]
    [InlineData("general@latest")]
    public async Task Publish_RejectsMissingOrNonConcreteSource(string? source)
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request(source: source), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False(result.Forbidden);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public async Task Publish_UnresolvableSource_Errors()
    {
        var (publisher, _, _) = CreatePublisher();

        var result = await publisher.PublishAsync(OwnerId, null, Request(source: "general@v2020.01.1"), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Contains("could not be resolved", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("wwwroot/evil.md")]
    [InlineData("prompts/..")]
    [InlineData("data/standards/nested/deeper.md")]
    [InlineData("prompts/sub/dir.md")]
    // #318: the value pattern matches "data/.." and "data/." by shape, so the
    // traversal guard is the only thing rejecting them. It became load-bearing
    // the moment one-segment data paths were allowed.
    [InlineData("data/..")]
    [InlineData("data/.")]
    [InlineData("data/../escape.txt")]
    [InlineData("data/./x.txt")]
    // "data/" is the one string the value pattern's + and * forms disagree on,
    // and the traversal guard rejects it under either. Pinned here so the
    // behaviour is covered no matter which check happens to catch it.
    [InlineData("data/")]
    public async Task Publish_RejectsIllegalPaths(string path)
    {
        var (publisher, _, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);
        files[path] = "content";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Contains(path, StringComparison.Ordinal) && error.Contains("not allowed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_RejectsStrayFiles_TheReverseClosure()
    {
        var (publisher, _, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);
        files["prompts/unreferenced.md"] = "not in the manifest";

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Contains("prompts/unreferenced.md", StringComparison.Ordinal) && error.Contains("not referenced", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_ASpecStylePrelude_Publishes()
    {
        // #978: the format's prelude convention is prompts/_<name>.md (the v5
        // example, every conformance vector) — which the path rule accepts.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        Assert.Equal("prompts/_snomed-tool-guidance.md", manifest.Preludes!["snomed-tool-guidance"]);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: V5Fixtures.Files(manifest)), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join("; ", result.Errors));
        Assert.Contains(writer.Blobs, blob => blob.Key.EndsWith("prompts/_snomed-tool-guidance.md", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_AnEditorStylePreludePath_IsRefusedByName()
    {
        // #978: the editor used to write a NEW prelude at preludes/<id>.md — a
        // directory the path rule never allowed, so an editor-authored prelude
        // never published. The editor no longer creates preludes; this pins the
        // door's answer so the two cannot disagree silently again.
        var (publisher, writer, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest() with
        {
            Preludes = new Dictionary<string, string> { ["snomed-tool-guidance"] = "preludes/snomed-tool-guidance.md" }
        };
        var files = V5Fixtures.Files(manifest);
        files["preludes/snomed-tool-guidance.md"] = files["prompts/_snomed-tool-guidance.md"];
        files.Remove("prompts/_snomed-tool-guidance.md");

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("'preludes/snomed-tool-guidance.md'") && e.Contains("is not allowed"));
        Assert.Empty(writer.Blobs);
    }

    [Fact]
    public async Task Publish_AMacroCarryingPackage_Publishes()
    {
        // #623's live demo surfaced the gap: the path rule and the reverse
        // closure predate v11's macros, so no macro-carrying package could
        // pass the desk — v11's own example went in through the content
        // repo and never exercised this door.
        var (publisher, writer, _) = CreatePublisher();
        var (manifest, files) = V11Fixtures.WithMacro();
        // The shared fixture bundle carries the guidelines collection the
        // minimal manifest never references; a real client sends the closure.
        var sent = files.Where(f => !f.Key.StartsWith("data/guidelines/", StringComparison.Ordinal))
            .ToDictionary(f => f.Key, f => f.Value, StringComparer.Ordinal);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: sent), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join("; ", result.Errors));
        Assert.NotEmpty(writer.Blobs);
    }

    [Fact]
    public async Task Publish_AnUnreferencedMacroFile_IsAStray()
    {
        var (publisher, _, _) = CreatePublisher();
        var (manifest, files) = V11Fixtures.WithMacro();
        var withStray = new Dictionary<string, string>(files, StringComparer.Ordinal)
        {
            ["macros/unreferenced.md"] = "not in the manifest"
        };

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: withStray), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Contains("macros/unreferenced.md", StringComparison.Ordinal) && error.Contains("not referenced", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_RejectsOversizedFiles()
    {
        var (publisher, _, _) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);
        files[V5Fixtures.StandardsDir + "hpi.md"] = new string('x', 300 * 1024);

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Contains("per-file limit", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Publish_InvalidPackage_ReturnsValidatorErrors_AndWritesNothing()
    {
        var (publisher, writer, settings) = CreatePublisher();
        var manifest = V5Fixtures.Manifest();
        var files = V5Fixtures.Files(manifest);
        files.Remove("prompts/identify-problem.md");

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Errors);
        Assert.Empty(writer.Blobs);
        Assert.Null(await settings.GetAsync(OwnerId, WorkflowPackagePinResolver.PackagePinSettingKey, CancellationToken.None));
    }

    [Fact]
    public async Task A30Publish_GoesThroughThe5To30Validator_AndIsStoredAt30()
    {
        // #1571: the newest version the 5–30 validator checks publishes as before (the 5 case is every V5Fixtures publish above)
        var (publisher, writer, _) = CreatePublisher();
        var (manifest, files) = V30Package.Minimal();

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest, files: files), CancellationToken.None);

        Assert.True(result.Succeeded, string.Join(" | ", result.Errors));
        Assert.Equal(30, writer.ReadManifest(AccountName, "v2026.07.1").SpecVersion);
        Assert.Equal("v2026.07.1", writer.LatestPointers[AccountName]);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(32)]
    public async Task APublishAtAVersionTheEngineDoesNotAdmit_IsS09001_ListingTheVersionsTo31_AndWritesNothing(int specVersion)
    {
        // the version beside the refused one: a 5 package at 4, a 30 package at 32 (its files as 25 and later lay them out)
        var (publisher, writer, _) = CreatePublisher();
        var (manifest, files) = specVersion < 5 ? (V5Fixtures.Manifest(), V5Fixtures.Files(V5Fixtures.Manifest())) : V30Package.Minimal();

        var result = await publisher.PublishAsync(OwnerId, null, Request(manifest: manifest with { SpecVersion = specVersion }, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        var refusal = Assert.Single(result.Errors, error => error.StartsWith($"specVersion {specVersion} is not supported", StringComparison.Ordinal));
        Assert.EndsWith(", 29, 30 or 31 (pre-v5 packages are archived; see registry-operations.md).", refusal, StringComparison.Ordinal);
        Assert.Empty(writer.Blobs);
    }

    private static WorkflowPackagePublisher PublisherWhoseSourceIsRefused(WorkflowPackageSpecVersionException refusal, FakeRegistryWriter writer, FakeOwnership ownership)
    {
        var store = Substitute.For<IWorkflowPackageStore>();
        store.ResolveAsync(Arg.Any<WorkflowPackageRef>(), Arg.Any<CancellationToken>())
            .Returns<Task<WorkflowPackage>>(_ => throw refusal);
        return new WorkflowPackagePublisher(
            store,
            writer,
            new FakeSettingsStore(),
            Catalog,
            new FixedTimeProvider(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero)),
            NullLogger<WorkflowPackagePublisher>.Instance,
            ownership,
            TestFormats.Catalog);
    }

    [Fact]
    public async Task TheRoute_AnswersAPublishWhoseSourceTheReaderRefuses_400WithTheReadersSentence()
    {
        // the refusal is a 400 { errors } with no Forbidden and no report, not the 500 an escaping exception made
        const string source = "general@v2026.12.1";
        var refusal = Assert.Throws<WorkflowPackageSpecVersionException>(() =>
            WorkflowPackageStore.ReadManifest("""{"specVersion":31}""", source));
        var writer = new FakeRegistryWriter();
        var authorizer = Substitute.For<IAccountAuthorizer>();
        authorizer.AuthorizeAsync(Arg.Any<Microsoft.Azure.Functions.Worker.Http.HttpRequestData>(), Arg.Any<CancellationToken>())
            .Returns(Consultologist.Api.Tests.V31Engine.AdminDrainTests.Admin.Account(OwnerId));
        var functions = new WorkflowPackages(
            Substitute.For<IWorkflowPackageStore>(), Substitute.For<IWorkflowPackagePinResolver>(),
            PublisherWhoseSourceIsRefused(refusal, writer, new FakeOwnership()),
            ingestor: null!, lineage: null!, containerFactory: null!, authorizer,
            Substitute.For<IWorkflowPackageOwnership>(), NullLogger<WorkflowPackages>.Instance);
        var (manifest, files) = V30Package.Minimal();
        var body = System.Text.Json.JsonSerializer.Serialize(Request(source: source, manifest: manifest, files: files), WorkflowPackageManifestJson.WriteOptions);

        var response = await functions.PublishAsync(Consultologist.Api.Tests.V31Engine.FakeHttp.Request("POST", body));

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        var answered = System.Text.Json.Nodes.JsonNode.Parse(Consultologist.Api.Tests.V31Engine.FakeHttp.TextOf(response))!;
        Assert.Equal(refusal.Message, (string)Assert.Single(answered["errors"]!.AsArray())!);
        Assert.Empty(writer.Blobs);
    }

    [Theory]
    [InlineData(31, "Workflow package general@v2026.12.1 is specVersion 31, which the specVersion 5 to 30 reader does not read.")]
    [InlineData(32, null)]
    [InlineData(4, null)]
    public async Task APublishWhoseSourceTheReaderRefuses_IsRefusedInTheReadersWords_AndWritesNothing(int sourceSpecVersion, string? sentence)
    {
        // the source resolves by throwing what the 5-30 reader throws for it; the body is a valid 30 package
        const string source = "general@v2026.12.1";
        var refusal = Assert.Throws<WorkflowPackageSpecVersionException>(() =>
            WorkflowPackageStore.ReadManifest($$"""{"specVersion":{{sourceSpecVersion}}}""", source));
        var writer = new FakeRegistryWriter();
        var ownership = new FakeOwnership();
        var publisher = PublisherWhoseSourceIsRefused(refusal, writer, ownership);
        var (manifest, files) = V30Package.Minimal();

        var result = await publisher.PublishAsync(OwnerId, null, Request(source: source, manifest: manifest, files: files), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.False(result.Forbidden);
        var error = Assert.Single(result.Errors);
        Assert.Equal(refusal.Message, error);
        if (sentence != null)
        {
            Assert.Equal(sentence, error);
        }
        else
        {
            Assert.StartsWith($"Workflow package general@v2026.12.1 is specVersion {sourceSpecVersion}; this engine runs specVersion 5 or 6 or ", error, StringComparison.Ordinal);
            Assert.EndsWith(" or 30 or 31. Pre-v5 packages are archived and not executable.", error, StringComparison.Ordinal);
        }

        Assert.Empty(writer.Blobs);
        Assert.Empty(ownership.Records);
    }
}

internal sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _nowUtc;

    public FixedTimeProvider(DateTimeOffset nowUtc)
    {
        _nowUtc = nowUtc;
    }

    public override DateTimeOffset GetUtcNow() => _nowUtc;
}

internal sealed class FakeRegistryWriter : IWorkflowPackageRegistryWriter
{
    public Dictionary<string, string> Blobs { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> LatestPointers { get; } = new(StringComparer.Ordinal);
    private readonly HashSet<string> _manifests = new(StringComparer.Ordinal);

    /// <summary>#433: every blob path in the order it was written — the stamp must precede the manifest.</summary>
    public List<string> Writes { get; } = new();

    /// <summary>#602: the kind each write carried, by blob path (the latest pointer under "{name}/latest.json"). A recorder — the kind→container mapping is the factory theory's job.</summary>
    public Dictionary<string, string?> KindByPath { get; } = new(StringComparer.Ordinal);

    public Task<string?> ReadLatestVersionAsync(string? accountKind, string name, CancellationToken cancellationToken) =>
        Task.FromResult(LatestPointers.TryGetValue(name, out var version) ? version : null);

    public Task UploadFileAsync(string? accountKind, string name, string version, string path, string content, CancellationToken cancellationToken)
    {
        Blobs[$"{name}/{version}/{path}"] = content;
        Writes.Add($"{name}/{version}/{path}");
        KindByPath[$"{name}/{version}/{path}"] = accountKind;
        return Task.CompletedTask;
    }

    public Task CreateManifestAsync(string? accountKind, string name, string version, string manifestJson, CancellationToken cancellationToken)
    {
        var key = $"{name}/{version}/manifest.json";

        if (!_manifests.Add(key))
        {
            throw new WorkflowPackageVersionConflictException(
                $"{name}@{version}",
                new InvalidOperationException("manifest exists"));
        }

        Blobs[key] = manifestJson;
        Writes.Add(key);
        KindByPath[key] = accountKind;
        return Task.CompletedTask;
    }

    public Task<int> DeletePackageAsync(string name, CancellationToken cancellationToken)
    {
        // #559: every blob under {name}/, the latest pointer included.
        var keys = Blobs.Keys.Where(k => k.StartsWith($"{name}/", StringComparison.Ordinal)).ToList();
        foreach (var key in keys)
        {
            Blobs.Remove(key);
            _manifests.Remove(key);
        }

        LatestPointers.Remove(name);
        return Task.FromResult(keys.Count);
    }

    public Task SetLatestPointerAsync(string? accountKind, string name, string version, CancellationToken cancellationToken)
    {
        LatestPointers[name] = version;
        KindByPath[$"{name}/latest.json"] = accountKind;
        return Task.CompletedTask;
    }

    public WorkflowPackageManifest ReadManifest(string name, string version)
    {
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return System.Text.Json.JsonSerializer.Deserialize<WorkflowPackageManifest>(
            Blobs[$"{name}/{version}/manifest.json"], options)!;
    }
}

internal sealed class FakePackageStore : IWorkflowPackageStore
{
    private readonly string _knownRef;
    private readonly WorkflowPackageManifest _manifest;
    private readonly Dictionary<string, string> _files;

    public FakePackageStore(
        string knownRef,
        WorkflowPackageManifest? manifest = null,
        Dictionary<string, string>? files = null)
    {
        _knownRef = knownRef;
        _manifest = manifest ?? V5Fixtures.Manifest();
        _files = files ?? V5Fixtures.Files(_manifest);
    }

    public Task<WorkflowPackage> ResolveAsync(WorkflowPackageRef packageRef, CancellationToken cancellationToken)
    {
        if (!string.Equals(packageRef.ToString(), _knownRef, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Workflow package blob '{packageRef}' was not found (fake).");
        }

        // Resolve the data table as the real store does. It used to come back
        // null, which made the parent unusable for anything that compares a
        // fork against its origin (#310).
        var errors = new List<string>();
        var data = WorkflowDataResolver.Resolve(_manifest, _files, errors);

        return Task.FromResult(new WorkflowPackage(_manifest, Data: data, SourceFiles: _files));
    }
}

internal sealed class FakeSettingsStore : IAccountSettingsStore
{
    private readonly Dictionary<(string AppUserId, string Key), AccountSetting> _settings = new();

    // #1570 (D14): a new ETag for each write, as the table gives one
    private readonly Dictionary<(string AppUserId, string Key), string> _etags = new();
    private int _writes;

    public Task<AccountSetting?> GetAsync(string appUserId, string key, CancellationToken cancellationToken) =>
        Task.FromResult(_settings.TryGetValue((appUserId, key), out var setting) ? setting : null);

    public Task SaveAsync(string appUserId, string key, string value, string contentType, CancellationToken cancellationToken)
    {
        _settings[(appUserId, key)] = new AccountSetting(key, value, contentType, DateTimeOffset.UtcNow);
        _etags[(appUserId, key)] = $"W/\"{++_writes}\"";
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string appUserId, string key, CancellationToken cancellationToken)
    {
        _settings.Remove((appUserId, key));
        _etags.Remove((appUserId, key));
        return Task.CompletedTask;
    }

    public Task<VersionedAccountSetting?> GetVersionedAsync(string appUserId, string key, CancellationToken cancellationToken) =>
        Task.FromResult(_settings.TryGetValue((appUserId, key), out var setting)
            ? new VersionedAccountSetting(setting, _etags[(appUserId, key)])
            : null);

    public async Task<bool> SaveIfUnchangedAsync(string appUserId, string key, string value, string contentType, string etag, CancellationToken cancellationToken)
    {
        if (!_etags.TryGetValue((appUserId, key), out var current) || current != etag)
            return false;
        await SaveAsync(appUserId, key, value, contentType, cancellationToken);
        return true;
    }

    public Task<int> DeleteAllAsync(string appUserId, CancellationToken cancellationToken)
    {
        var keys = _settings.Keys.Where(k => k.AppUserId == appUserId).ToList();
        foreach (var key in keys)
        {
            _settings.Remove(key);
            _etags.Remove(key);
        }

        return Task.FromResult(keys.Count);
    }
}

public class ContainerRoutingTests
{
    private static WorkflowPackageBlobContainerFactory CreateFactory(bool withPublicUri)
    {
        var settings = new Dictionary<string, string?>
        {
            ["WorkflowPackages:ConnectionStringName"] = "TestRegistryConnection",
            ["TestRegistryConnection"] = "UseDevelopmentStorage=true"
        };

        if (withPublicUri)
        {
            settings["WorkflowPackages:PublicBlobServiceUri"] = "https://public.example.net";
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        return new WorkflowPackageBlobContainerFactory(
            configuration,
            NSubstitute.Substitute.For<Azure.Core.TokenCredential>(),
            NullLogger<WorkflowPackageBlobContainerFactory>.Instance);
    }

    [Theory]
    [InlineData("oncology/breast", false)]
    [InlineData("acct-0123456789ab/oncology/breast", true)]
    [InlineData("acct-0123456789ab-breast", true)]
    public void ANestedName_RoutesByItsFirstSegment(string name, bool isPrivate)
    {
        // #448: the account root is the first segment, so the prefix rule
        // that routes to the private drive holds for every depth.
        Assert.Equal(isPrivate, WorkflowPackageNaming.IsAccountPackage(name));
    }

    // #602: the account's kind names the private container — TextBlobNaming's
    // rule, null and "" falling to personal (the JobOutputsBlobStore table).
    [Theory]
    [InlineData(SignInKinds.Organisation, WorkflowPackageBlobContainerFactory.OrganisationContainerName)]
    [InlineData(SignInKinds.Personal, WorkflowPackageBlobContainerFactory.PersonalContainerName)]
    [InlineData(null, WorkflowPackageBlobContainerFactory.PersonalContainerName)]
    [InlineData("", WorkflowPackageBlobContainerFactory.PersonalContainerName)]
    public void TheKind_NamesThePrivateContainer(string? accountKind, string container)
    {
        Assert.Equal(container, WorkflowPackageBlobContainerFactory.ContainerFor(accountKind));
        Assert.Equal(container, CreateFactory(withPublicUri: true).GetContainer(accountKind).Name);
    }

    [Fact]
    public void RepoOwnedName_RoutesToThePublicContainer()
    {
        var factory = CreateFactory(withPublicUri: true);
        var candidate = Assert.Single(factory.GetContainersFor("general"));
        Assert.Equal("public.example.net", candidate.Uri.Host);
    }

    [Fact]
    public void AccountName_RoutesToThePrivatePair_EvenWithPublicConfigured()
    {
        // #602: a fork's candidates are the org/personal pair, in that order —
        // a fork lives in exactly one, so the first hit is the only hit.
        var factory = CreateFactory(withPublicUri: true);
        var candidates = factory.GetContainersFor("acct-0123456789ab");
        Assert.Equal(
            new[] { WorkflowPackageBlobContainerFactory.OrganisationContainerName, WorkflowPackageBlobContainerFactory.PersonalContainerName },
            candidates.Select(container => container.Name));
        Assert.DoesNotContain(candidates, container => container.Uri.Host == "public.example.net");
    }

    [Fact]
    public void NoPublicUri_RepoNamesFallToThePrivatePair()
    {
        var factory = CreateFactory(withPublicUri: false);
        Assert.Equal(
            factory.GetPrivateContainers().Select(container => container.Uri),
            factory.GetContainersFor("general").Select(container => container.Uri));
    }

    [Fact]
    public void TheWriterTarget_IsNeverThePublicContainer()
    {
        var factory = CreateFactory(withPublicUri: true);
        Assert.NotEqual("public.example.net", factory.GetContainer(SignInKinds.Organisation).Uri.Host);
        Assert.NotEqual("public.example.net", factory.GetContainer(SignInKinds.Personal).Uri.Host);
    }

    [Fact]
    public void ThePrivatePair_IsOrgThenPersonal()
    {
        var factory = CreateFactory(withPublicUri: false);
        Assert.Equal(
            new[] { WorkflowPackageBlobContainerFactory.OrganisationContainerName, WorkflowPackageBlobContainerFactory.PersonalContainerName },
            factory.GetPrivateContainers().Select(container => container.Name));
    }
}

public class PublicChainAssembleTests
{
    private static readonly IReadOnlyList<string> PackageBlobs = new[]
    {
        "general/latest.json",
        "general/v2026.07.1/manifest.json",
        "general/v2026.07.6/manifest.json",
        "general/v2026.07.6/prompts/identify-problem.md",
        "general/v2026.07.10/manifest.json"
    };

    private static readonly IReadOnlyList<string> ContractBlobs = new[]
    {
        "latest.json",
        "v2026.07.1/output-contracts.json",
        "v2026.07.1/schemas/concept-list.json"
    };

    private static readonly IReadOnlyList<string> AgentBlobs = new[]
    {
        "test-json/latest.json",
        "test-json/47/definition.yaml",
        "concept-extraction/latest.json",
        "concept-extraction/1/definition.yaml"
    };

    private static readonly IReadOnlyDictionary<string, string> SmallFiles = new Dictionary<string, string>
    {
        ["workflow-packages/general/latest.json"] = """{"version": "v2026.07.10"}""",
        ["output-contracts/latest.json"] = """{"version": "v2026.07.1"}""",
        ["output-contracts/v2026.07.1/output-contracts.json"] =
            """{"version": "v2026.07.1", "contracts": {"text": {"agentName": "test-json", "agentVersion": "47"}, "concept-list": {"agentName": "concept-extraction", "agentVersion": "1", "schemaFile": "schemas/concept-list.json"}}}""",
        ["agent-definitions/test-json/latest.json"] = """{"version": "47"}""",
        ["agent-definitions/concept-extraction/latest.json"] = """{"version": "1"}"""
    };

    [Fact]
    public void Assemble_BuildsTheWholeChainView()
    {
        var chain = PublicRegistryReader.Assemble(PackageBlobs, ContractBlobs, AgentBlobs, SmallFiles, DateTimeOffset.UnixEpoch);

        var package = Assert.Single(chain.Packages);
        Assert.Equal("general", package.Name);
        Assert.Equal("v2026.07.10", package.Latest);
        // CalVer-numeric ordering, not lexicographic: .10 sorts after .6.
        Assert.Equal(new[] { "v2026.07.1", "v2026.07.6", "v2026.07.10" }, package.Versions);

        Assert.NotNull(chain.OutputContracts);
        Assert.Equal("v2026.07.1", chain.OutputContracts!.Latest);
        Assert.Equal(new[] { "v2026.07.1" }, chain.OutputContracts.Versions);
        Assert.Equal("test-json", chain.OutputContracts.Contracts!["text"].AgentName);
        Assert.False(chain.OutputContracts.Contracts["text"].HasSchema);
        Assert.True(chain.OutputContracts.Contracts["concept-list"].HasSchema);

        Assert.Equal(2, chain.AgentDefinitions.Count);
        var conceptAgent = chain.AgentDefinitions.First(a => a.Name == "concept-extraction");
        Assert.Equal("1", conceptAgent.Latest);
        Assert.Equal(new[] { "1" }, conceptAgent.Versions);
    }

    [Fact]
    public void Assemble_EmptyRegistries_ProducesEmptyView()
    {
        var chain = PublicRegistryReader.Assemble(
            Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>(),
            new Dictionary<string, string>(), DateTimeOffset.UnixEpoch);

        Assert.Empty(chain.Packages);
        Assert.Null(chain.OutputContracts);
        Assert.Empty(chain.AgentDefinitions);
    }

    [Fact]
    public void Assemble_UnparseablePointerOrCatalog_DegradesGracefully()
    {
        var files = new Dictionary<string, string>
        {
            ["workflow-packages/general/latest.json"] = "not json",
            ["output-contracts/latest.json"] = """{"version": "v2026.07.1"}""",
            ["output-contracts/v2026.07.1/output-contracts.json"] = "also not json"
        };

        var chain = PublicRegistryReader.Assemble(PackageBlobs, ContractBlobs, Array.Empty<string>(), files, DateTimeOffset.UnixEpoch);

        Assert.Null(chain.Packages[0].Latest);
        Assert.NotNull(chain.OutputContracts);
        Assert.Null(chain.OutputContracts!.Contracts);
    }
}

public class WorkflowPackageLineageTests
{
    private static WorkflowPackageRef Ref(string value)
    {
        Assert.True(WorkflowPackageRef.TryParse(value, out var parsed));
        return parsed!;
    }

    private static Func<WorkflowPackageRef, Task<string?>> Reader(Dictionary<string, string?> derivedFrom) =>
        reference => derivedFrom.TryGetValue(reference.ToString(), out var parent)
            ? Task.FromResult(parent)
            : throw new InvalidOperationException($"Workflow package '{reference}' was not found in the registry.");

    [Fact]
    public async Task Walk_RootPackage_SingleElementChain()
    {
        var chain = await WorkflowPackageLineageResolver.WalkAsync(
            Ref("general@v2026.07.6"),
            Reader(new Dictionary<string, string?> { ["general@v2026.07.6"] = null }));

        Assert.Equal(new[] { "general@v2026.07.6" }, chain);
    }

    [Fact]
    public async Task Walk_ForkToRoot_OrderedChain()
    {
        var chain = await WorkflowPackageLineageResolver.WalkAsync(
            Ref("acct-0123456789ab@v2026.07.2"),
            Reader(new Dictionary<string, string?>
            {
                ["acct-0123456789ab@v2026.07.2"] = "acct-0123456789ab@v2026.07.1",
                ["acct-0123456789ab@v2026.07.1"] = "general@v2026.07.6",
                ["general@v2026.07.6"] = null
            }));

        Assert.Equal(
            new[] { "acct-0123456789ab@v2026.07.2", "acct-0123456789ab@v2026.07.1", "general@v2026.07.6" },
            chain);
    }

    [Fact]
    public async Task Walk_LatestStart_Rejected()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            WorkflowPackageLineageResolver.WalkAsync(Ref("general@latest"), Reader(new())));
    }

    [Fact]
    public async Task Walk_Cycle_Trips()
    {
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            WorkflowPackageLineageResolver.WalkAsync(
                Ref("a@v2026.07.1"),
                Reader(new Dictionary<string, string?>
                {
                    ["a@v2026.07.1"] = "b@v2026.07.1",
                    ["b@v2026.07.1"] = "a@v2026.07.1"
                })));

        Assert.Contains("cycle", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Walk_ALongChain_WalksToItsRoot()
    {
        // #463: a chain is as long as a package's history — one hop per
        // republish — and the tenth was already published when a cap of ten
        // fired. Forty versions back to a root, no cap, the visited set as the
        // only guard.
        var derivedFrom = new Dictionary<string, string?>();
        for (var i = 1; i <= 40; i++)
        {
            derivedFrom[$"p@v2026.07.{i}"] = $"p@v2026.07.{i + 1}";
        }
        derivedFrom["p@v2026.07.41"] = null;

        var chain = await WorkflowPackageLineageResolver.WalkAsync(Ref("p@v2026.07.1"), Reader(derivedFrom));

        Assert.Equal(41, chain.Count);
        Assert.Equal("p@v2026.07.1", chain[0]);
        Assert.Equal("p@v2026.07.41", chain[^1]);
    }

    [Fact]
    public async Task Walk_InvalidDerivedFrom_FailsLoud()
    {
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            WorkflowPackageLineageResolver.WalkAsync(
                Ref("a@v2026.07.1"),
                Reader(new Dictionary<string, string?> { ["a@v2026.07.1"] = "general@latest" })));

        Assert.Contains("invalid derivedFrom", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Walk_MissingPackage_SurfacesTheRef()
    {
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            WorkflowPackageLineageResolver.WalkAsync(
                Ref("a@v2026.07.1"),
                Reader(new Dictionary<string, string?> { ["a@v2026.07.1"] = "gone@v2026.07.1" })));

        Assert.Contains("gone@v2026.07.1", ex.Message, StringComparison.Ordinal);
    }

    private static readonly System.Text.Json.JsonSerializerOptions TypedRead = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// #1571: a stored <c>manifest.json</c> at <paramref name="specVersion"/>: 5 the v5 case naming
    /// <c>general@v2026.07.6</c>, 30 and 31 the in-repo <c>example-two-documents</c> (vendored and migrated), each naming
    /// <c>general@v2026.07.9</c>.
    /// </summary>
    private static string StoredManifest(int specVersion) => specVersion switch
    {
        5 => System.Text.Json.JsonSerializer.Serialize(
            V5Fixtures.Manifest() with { DerivedFrom = "general@v2026.07.6" }, WorkflowPackageManifestJson.WriteOptions),
        30 => File.ReadAllText(Path.Combine(ByteEquivalence.ByteEquivalenceFixtures.Root, "vendored", "example-two-documents", "manifest.json")),
        31 => File.ReadAllText(Path.Combine(ByteEquivalence.ByteEquivalenceFixtures.Root, "migrated", "example-two-documents", "manifest.json")),
        _ => throw new ArgumentOutOfRangeException(nameof(specVersion)),
    };

    [Theory]
    [InlineData(5, "general@v2026.07.6")]
    [InlineData(30, "general@v2026.07.9")]
    [InlineData(31, "general@v2026.07.9")]
    public void TheLineage_ReadsDerivedFrom_FromAStoredManifest_AtEachVersion(int specVersion, string expected)
    {
        Assert.Equal(expected, WorkflowPackageLineageResolver.DerivedFromOf(StoredManifest(specVersion), "example-two-documents@v2026.11.3"));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(30)]
    public void AtFiveAndThirty_TheLineageReadsWhatTheTypedManifestRead(int specVersion)
    {
        var stored = StoredManifest(specVersion);

        Assert.Equal(
            System.Text.Json.JsonSerializer.Deserialize<WorkflowPackageManifest>(stored, TypedRead)!.DerivedFrom,
            WorkflowPackageLineageResolver.DerivedFromOf(stored, "example-two-documents@v2026.11.3"));
    }

    [Theory]
    [InlineData("""{"name":"general","version":"v2026.11.3","specVersion":30}""")]
    [InlineData("""{"name":"general","version":"v2026.11.3","specVersion":30,"derivedFrom":null}""")]
    [InlineData("""{"name":"general","version":"v2026.11.3","specVersion":30,"DerivedFrom":"general@v2026.07.6"}""")]
    [InlineData("""{"name":"general","version":"v2026.11.3","specVersion":30,"derivedFrom":"general@v2026.07.5","derivedFrom":"general@v2026.07.6"}""")]
    public void TheMembersSpelling_IsReadAsTheTypedManifestReadIt(string stored)
    {
        Assert.Equal(
            System.Text.Json.JsonSerializer.Deserialize<WorkflowPackageManifest>(stored, TypedRead)!.DerivedFrom,
            WorkflowPackageLineageResolver.DerivedFromOf(stored, "general@v2026.11.3"));
    }

    [Fact]
    public async Task TheChain_ThroughA31Version_ReachesIts30AncestorAndThatOnesRoot()
    {
        var at31 = System.Text.Json.Nodes.JsonNode.Parse(StoredManifest(31))!.AsObject();
        at31["version"] = "v2026.12.1";
        at31["derivedFrom"] = "example-two-documents@v2026.11.3";
        var registry = new Dictionary<string, string>
        {
            ["example-two-documents@v2026.12.1"] = at31.ToJsonString(),
            ["example-two-documents@v2026.11.3"] = StoredManifest(30),
            ["general@v2026.07.9"] = System.Text.Json.JsonSerializer.Serialize(V5Fixtures.Manifest(), WorkflowPackageManifestJson.WriteOptions),
        };

        var chain = await WorkflowPackageLineageResolver.WalkAsync(
            Ref("example-two-documents@v2026.12.1"),
            reference => Task.FromResult(WorkflowPackageLineageResolver.DerivedFromOf(registry[reference.ToString()], reference.ToString())));

        Assert.Equal(new[] { "example-two-documents@v2026.12.1", "example-two-documents@v2026.11.3", "general@v2026.07.9" }, chain);
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("[]")]
    [InlineData("\"general\"")]
    [InlineData("""{"specVersion":30,"derivedFrom":7}""")]
    public void AManifestTheLineageCannotRead_IsAJsonException_AsBefore(string stored)
    {
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => System.Text.Json.JsonSerializer.Deserialize<WorkflowPackageManifest>(stored, TypedRead));
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => WorkflowPackageLineageResolver.DerivedFromOf(stored, "general@v2026.11.3"));
    }

    [Fact]
    public void AManifestThatIsJsonNull_IsEmptyOrMalformed_AsBefore()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => WorkflowPackageLineageResolver.DerivedFromOf("null", "general@v2026.11.3"));

        Assert.Equal("Workflow package manifest for 'general@v2026.11.3' is empty or malformed.", ex.Message);
    }
}

public class AccountPackageListingTests
{
    [Fact]
    public void Build_ParsesVersionsAndLatestPointer()
    {
        var summary = AccountPackageListing.Build(
            "acct-1234567890ab",
            new[]
            {
                "acct-1234567890ab/v2026.07.1/manifest.json",
                "acct-1234567890ab/v2026.07.1/prompts/section.md",
                "acct-1234567890ab/v2026.07.2/manifest.json",
                "acct-1234567890ab/latest.json"
            },
            """{"version":"v2026.07.2"}""");

        Assert.Equal("acct-1234567890ab", summary.Name);
        Assert.Equal("v2026.07.2", summary.Latest);
        Assert.Equal(new[] { "v2026.07.1", "v2026.07.2" }, summary.Versions);
    }

    [Fact]
    public void Build_NoBlobs_IsAnEmptySummary()
    {
        var summary = AccountPackageListing.Build("acct-1234567890ab", Array.Empty<string>(), null);

        Assert.Null(summary.Latest);
        Assert.Empty(summary.Versions);
    }

    [Fact]
    public void Build_MalformedPointer_DegradesToNoLatest()
    {
        var summary = AccountPackageListing.Build(
            "acct-1234567890ab",
            new[] { "acct-1234567890ab/v2026.07.1/manifest.json" },
            "{not json");

        Assert.Null(summary.Latest);
        Assert.Equal(new[] { "v2026.07.1" }, summary.Versions);
    }

    [Fact]
    public void Build_IgnoresForeignAndNonManifestBlobs()
    {
        var summary = AccountPackageListing.Build(
            "acct-1234567890ab",
            new[]
            {
                "acct-000000000000/v2026.07.9/manifest.json",
                "acct-1234567890ab/v2026.07.1/data/standards/index.json",
                "acct-1234567890ab/v2026.07.1/manifest.json"
            },
            null);

        Assert.Equal(new[] { "v2026.07.1" }, summary.Versions);
    }
}

public class AccountPackageListingSpecTests
{
    [Fact]
    public void Build_CarriesSpecVersions()
    {
        var summary = AccountPackageListing.Build(
            "acct-1234567890ab",
            new[] { "acct-1234567890ab/v2026.07.1/manifest.json" },
            null,
            new Dictionary<string, int> { ["v2026.07.1"] = 5 });

        Assert.NotNull(summary.SpecVersions);
        Assert.Equal(5, summary.SpecVersions!["v2026.07.1"]);
    }

    [Theory]
    [InlineData("""{"specVersion":5}""", 5)]
    [InlineData("""{"specVersion":2,"prompts":[]}""", 2)]
    [InlineData("""{"name":"x"}""", null)]
    [InlineData("""{"specVersion":"five"}""", null)]
    [InlineData("{not json", null)]
    public void ReadSpecVersion_ParsesOrDegrades(string manifestJson, int? expected)
    {
        Assert.Equal(expected, AccountPackageListing.ReadSpecVersion(manifestJson));
    }

    [Fact]
    public void Assemble_MapsSpecVersionsPerPackage()
    {
        var chain = PublicRegistryReader.Assemble(
            new[]
            {
                "general/v2026.07.3/manifest.json",
                "general/v2026.07.6/manifest.json"
            },
            Array.Empty<string>(),
            Array.Empty<string>(),
            new Dictionary<string, string>(),
            DateTimeOffset.UtcNow,
            new Dictionary<string, int>
            {
                ["general/v2026.07.3"] = 2,
                ["general/v2026.07.6"] = 5
            });

        var package = Assert.Single(chain.Packages);
        Assert.Equal(2, package.SpecVersions!["v2026.07.3"]);
        Assert.Equal(5, package.SpecVersions!["v2026.07.6"]);
    }

    [Fact]
    public void Assemble_WithoutSpecVersions_LeavesSummariesNull()
    {
        var chain = PublicRegistryReader.Assemble(
            new[] { "general/v2026.07.6/manifest.json" },
            Array.Empty<string>(),
            Array.Empty<string>(),
            new Dictionary<string, string>(),
            DateTimeOffset.UtcNow);

        Assert.Null(Assert.Single(chain.Packages).SpecVersions);
    }
}

/// <summary>#447: ownership records, in memory. Empty by default, so the derived-name fallback carries every pre-#447 fact unchanged.</summary>
public sealed class FakeOwnership : IWorkflowPackageOwnership
{
    public HashSet<(string AppUserId, string Name)> Records { get; } = new();

    public Task<bool> OwnsAsync(string appUserId, string name, CancellationToken cancellationToken) =>
        Task.FromResult(Records.Contains((appUserId, name)));

    public Task<IReadOnlyList<string>> ListAsync(string appUserId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<string>>(Records.Where(r => r.AppUserId == appUserId).Select(r => r.Name).OrderBy(n => n, StringComparer.Ordinal).ToList());

    public Task RecordAsync(string appUserId, string name, CancellationToken cancellationToken)
    {
        Records.Add((appUserId, name));
        return Task.CompletedTask;
    }

    public Task<int> DeleteAllAsync(string appUserId, CancellationToken cancellationToken)
    {
        var removed = Records.RemoveWhere(r => r.AppUserId == appUserId);
        return Task.FromResult(removed);
    }
}
