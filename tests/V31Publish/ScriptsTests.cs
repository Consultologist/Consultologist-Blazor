using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Consultologist.Api.Tests.V31Resolve;
using Consultologist.Api.Tests.V31Run;
using Consultologist.Api.Tests.V31Source;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Consultologist.PackageFormat.V31.Diagram;
using Consultologist.PackageFormat.V31.Harness;
using Consultologist.PackageFormat.V31.Publish;
using Consultologist.PackageFormat.V31.Run;
using static Consultologist.Api.Tests.V31Source.SourceFixture;

namespace Consultologist.Api.Tests.V31Publish;

/// <summary>
/// #1508 (specVersion 31, area 11, Task 20; part 07 §§ 4.4, 5, 9; D11): <c>scripts/check-workflow-package-v31.cs</c> and
/// <c>scripts/rerender-workflow-packages-v31.cs</c>. As for <c>migrate-workflow-package.cs</c> (MigrateScriptTests), no test
/// runs a script as a process (a file-based app takes a build each time). What each script decides is the library's
/// (<see cref="PackagePublish"/>), so these tests pin the pipeline's answers the scripts print and write from (the file order the
/// stamp follows, S07-015 per dropped evidence file, a re-run's hashes against the stored report) and the scripts' text (their
/// usage, exits and the lines that carry the behaviours). What stays covered by the recorded manual runs alone (the task report
/// and the final fix report): the folder walks (nested names, links skipped), the out-folder refusals, <c>--version</c>
/// editing the manifest, the stamp written after the files, the trailing-separator out folder and the re-render's
/// difference lines.
/// </summary>
public class ScriptsTests
{
    private const string TestPath = "tests/snapshot.json";

