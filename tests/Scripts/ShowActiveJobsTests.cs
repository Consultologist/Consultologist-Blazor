using System.Diagnostics;
using System.Text.Json;

namespace Consultologist.Api.Tests.Scripts;

/// <summary>
/// #1570 (ruling 4; D7–D10): <c>scripts/show-active-jobs.sh</c>, the operator's check before a release. Each test runs the
/// script as a process with <c>bash</c>, a fake <c>az</c> (<c>tests/Scripts/fake-az.sh</c>) first on <c>PATH</c> answering
/// from canned files, and invented account names. Where <c>bash</c> or <c>python3</c> is missing, they fail.
/// Wake times are hours from now, so the wall clock cannot move a job across the window.
/// </summary>
public sealed class ShowActiveJobsTests : IDisposable
{
    private const string HubFilter =
        "(Name eq 'ConsultGenerationOrchestrator' or Name eq 'ConsultGenerationOrchestratorV31') and (RuntimeStatus eq 'Running' or RuntimeStatus eq 'Pending' or RuntimeStatus eq 'Suspended')";

    private const string SuspendedNote = "suspended: holds the release until it is resumed or terminated";

    private const string HubTable = "entity-hostexample-consultologistjobsInstances";
    private const string IndexTable = "entity-indexexample-ConsultGenerationJobIndex";
    private const string PersonalBlobs = "blob-textexample-personal-job-outputs";
    private const string OrgBlobs = "blob-textexample-org-job-outputs";
    private const string V530 = "ConsultGenerationOrchestrator";
    private const string V31 = "ConsultGenerationOrchestratorV31";
    private const string Safe = "Safe to release";
    private const string NotChecked = "Parked jobs: not checked. Ask the engine: GET Operator/Drain.";
    private const string Waiting = "Waiting for an update to finish";

    private readonly string _root = Directory.CreateTempSubdirectory("show-active-jobs-").FullName;
    private readonly string _canned;

