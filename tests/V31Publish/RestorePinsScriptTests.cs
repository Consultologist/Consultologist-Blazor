using System.Text.Json.Nodes;
using Consultologist.Api.V31;
using Consultologist.PackageFormat;
using static Consultologist.Api.Tests.V31Publish.ScriptsTests;

namespace Consultologist.Api.Tests.V31Publish;

/// <summary>
/// #1570 (ruling 5, the operator's side; D13, D15): <c>scripts/restore-pins-v31.cs</c> over <see cref="RestorePinsScript"/>.
/// Each test first runs the bulk publish (<see cref="BulkPublishScript"/>) against <see cref="ScriptsTests.FakeEngine"/>, which
/// saves the pins and moves each published package's pin to <c>v2026.12.1</c>; the restore then asks the same fake engine's
/// <c>Operator/RestorePin</c>, which decides over the owners' pins as the route does. As for the bulk publish, no test runs
/// the script as a process: its logic is the library's, and the script's text is pinned.
/// </summary>
public class RestorePinsScriptTests
{
    private const string Owner3 = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string Third = "acct-aaaaaaaaaaaa-third";
    private const string At31 = "v2026.12.1";

    private static readonly Uri RestoreRoute = new("https://engine.example.test/api/Operator/RestorePin");

    /// <summary>Two accounts, each pinned to the exact version of its own package.</summary>
    private static JsonObject[] TwoAccounts() =>
        [FakeEngine.Row(Owner1, Letters, "v2026.11.3"), FakeEngine.Row(Owner2, Other, "v2026.11.1")];

    /// <summary>A new operator folder after a bulk publish of <paramref name="rows"/> in which every package published.</summary>
    private static async Task<string> PublishedAsync(FakeEngine engine, params JsonObject[] rows)
    {
        var folder = Directory.CreateTempSubdirectory("restore-pins-").FullName;
        engine.List = ListingOf(rows);
        engine.Outcomes.Clear();
        var (exit, _, error) = await BulkAsync(engine, folder, publish: true);
        Assert.True(exit == BulkPublishScript.Clean, error);
        Assert.All(rows, r => Assert.Equal($"{r["name"]}@{At31}", engine.Pins[(string)r["owner"]!]));
        engine.Requests.Clear();
        return folder;
    }