    internal static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 30, 0, TimeSpan.Zero);

    internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static PublishOptions Options(string publishedBy = "ci v2026.12.7") =>
        new(ResolveFixture.Published(), CompiledGoldenTests.Fixed, new PublishLimits(1, 200, 500), publishedBy, new FixedClock(Now));

    private static async Task<Dictionary<string, byte[]>> Folder()
    {
        var upload = ResolveFixture.NestedNote();
        var plan = RunFixture.Plan(upload);
        var request = SnapshotTest.Fictional(plan);
        var file = SnapshotTest.Write(plan, request, await OfflineRun.RunAsync(plan, request));
        return upload.With("tests/index.json", Index(["snapshot"])).With(TestPath, file.ToJsonString());
    }

    internal static string Script(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Consultologist.sln")))
            dir = dir.Parent;
        return File.ReadAllText(Path.Combine(dir!.FullName, "scripts", name), Encoding.UTF8);
    }

    // ---- what the scripts print and write from ------------------------------------------------------------------------

    [Fact]
    public async Task APublish_GivesTheFilesInWriteOrder_WithTheStampSeparateForTheScriptToWriteLast()
    {
        var outcome = await PackagePublish.RunAsync(await Folder(), Options());

        Assert.True(outcome.Published);
        Assert.Equal(CompiledPackage.ResolveFile, outcome.Files[^1].Path);
        Assert.DoesNotContain(outcome.Files, f => f.Path == PublishedStamp.FileName);
        Assert.NotNull(outcome.Stamp);
        Assert.Equal(outcome.Report.ResolveHash, outcome.Stamp!.ResolveHash);
        Assert.StartsWith("{", outcome.Stamp.ToJson(), StringComparison.Ordinal);
        Assert.Equal("ci v2026.12.7", (string?)outcome.Report.ToJson()["publishedBy"]);
    }

    [Fact]
    public async Task ACheck_GivesNoFilesAndNoStamp_AndTheSameResolveHashAsThePublish()
    {
        var upload = await Folder();
        var check = await PackagePublish.CheckAsync(upload, Options());
        var publish = await PackagePublish.RunAsync(upload, Options());

        Assert.True(check.Report.Published);
        Assert.Empty(check.Files);
        Assert.Null(check.Stamp);
        Assert.Null(check.Report.PublishedAtUtc);
        Assert.Equal(publish.Report.ResolveHash, check.Report.ResolveHash);
    }

    [Fact]
    public async Task EachEvidenceFileInTheFolder_IsDroppedAndSaidAsS07015()
    {
        var upload = await Folder();
        string[] evidence = ["lock.json", "publish-report.json", "publish.json", "resolve.json"];
        foreach (var path in evidence)
            upload[path] = Encoding.UTF8.GetBytes("{}");

        var outcome = await PackagePublish.CheckAsync(upload, Options());

        Assert.True(outcome.Report.Published, string.Join(" | ", outcome.Report.Refusals.Select(r => r.Sentence)));
        Assert.Equal(evidence, outcome.Dropped);
        foreach (var path in evidence)
        {
            var sentence = PackagePublishSentences.EvidenceCommitted(path);
            Assert.Equal("S07-015", sentence.Id);
            Assert.Equal($"{path} is evidence written only by publish; it is ignored and shouldn't be committed.", sentence.Sentence);
        }
    }

    [Fact]
    public async Task ARefusal_IsAReportThatIsNotPublished_ForExitOne()
    {
        var upload = await Folder();
        upload["manifest.json"] = Encoding.UTF8.GetBytes("{ \"specVersion\": 31, \"name\": 7 }");

        var outcome = await PackagePublish.CheckAsync(upload, Options());

        Assert.False(outcome.Report.Published);
        Assert.NotEmpty(outcome.Report.Refusals);
        Assert.Empty(outcome.Files);
    }

    [Fact]
    public async Task ARerun_OfWhatWasPublished_GivesTheStoredResolveHashAndOutcomeHashes_AndAnEditedStubDoesNot()
    {
        var upload = await Folder();
        var published = await PackagePublish.RunAsync(upload, Options());
        var stored = (JsonObject)JsonNode.Parse(Encoding.UTF8.GetString(published.Files.Single(f => f.Path == PublishReport.FileName).Bytes))!;

        // What the re-render rebuilds from: the stored source (evidence is dropped), checked in memory.
        var stored31 = published.Files.ToDictionary(f => f.Path, f => f.Bytes, StringComparer.Ordinal);
        stored31[PublishedStamp.FileName] = Encoding.UTF8.GetBytes(published.Stamp!.ToJson());
        var again = await PackagePublish.CheckAsync(stored31, Options());

        Assert.Equal((string?)stored["resolveHash"], again.Report.ResolveHash);
        var storedTest = stored["tests"]!.AsArray().Single()!;
        Assert.Equal((string?)storedTest["outcomeHash"], again.Report.Tests.Single().OutcomeHash);

        // An edit to the test's stubs: a difference (here the test fails, so the package is refused now).
        var edited = (JsonObject)JsonNode.Parse(Encoding.UTF8.GetString(stored31[TestPath]))!;
        var first = edited["outputs"]!.AsObject().First();
        edited["outputs"]![first.Key] = "An edited stub.";
        stored31[TestPath] = Encoding.UTF8.GetBytes(edited.ToJsonString());
        var after = await PackagePublish.CheckAsync(stored31, Options());

        Assert.False(after.Report.Published && after.Report.Tests.Single().OutcomeHash == (string?)storedTest["outcomeHash"]);
    }

    // ---- the scripts' own text ----------------------------------------------------------------------------------------

    [Fact]
    public void TheCheckScript_ListsItsUsage_ItsExits_AndCallsThePipeline()
    {
        var script = Script("check-workflow-package-v31.cs");

        Assert.Contains("//   dotnet run -v q --file scripts/check-workflow-package-v31.cs -- <folder> --write <out folder> [--version <tag>] [--published-by \"ci <tag>\"]", script, StringComparison.Ordinal);
        Assert.Contains("// Exit codes: 0 published", script, StringComparison.Ordinal);
        Assert.Contains("PackagePublish.RunAsync(upload, options)", script, StringComparison.Ordinal);
        Assert.Contains("PackagePublish.CheckAsync(upload, options)", script, StringComparison.Ordinal);
        Assert.Contains("PackagePublishSentences.EvidenceCommitted(path)", script, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCheckScript_WritesTheStampAfterTheFiles_AndKeepsTheOutFolderWithoutATrailingSeparator()
    {
        var script = Script("check-workflow-package-v31.cs");

        var files = script.IndexOf("foreach (var file in outcome.Files)", StringComparison.Ordinal);
        var stamp = script.IndexOf("WriteInto(outRoot, PublishedStamp.FileName", StringComparison.Ordinal);
        Assert.True(files > 0 && stamp > files, "the stamp is written after the files");
        Assert.Contains("Path.TrimEndingDirectorySeparator(Path.GetFullPath(outFolder))", script, StringComparison.Ordinal);
        Assert.DoesNotContain("Path.GetFullPath(outFolder)", script.Replace("Path.TrimEndingDirectorySeparator(Path.GetFullPath(outFolder))", ""), StringComparison.Ordinal);
        Assert.Contains("a stamped version is never written into", script, StringComparison.Ordinal);
        Assert.Contains("is not empty; write into a new or empty folder", script, StringComparison.Ordinal);
        Assert.Contains("manifest[\"version\"] = tag;", script, StringComparison.Ordinal);
        Assert.DoesNotContain("manifest[\"name\"] =", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ACheck_GivesTheCompiledResolve_WhoseDrawingIsThePublishedDiagram()
    {
        // #1510 (area 13, D13): what the check script compares a committed dag.mmd with, and what --write-dag writes, is the
        // drawing of the check's in-memory resolve.json, which is the dag.mmd a publish with the drawing writes.
        var upload = await Folder();
        var check = await PackagePublish.CheckAsync(upload, Options());
        var publish = await PackagePublish.RunAsync(upload, Options() with { Diagram = PackageDiagram.Generate });

        Assert.True(check.Report.Published);
        var stored = Encoding.UTF8.GetString(publish.Files.Single(f => f.Path == PackagePublish.DiagramFile).Bytes);
        Assert.Equal(stored, PackageDiagram.Generate(check.Compiled!.Resolve));
    }

    [Fact]
    public void TheCheckScript_FailsOnAStaleCommittedDiagram_AndWritesItWithWriteDag()
    {
        // #1510 (area 13, D13; part 07 § 7): a committed dag.mmd that differs from a fresh one fails (exit 1); --write-dag
        // writes the fresh one into the folder; --write publishes the drawing with the version.
        var script = Script("check-workflow-package-v31.cs");

        Assert.Contains("//   dotnet run -v q --file scripts/check-workflow-package-v31.cs -- <folder> --write-dag", script, StringComparison.Ordinal);
        Assert.Contains("case \"--write-dag\":", script, StringComparison.Ordinal);
        Assert.Contains("Diagram: PackageDiagram.Generate", script, StringComparison.Ordinal);
        Assert.Contains("var fresh = PackageDiagram.Generate(outcome.Compiled!.Resolve);", script, StringComparison.Ordinal);
        Assert.Contains("dag.mmd differs from the drawing of the package's resolve.json", script, StringComparison.Ordinal);
        var check = script.IndexOf("var fresh = PackageDiagram.Generate", StringComparison.Ordinal);
        var written = script.IndexOf("foreach (var file in outcome.Files)", StringComparison.Ordinal);
        Assert.True(check > 0 && written > check, "the diagram is checked before a version is written");
    }

    [Fact]
    public void TheCheckScript_ReadsACommittedDiagramsCrlfAsLf_AndNeverWritesThroughALink()
    {
        // #1510 (final review): .gitattributes is text=auto, so a checkout may write dag.mmd with \r\n: the committed side
        // is compared with \r\n read as \n. --write-dag never follows a link, as the folder's read never does.
        var script = Script("check-workflow-package-v31.cs");

        Assert.Contains("Encoding.UTF8.GetString(committed).Replace(\"\\r\\n\", \"\\n\", StringComparison.Ordinal), fresh, StringComparison.Ordinal)", script, StringComparison.Ordinal);
        Assert.DoesNotContain("committed.AsSpan().SequenceEqual", script, StringComparison.Ordinal);
        var refusal = script.IndexOf("is a symbolic link, which this script never follows", StringComparison.Ordinal);
        var write = script.IndexOf("File.WriteAllBytes(dagPath", StringComparison.Ordinal);
        Assert.True(refusal > 0 && write > refusal, "a linked dag.mmd is refused before it is written");
        Assert.Contains("if (existing.LinkTarget != null || (existing.Exists && IsLink(existing)))", script, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRerenderScript_ListsItsUsage_ItsExits_AndComparesBothHashes()
    {
        var script = Script("rerender-workflow-packages-v31.cs");

        Assert.Contains("//   dotnet run -v q --file scripts/rerender-workflow-packages-v31.cs -- <folder of name/version folders>", script, StringComparison.Ordinal);
        Assert.Contains("// Exit codes: 0 no difference; 1 at least one difference; 2 usage or environment, or no stamped 31 version found.", script, StringComparison.Ordinal);
        Assert.Contains("PackagePublish.CheckAsync(upload, options)", script, StringComparison.Ordinal);
        Assert.Contains("resolveHash was", script, StringComparison.Ordinal);
        Assert.Contains("outcomeHash was", script, StringComparison.Ordinal);
    }

    [Fact]
    public void TheRerenderScript_WalksNestedNames_ToEveryFolderWithAStamp()
    {
        // An account package published with a slug is acct-<12hex>/<slug>/<version>, and a public name nests too
        // (test/general): the walk is not two levels. A folder holding publish.json is a version, its name the relative
        // path of its parent; a stamp that is not readable JSON is a difference, one whose specVersion is not 31 is skipped,
        // and a walk that checked nothing is exit 2, never "no difference".
        var script = Script("rerender-workflow-packages-v31.cs");

        Assert.DoesNotContain("Directory.EnumerateDirectories(nameFolder)", script, StringComparison.Ordinal);
        Assert.Contains("foreach (var versionFolder in StampedFolders(corpus))", script, StringComparison.Ordinal);
        Assert.Contains("var name = Relative(corpus, Path.GetDirectoryName(versionFolder)!);", script, StringComparison.Ordinal);
        Assert.Contains("var version = Path.GetFileName(versionFolder);", script, StringComparison.Ordinal);
        Assert.Contains("case StampKind.Unreadable:", script, StringComparison.Ordinal);
        Assert.Contains("is not readable or not valid JSON", script, StringComparison.Ordinal);
        Assert.Contains("case StampKind.Other:", script, StringComparison.Ordinal);
        Assert.Contains("if (checkedCount == 0)", script, StringComparison.Ordinal);
        Assert.Contains("no stamped 31 version found under", script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("check-workflow-package-v31.cs")]
    [InlineData("rerender-workflow-packages-v31.cs")]
    public void TheScripts_SkipLinks_FilesAndFolders_AndSaySo(string name)
    {
        // A symbolic link (a reparse point) in the folder is never followed: --write would copy a link's target into
        // Release assets, and a re-render would read a file outside the version.
        var script = Script(name);

        Assert.DoesNotContain("SearchOption.AllDirectories", script, StringComparison.Ordinal);
        Assert.Contains("static bool IsLink(FileSystemInfo entry) =>", script, StringComparison.Ordinal);
        Assert.Contains("(entry.Attributes & FileAttributes.ReparsePoint) != 0 || entry.LinkTarget != null", script, StringComparison.Ordinal);
        Assert.Contains("// A symbolic link (or any reparse point), file or folder, is skipped", script, StringComparison.Ordinal);
    }

    // ---- the bulk publish (Task 36) --------------------------------------------------------------------------------------

    internal const string Owner1 = "0123456789abcdef0123456789abcdef";
    internal const string Owner2 = "fedcba9876543210fedcba9876543210";
    internal const string Letters = "acct-0123456789ab-letters";
    internal const string Nested = "acct-0123456789ab/nested";
    internal const string Other = "acct-fedcba987654-other";
    private const string A11001 = "Up to 80,614 steps could run in one job, through node.sections; this engine runs at most 10,000 for one job. Lower a loop's max or split the workflow.";
    private const string FlagNotice = "Node 'draft' kept a reply that did not fit its format (onInvalid: flag); 31 makes one more attempt with the validation error, then the node fails.";

    internal static readonly Uri Engine = new("https://engine.example.test");

    /// <summary>
    /// An in-process engine: it answers <c>Operator/MigratePackage</c> as the route does, and records every request. #1570
    /// (ruling 5): each list row has its owner's pin and the package's latest version (D12); a publish moves the owner's pin
    /// in <see cref="Pins"/>, and <c>Operator/RestorePin</c> is answered over <see cref="Pins"/> as the route decides. #1575
    /// (ruling 3): a <c>pin changed</c> answer has the owner's pin last (D7); the restore refuses a <c>from</c> that is not a 31
    /// version this engine published, or one not migrated from <c>to</c> (<see cref="Migrated"/>, D6), and a refusal carries
    /// no pin, as the route answers.
    /// </summary>
    internal sealed class FakeEngine : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri Uri, string? Authorization, JsonObject? Body)> Requests { get; } = [];

        public JsonObject List { get; set; } = new()
        {
            ["packages"] = new JsonArray(
                Row(Owner1, Letters, "v2026.11.3", Letters + "@latest"), Row(Owner1, Nested, "v2026.11.2"),
                Row(Owner2, Other, "v2026.11.1", Other, latest: "v2026.11.4")),
            ["notRead"] = 0,
        };

        /// <summary>#1570: each owner's pin, as the account settings hold it; a publish moves it, a restore reads and writes it.</summary>
        public Dictionary<string, string> Pins { get; } = new(StringComparer.Ordinal);

        /// <summary>#1570: the restore's outcome for each package name, instead of deciding it over <see cref="Pins"/>.</summary>
        public Dictionary<string, string> RestoreOutcomes { get; } = new(StringComparer.Ordinal);

        /// <summary>#1570: a name whose restore is answered with a 500, nothing written.</summary>
        public string? RestoreFaulting { get; set; }

        /// <summary>#1570: a name whose restore is made, then its answer lost (the connection closes).</summary>
        public string? RestoreLost { get; set; }

        /// <summary>The outcome for each package name; one not named publishes.</summary>
        public Dictionary<string, string> Outcomes { get; } = new(StringComparer.Ordinal) { [Nested] = "not migrated: " + A11001 };

        /// <summary>The account notices the engine says for each owner (#1543, D9); an owner not named has none, and its answer no member.</summary>
        public Dictionary<string, string[]> AccountNotices { get; } = new(StringComparer.Ordinal);

        /// <summary>The files where the migration moved a read, for each package name (#1549, D14); a package not named has none, and its answer no member.</summary>
        public Dictionary<string, string[]> MovedReads { get; } = new(StringComparer.Ordinal);

        /// <summary>A name whose POST is answered with a 500.</summary>
        public string? Faulting { get; set; }

        /// <summary>Called with the package's name when its POST arrives, before it is answered.</summary>
        public Action<string>? OnPost { get; set; }

        /// <summary>A list row: <paramref name="pin"/> the owner's pin as stored (by default the exact version), <paramref name="latest"/> the package's latest version (by default the pinned one).</summary>
        internal static JsonObject Row(string owner, string name, string version, string? pin = "", string? latest = null) => new()
        {
            ["owner"] = owner, ["name"] = name, ["version"] = version, ["specVersion"] = 30,
            ["pin"] = pin == "" ? $"{name}@{version}" : pin, ["latest"] = latest ?? version,
        };

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : JsonNode.Parse(await request.Content.ReadAsStringAsync(cancellationToken))!.AsObject();
            Requests.Add((request.Method, request.RequestUri!, request.Headers.Authorization?.ToString(), body));
            if (request.Method == HttpMethod.Get)
                return Json(HttpStatusCode.OK, List);
            if (request.RequestUri!.AbsolutePath.EndsWith("/RestorePin", StringComparison.Ordinal))
                return Restore(body!);

            var name = (string)body!["name"]!;
            OnPost?.Invoke(name);
            if (name == Faulting)
                return Json(HttpStatusCode.InternalServerError, new JsonObject { ["error"] = "boom" });
            var publish = (bool)body["publish"]!;
            var outcome = Outcomes.GetValueOrDefault(name) ?? (publish ? "published" : "would publish");
            var published = !outcome.StartsWith("not migrated: ", StringComparison.Ordinal);
            var answer = new JsonObject
            {
                ["owner"] = body["owner"]!.DeepClone(),
                ["name"] = name,
                ["oldVersion"] = ListedVersion((string)body["owner"]!, name) ?? (name == Letters ? "v2026.11.3" : name == Nested ? "v2026.11.2" : "v2026.11.1"),
                ["newVersion"] = published ? "v2026.12.1" : null,
                ["outcome"] = outcome,
                ["handEditsLeft"] = new JsonArray(),
                ["notices"] = new JsonArray(name == Letters ? FlagNotice : MigrationReport.OneMessageEach),
                ["report"] = new JsonObject { ["outcome"] = published ? "published" : "refused" },
                ["options"] = new JsonObject { ["renames"] = new JsonObject(), ["whenEmpty"] = new JsonObject(), ["folderFormats"] = new JsonObject() },
                ["defaults"] = body["options"] is null ? MigrationOptionsFile.Defaults : null,
            };
            if (AccountNotices.TryGetValue((string)body["owner"]!, out var notices))
                answer["accountNotices"] = new JsonArray([.. notices.Select(n => (JsonNode?)JsonValue.Create(n))]);
            if (MovedReads.TryGetValue(name, out var moved))
                answer["movedReads"] = new JsonArray([.. moved.Select(n => (JsonNode?)JsonValue.Create(n))]);
            // #1575 (D7): a pin changed answer alone has it, last: the owner's pin found (null when there is none)
            if (outcome == "pin changed")
                answer["pin"] = Pins.GetValueOrDefault((string)body["owner"]!);
            // a publish moves the owner's pin to the version it published, and the 31 version's stamp names the version migrated
            if (publish && outcome == "published")
            {
                Pins[(string)body["owner"]!] = $"{name}@v2026.12.1";
                Migrated[(name, "v2026.12.1")] = (string)answer["oldVersion"]!;
            }

            return Json(HttpStatusCode.OK, answer);
        }

        /// <summary>#1575 (D6): each 31 version published, by (name, version), with the version its stamp says it was migrated from.</summary>
        public Dictionary<(string Name, string Version), string> Migrated { get; } = [];

        /// <summary>The version the list gives the package of <paramref name="owner"/>, the version a publish migrates from; null if not listed.</summary>
        private string? ListedVersion(string owner, string name) =>
            (List["packages"] as JsonArray)?.Select(p => p as JsonObject)
                .FirstOrDefault(p => (string?)p?["owner"] == owner && (string?)p?["name"] == name)?["version"]?.GetValue<string>();

        /// <summary>#1570: <c>Operator/RestorePin</c>, as <c>RestorePin</c> decides it over the owner's pin.</summary>
        private HttpResponseMessage Restore(JsonObject body)
        {
            var (owner, name, from, to, write) = ((string)body["owner"]!, (string)body["name"]!, (string)body["from"]!, (string)body["to"]!, (bool)body["write"]!);
            if (name == RestoreFaulting)
                return Json(HttpStatusCode.InternalServerError, new JsonObject { ["error"] = "boom" });

            var pin = Pins.GetValueOrDefault(owner);
            string outcome;
            if (RestoreOutcomes.TryGetValue(name, out var given))
                (outcome, pin) = (given, given.StartsWith("not restored: ", StringComparison.Ordinal) ? null : pin);
            // #1575 (D6): before the pin is read, from is a published 31 version migrated from to; a refusal carries no pin
            else if (!Migrated.TryGetValue((name, from), out var migratedFrom))
                (outcome, pin) = ("not restored: from is not a published specVersion 31 version of the package.", null);
            else if (migratedFrom != to)
                (outcome, pin) = ("not restored: from was not migrated from to.", null);
            else if (pin is null)
                outcome = "not restored: the account has no pin.";
            else if (pin == $"{name}@{to}")
                outcome = "restored";
            else if (pin != $"{name}@{from}")
                outcome = "changed";
            else if (!write)
                outcome = "would restore";
            else
            {
                Pins[owner] = pin = $"{name}@{to}";
                outcome = "restored";
            }

            if (name == RestoreLost)
                throw new HttpRequestException("The connection was closed.");
            return Json(HttpStatusCode.OK, new JsonObject
            {
                ["owner"] = owner, ["name"] = name, ["from"] = from, ["to"] = to, ["outcome"] = outcome, ["pin"] = pin,
            });
        }

        private static HttpResponseMessage Json(HttpStatusCode status, JsonObject body) =>
            new(status) { Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json") };
    }

    /// <summary>
    /// An operator's folder: <c>letters</c> has its options.json and hand edits (one a <c>.deleted</c>), <c>nested</c> (a
    /// nested name) only its options.json, <c>other</c> no folder at all.
    /// </summary>
    private static string OperatorFolder()
    {
        var dir = Directory.CreateTempSubdirectory("bulk-publish-").FullName;
        var letters = Path.Combine(dir, Owner1, Letters);
        Directory.CreateDirectory(Path.Combine(letters, "hand-edits", "nodes"));
        File.WriteAllText(Path.Combine(letters, "options.json"), """{ "renames": { "parts": "sections" }, "whenEmpty": {}, "folderFormats": {} }""");
        File.WriteAllText(Path.Combine(letters, "hand-edits", "nodes", "draft.md"), "Write the letter for Dr A. Sample.\n");
        File.WriteAllText(Path.Combine(letters, "hand-edits", "nodes", "old.md.deleted"), "");
        var nested = Path.Combine([dir, Owner1, .. Nested.Split('/')]);
        Directory.CreateDirectory(nested);
        File.WriteAllText(Path.Combine(nested, "options.json"), """{ "renames": {}, "whenEmpty": { "note": "hold" }, "folderFormats": {} }""");
        return dir;
    }

    internal static async Task<(int Exit, string Output, string Error)> BulkAsync(
        FakeEngine engine, string folder, bool publish, string? token = "operator-token", TimeProvider? clock = null)
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        using var http = new HttpClient(engine, disposeHandler: false);
        var exit = await BulkPublishScript.RunAsync(new BulkPublishArguments(folder, Engine, publish), http, token, clock ?? new FixedClock(Now), output, error);
        return (exit, output.ToString(), error.ToString());
    }

    internal static JsonObject ReadJson(string folder, string file) =>
        JsonNode.Parse(File.ReadAllText(Path.Combine(folder, file), Encoding.UTF8))!.AsObject();

    [Fact]
    public async Task TheBulkPublish_SendsEachPackageWithItsFolder_AndWritesTheRecordAndTheOwnersList()
    {
        var engine = new FakeEngine();
        var folder = OperatorFolder();
        try
        {
            var (exit, output, error) = await BulkAsync(engine, folder, publish: true);

            // one package not migrated: exit 1
            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            Assert.Equal("", error);
            Assert.Equal(
                $"{Owner1} {Letters}@v2026.11.3: published\n{Owner1} {Nested}@v2026.11.2: not migrated: {A11001}\n{Owner2} {Other}@v2026.11.1: published\n"
                + "2 published, 0 would publish, 1 not migrated; written bulk-publish-record.json and owners.json.\n",
                output);

            // it talks only to the engine it is given, with the operator's token, the list first
            Assert.All(engine.Requests, r => Assert.Equal(new Uri("https://engine.example.test/api/Operator/MigratePackage"), r.Uri));
            Assert.All(engine.Requests, r => Assert.Equal("Bearer operator-token", r.Authorization));
            Assert.Equal([HttpMethod.Get, HttpMethod.Post, HttpMethod.Post, HttpMethod.Post], engine.Requests.Select(r => r.Method));

            // each package's folder: its options.json and its hand edits (a .deleted file as null); none for no folder
            var letters = engine.Requests[1].Body!;
            Assert.Equal(["owner", "name", "options", "handEdits", "publish"], letters.Select(p => p.Key));
            Assert.Equal("""{"renames":{"parts":"sections"},"whenEmpty":{},"folderFormats":{}}""", letters["options"]!.ToJsonString());
            Assert.Equal("""{"nodes/draft.md":"Write the letter for Dr A. Sample.\n","nodes/old.md":null}""", letters["handEdits"]!.ToJsonString());
            Assert.True((bool)letters["publish"]!);
            Assert.Equal(Nested, (string?)engine.Requests[2].Body!["name"]);
            Assert.Equal("""{}""", engine.Requests[2].Body!["handEdits"]!.ToJsonString());
            var other = engine.Requests[3].Body!;
            Assert.Null(other["options"]);
            Assert.Equal("""{}""", other["handEdits"]!.ToJsonString());

            // the record: one row per package, the engine's answer with the time
            var record = ReadJson(folder, BulkPublishScript.RecordFile);
            Assert.Equal(["engine", "publish", "notRead", "rows"], record.Select(p => p.Key));
            Assert.True((bool)record["publish"]!);
            var rows = record["rows"]!.AsArray();
            Assert.Equal(3, rows.Count);
            Assert.Equal(["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults", "time"],
                rows[0]!.AsObject().Select(p => p.Key));
            Assert.Equal("2026-12-01T09:30:00.000Z", (string?)rows[0]!["time"]);
            Assert.Null((string?)rows[0]!["defaults"]);
            Assert.Equal(MigrationOptionsFile.Defaults, (string?)rows[2]!["defaults"]);

            // the owners' list: per owner, what was published with its notices, and what was not with the reason and the deadline
            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Equal([Owner1, Owner2], owners.Select(p => p.Key));
            var first = owners[Owner1]!;
            var published = Assert.Single(first["published"]!.AsArray())!;
            Assert.Equal(Letters, (string?)published["name"]);
            Assert.Equal("v2026.12.1", (string?)published["newVersion"]);
            Assert.Equal([FlagNotice], published["notices"]!.AsArray().Select(n => (string)n!));
            var notMigrated = Assert.Single(first["notMigrated"]!.AsArray())!;
            Assert.Equal(["name", "version", "reason", "notice", "deadline"], notMigrated.AsObject().Select(p => p.Key));
            Assert.Equal(Nested, (string?)notMigrated["name"]);
            Assert.Equal("v2026.11.2", (string?)notMigrated["version"]);
            Assert.Equal(A11001, (string?)notMigrated["reason"]);
            Assert.Equal(PackagePublishSentences.StaysAt30(Nested, A11001.TrimEnd('.')).Sentence, (string?)notMigrated["notice"]);
            Assert.Equal("This package stops working when specVersion 30 is retired.", (string?)notMigrated["deadline"]);
            V31Contract.AssertSentence(new SourceRefusal("A11-015", (string)notMigrated["deadline"]!, ""));
            Assert.Empty(owners[Owner2]!["notMigrated"]!.AsArray());
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task WithoutPublish_ItIsADryRun_AndExits0WhenEveryPackageWouldPublish()
    {
        var engine = new FakeEngine();
        engine.Outcomes.Clear();
        var folder = OperatorFolder();
        try
        {
            var (exit, output, error) = await BulkAsync(engine, folder, publish: false);

            Assert.Equal(BulkPublishScript.Clean, exit);
            Assert.Equal("", error);
            Assert.All(engine.Requests.Skip(1), r => Assert.False((bool)r.Body!["publish"]!));
            Assert.EndsWith("0 published, 3 would publish, 0 not migrated (dry run; pass --publish to publish); written bulk-publish-record.json and owners.json.\n", output, StringComparison.Ordinal);
            Assert.False((bool)ReadJson(folder, BulkPublishScript.RecordFile)["publish"]!);
            Assert.Equal("would publish", (string?)ReadJson(folder, BulkPublishScript.OwnersFile)[Owner2]!["published"]![0]!["outcome"]);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task TheOwnersList_NamesAnAccountsNoticesOnce()
    {
        // #1543 (ruling 2, D9): the engine says the account's notices with each of its packages, published or not; the list
        // names them once for the owner, as account, after its packages. An owner the engine says none for (or an older
        // engine, whose answer has no accountNotices) has no account member.
        const string Signature = "Your signature has 3 lines. From specVersion 31, end each line with \\, or leave a blank line between them.";
        const string Closing = "Your closing has 2 lines. From specVersion 31, end each line with \\, or leave a blank line between them.";
        var engine = new FakeEngine();
        engine.AccountNotices[Owner1] = [Signature, Closing];
        var folder = OperatorFolder();
        try
        {
            await BulkAsync(engine, folder, publish: true);

            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Equal(["published", "notMigrated", "unknown", "account"], owners[Owner1]!.AsObject().Select(p => p.Key));
            Assert.Single(owners[Owner1]!["published"]!.AsArray());
            Assert.Single(owners[Owner1]!["notMigrated"]!.AsArray());
            Assert.Equal([Signature, Closing], owners[Owner1]!["account"]!.AsArray().Select(n => (string)n!));
            Assert.Equal(["published", "notMigrated", "unknown"], owners[Owner2]!.AsObject().Select(p => p.Key));

            // the record keeps each row's answer as the engine gave it
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.All(rows.Where(r => (string?)r!["owner"] == Owner1), r => Assert.Equal(2, r!["accountNotices"]!.AsArray().Count));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void TheOwnersList_ReadsAnAccountNoticeTolerantly()
    {
        // a row of an older engine has no accountNotices; a member that is not an array of text names nothing
        var rows = new JsonArray(
            new JsonObject { ["owner"] = Owner1, ["name"] = Letters, ["outcome"] = "published", ["accountNotices"] = "not a list" },
            new JsonObject { ["owner"] = Owner1, ["name"] = Nested, ["outcome"] = "published", ["accountNotices"] = new JsonArray(3, null, "A sentence.") },
            new JsonObject { ["owner"] = Owner2, ["name"] = Other, ["outcome"] = "published" });

        var owners = BulkPublishScript.Owners(rows);

        Assert.Equal(["A sentence."], owners[Owner1]!["account"]!.AsArray().Select(n => (string)n!));
        Assert.False(owners[Owner2]!.AsObject().ContainsKey("account"));
    }

    [Fact]
    public async Task TheOwnersList_NamesEachPackagesMovedFiles()
    {
        // #1549 (ruling 4, D14): one A11-020 sentence per package that has moved files, after account, whatever its row's outcome
        var engine = new FakeEngine();
        engine.AccountNotices[Owner1] = ["A sentence."];
        engine.MovedReads[Letters] = ["snippets/clinic_line.md", "deliverables/letter.md"];
        engine.MovedReads[Nested] = ["snippets/seen.md"];
        var folder = OperatorFolder();
        try
        {
            await BulkAsync(engine, folder, publish: true);

            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Equal(["published", "notMigrated", "unknown", "account", "movedReads"], owners[Owner1]!.AsObject().Select(p => p.Key));
            Assert.Equal(
                [
                    $"In '{Letters}', a value now starts its own paragraph in deliverables/letter.md, snippets/clinic_line.md: at specVersion 31 a markdown_block value stands alone on its line. To keep a value inside a line, read it from a markdown_inline input, which refuses a line ending.",
                    $"In '{Nested}', a value now starts its own paragraph in snippets/seen.md: at specVersion 31 a markdown_block value stands alone on its line. To keep a value inside a line, read it from a markdown_inline input, which refuses a line ending.",
                ],
                owners[Owner1]!["movedReads"]!.AsArray().Select(n => (string)n!));
            Assert.All(owners[Owner1]!["movedReads"]!.AsArray(), n => V31Contract.AssertSentence(new SourceRefusal("A11-020", (string)n!, "")));

            // an owner with none has no member
            Assert.Equal(["published", "notMigrated", "unknown"], owners[Owner2]!.AsObject().Select(p => p.Key));
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.All(rows.Where(r => (string?)r!["name"] == Letters), r => Assert.Equal(2, r!["movedReads"]!.AsArray().Count));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void TheOwnersList_ReadsMovedReadsTolerantly()
    {
        // an answer from a build without the member names nothing; one that is not an array of text, or an empty one, likewise
        var rows = new JsonArray(
            new JsonObject { ["owner"] = Owner1, ["name"] = Letters, ["outcome"] = "published" },
            new JsonObject { ["owner"] = Owner1, ["name"] = Nested, ["outcome"] = "published", ["movedReads"] = "not a list" },
            new JsonObject { ["owner"] = Owner1, ["name"] = Other, ["outcome"] = "would publish", ["movedReads"] = new JsonArray() },
            new JsonObject { ["owner"] = Owner2, ["name"] = Other, ["outcome"] = "published", ["movedReads"] = new JsonArray(3, null, "snippets/a.md") });

        var owners = BulkPublishScript.Owners(rows);

        Assert.False(owners[Owner1]!.AsObject().ContainsKey("movedReads"));
        Assert.Equal([PackagePublishSentences.ReadsMoved(Other, ["snippets/a.md"])], owners[Owner2]!["movedReads"]!.AsArray().Select(n => (string)n!));
    }

    private const string A11017 = "The engine did not answer for this package; check whether it was published before sending this list.";

    [Fact]
    public async Task AFaultOnTheSecondOfThree_KeepsTheFirstsRow_RecordsTheSecondAsUnknown_AndSendsNothingForTheThird()
    {
        // Final review of Part F, finding 1: both files are written after every answered row, so when the second request
        // arrives the first's row is on disk and readable; the in-flight package of a fault is recorded "unknown: <fault>"
        // (it may have been published), the run stops with exit 2, and owners.json names everything known.
        var engine = new FakeEngine { Faulting = Nested };
        engine.Outcomes.Clear();
        var folder = OperatorFolder();
        JsonArray? onDiskAtSecond = null;
        JsonObject? ownersAtSecond = null;
        engine.OnPost = name =>
        {
            if (name != Nested)
                return;
            onDiskAtSecond = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            ownersAtSecond = ReadJson(folder, BulkPublishScript.OwnersFile);
        };
        try
        {
            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains($"error: POST https://engine.example.test/api/Operator/MigratePackage for {Owner1} {Nested}: 500 boom", error, StringComparison.Ordinal);

            // what was on disk when the second request arrived: the first's row
            Assert.NotNull(onDiskAtSecond);
            Assert.Equal([(Letters, "published")], onDiskAtSecond!.Select(r => ((string)r!["name"]!, (string)r["outcome"]!)));
            Assert.Equal([Letters], ownersAtSecond![Owner1]!["published"]!.AsArray().Select(p => (string)p!["name"]!));

            // the run stops at the fault: the third package is never sent
            Assert.Equal(3, engine.Requests.Count);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([(Letters, "published"), (Nested, "unknown: the engine answered 500")],
                rows.Select(r => ((string)r!["name"]!, (string)r["outcome"]!)));
            Assert.Equal(["owner", "name", "oldVersion", "outcome", "time"], rows[1]!.AsObject().Select(p => p.Key));
            Assert.Equal("v2026.11.2", (string?)rows[1]!["oldVersion"]);
            Assert.DoesNotContain("boom", rows.ToJsonString(), StringComparison.Ordinal);

            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Equal([Owner1], owners.Select(p => p.Key));
            Assert.Equal(["published", "notMigrated", "unknown"], owners[Owner1]!.AsObject().Select(p => p.Key));
            Assert.Equal([Letters], owners[Owner1]!["published"]!.AsArray().Select(p => (string)p!["name"]!));
            var unknown = Assert.Single(owners[Owner1]!["unknown"]!.AsArray())!;
            Assert.Equal(["name", "notice"], unknown.AsObject().Select(p => p.Key));
            Assert.Equal(Nested, (string?)unknown["name"]);
            Assert.Equal(A11017, (string?)unknown["notice"]);
            Assert.Equal(PackagePublishSentences.NotAnswered, A11017);
            V31Contract.AssertSentence(new SourceRefusal("A11-017", A11017, ""));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile + ".tmp")));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ACarriedUnknownRow_StaysInTheOwnersList_AndTheRunExits2UntilThePackageIsAnswered()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine { Faulting = Other };
            engine.Outcomes.Clear();
            await BulkAsync(engine, folder, publish: true);

            // a rerun the engine no longer lists the package for: the unknown row is carried, and the run exits 2
            var rerun = new FakeEngine { List = Listing() };
            var (exit, _, error) = await BulkAsync(rerun, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains($"error: {Owner2} {Other} is unknown in the record", error, StringComparison.Ordinal);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([Letters, Nested, Other], rows.Select(r => (string)r!["name"]!));
            Assert.StartsWith("unknown: ", (string?)rows[2]!["outcome"], StringComparison.Ordinal);
            Assert.Equal([Other], ReadJson(folder, BulkPublishScript.OwnersFile)[Owner2]!["unknown"]!.AsArray().Select(p => (string)p!["name"]!));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ARecordFromAnotherEngine_Exits2_NeitherFileChanged_AndNothingIsSent()
    {
        var folder = OperatorFolder();
        try
        {
            var record = """{ "engine": "https://dev.example.test/", "publish": true, "notRead": 0, "rows": [] }""";
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.RecordFile), record);
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.OwnersFile), "kept");
            var engine = new FakeEngine();

            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains("was written for the engine https://dev.example.test/, not https://engine.example.test/", error, StringComparison.Ordinal);
            Assert.Empty(engine.Requests);
            Assert.Equal(record, File.ReadAllText(Path.Combine(folder, BulkPublishScript.RecordFile)));
            Assert.Equal("kept", File.ReadAllText(Path.Combine(folder, BulkPublishScript.OwnersFile)));

            // the same engine, written without the trailing '/', is this engine
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.RecordFile), record.Replace("https://dev.example.test/", "https://engine.example.test", StringComparison.Ordinal));
            (exit, _, _) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task TwoCarriedRowsForOnePackage_GiveOne_TheLatest()
    {
        var folder = OperatorFolder();
        try
        {
            JsonObject Published(string name, string newVersion) => new()
            {
                ["owner"] = Owner1, ["name"] = name, ["oldVersion"] = "v2026.11.3", ["newVersion"] = newVersion,
                ["outcome"] = "published", ["notices"] = new JsonArray(), ["time"] = "2026-11-30T09:00:00.000Z",
            };
            var record = new JsonObject
            {
                ["engine"] = Engine.AbsoluteUri, ["publish"] = true, ["notRead"] = 0,
                ["rows"] = new JsonArray(Published(Letters, "v2026.12.1"), Published(Nested, "v2026.12.1"), Published(Letters, "v2026.12.2")),
            };
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.RecordFile), record.ToJsonString());
            var engine = new FakeEngine { List = Listing((Owner2, Other, "v2026.11.1")) };

            var (exit, _, _) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Clean, exit);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([(Nested, "v2026.12.1"), (Letters, "v2026.12.2"), (Other, "v2026.12.1")],
                rows.Select(r => ((string)r!["name"]!, (string)r["newVersion"]!)));
            Assert.Equal([Nested, Letters], ReadJson(folder, BulkPublishScript.OwnersFile)[Owner1]!["published"]!.AsArray().Select(p => (string)p!["name"]!));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task AFolderThatMatchesNoPackage_Exits2_NothingSent_NeitherFileWritten()
    {
        // Final review of Part F, finding 4: a misspelt <owner>/<name> folder would leave the real package at the defaults.
        var folder = OperatorFolder();
        try
        {
            var misspelt = Path.Combine(folder, Owner2, "acct-fedcba987654-othr");
            Directory.CreateDirectory(misspelt);
            File.WriteAllText(Path.Combine(misspelt, "options.json"), """{ "renames": {}, "whenEmpty": { "note": "hold" }, "folderFormats": {} }""");
            var edits = Path.Combine(folder, Owner1, "acct-0123456789ab", "nestd", "hand-edits");
            Directory.CreateDirectory(edits);
            var engine = new FakeEngine();

            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains($"error: {Path.Combine(folder, Owner1, "acct-0123456789ab", "nestd")} matches no package", error, StringComparison.Ordinal);
            Assert.Contains($"error: {misspelt} matches no package", error, StringComparison.Ordinal);
            Assert.Equal([HttpMethod.Get], engine.Requests.Select(r => r.Method));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.OwnersFile)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    internal static JsonObject Listing(params (string Owner, string Name, string Version)[] packages) =>
        ListingOf(packages.Select(p => FakeEngine.Row(p.Owner, p.Name, p.Version)).ToArray());

    /// <summary>The engine's list of <paramref name="rows"/> (<see cref="FakeEngine.Row"/>), every package read.</summary>
    internal static JsonObject ListingOf(params JsonObject[] rows) => new()
    {
        ["packages"] = new JsonArray([.. rows.Select(r => (JsonNode?)r)]),
        ["notRead"] = 0,
    };

    [Fact]
    public async Task ARerunAfterAFault_CarriesForwardWhatWasPublished_AndItsOwnersStayInTheList()
    {
        // Fix round 1, ruling (3): A and B publish, C faults (exit 2); the rerun lists only C (A and B are at 31 now), and
        // the record and the owners' list still hold A and B.
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine { Faulting = Other };
            engine.Outcomes.Clear();
            var (exit, _, _) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Equal(["published", "published", "unknown: the engine answered 500"],
                ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray().Select(r => (string)r!["outcome"]!));

            // the rerun answers the unknown package: its answer replaces the unknown row
            var rerun = new FakeEngine { List = Listing((Owner2, Other, "v2026.11.1")) };
            string output;
            (exit, output, _) = await BulkAsync(rerun, folder, publish: true);

            Assert.Equal(BulkPublishScript.Clean, exit);
            Assert.EndsWith("1 published, 0 would publish, 0 not migrated; 2 published by an earlier run carried forward; written bulk-publish-record.json and owners.json.\n", output, StringComparison.Ordinal);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([Letters, Nested, Other], rows.Select(r => (string)r!["name"]!));
            Assert.All(rows, r => Assert.Equal("published", (string?)r!["outcome"]));
            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Equal([Owner1, Owner2], owners.Select(p => p.Key));
            Assert.Equal([Letters, Nested], owners[Owner1]!["published"]!.AsArray().Select(p => (string)p!["name"]!));
            Assert.Empty(owners[Owner2]!["unknown"]!.AsArray());
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task AStorageFaultsFiveHundred_IsStillTheRowUnknown_AndTheRerunsAnswer_ReplacesIt_WithItsNotices()
    {
        // #1549 (ruling 13, D13): a storage fault in the publish is the route's 500, so the row is unknown and the run stops;
        // the rerun's answer (the pin moved to the version already published) is a published row like any other
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine { Faulting = Letters };
            engine.Outcomes.Clear();
            var (exit, _, _) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            var row = Assert.Single(ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray())!;
            Assert.Equal("unknown: the engine answered 500", (string?)row["outcome"]);
            Assert.Equal([Letters], ReadJson(folder, BulkPublishScript.OwnersFile)[Owner1]!["unknown"]!.AsArray().Select(p => (string)p!["name"]!));

            var rerun = new FakeEngine();
            rerun.Outcomes.Clear();
            (exit, _, _) = await BulkAsync(rerun, folder, publish: true);

            Assert.Equal(BulkPublishScript.Clean, exit);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([(Letters, "published"), (Nested, "published"), (Other, "published")], rows.Select(r => ((string)r!["name"]!, (string)r["outcome"]!)));
            var owners = ReadJson(folder, BulkPublishScript.OwnersFile);
            Assert.Empty(owners[Owner1]!["unknown"]!.AsArray());
            var letters = owners[Owner1]!["published"]!.AsArray().Single(p => (string)p!["name"]! == Letters)!;
            Assert.Equal("v2026.12.1", (string?)letters["newVersion"]);
            Assert.Equal([FlagNotice], letters["notices"]!.AsArray().Select(n => (string)n!));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ADryRunAfterAPublish_KeepsThePublishedRows()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.Outcomes.Clear();
            await BulkAsync(engine, folder, publish: true);

            var dry = new FakeEngine { List = Listing((Owner2, "acct-fedcba987654-second", "v2026.11.4")) };
            var (exit, _, _) = await BulkAsync(dry, folder, publish: false);

            Assert.Equal(BulkPublishScript.Clean, exit);
            var rows = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal(["published", "published", "published", "would publish"], rows.Select(r => (string)r!["outcome"]!));
            Assert.False((bool)ReadJson(folder, BulkPublishScript.RecordFile)["publish"]!);
            Assert.Equal(2, ReadJson(folder, BulkPublishScript.OwnersFile)[Owner2]!["published"]!.AsArray().Count);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task AnEarlierRecordThatDoesNotRead_Exits2_NeitherFileOverwritten_AndNothingIsSent()
    {
        var folder = OperatorFolder();
        try
        {
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.RecordFile), """{ "rows": [1] }""");
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.OwnersFile), "kept");
            var engine = new FakeEngine();

            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains("is not a bulk publish record", error, StringComparison.Ordinal);
            Assert.Empty(engine.Requests);
            Assert.Equal("""{ "rows": [1] }""", File.ReadAllText(Path.Combine(folder, BulkPublishScript.RecordFile)));
            Assert.Equal("kept", File.ReadAllText(Path.Combine(folder, BulkPublishScript.OwnersFile)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task AListThatDoesNotAnswer_OrAFolderThatDoesNotRead_Exits2_AndNothingIsSent()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine { List = new JsonObject { ["error"] = "not a list" } };
            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.StartsWith("error: GET https://engine.example.test/api/Operator/MigratePackage did not answer the list", error, StringComparison.Ordinal);
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));

            // an options.json that does not read is said before anything is sent
            File.WriteAllText(Path.Combine([folder, Owner1, .. Nested.Split('/'), "options.json"]), """{ "renames": {}, "renames": {} }""");
            engine = new FakeEngine();
            (exit, _, error) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains("does not read: it names the member 'renames' twice", error, StringComparison.Ordinal);
            Assert.Equal([HttpMethod.Get], engine.Requests.Select(r => r.Method));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));

            // a name that would leave the folder is never read
            engine = new FakeEngine();
            engine.List["packages"] = new JsonArray(new JsonObject { ["owner"] = Owner1, ["name"] = "acct-0123456789ab/../../x", ["version"] = "v1", ["specVersion"] = 30 });
            (exit, _, error) = await BulkAsync(engine, folder, publish: true);
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains("without a usable owner and name", error, StringComparison.Ordinal);
            Assert.Single(engine.Requests);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task APublishRun_WithAPackageThatCouldNotBeRead_PublishesNothing()
    {
        // #1575 (ruling 3, D11): an earlier run's files are there; the list says 2 could not be read
        var folder = OperatorFolder();
        try
        {
            var first = new FakeEngine();
            first.Outcomes.Clear();
            first.Faulting = Other;
            await BulkAsync(first, folder, publish: true);
            var files = new[] { BulkPublishScript.SavedPinsFile, BulkPublishScript.RecordFile, BulkPublishScript.OwnersFile };
            var before = files.Select(f => File.ReadAllBytes(Path.Combine(folder, f))).ToList();

            var engine = new FakeEngine();
            engine.Outcomes.Clear();
            engine.List["notRead"] = 2;
            var (exit, output, error) = await BulkAsync(engine, folder, publish: true);

            // the list alone was asked for; nothing published, no file written or changed
            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Equal([HttpMethod.Get], engine.Requests.Select(r => r.Method));
            Assert.Equal("", output);
            Assert.Equal(
                "error: 2 of the accounts' active packages could not be read, so a --publish run publishes nothing; a dry run lists the rest. Nothing is sent, no file is written.\n",
                error);
            Assert.Equal(before, files.Select(f => File.ReadAllBytes(Path.Combine(folder, f))));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }

        // and in a folder with no earlier run, none of the three files is written
        folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.List["notRead"] = 2;
            var (exit, _, _) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Single(engine.Requests);
            Assert.False(File.Exists(SavedPath(folder)));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.OwnersFile)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ADryRun_WithAPackageThatCouldNotBeRead_ListsWhatItRead()
    {
        var engine = new FakeEngine();
        engine.Outcomes.Clear();
        engine.List["notRead"] = 2;
        var folder = OperatorFolder();
        try
        {
            var (exit, _, error) = await BulkAsync(engine, folder, publish: false);

            // every listed package sent as a dry run, exit 1, and the warning
            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            Assert.Equal([Letters, Nested, Other], engine.Requests.Skip(1).Select(r => (string)r.Body!["name"]!));
            Assert.All(engine.Requests.Skip(1), r => Assert.False((bool)r.Body!["publish"]!));
            Assert.Equal("warning: 2 of the accounts' active packages could not be read and are not in the record.\n", error);
            Assert.Equal(2, (int)ReadJson(folder, BulkPublishScript.RecordFile)["notRead"]!);
            Assert.False(File.Exists(SavedPath(folder)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task APinChangedRow_IsRecorded_Exits1_AndIsNotCarried()
    {
        // #1575 (ruling 3, D8): the rerun found Letters published from its pinned version, its pin changed since
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.Outcomes.Clear();
            engine.Outcomes[Letters] = "pin changed";
            engine.Pins[Owner1] = "general@latest";

            var (exit, output, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            Assert.Equal("", error);
            Assert.StartsWith($"{Owner1} {Letters}@v2026.11.3: pin changed\n", output, StringComparison.Ordinal);
            Assert.EndsWith("2 published, 0 would publish, 0 not migrated, 1 pin changed; written bulk-publish-record.json and owners.json.\n", output, StringComparison.Ordinal);
            // the row as the engine answered it, with the time
            var row = ReadJson(folder, BulkPublishScript.RecordFile)["rows"]![0]!.AsObject();
            Assert.Equal(["owner", "name", "oldVersion", "newVersion", "outcome", "handEditsLeft", "notices", "report", "options", "defaults", "pin", "time"],
                row.Select(p => p.Key));
            Assert.Equal("pin changed", (string?)row["outcome"]);
            Assert.Equal("v2026.12.1", (string?)row["newVersion"]);
            Assert.Equal("general@latest", (string?)row["pin"]);
            Assert.Equal("2026-12-01T09:30:00.000Z", (string?)row["time"]);

            // a later run that does not list the package drops it: only published and unknown rows are carried (its
            // folder, which would name no package, is removed first)
            Directory.Delete(Path.Combine(folder, Owner1, Letters), recursive: true);
            var rerun = new FakeEngine { List = Listing((Owner2, "acct-fedcba987654-second", "v2026.11.4")) };
            (exit, output, _) = await BulkAsync(rerun, folder, publish: true);
            Assert.Equal(BulkPublishScript.Clean, exit);
            Assert.Equal([Nested, Other, "acct-fedcba987654-second"],
                ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray().Select(r => (string)r!["name"]!));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task APinChangedRow_NeverLowersAnExitOf2()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine { Faulting = Other };
            engine.Outcomes.Clear();
            engine.Outcomes[Letters] = "pin changed";

            var (exit, _, _) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Equal(["pin changed", "published", "unknown: the engine answered 500"],
                ReadJson(folder, BulkPublishScript.RecordFile)["rows"]!.AsArray().Select(r => (string)r!["outcome"]!));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task OwnersLists_APinChangedPackage_UnderPublished()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.Outcomes.Clear();
            engine.Outcomes[Letters] = "pin changed";
            engine.Pins[Owner1] = "general@latest";

            await BulkAsync(engine, folder, publish: true);

            var owner = ReadJson(folder, BulkPublishScript.OwnersFile)[Owner1]!;
            var letters = owner["published"]!.AsArray().Single(p => (string)p!["name"]! == Letters)!;
            Assert.Equal("pin changed", (string?)letters["outcome"]);
            Assert.Equal("v2026.11.3", (string?)letters["oldVersion"]);
            Assert.Equal("v2026.12.1", (string?)letters["newVersion"]);
            Assert.Equal([FlagNotice], letters["notices"]!.AsArray().Select(n => (string)n!));
            Assert.Empty(owner["notMigrated"]!.AsArray());
            Assert.Empty(owner["unknown"]!.AsArray());
            Assert.DoesNotContain("general@latest", File.ReadAllText(Path.Combine(folder, BulkPublishScript.OwnersFile)), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    // ---- the pins saved before the first publish (#1570, ruling 5, D11, D12) -------------------------------------------

    private static string SavedPath(string folder) => Path.Combine(folder, BulkPublishScript.SavedPinsFile);

    private static JsonArray SavedEntries(string folder) => ReadJson(folder, BulkPublishScript.SavedPinsFile)["entries"]!.AsArray();

    /// <summary>The saved file's entries as (owner, name, pin, resolved, latest).</summary>
    private static List<(string?, string?, string?, string?, string?)> Saved(string folder) =>
        [.. SavedEntries(folder).Select(e => ((string?)e!["owner"], (string?)e["name"], (string?)e["pin"], (string?)e["resolved"], (string?)e["latest"]))];

    [Fact]
    public async Task APublishRun_SavesEveryListedPackagesPin_BeforeItsFirstPublish()
    {
        var engine = new FakeEngine();
        var folder = OperatorFolder();
        List<(string?, string?, string?, string?, string?)>? atFirstPost = null;
        engine.OnPost = _ => atFirstPost ??= Saved(folder);
        try
        {
            await BulkAsync(engine, folder, publish: true);

            // on disk when the first publish arrived: every listed package, its pin as stored (at latest, exact, a name
            // alone), the exact version it resolves to, and the package's latest version
            Assert.Equal(
                [
                    (Owner1, Letters, Letters + "@latest", "v2026.11.3", "v2026.11.3"),
                    (Owner1, Nested, Nested + "@v2026.11.2", "v2026.11.2", "v2026.11.2"),
                    (Owner2, Other, Other, "v2026.11.1", "v2026.11.4"),
                ],
                atFirstPost);
            var saved = ReadJson(folder, BulkPublishScript.SavedPinsFile);
            Assert.Equal("https://engine.example.test/", (string?)saved["engine"]);
            Assert.All(saved["entries"]!.AsArray(), e => Assert.Equal("2026-12-01T09:30:00.000Z", (string?)e!["time"]));
            Assert.False(File.Exists(SavedPath(folder) + ".tmp"));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ARerun_NeverChangesOrRemovesASavedEntry()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.Outcomes.Clear();
            engine.Faulting = Other;
            await BulkAsync(engine, folder, publish: true);
            var before = File.ReadAllBytes(SavedPath(folder));

            // the rerun: the engine now lists fewer packages, with other values (the pin moved, a newer latest)
            var rerun = new FakeEngine { List = ListingOf(FakeEngine.Row(Owner2, Other, "v2026.11.5", Other + "@v2026.11.5", latest: "v2026.12.1")) };
            rerun.Outcomes.Clear();
            var (exit, _, _) = await BulkAsync(rerun, folder, publish: true);

            Assert.Equal(BulkPublishScript.Clean, exit);
            Assert.Equal(before, File.ReadAllBytes(SavedPath(folder)));
            Assert.Equal((Owner2, Other, Other, "v2026.11.1", "v2026.11.4"), Saved(folder)[2]);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ARerun_AddsOnlyAPackageNotYetSaved()
    {
        var folder = Directory.CreateTempSubdirectory("bulk-publish-").FullName;
        try
        {
            var engine = new FakeEngine { List = ListingOf(FakeEngine.Row(Owner1, Letters, "v2026.11.3"), FakeEngine.Row(Owner2, Other, "v2026.11.1")) };
            engine.Outcomes.Clear();
            await BulkAsync(engine, folder, publish: true);
            var earlier = SavedEntries(folder).Select(e => e!.ToJsonString()).ToList();

            // Letters listed again with other values, Nested listed for the first time
            var rerun = new FakeEngine
            {
                List = ListingOf(FakeEngine.Row(Owner1, Letters, "v2026.12.1", latest: "v2026.12.1"), FakeEngine.Row(Owner1, Nested, "v2026.11.2", null)),
            };
            rerun.Outcomes.Clear();
            List<(string?, string?, string?, string?, string?)>? atFirstPost = null;
            rerun.OnPost = _ => atFirstPost ??= Saved(folder);
            await BulkAsync(rerun, folder, publish: true, clock: new FixedClock(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.Zero)));

            var entries = SavedEntries(folder);
            Assert.Equal(earlier, entries.Take(2).Select(e => e!.ToJsonString()));
            Assert.Equal(3, atFirstPost!.Count);
            Assert.Equal((Owner1, Nested, (string?)null, "v2026.11.2", "v2026.11.2"), Saved(folder)[2]);
            Assert.Equal("2026-12-02T08:00:00.000Z", (string?)entries[2]!["time"]);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ADryRun_WritesNoSavedFile_AndChangesNone()
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            var (exit, _, _) = await BulkAsync(engine, folder, publish: false);
            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            Assert.False(File.Exists(SavedPath(folder)));

            // a saved file a dry run finds is read and checked, and left as it is, whatever the engine now lists
            await BulkAsync(new FakeEngine { List = Listing((Owner1, Letters, "v2026.11.3"), (Owner1, Nested, "v2026.11.2")) }, folder, publish: true);
            var before = File.ReadAllBytes(SavedPath(folder));
            (exit, _, _) = await BulkAsync(new FakeEngine(), folder, publish: false);
            Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            Assert.Equal(before, File.ReadAllBytes(SavedPath(folder)));
            Assert.Equal(2, SavedEntries(folder).Count);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A saved file put in the folder; the run sends nothing (not even the list), writes neither file and leaves it as it was, in a publish run and a dry run.</summary>
    private static async Task AssertStopsTheRun(string saved, string expected)
    {
        foreach (var publish in new[] { true, false })
        {
            var folder = OperatorFolder();
            try
            {
                File.WriteAllText(SavedPath(folder), saved);
                var engine = new FakeEngine();

                var (exit, _, error) = await BulkAsync(engine, folder, publish);

                Assert.Equal(BulkPublishScript.Fault, exit);
                Assert.Contains(expected, error, StringComparison.Ordinal);
                Assert.Empty(engine.Requests);
                Assert.Equal(saved, File.ReadAllText(SavedPath(folder)));
                Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));
                Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.OwnersFile)));
            }
            finally
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }

    private static string SavedFile(params string[] entries) =>
        $$"""{ "engine": "https://engine.example.test/", "entries": [{{string.Join(", ", entries)}}] }""";

    private static string Entry(string owner = Owner1, string name = Letters, string pin = "\"" + Letters + "@v2026.11.3\"") =>
        $$"""{ "owner": "{{owner}}", "name": "{{name}}", "pin": {{pin}}, "resolved": "v2026.11.3", "latest": "v2026.11.3", "time": "2026-11-30T09:00:00.000Z" }""";

    [Theory]
    [InlineData("not json")]
    [InlineData("""{ "engine": "https://engine.example.test/", "entries": [1] }""")]
    [InlineData("""{ "engine": "https://engine.example.test/" }""")]
    [InlineData("""{ "entries": [] }""")]
    [InlineData("""{ "engine": "https://engine.example.test/", "engine": "https://engine.example.test/", "entries": [] }""")]
    [InlineData("""{ "engine": "https://engine.example.test/", "entries": [{ "owner": "0123456789abcdef0123456789abcdef", "pin": null }] }""")]
    public async Task ASavedFileThatDoesNotRead_StopsTheRun(string saved)
    {
        await AssertStopsTheRun(saved, $"is not the pins saved before the bulk publish");
    }

    [Fact]
    public async Task ASavedFileForAnotherEngine_StopsTheRun()
    {
        await AssertStopsTheRun(
            SavedFile(Entry()).Replace("https://engine.example.test/", "https://dev.example.test/", StringComparison.Ordinal),
            "was written for the engine https://dev.example.test/, not https://engine.example.test/");
    }

    [Fact]
    public async Task TwoEntriesForOnePackage_AreRefused()
    {
        await AssertStopsTheRun(SavedFile(Entry(), Entry(pin: "null")), $"holds two entries for {Owner1} {Letters}");
    }

    [Theory]
    [InlineData("pin")]
    [InlineData("latest")]
    [InlineData("version")]
    public async Task AListRowWithoutItsPin_StopsAPublishRun_BeforeAnythingIsSent(string member)
    {
        var folder = OperatorFolder();
        try
        {
            var engine = new FakeEngine();
            engine.List["packages"]![1]!.AsObject().Remove(member);

            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains($"listed {Owner1} {Nested} without its pin, its version or its latest version", error, StringComparison.Ordinal);
            Assert.Equal([HttpMethod.Get], engine.Requests.Select(r => r.Method));
            Assert.False(File.Exists(SavedPath(folder)));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));

            // a dry run, which saves nothing, still runs over such a list (pin and latest only)
            if (member != "version")
            {
                (exit, _, _) = await BulkAsync(engine, folder, publish: false);
                Assert.Equal(BulkPublishScript.NotMigratedExit, exit);
            }
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task ASavedFileThatCannotBeWritten_PublishesNothing()
    {
        var folder = OperatorFolder();
        try
        {
            // the temporary file's path is a folder: the write fails
            Directory.CreateDirectory(SavedPath(folder) + ".tmp");
            var engine = new FakeEngine();

            var (exit, _, error) = await BulkAsync(engine, folder, publish: true);

            Assert.Equal(BulkPublishScript.Fault, exit);
            Assert.Contains($"{SavedPath(folder)} could not be written", error, StringComparison.Ordinal);
            Assert.Equal([HttpMethod.Get], engine.Requests.Select(r => r.Method));
            Assert.False(File.Exists(SavedPath(folder)));
            Assert.False(File.Exists(Path.Combine(folder, BulkPublishScript.RecordFile)));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task TheSavedFile_HoldsNoPackageText()
    {
        var folder = OperatorFolder();
        try
        {
            await BulkAsync(new FakeEngine(), folder, publish: true);

            var saved = ReadJson(folder, BulkPublishScript.SavedPinsFile);
            Assert.Equal(["engine", "entries"], saved.Select(p => p.Key));
            Assert.All(saved["entries"]!.AsArray(), e => Assert.Equal(["owner", "name", "pin", "resolved", "latest", "time"], e!.AsObject().Select(p => p.Key)));
            var text = File.ReadAllText(SavedPath(folder));
            Assert.DoesNotContain("Dr A. Sample", text, StringComparison.Ordinal);
            Assert.DoesNotContain("renames", text, StringComparison.Ordinal);
            Assert.DoesNotContain("notices", text, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Theory]
    [InlineData(new[] { "folder" }, "--engine is not given.")]
    [InlineData(new[] { "--engine", "https://engine.example.test" }, "The operator folder is not given.")]
    [InlineData(new[] { "folder", "--engine", "engine.example.test" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "https://engine.example.test/?code=x" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "http://engine.example.test" }, "--engine takes https:// (http:// only for localhost, 127.0.0.1 or [::1]): the token is sent to it.")]
    [InlineData(new[] { "folder", "--engine", "http://127.0.0.2" }, "--engine takes https:// (http:// only for localhost, 127.0.0.1 or [::1]): the token is sent to it.")]
    [InlineData(new[] { "folder", "--engine", "ftp://engine.example.test" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "https://a.test", "--engine", "https://b.test" }, "--engine is given twice.")]
    [InlineData(new[] { "folder", "other", "--engine", "https://a.test" }, "'other' is a second operator folder.")]
    [InlineData(new[] { "folder", "--engine", "https://a.test", "--write" }, "--write is not an option of the bulk publish.")]
    public void TheBulkPublishsArguments_AreRefusedWithAReason(string[] args, string usage)
    {
        Assert.Equal((null, usage), BulkPublishScript.Parse(args));
    }

    [Fact]
    public void TheBulkPublishScript_IsTheLibrarysRun()
    {
        Assert.Equal((new BulkPublishArguments("folder", new Uri("https://engine.example.test"), true), null),
            BulkPublishScript.Parse(["folder", "--engine", "https://engine.example.test", "--publish"]));
        Assert.Equal((new BulkPublishArguments("folder", new Uri("https://a.test"), false), null),
            BulkPublishScript.Parse(["--engine", "https://a.test", "folder"]));
        // http:// only to this machine (final review of Part F, item 7: the bearer token is sent to the engine)
        foreach (var local in new[] { "http://localhost:7071", "http://127.0.0.1:7071", "http://[::1]:7071" })
            Assert.Equal((new BulkPublishArguments("folder", new Uri(local), false), null), BulkPublishScript.Parse(["folder", "--engine", local]));

        var script = Script("bulk-publish-v31.cs");
        Assert.Contains("BulkPublishScript.Parse(args)", script, StringComparison.Ordinal);
        Assert.Contains("Environment.GetEnvironmentVariable(BulkPublishScript.TokenVariable)", script, StringComparison.Ordinal);
        Assert.Contains("return await BulkPublishScript.RunAsync(", script, StringComparison.Ordinal);
        Assert.Contains("return BulkPublishScript.Fault;", script, StringComparison.Ordinal);
        Assert.Equal("ACCESS_TOKEN", BulkPublishScript.TokenVariable);
    }
}