    public ShowActiveJobsTests()
    {
        _canned = Directory.CreateDirectory(Path.Combine(_root, "canned")).FullName;
        var bin = Directory.CreateDirectory(Path.Combine(_root, "bin")).FullName;
        var fake = Path.Combine(bin, "az");
        File.Copy(Path.Combine(AppContext.BaseDirectory, "Scripts", "fake-az.sh"), fake);
        File.SetUnixFileMode(fake, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A31JobRunning_Holds()
    {
        Hub(Live("job-31-a", V31, "Running"));
        Index(Row("job-31-a", "Running"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
        Assert.Contains(HubFilter, run.Calls);
    }

    [Fact]
    public void A31JobPending_Holds()
    {
        Hub(Live("job-31-a", V31, "Pending"));
        Index(Row("job-31-a", "Queued"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void A31JobWaitingForAnUpdate_Holds()
    {
        Hub(Live("job-31-a", V31, "Running"));
        Index(Row("job-31-a", Waiting));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
        Assert.Contains("Status eq 'Waiting for an update to finish' or Status eq 'delivering'", run.Calls);
    }

    [Fact]
    public void A530JobRunning_Holds()
    {
        Hub(Live("job-530-a", V530, "Running"));
        Index(Row("job-530-a", "Running"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void NoJob_IsSafeToRelease()
    {
        Hub();
        Index();

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains("No job is running.", run.Lines);
        Assert.Equal(Safe, run.LastLine);
    }

    [Theory]
    [InlineData(V530)]
    [InlineData(V31)]
    public void AScheduledJobBeyondTheWindow_SleepsThrough_ForEitherOrchestrator(string orchestrator)
    {
        Hub(Live("job-a", orchestrator, "Running"));
        Index(Row("job-a", "Scheduled", DateTimeOffset.UtcNow.AddHours(6)));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.StartsWith("job-a", StringComparison.Ordinal) && line.Contains("sleeps through the release"));
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void AScheduledJobInsideTheWindow_Holds()
    {
        Hub(Live("job-31-a", V31, "Running"));
        Index(Row("job-31-a", "Scheduled", DateTimeOffset.UtcNow.AddHours(2)));

        var run = Run("--window", "600");

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void AScheduledJobWithNoWakeTime_Holds()
    {
        Hub(Live("job-31-a", V31, "Running"), Live("job-31-b", V31, "Running"));
        Index(Row("job-31-a", "Scheduled"), Row("job-31-b", "Scheduled", wake: "not a time"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 2 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void AStaleQueuedRow_DoesNotGiveTheStatus()
    {
        Hub(Live("job-530-a", V530, "Running"));
        Index(Row("job-530-a", "Queued"), Row("job-530-a", "Scheduled", DateTimeOffset.UtcNow.AddHours(6)), Row("job-530-a", "Queued"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void AnIndexRowWithNoOrchestration_IsListedAndNotCounted()
    {
        Hub();
        Index(Row("job-stale", "Queued"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains("1 index row(s) say active but have no orchestration (not counted):", run.Lines);
        Assert.Contains(run.Lines, line => line.Contains("job-stale"));
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void TheHubQueryFails_NoVerdict()
    {
        Fail(HubTable);
        Index();

        AssertNoVerdict(Run());
    }

    [Fact]
    public void TheIndexQueryFails_NoVerdict()
    {
        Hub();
        Fail(IndexTable);

        AssertNoVerdict(Run());
    }

    [Fact]
    public void OutputThatIsNotJson_NoVerdict()
    {
        File.WriteAllText(Path.Combine(_canned, HubTable + ".json"), "WARNING: not what was asked for\n");
        Index();

        AssertNoVerdict(Run());
    }

    [Theory]
    [InlineData("hub", "RuntimeStatus")]
    [InlineData("index", "JobId")]
    [InlineData("index", "Status")]
    public void ARowMissingAColumn_NoVerdict(string table, string column)
    {
        var live = Live("job-31-a", V31, "Running");
        var row = Row("job-31-a", "Running");
        (table == "hub" ? live : row).Remove(column);
        Hub(live);
        Index(row);

        AssertNoVerdict(Run());
    }

    [Fact]
    public void ASecondPage_IsRead()
    {
        Page(HubTable, Marker("p2", "r2"));
        Page(HubTable + "@p2", null, Live("job-31-a", V31, "Running"));
        Index(Row("job-31-a", "Running"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
        var hubCalls = run.CallLines.Where(call => call.Contains("--table-name consultologistjobsInstances")).ToList();
        Assert.Equal(2, hubCalls.Count);
        Assert.DoesNotContain("--marker", hubCalls[0]);
        Assert.Contains("--marker nextpartitionkey=p2 nextrowkey=r2", hubCalls[1]);
    }

    [Fact]
    public void ASecondPageThatFails_NoVerdict()
    {
        Hub();
        Page(IndexTable, Marker("p2", "r2"), Row("job-31-a", "Running"));
        Fail(IndexTable + "@p2");

        AssertNoVerdict(Run());
    }

    [Fact]
    public void ParkedJobs_AreSaid()
    {
        Hub();
        Index();
        Blobs("personal-job-outputs", "drain/parked/job-31-p.json");
        Blobs("org-job-outputs");

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.Contains("job-31-p"));
        Assert.Equal("No job is running, but 1 job(s) are parked by a drain: Resume before a release that uses the hold", run.LastLine);
        Assert.Contains(run.CallLines, call => call.StartsWith("storage blob list --account-name textexample --auth-mode login --container-name org-job-outputs --prefix drain/parked/", StringComparison.Ordinal));
    }

    [Fact]
    public void NoParkedJobs_IsSaid()
    {
        Hub();
        Index();
        Blobs("personal-job-outputs");
        Blobs("org-job-outputs");

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains("Parked jobs: none.", run.Lines);
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void WithoutTheTextAccount_ParkedIsNotChecked_AndPointsToTheRoute()
    {
        Hub();
        Index();

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(NotChecked, run.Lines);
        Assert.DoesNotContain("storage blob list", run.Calls);
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void TheParkedListingFails_IsNotChecked()
    {
        Hub();
        Index();
        Fail(PersonalBlobs);
        Blobs("org-job-outputs");

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(NotChecked, run.Lines);
        Assert.Contains("storage blob list", run.Calls);
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void AWaitingIndexRowWithNoOrchestration_IsParked()
    {
        Hub();
        Index(Row("job-31-w", Waiting));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.Contains("job-31-w"));
        Assert.DoesNotContain(run.Lines, line => line.Contains("have no orchestration (not counted)"));
        Assert.Equal("No job is running, but 1 job(s) are parked by a drain: Resume before a release that uses the hold", run.LastLine);
    }

    [Fact]
    public void ARunningJobOutranksAParkedOne()
    {
        Hub(Live("job-530-a", V530, "Running"));
        Index(Row("job-530-a", "Running"), Row("job-31-w", Waiting));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void AWakeTimeWithSevenFractionalDigits_SleepsThrough()
    {
        Hub(Live("job-530-a", V530, "Running"));
        Index(Row("job-530-a", "Scheduled", wake: DateTimeOffset.UtcNow.AddHours(6).ToString("yyyy-MM-ddTHH:mm:ss") + ".1234567Z"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal(Safe, run.LastLine);
    }

    [Theory]
    [InlineData("absent")]
    [InlineData("null")]
    public void APageWithoutAMarker_NoVerdict(string marker)
    {
        var page = marker == "absent" ? "{\"items\":[]}" : "{\"items\":[],\"nextMarker\":null}";
        File.WriteAllText(Path.Combine(_canned, HubTable + ".json"), page);
        Index();

        AssertNoVerdict(Run());
    }

    [Fact]
    public void AMalformedMarker_NoVerdict()
    {
        File.WriteAllText(Path.Combine(_canned, HubTable + ".json"), "{\"items\":[],\"nextMarker\":{\"nextpartitionkey\":\"p2\"}}");
        Index();

        AssertNoVerdict(Run());
    }

    [Fact]
    public void AMarkerReturnedTwice_NoVerdict()
    {
        Page(HubTable, Marker("p2", "r2"));
        Page(HubTable + "@p2", Marker("p2", "r2"));
        Index();

        AssertNoVerdict(Run());
    }

    [Fact]
    public void AHubRowWithoutAPartitionKey_NoVerdict()
    {
        var live = Live("job-31-a", V31, "Running");
        live.Remove("PartitionKey");
        Hub(live);
        Index();

        AssertNoVerdict(Run());
    }

    [Fact]
    public void IndexOutputThatIsNotJson_NoVerdict()
    {
        Hub();
        File.WriteAllText(Path.Combine(_canned, IndexTable + ".json"), "WARNING: not what was asked for\n");

        AssertNoVerdict(Run());
    }

    [Fact]
    public void AnIndexSecondPage_IsRead()
    {
        Hub(Live("job-530-a", V530, "Running"));
        Page(IndexTable, Marker("p2", "r2"));
        Page(IndexTable + "@p2", null, Row("job-530-a", "Scheduled", DateTimeOffset.UtcNow.AddHours(6)));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.StartsWith("job-530-a", StringComparison.Ordinal) && line.Contains("sleeps through the release"));
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void APartialParkedListing_CountsWhatItSaw_AndIsNotChecked()
    {
        Hub();
        Index();
        Blobs("personal-job-outputs", "drain/parked/job-31-p.json");
        Fail(OrgBlobs);

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(NotChecked, run.Lines);
        Assert.Contains(run.Lines, line => line.Contains("job-31-p"));
        Assert.Equal("No job is running, but 1 job(s) are parked by a drain: Resume before a release that uses the hold", run.LastLine);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void TheTextAccountWithNoContainers_IsAUsageError(string containers)
    {
        Hub();
        Index();

        var run = Run(true, containers);

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Stdout);
        Assert.Equal("", run.Calls);
    }

    [Theory]
    [InlineData("hub")]
    [InlineData("index")]
    public void AFullPageWithAnEmptyMarker_NoVerdict(string table)
    {
        if (table == "hub")
        {
            Hub(Enumerable.Range(0, 1000).Select(i => Live($"job-{i}", V31, "Running")).ToArray());
            Index();
        }
        else
        {
            Hub();
            Index(Enumerable.Range(0, 1000).Select(i => Row($"job-{i}", "Running")).ToArray());
        }

        var run = Run();

        AssertNoVerdict(run);
        Assert.Contains("a full page came with no continuation marker", run.Stderr);
    }

    [Fact]
    public void AFullPageWithAMarker_IsRead_AndItsLastPageEndsIt()
    {
        Page(HubTable, Marker("p2", "r2"), Enumerable.Range(0, 1000).Select(i => Live($"job-{i}", V31, "Running")).ToArray());
        Page(HubTable + "@p2", null, Live("job-last", V530, "Running"));
        Index();

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1001 job(s) running or due", run.LastLine);
    }

    [Theory]
    [InlineData(V530)]
    [InlineData(V31)]
    public void ASuspendedJob_Holds(string orchestrator)
    {
        // job-a's index row says Running; job-b has no index row
        Hub(Live("job-a", orchestrator, "Suspended"), Live("job-b", orchestrator, "Suspended"));
        Index(Row("job-a", "Running"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.StartsWith("job-a ", StringComparison.Ordinal) && line.EndsWith(" " + SuspendedNote, StringComparison.Ordinal));
        Assert.Contains(run.Lines, line => line.StartsWith("job-b ", StringComparison.Ordinal) && line.Contains("Suspended") && line.EndsWith(" " + SuspendedNote, StringComparison.Ordinal));
        Assert.Equal("Wait: 2 job(s) running or due", run.LastLine);
        Assert.Contains("RuntimeStatus eq 'Suspended'", run.Calls);
    }

    [Theory]
    [InlineData(V530)]
    [InlineData(V31)]
    public void ASuspendedJobScheduledBeyondTheWindow_SleepsThrough_AndSaysSuspended(string orchestrator)
    {
        Hub(Live("job-a", orchestrator, "Suspended"));
        Index(Row("job-a", "Scheduled", DateTimeOffset.UtcNow.AddHours(6)));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.StartsWith("job-a ", StringComparison.Ordinal) && line.EndsWith("after the window (sleeps through the release), suspended", StringComparison.Ordinal));
        Assert.DoesNotContain(run.Lines, line => line.Contains(SuspendedNote));
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void ALiveJobWithNoIndexRow_Holds()
    {
        Hub(Live("job-31-a", V31, "Running"));
        Index();

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(run.Lines, line => line.StartsWith("job-31-a", StringComparison.Ordinal) && line.Contains("Running") && line.EndsWith(" holds the release", StringComparison.Ordinal));
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Fact]
    public void A530JobPending_Holds()
    {
        Hub(Live("job-530-a", V530, "Pending"));
        Index(Row("job-530-a", "Queued"));

        var run = Run();

        Assert.Equal(0, run.ExitCode);
        Assert.Equal("Wait: 1 job(s) running or due", run.LastLine);
    }

    [Theory]
    [InlineData("--window")]
    [InlineData("--window abc")]
    [InlineData("--window -5")]
    [InlineData("--window 1.5")]
    [InlineData("--unknown")]
    public void TheWindowArgument_UsageErrors(string arguments)
    {
        Hub();
        Index();

        var run = Run(arguments.Split(' '));

        Assert.Equal(2, run.ExitCode);
        Assert.Equal("", run.Stdout);
        Assert.Equal("", run.Calls);
    }

    [Fact]
    public void ABlobOutsideTheParkedFolder_IsNotChecked()
    {
        Hub();
        Index();
        Blobs("personal-job-outputs", "drain/parked/job-31-p.json");
        Blobs("org-job-outputs", "other/x.json");

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(NotChecked, run.Lines);
        Assert.Contains(run.Lines, line => line.Contains("job-31-p"));
        Assert.Equal("No job is running, but 1 job(s) are parked by a drain: Resume before a release that uses the hold", run.LastLine);
    }

    [Theory]
    [InlineData("personal-job-outputs")]
    [InlineData("org-job-outputs")]
    public void AFailedBlobListing_IsNotChecked_ForEitherContainer(string failing)
    {
        Hub();
        Index();
        Blobs("personal-job-outputs");
        Blobs("org-job-outputs");
        Fail($"blob-textexample-{failing}");

        var run = Run(text: true);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains(NotChecked, run.Lines);
        Assert.Equal(Safe, run.LastLine);
    }

    [Fact]
    public void TheFakesRefusal_IsToldFromACannedFailure()
    {
        var refused = RunFake("storage", "entity", "query", "--account-name", "hostexample", "--table-name", "t");
        Assert.Equal(97, refused.ExitCode);
        Assert.Contains("without --auth-mode login", File.ReadAllText(Path.Combine(_canned, "refused.log")));

        File.Delete(Path.Combine(_canned, "refused.log"));
        Fail("entity-hostexample-t");
        var failed = RunFake("storage", "entity", "query", "--account-name", "hostexample", "--auth-mode", "login", "--table-name", "t");
        Assert.Equal(1, failed.ExitCode);
        Assert.False(File.Exists(Path.Combine(_canned, "refused.log")));
    }

    [Fact]
    public void TheScript_NamesBothOrchestrators()
    {
        var text = File.ReadAllText(ScriptPath());

        Assert.Contains(HubFilter, text);
    }

    private static void AssertNoVerdict(Result run)
    {
        Assert.Equal(1, run.ExitCode);
        Assert.Equal("", run.Stdout);
        Assert.Single(run.Stderr.Split('\n', StringSplitOptions.RemoveEmptyEntries));
        Assert.Equal("", run.Refused);
    }

    private static Dictionary<string, object?> Live(string jobId, string orchestrator, string runtimeStatus) =>
        new() { ["PartitionKey"] = jobId, ["Name"] = orchestrator, ["RuntimeStatus"] = runtimeStatus };

    private static Dictionary<string, object?> Row(string jobId, string status, DateTimeOffset? wakeAt = null, string? wake = null) =>
        new()
        {
            ["JobId"] = jobId,
            ["Status"] = status,
            ["Source"] = "http",
            ["ScheduledAtUtc"] = wake ?? wakeAt?.ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ"),
        };

    private static Dictionary<string, string> Marker(string partitionKey, string rowKey) =>
        new() { ["nextpartitionkey"] = partitionKey, ["nextrowkey"] = rowKey };

    private void Hub(params Dictionary<string, object?>[] rows) => Page(HubTable, null, rows);

    private void Index(params Dictionary<string, object?>[] rows) => Page(IndexTable, null, rows);

    /// <summary>A page as <c>az storage entity query</c> prints it: the rows, and the marker (<c>{}</c> on the last page).</summary>
    private void Page(string name, Dictionary<string, string>? next, params Dictionary<string, object?>[] rows) =>
        File.WriteAllText(
            Path.Combine(_canned, name + ".json"),
            JsonSerializer.Serialize(new { items = rows, nextMarker = next ?? new Dictionary<string, string>() }));

    private void Blobs(string container, params string[] names) =>
        File.WriteAllText(Path.Combine(_canned, $"blob-textexample-{container}.json"), JsonSerializer.Serialize(names));

    private void Fail(string name) => File.WriteAllText(Path.Combine(_canned, name + ".fail"), "");

    private Result Run(params string[] args) => Run(text: false, args);

    private Result Run(bool text, params string[] args) => Run(text, null, args);

    private Result Run(bool text, string? parkedContainers, params string[] args)
    {
        var start = new ProcessStartInfo("bash")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.ArgumentList.Add(ScriptPath());
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        foreach (var name in new[] { "TEXT_ACCOUNT", "HUB", "INDEX_TABLE", "PARKED_CONTAINERS" })
        {
            start.Environment.Remove(name);
        }

        start.Environment["PATH"] = Path.Combine(_root, "bin") + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH");
        start.Environment["FAKE_AZ_DIR"] = _canned;
        start.Environment["HOST_ACCOUNT"] = "hostexample";
        start.Environment["INDEX_ACCOUNT"] = "indexexample";
        if (text)
        {
            start.Environment["TEXT_ACCOUNT"] = "textexample";
        }

        if (parkedContainers != null)
        {
            start.Environment["PARKED_CONTAINERS"] = parkedContainers;
        }

        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(60)), "the script did not finish within a minute");
        var log = Path.Combine(_canned, "calls.log");
        var refusals = Path.Combine(_canned, "refused.log");
        var result = new Result(process.ExitCode, stdout.Result, stderr.Result, File.Exists(log) ? File.ReadAllText(log) : "",
            File.Exists(refusals) ? File.ReadAllText(refusals) : "");
        Assert.True(result.Refused == "", "the fake refused a call: " + result.Refused);

        return result;
    }

    private (int ExitCode, string Stderr) RunFake(params string[] args)
    {
        var start = new ProcessStartInfo(Path.Combine(_root, "bin", "az"))
        {
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        start.Environment["FAKE_AZ_DIR"] = _canned;
        using var process = Process.Start(start)!;
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, stderr);
    }

    private static string ScriptPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Consultologist.sln")))
        {
            dir = dir.Parent;
        }

        return Path.Combine(dir!.FullName, "scripts", "show-active-jobs.sh");
    }

    private sealed record Result(int ExitCode, string Stdout, string Stderr, string Calls, string Refused)
    {
        public string[] Lines => Stdout.Split('\n').Select(line => line.TrimEnd()).ToArray();

        public string LastLine => Lines.Last(line => line.Length > 0);

        public string[] CallLines => Calls.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