    private static async Task<(int Exit, string Output, string Error)> RestoreAsync(
        FakeEngine engine, string folder, bool write, TimeProvider? clock = null, string? token = "operator-token")
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        using var http = new HttpClient(engine, disposeHandler: false);
        var exit = await RestorePinsScript.RunAsync(new RestorePinsArguments(folder, ScriptsTests.Engine, write), http, token, clock ?? new FixedClock(Now), output, error);
        return (exit, output.ToString(), error.ToString());
    }

    /// <summary>The restore requests sent, as (owner, name, from, to, write).</summary>
    private static List<(string, string, string, string, bool)> Asked(FakeEngine engine) =>
        [.. engine.Requests.Where(r => r.Uri == RestoreRoute).Select(r =>
            ((string)r.Body!["owner"]!, (string)r.Body["name"]!, (string)r.Body["from"]!, (string)r.Body["to"]!, (bool)r.Body["write"]!))];

    /// <summary>The restore record's rows as (name, outcome).</summary>
    private static List<(string, string)> Outcomes(string folder) =>
        [.. ReadJson(folder, RestorePinsScript.RecordFile)["rows"]!.AsArray().Select(r => ((string)r!["name"]!, (string)r["outcome"]!))];

    private static void Delete(string folder) => Directory.Delete(folder, recursive: true);

    [Fact]
    public async Task APreview_IsTheDefault_AndSendsWriteFalse()
    {
        Assert.False(RestorePinsScript.Parse(["folder", "--engine", "https://engine.example.test"]).Arguments!.Write);
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var (exit, output, error) = await RestoreAsync(engine, folder, write: false);

            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal("", error);
            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", false), (Owner2, Other, At31, "v2026.11.1", false)], Asked(engine));
            Assert.All(engine.Requests, r => Assert.Equal("Bearer operator-token", r.Authorization));
            Assert.Equal(["owner", "name", "from", "to", "write"], engine.Requests[0].Body!.Select(p => p.Key));
            Assert.Equal(
                $"{Owner1} {Letters}@{At31} -> {Letters}@v2026.11.3: would restore\n{Owner2} {Other}@{At31} -> {Other}@v2026.11.1: would restore\n"
                + "0 restored, 2 would restore, 0 changed, 0 not restored, 0 nothing saved, 0 no pin was set (preview; pass --write to restore); no record written.\n",
                output);

            // nothing moved, and a preview writes no record: its rows are on the screen only
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
            Assert.False(File.Exists(Path.Combine(folder, RestorePinsScript.RecordFile)));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task Write_RestoresEachPublishedPackagesPin_ToTheExactSavedVersion()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", true), (Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal($"{Letters}@v2026.11.3", engine.Pins[Owner1]);
            Assert.Equal($"{Other}@v2026.11.1", engine.Pins[Owner2]);
            Assert.EndsWith("2 restored, 0 would restore, 0 changed, 0 not restored, 0 nothing saved, 0 no pin was set; written restore-pins-record.json.\n", output, StringComparison.Ordinal);
            Assert.Equal([(Letters, "restored"), (Other, "restored")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ASavedPinAtLatest_IsRestoredToTheExactVersionSavedWithIt()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, FakeEngine.Row(Owner1, Letters, "v2026.11.3", Letters + "@latest", latest: "v2026.11.4"));
        try
        {
            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            // the version the pin resolved to, never latest (now 31) nor the latest saved beside it
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", true)], Asked(engine));
            Assert.Equal($"{Letters}@v2026.11.3", engine.Pins[Owner1]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ASavedPinThatIsANameAlone_IsRestoredToTheExactVersionSavedWithIt()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, FakeEngine.Row(Owner2, Other, "v2026.11.1", Other));
        try
        {
            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal($"{Other}@v2026.11.1", engine.Pins[Owner2]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task NoPinWasSet_ChangesNothing_AndIsReported()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, FakeEngine.Row(Owner1, Letters, "v2026.11.3", null), FakeEngine.Row(Owner2, Other, "v2026.11.1"));
        try
        {
            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // the account with no pin is not asked for; the other is restored
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
            Assert.Contains($"{Owner1} {Letters}@{At31}: no pin was set\n", output, StringComparison.Ordinal);
            Assert.Equal([(Letters, "no pin was set"), (Other, "restored")], Outcomes(folder));
            Assert.Null((string?)ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!["newPin"]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task AMissingOrUnreadableEntry_ChangesNothing_AndIsReported()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, [.. TwoAccounts(), FakeEngine.Row(Owner3, Third, "v2026.11.2")]);
        try
        {
            // Letters' entry removed, Other's resolved version not text; Third's as saved
            var saved = ReadJson(folder, BulkPublishScript.SavedPinsFile);
            var entries = saved["entries"]!.AsArray();
            entries[1]!["resolved"] = 3;
            entries.RemoveAt(0);
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.SavedPinsFile), saved.ToJsonString());

            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner3, Third, At31, "v2026.11.2", true)], Asked(engine));
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
            Assert.Equal($"{Other}@{At31}", engine.Pins[Owner2]);
            Assert.Equal([(Letters, "nothing saved"), (Other, "nothing saved"), (Third, "restored")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ASavedFileForAnotherEngine_SendsNothing()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.SavedPinsFile);
            var saved = File.ReadAllText(path);
            File.WriteAllText(path, saved.Replace("https://engine.example.test/", "https://dev.example.test/", StringComparison.Ordinal));

            var (exit, _, error) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Contains("was written for the engine https://dev.example.test/, not https://engine.example.test/", error, StringComparison.Ordinal);
            Assert.Empty(engine.Requests);
            Assert.False(File.Exists(Path.Combine(folder, RestorePinsScript.RecordFile)));
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Theory]
    [InlineData("no saved file", "the bulk publish's --publish run saves the pins")]
    [InlineData("no record", "the bulk publish's record")]
    [InlineData("a saved file that does not read", "is not the pins saved before the bulk publish")]
    [InlineData("two entries for one package", "holds two entries for")]
    [InlineData("a record that does not read", "is not a bulk publish record")]
    [InlineData("a record for another engine", "was written for the engine https://dev.example.test/")]
    [InlineData("a restore record for another engine", "was written for the engine https://dev.example.test/")]
    [InlineData("a restore record that does not read", "is not a restore record")]
    public async Task AFileMissingOrThatDoesNotRead_SendsNothing(string what, string expected)
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var saved = Path.Combine(folder, BulkPublishScript.SavedPinsFile);
            var record = Path.Combine(folder, BulkPublishScript.RecordFile);
            var restore = Path.Combine(folder, RestorePinsScript.RecordFile);
            switch (what)
            {
                case "no saved file": File.Delete(saved); break;
                case "no record": File.Delete(record); break;
                case "a saved file that does not read": File.WriteAllText(saved, "{"); break;
                case "two entries for one package":
                    var json = ReadJson(folder, BulkPublishScript.SavedPinsFile);
                    json["entries"]!.AsArray().Add(json["entries"]![0]!.DeepClone());
                    File.WriteAllText(saved, json.ToJsonString());
                    break;
                case "a record that does not read": File.WriteAllText(record, """{ "rows": [] }"""); break;
                case "a record for another engine":
                    File.WriteAllText(record, File.ReadAllText(record).Replace("https://engine.example.test/", "https://dev.example.test/", StringComparison.Ordinal));
                    break;
                case "a restore record for another engine":
                    File.WriteAllText(restore, """{ "engine": "https://dev.example.test/", "write": true, "rows": [] }""");
                    break;
                case "a restore record that does not read": File.WriteAllText(restore, """{ "engine": "https://engine.example.test/", "rows": [1] }"""); break;
            }

            var restoreBefore = File.Exists(restore) ? File.ReadAllText(restore) : null;

            var (exit, _, error) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Contains(expected, error, StringComparison.Ordinal);
            Assert.Empty(engine.Requests);
            Assert.Equal(restoreBefore, File.Exists(restore) ? File.ReadAllText(restore) : null);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APinChangedByItsOwner_IsReported_AndExits1()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            engine.Pins[Owner1] = "general@latest";

            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal("general@latest", engine.Pins[Owner1]);
            Assert.Equal($"{Other}@v2026.11.1", engine.Pins[Owner2]);
            Assert.Contains($"{Owner1} {Letters}@{At31} -> {Letters}@v2026.11.3: changed\n", output, StringComparison.Ordinal);
            Assert.Equal([(Letters, "changed"), (Other, "restored")], Outcomes(folder));
            // the pin the engine found, for whoever follows up with the owner
            Assert.Equal("general@latest", (string?)ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!["foundPin"]);

            // a refusal is reported likewise, its reason kept
            engine.RestoreOutcomes[Other] = "not restored: the version does not exist.";
            (exit, _, _) = await RestoreAsync(engine, folder, write: true);
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Letters, "changed"), (Other, "not restored: the version does not exist.")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ALostAnswer_IsUnknown_ExitsTwo_AndTheNextRunAsksAgain()
    {
        var engine = new FakeEngine { RestoreLost = Letters };
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var (exit, _, error) = await RestoreAsync(engine, folder, write: true);

            // the pin was written, the answer lost: unknown, and the run stops there
            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Contains($"error: POST {RestoreRoute} for {Owner1} {Letters}: the engine did not answer (HttpRequestException)", error, StringComparison.Ordinal);
            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", true)], Asked(engine));
            Assert.Equal([(Letters, "unknown: the engine did not answer (HttpRequestException)")], Outcomes(folder));
            Assert.DoesNotContain("connection was closed", File.ReadAllText(Path.Combine(folder, RestorePinsScript.RecordFile)), StringComparison.Ordinal);
            Assert.DoesNotContain("connection was closed", error, StringComparison.Ordinal);

            // the next run asks again; the engine checks before it writes, and the pin is restored already
            engine.RestoreLost = null;
            engine.Requests.Clear();
            (exit, _, _) = await RestoreAsync(engine, folder, write: true);
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal(2, Asked(engine).Count);
            Assert.Equal([(Letters, "restored"), (Other, "restored")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APartlyFinishedRun_IsFinishedByTheNext()
    {
        var engine = new FakeEngine { RestoreFaulting = Other };
        var folder = await PublishedAsync(engine, [.. TwoAccounts(), FakeEngine.Row(Owner3, Third, "v2026.11.2")]);
        try
        {
            // the first run: Letters restored, Other's answer a 500, Third never asked
            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);
            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Equal([Letters, Other], Asked(engine).Select(a => a.Item2));
            Assert.Equal([(Letters, "restored"), (Other, "unknown: the engine answered 500")], Outcomes(folder));
            Assert.DoesNotContain("boom", File.ReadAllText(Path.Combine(folder, RestorePinsScript.RecordFile)), StringComparison.Ordinal);

            // a second run that stops at its first package keeps the rows it did not reach
            engine.RestoreFaulting = Letters;
            (exit, _, _) = await RestoreAsync(engine, folder, write: true);
            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Equal([(Other, "unknown: the engine answered 500"), (Letters, "unknown: the engine answered 500")], Outcomes(folder));

            // the next run asks for every package again and finishes
            engine.RestoreFaulting = null;
            engine.Requests.Clear();
            string output;
            (exit, output, _) = await RestoreAsync(engine, folder, write: true);
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([Letters, Other, Third], Asked(engine).Select(a => a.Item2));
            Assert.Equal([(Letters, "restored"), (Other, "restored"), (Third, "restored")], Outcomes(folder));
            Assert.EndsWith("3 restored, 0 would restore, 0 changed, 0 not restored, 0 nothing saved, 0 no pin was set; written restore-pins-record.json.\n", output, StringComparison.Ordinal);
            Assert.Equal($"{Third}@v2026.11.2", engine.Pins[Owner3]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ASecondRun_ReportsRestored()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            await RestoreAsync(engine, folder, write: true);
            var pins = new Dictionary<string, string>(engine.Pins);

            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal(pins, engine.Pins);
            Assert.Equal([(Letters, "restored"), (Other, "restored")], Outcomes(folder));

            // and a preview after it says so too, leaving the write run's record as it was
            var record = File.ReadAllBytes(Path.Combine(folder, RestorePinsScript.RecordFile));
            string output;
            (exit, output, _) = await RestoreAsync(engine, folder, write: false);
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.StartsWith($"{Owner1} {Letters}@{At31} -> {Letters}@v2026.11.3: restored\n", output, StringComparison.Ordinal);
            Assert.Equal(record, File.ReadAllBytes(Path.Combine(folder, RestorePinsScript.RecordFile)));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task EachResult_HasItsTimeItsOldPinAndItsNew()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, FakeEngine.Row(Owner1, Letters, "v2026.11.3", null), FakeEngine.Row(Owner2, Other, "v2026.11.1"));
        try
        {
            await RestoreAsync(engine, folder, write: true, clock: new FixedClock(new DateTimeOffset(2026, 12, 3, 14, 5, 6, 789, TimeSpan.Zero)));

            var record = ReadJson(folder, RestorePinsScript.RecordFile);
            Assert.Equal(["engine", "rows"], record.Select(p => p.Key));
            Assert.Equal("https://engine.example.test/", (string?)record["engine"]);
            var rows = record["rows"]!.AsArray();
            Assert.All(rows, r => Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "time"], r!.AsObject().Select(p => p.Key)));
            Assert.All(rows, r => Assert.Equal("2026-12-03T14:05:06.789Z", (string?)r!["time"]));
            Assert.Equal(
                $$"""{"owner":"{{Owner1}}","name":"{{Letters}}","oldPin":"{{Letters}}@{{At31}}","newPin":null,"outcome":"no pin was set","time":"2026-12-03T14:05:06.789Z"}""",
                rows[0]!.ToJsonString());
            Assert.Equal(
                $$"""{"owner":"{{Owner2}}","name":"{{Other}}","oldPin":"{{Other}}@{{At31}}","newPin":"{{Other}}@v2026.11.1","outcome":"restored","time":"2026-12-03T14:05:06.789Z"}""",
                rows[1]!.ToJsonString());
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task TheSavedFile_IsNeverWrittenByTheRestore()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.SavedPinsFile);
            var before = File.ReadAllBytes(path);
            var written = File.GetLastWriteTimeUtc(path);

            await RestoreAsync(engine, folder, write: false);
            Assert.Equal(before, File.ReadAllBytes(path));
            await RestoreAsync(engine, folder, write: true);
            Assert.Equal(before, File.ReadAllBytes(path));
            engine.RestoreFaulting = Letters;
            await RestoreAsync(engine, folder, write: true);
            Assert.Equal(before, File.ReadAllBytes(path));
            Assert.Equal(written, File.GetLastWriteTimeUtc(path));
            Assert.False(File.Exists(path + ".tmp"));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APackageNotPublished_IsReported_AndNotSent()
    {
        // the bulk publish: Letters published, Nested not migrated (its pin never moved), Other unknown (it may have been
        // published, its pin moved to 31)
        var engine = new FakeEngine { Faulting = Other };
        var folder = Directory.CreateTempSubdirectory("restore-pins-").FullName;
        try
        {
            engine.List = ListingOf([.. TwoAccounts().Take(1), FakeEngine.Row(Owner1, Nested, "v2026.11.2"), TwoAccounts()[1]]);
            Assert.Equal(BulkPublishScript.Fault, (await BulkAsync(engine, folder, publish: true)).Exit);
            engine.Requests.Clear();

            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // an unknown package was not restored: at least exit 1; neither is sent
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", true)], Asked(engine));
            Assert.Equal([(Letters, "restored"), (Nested, "not published: not migrated"), (Other, "not published: unknown")], Outcomes(folder));
            Assert.Contains($"{Owner2} {Other}: not published: unknown\n", output, StringComparison.Ordinal);
            Assert.Contains(", 1 not published (not migrated), 1 not published (unknown);", output, StringComparison.Ordinal);
            var record = File.ReadAllText(Path.Combine(folder, RestorePinsScript.RecordFile));
            Assert.DoesNotContain("500", record, StringComparison.Ordinal);
            Assert.DoesNotContain("80,614", record, StringComparison.Ordinal);
            var row = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![2]!;
            Assert.Null((string?)row["oldPin"]);
            Assert.Null((string?)row["newPin"]);
        }
        finally
        {
            Delete(folder);
        }

        // a package not migrated alone does not change the exit: its pin never moved
        engine = new FakeEngine();
        folder = Directory.CreateTempSubdirectory("restore-pins-").FullName;
        try
        {
            engine.List = ListingOf(FakeEngine.Row(Owner1, Letters, "v2026.11.3"), FakeEngine.Row(Owner2, Nested, "v2026.11.2"));
            Assert.Equal(BulkPublishScript.NotMigratedExit, (await BulkAsync(engine, folder, publish: true)).Exit);

            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Letters, "restored"), (Nested, "not published: not migrated")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APublishedRowWithoutItsNewVersion_IsReportedAlone_AndTheOthersAreSent()
    {
        // an unknown row the operator marked "published" by hand, without the 31 version
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.RecordFile);
            var record = ReadJson(folder, BulkPublishScript.RecordFile);
            record["rows"]![0]!.AsObject().Remove("newVersion");
            File.WriteAllText(path, record.ToJsonString());

            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal([(Letters, "no 31 version recorded"), (Other, "restored")], Outcomes(folder));
            Assert.Contains($"{Owner1} {Letters}: no 31 version recorded\n", output, StringComparison.Ordinal);
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Theory]
    [InlineData("v2026.11.4")]
    [InlineData(null)]
    public async Task ASavedVersionThatIsNotTheVersionMigrated_IsReported_AndNotSent(string? migratedFrom)
    {
        // the saved version is v2026.11.3; the bulk row says the engine migrated from another version (one the owner
        // published after an earlier run saved the pins), or does not say
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.RecordFile);
            var record = ReadJson(folder, BulkPublishScript.RecordFile);
            if (migratedFrom is null)
                record["rows"]![0]!.AsObject().Remove("oldVersion");
            else
                record["rows"]![0]!["oldVersion"] = migratedFrom;
            File.WriteAllText(path, record.ToJsonString());

            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // not sent, exit 1; the package whose saved version is the one migrated is sent and restored
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
            Assert.Equal($"{Other}@v2026.11.1", engine.Pins[Owner2]);
            Assert.Equal([(Letters, "saved version differs from the version migrated"), (Other, "restored")], Outcomes(folder));
            Assert.Contains($"{Owner1} {Letters}@{At31}: saved version differs from the version migrated\n", output, StringComparison.Ordinal);
            Assert.Contains(", 1 saved version differs from the version migrated;", output, StringComparison.Ordinal);

            // both versions are kept in the row, for the owner's decision
            var row = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!;
            Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "savedVersion", "migratedFrom", "time"], row.AsObject().Select(p => p.Key));
            Assert.Equal("v2026.11.3", (string?)row["savedVersion"]);
            Assert.Equal(migratedFrom, (string?)row["migratedFrom"]);
            Assert.Null((string?)row["newPin"]);
        }
        finally
        {
            Delete(folder);
        }
    }

    // ---- #1575 (ruling 3, D9, D10): what the record says, and the packages the restore can't account for ----------------

    [Theory]
    [InlineData("changed with a pin")]
    [InlineData("changed with no pin")]
    [InlineData("the account has no pin")]
    [InlineData("unknown")]
    public async Task ARowThatDidNotWrite_HasNoNewPin_AndThePinFound(string answer)
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            switch (answer)
            {
                case "changed with a pin": engine.Pins[Owner1] = "general@latest"; break;
                case "changed with no pin": engine.Pins.Remove(Owner1); engine.RestoreOutcomes[Letters] = RestorePinsScript.Changed; break;
                case "the account has no pin": engine.Pins.Remove(Owner1); break;
                case "unknown": engine.RestoreFaulting = Letters; break;
            }

            var (_, output, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal([(Owner1, Letters, At31, "v2026.11.3", true)], Asked(engine).Take(1));
            var row = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!.AsObject();
            Assert.Null((string?)row["newPin"]);
            Assert.Equal($"{Letters}@{At31}", (string?)row["oldPin"]);
            switch (answer)
            {
                case "changed with a pin":
                    Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "foundPin", "time"], row.Select(p => p.Key));
                    Assert.Equal("changed", (string?)row["outcome"]);
                    Assert.Equal("general@latest", (string?)row["foundPin"]);
                    break;
                case "changed with no pin":
                    Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "foundPin", "time"], row.Select(p => p.Key));
                    Assert.Null((string?)row["foundPin"]);
                    break;
                case "the account has no pin":
                    Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "time"], row.Select(p => p.Key));
                    Assert.Equal("not restored: the account has no pin.", (string?)row["outcome"]);
                    break;
                case "unknown":
                    Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "time"], row.Select(p => p.Key));
                    Assert.Equal("unknown: the engine answered 500", (string?)row["outcome"]);
                    break;
            }

            // the printed line still says where the pin was to go
            if (answer != "unknown")
                Assert.StartsWith($"{Owner1} {Letters}@{At31} -> {Letters}@v2026.11.3: ", output, StringComparison.Ordinal);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task ARestoredRow_HasItsNewPin_AndNoFoundPin()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            await RestoreAsync(engine, folder, write: true);

            var rows = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]!.AsArray();
            Assert.All(rows, r => Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "time"], r!.AsObject().Select(p => p.Key)));
            Assert.Equal([$"{Letters}@v2026.11.3", $"{Other}@v2026.11.1"], rows.Select(r => (string)r!["newPin"]!));

            // a rerun finds each pin restored already, and its row says so with its new pin
            await RestoreAsync(engine, folder, write: true);
            Assert.Equal($"{Letters}@v2026.11.3", (string?)ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!["newPin"]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APreview_PrintsWhereEachPinWouldGo()
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            engine.Pins[Owner2] = "general@latest";

            var (exit, output, _) = await RestoreAsync(engine, folder, write: false);

            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.StartsWith(
                $"{Owner1} {Letters}@{At31} -> {Letters}@v2026.11.3: would restore\n{Owner2} {Other}@{At31} -> {Other}@v2026.11.1: changed\n",
                output, StringComparison.Ordinal);
            Assert.False(File.Exists(Path.Combine(folder, RestorePinsScript.RecordFile)));
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APackageAlreadyAt31InTheBulkRecord_IsReported_AndExits1()
    {
        // a published package whose row a later bulk run replaced: the engine then listed it at 31 already
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.RecordFile);
            var record = ReadJson(folder, BulkPublishScript.RecordFile);
            record["rows"]!.AsArray().Add(new JsonObject
            {
                ["owner"] = Owner1, ["name"] = Letters, ["oldVersion"] = At31, ["newVersion"] = null,
                ["outcome"] = "not migrated: " + Consultologist.PackageFormat.V31.Migration.MigrationSentences.AlreadyAt(31),
                ["time"] = "2026-12-02T09:00:00.000Z",
            });
            File.WriteAllText(path, record.ToJsonString());

            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // not sent, exit 1; the other package is still sent and restored
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal($"{Letters}@{At31}", engine.Pins[Owner1]);
            Assert.Equal([(Other, "restored"), (Letters, "not published: already at specVersion 31")], Outcomes(folder));
            Assert.Contains($"{Owner1} {Letters}: not published: already at specVersion 31\n", output, StringComparison.Ordinal);
            Assert.Contains(", 1 not published (already at specVersion 31);", output, StringComparison.Ordinal);
            Assert.Equal(RestorePinsScript.NotPublishedPrefix + RestorePinsScript.AlreadyAt31Kind, Outcomes(folder)[1].Item2);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task APublishedRowCopiedAfterTheAlreadyAt31Row_IsSent()
    {
        // the operator's repair: the package's own published row, copied from the earlier record, after its not migrated row
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var path = Path.Combine(folder, BulkPublishScript.RecordFile);
            var record = ReadJson(folder, BulkPublishScript.RecordFile);
            var rows = record["rows"]!.AsArray();
            var published = rows[0]!.DeepClone();
            rows.Add(new JsonObject
            {
                ["owner"] = Owner1, ["name"] = Letters, ["oldVersion"] = At31, ["newVersion"] = null,
                ["outcome"] = "not migrated: " + Consultologist.PackageFormat.V31.Migration.MigrationSentences.AlreadyAt(31),
                ["time"] = "2026-12-02T09:00:00.000Z",
            });
            rows.Add(published);
            File.WriteAllText(path, record.ToJsonString());

            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            // the last row of the package wins: it is sent and restored, as is the other
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true), (Owner1, Letters, At31, "v2026.11.3", true)], Asked(engine));
            Assert.Equal($"{Letters}@v2026.11.3", engine.Pins[Owner1]);
            Assert.Equal([(Other, "restored"), (Letters, "restored")], Outcomes(folder));
        }
        finally
        {
            Delete(folder);
        }
    }

    /// <summary>The bulk row's <c>pin</c> member is dropped (a row written without one).</summary>
    private const string NoPinMember = "(no pin member)";

    /// <summary>
    /// A new operator folder after a bulk publish whose rerun answered <c>pin changed</c> for <see cref="Letters"/> with
    /// <paramref name="pin"/> (null: no pin; <see cref="NoPinMember"/>: the member dropped from the bulk row), the other
    /// package published.
    /// </summary>
    private static async Task<string> PinChangedAsync(FakeEngine engine, string? pin)
    {
        var folder = Directory.CreateTempSubdirectory("restore-pins-").FullName;
        engine.List = ListingOf(TwoAccounts());
        engine.Outcomes.Clear();
        engine.Outcomes[Letters] = "pin changed";
        if (pin is null or NoPinMember)
            engine.Pins.Remove(Owner1);
        else
            engine.Pins[Owner1] = pin;
        Assert.Equal(BulkPublishScript.NotMigratedExit, (await BulkAsync(engine, folder, publish: true)).Exit);
        engine.Requests.Clear();

        var record = ReadJson(folder, BulkPublishScript.RecordFile);
        var row = record["rows"]!.AsArray().Single(r => (string?)r!["name"] == Letters)!.AsObject();
        Assert.Equal(At31, (string?)row["newVersion"]);
        if (pin == NoPinMember)
        {
            row.Remove("pin");
            File.WriteAllText(Path.Combine(folder, BulkPublishScript.RecordFile), record.ToJsonString());
        }

        return folder;
    }

    [Theory]
    [InlineData("general@latest", "pin found: general@latest")] // another package
    [InlineData(null, "no pin found")] // no pin
    [InlineData(Letters + "@v2026.11.2", "pin found: " + Letters + "@v2026.11.2")] // another exact version
    public async Task APinChangedBulkRow_IsReported_AndLeavesTheExit(string? pin, string said)
    {
        var engine = new FakeEngine();
        var folder = await PinChangedAsync(engine, pin);
        try
        {
            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // the pin does not run the 31 version: not sent, and the exit is as the others leave it
            Assert.Equal(RestorePinsScript.Clean, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal(pin, engine.Pins.GetValueOrDefault(Owner1));
            Assert.Equal([(Letters, "not published: pin changed"), (Other, "restored")], Outcomes(folder));
            Assert.Contains($"{Owner1} {Letters}: not published: pin changed ({said})\n", output, StringComparison.Ordinal);
            Assert.Contains(", 1 not published (pin changed);", output, StringComparison.Ordinal);
            Assert.Equal(RestorePinsScript.NotPublishedPrefix + RestorePinsScript.PinChangedKind, Outcomes(folder)[0].Item2);

            // the pin found, before the time
            var row = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!.AsObject();
            Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "foundPin", "time"], row.Select(p => p.Key));
            Assert.Equal(pin, (string?)row["foundPin"]);
            Assert.Null(row["newPin"]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Theory]
    [InlineData(Letters + "@latest", "pin found: " + Letters + "@latest")]
    [InlineData(Letters, "pin found: " + Letters)]
    [InlineData(Letters + "@" + At31, "pin found: " + Letters + "@" + At31)]
    [InlineData(NoPinMember, "pin not recorded")]
    [InlineData(" " + Letters + "@latest ", "pin found:  " + Letters + "@latest ")] // the engine reads the pin trimmed
    public async Task APinChangedBulkRow_WhosePinStillRunsThe31Version_Exits1(string pin, string said)
    {
        var engine = new FakeEngine();
        var folder = await PinChangedAsync(engine, pin);
        try
        {
            var (exit, output, _) = await RestoreAsync(engine, folder, write: true);

            // the pin runs, or may run, the 31 version, and the restore does not move it: not sent, exit 1
            Assert.Equal(RestorePinsScript.NotRestoredExit, exit);
            Assert.Equal([(Owner2, Other, At31, "v2026.11.1", true)], Asked(engine));
            Assert.Equal([(Letters, "not published: pin changed"), (Other, "restored")], Outcomes(folder));
            Assert.Contains(
                $"{Owner1} {Letters}: not published: pin changed ({said}, which may run the 31 version: tell the owner)\n",
                output, StringComparison.Ordinal);
            Assert.Contains(", 1 not published (pin changed);", output, StringComparison.Ordinal);

            var row = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]![0]!.AsObject();
            Assert.Equal(["owner", "name", "oldPin", "newPin", "outcome", "foundPin", "time"], row.Select(p => p.Key));
            Assert.Equal(pin == NoPinMember ? null : pin, (string?)row["foundPin"]);
            Assert.Null(row["newPin"]);
        }
        finally
        {
            Delete(folder);
        }
    }

    [Fact]
    public async Task AnEarlierRecordsRows_AreCarriedAsWritten()
    {
        // a record written before #1575: a changed row with its newPin set, and a restored row of a package this run does
        // not ask for, its members in the earlier order
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        try
        {
            var restored = $$"""{"owner":"{{Owner3}}","name":"{{Third}}","oldPin":"{{Third}}@{{At31}}","newPin":"{{Third}}@v2026.11.2","outcome":"restored","time":"2026-11-30T09:00:00.000Z"}""";
            var changed = $$"""{"owner":"{{Owner1}}","name":"{{Letters}}","oldPin":"{{Letters}}@{{At31}}","newPin":"{{Letters}}@v2026.11.3","outcome":"changed","foundPin":"general@latest","time":"2026-11-30T09:00:00.000Z"}""";
            File.WriteAllText(Path.Combine(folder, RestorePinsScript.RecordFile),
                $$"""{ "engine": "https://engine.example.test/", "rows": [{{restored}}, {{changed}}] }""");

            var (exit, _, _) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Clean, exit);
            var rows = ReadJson(folder, RestorePinsScript.RecordFile)["rows"]!.AsArray();
            Assert.Equal([(Third, "restored"), (Letters, "restored"), (Other, "restored")], Outcomes(folder));
            Assert.Equal(restored, rows[0]!.ToJsonString());
        }
        finally
        {
            Delete(folder);
        }
    }

    [Theory]
    [InlineData(BulkPublishScript.RecordFile)]
    [InlineData(BulkPublishScript.SavedPinsFile)]
    [InlineData(RestorePinsScript.RecordFile)]
    public async Task AFileThatCannotBeRead_IsSaidByTheExceptionsTypeAlone(string file)
    {
        var engine = new FakeEngine();
        var folder = await PublishedAsync(engine, TwoAccounts());
        var path = Path.Combine(folder, file);
        try
        {
            if (file == RestorePinsScript.RecordFile)
                await RestoreAsync(engine, folder, write: true);
            engine.Requests.Clear();
            var before = File.ReadAllBytes(path);
            File.SetUnixFileMode(path, UnixFileMode.None);

            var (exit, output, error) = await RestoreAsync(engine, folder, write: true);

            Assert.Equal(RestorePinsScript.Fault, exit);
            Assert.Contains($"{path} could not be read (UnauthorizedAccessException)", error, StringComparison.Ordinal);
            Assert.DoesNotContain("denied", output + error, StringComparison.OrdinalIgnoreCase);
            Assert.Empty(engine.Requests);
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            Assert.Equal(before, File.ReadAllBytes(path));
        }
        finally
        {
            File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            Delete(folder);
        }
    }

    [Theory]
    [InlineData(new[] { "folder" }, "--engine is not given.")]
    [InlineData(new[] { "--engine", "https://engine.example.test" }, "The operator folder is not given.")]
    [InlineData(new[] { "folder", "--engine", "engine.example.test" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "https://engine.example.test/?code=x" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "http://engine.example.test" }, "--engine takes https:// (http:// only for localhost, 127.0.0.1 or [::1]): the token is sent to it.")]
    [InlineData(new[] { "folder", "--engine", "http://127.0.0.2" }, "--engine takes https:// (http:// only for localhost, 127.0.0.1 or [::1]): the token is sent to it.")]
    [InlineData(new[] { "folder", "--engine" }, "--engine takes the engine's URL (https://<host>), with no query.")]
    [InlineData(new[] { "folder", "--engine", "https://a.test", "--engine", "https://b.test" }, "--engine is given twice.")]
    [InlineData(new[] { "folder", "other", "--engine", "https://a.test" }, "'other' is a second operator folder.")]
    [InlineData(new[] { "folder", "--engine", "https://a.test", "--publish" }, "--publish is not an option of the restore.")]
    public void TheRestoresArguments_AreRefusedWithAReason(string[] args, string usage)
    {
        Assert.Equal((null, usage), RestorePinsScript.Parse(args));
    }

    [Fact]
    public void TheRestoreScript_IsTheLibrarysRun()
    {
        Assert.Equal((new RestorePinsArguments("folder", new Uri("https://engine.example.test"), true), null),
            RestorePinsScript.Parse(["folder", "--engine", "https://engine.example.test", "--write"]));
        Assert.Equal((new RestorePinsArguments("folder", new Uri("https://a.test"), false), null),
            RestorePinsScript.Parse(["--engine", "https://a.test", "folder"]));
        foreach (var local in new[] { "http://localhost:7071", "http://127.0.0.1:7071", "http://[::1]:7071" })
            Assert.Equal((new RestorePinsArguments("folder", new Uri(local), false), null), RestorePinsScript.Parse(["folder", "--engine", local]));

        var script = Script("restore-pins-v31.cs");
        Assert.Contains("#:project ../src/Consultologist.PackageFormat/Consultologist.PackageFormat.csproj", script, StringComparison.Ordinal);
        Assert.Contains("RestorePinsScript.Parse(args)", script, StringComparison.Ordinal);
        Assert.Contains("Environment.GetEnvironmentVariable(RestorePinsScript.TokenVariable)", script, StringComparison.Ordinal);
        Assert.Contains("return await RestorePinsScript.RunAsync(", script, StringComparison.Ordinal);
        Assert.Contains("return RestorePinsScript.Fault;", script, StringComparison.Ordinal);
        Assert.Equal("ACCESS_TOKEN", RestorePinsScript.TokenVariable);
        Assert.Equal("api/Operator/RestorePin", RestorePinsScript.Route);
    }

    [Fact]
    public void TheOutcomes_AreTheRoutes()
    {
        // the library cannot reference the Api: the route's outcomes are repeated, and held equal here
        Assert.Equal(RestorePin.Restored, RestorePinsScript.Restored);
        Assert.Equal(RestorePin.WouldRestore, RestorePinsScript.WouldRestore);
        Assert.Equal(RestorePin.Changed, RestorePinsScript.Changed);
        Assert.Equal(RestorePin.NotRestoredPrefix, RestorePinsScript.NotRestoredPrefix);
        // #1575 (D8): a bulk row of the rerun's pin changed is reported by that outcome
        Assert.Equal(MigratePackage.PinChanged, RestorePinsScript.PinChangedKind);
    }
}
