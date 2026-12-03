using System.Diagnostics;

namespace Consultologist.Api.Tests.Scripts;

/// <summary>
/// #1571: <c>scripts/m39-build/run-areas.sh</c>, the M39 build driver, never merges area 19. Each test runs the real
/// driver with <c>bash</c>, with a fake <c>gh</c>, <c>git</c> and <c>claude</c> first on <c>PATH</c>. The fakes are
/// written here, answer from made-up issues and pull requests, and log every call; nothing reaches GitHub. Where
/// <c>bash</c> is missing, they fail.
/// </summary>
public sealed class RunAreasTests : IDisposable
{
    private const string Repo = "repos/Consultologist/Consultologist-Blazor";

    private readonly string _root = Directory.CreateTempSubdirectory("run-areas-").FullName;
    private readonly string _fake;

    public RunAreasTests()
    {
        _fake = Directory.CreateDirectory(Path.Combine(_root, "fake")).FullName;
        var bin = Directory.CreateDirectory(Path.Combine(_root, "bin")).FullName;
        Executable(Path.Combine(bin, "gh"), FakeGh);
        Executable(Path.Combine(bin, "git"), FakeGit);
        Executable(Path.Combine(bin, "claude"), FakeClaude);

        var runbook = Path.Combine(_root, "checkout", "docs", "customizable-workflow", "package-format-v31", "BUILD-RUNBOOK.md");
        Directory.CreateDirectory(Path.GetDirectoryName(runbook)!);
        File.WriteAllText(runbook, "# A made-up runbook\n");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Area19_WithEveryCheckGreen_IsNotMerged_AndWaitsForTheUser()
    {
        Area("19", issue: 9101, pr: 9201, sha: "a19a19a19");

        var run = Run("19");

        Assert.Equal(3, run.ExitCode);
        Assert.DoesNotContain("/merge", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9201/labels -f labels[]=do-not-merge", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9201/comments -f body=Ready for review, not merged", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9101/labels -f labels[]=m39-ready-unmerged", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9101/comments -f body=Ready for review, not merged", run.Gh);
        Assert.DoesNotContain("labels[]=m39-built", run.Gh);
        Assert.Equal("", run.Claude);
        Assert.Contains("Area 19 is ready for your review", run.Stdout);
    }

    [Fact]
    public void Area20_IsStillMerged_AndArea19AfterItIsNot()
    {
        Area("20", issue: 9100, pr: 9200, sha: "a20a20a20");
        Area("19", issue: 9101, pr: 9201, sha: "a19a19a19");

        var run = Run("20");

        Assert.Equal(3, run.ExitCode);
        Assert.Contains($"api -X PUT {Repo}/pulls/9200/merge -f merge_method=merge -f sha=a20a20a20", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9100/labels -f labels[]=m39-built", run.Gh);
        Assert.DoesNotContain("pulls/9201/merge", run.Gh);
        Assert.Contains($"api -X POST {Repo}/issues/9101/labels -f labels[]=m39-ready-unmerged", run.Gh);
    }

    [Fact]
    public void Area19_ReadyAndUnmerged_IsSkipped_WithoutASession()
    {
        Area("19", issue: 9101, pr: 9201, sha: "a19a19a19", labels: "m39-area,m39-ready-unmerged");

        var run = Run("19");

        Assert.Equal(0, run.ExitCode);
        Assert.DoesNotContain("/merge", run.Gh);
        Assert.DoesNotContain("pulls?state=open", run.Gh);
        Assert.Equal("", run.Claude);
        Assert.Contains("Area 19 is ready and not merged", run.Stdout);
    }

    [Fact]
    public void Area19_WithoutAPullRequest_GetsASession_AndIsNotMerged()
    {
        Area("19", issue: 9101, pr: null, sha: null);

        var run = Run("19", maxSessions: 1);

        Assert.Equal(4, run.ExitCode);
        Assert.DoesNotContain("/merge", run.Gh);
        Assert.Contains("area 19 of the Milestone 39 build", run.Claude);
    }

    /// <summary>The merge refuses area 19 by itself: with the gate's own stop cut out of a copy of the driver, nothing merges.</summary>
    [Fact]
    public void TheSecondGuard_RefusesArea19_WhenTheGateIsBypassed()
    {
        const string gateStop = "  if no_merge \"$nn\"; then\n    add_label \"$pr\" do-not-merge";
        var driver = File.ReadAllText(DriverPath());
        Assert.Contains(gateStop, driver);
        var bypassed = Path.Combine(_root, "run-areas-bypassed.sh");
        File.WriteAllText(bypassed, driver.Replace(gateStop, "  if false; then\n    add_label \"$pr\" do-not-merge"));
        Area("19", issue: 9101, pr: 9201, sha: "a19a19a19");

        var run = Run("19", driver: bypassed);

        Assert.Equal(3, run.ExitCode);
        Assert.DoesNotContain("/merge", run.Gh);
        Assert.DoesNotContain("do-not-merge", run.Gh.Replace("name=do-not-merge", ""));
        Assert.Contains("refused to merge PR #9201: the driver never merges area 19", run.Stdout);
    }

    /// <summary>The area's issue, and its open pull request when <paramref name="pr"/> is set, as the driver's lookups answer them.</summary>
    private void Area(string nn, int issue, int? pr, string? sha, string labels = "m39-area")
    {
        File.WriteAllText(Path.Combine(_fake, "issue-" + nn), $"{issue} {labels}\n");
        if (pr is not null)
        {
            File.WriteAllText(Path.Combine(_fake, "pr-" + nn), $"{pr} false {sha}\n");
        }
    }

    private Result Run(string firstArea, int maxSessions = 8, string? driver = null)
    {
        var start = new ProcessStartInfo("bash")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.ArgumentList.Add(driver ?? DriverPath());
        start.ArgumentList.Add(firstArea);
        foreach (var name in new[] { "NTFY_TOPIC", "M39_DRIVER_COPY" })
        {
            start.Environment.Remove(name);
        }

        start.Environment["PATH"] = Path.Combine(_root, "bin") + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH");
        start.Environment["FAKE_DIR"] = _fake;
        start.Environment["TMPDIR"] = _root;
        start.Environment["M39_ROOT"] = Path.Combine(_root, "checkout");
        start.Environment["M39_LOGS"] = Path.Combine(_root, "logs");
        start.Environment["M39_STOP_FILE"] = Path.Combine(_root, "stop");
        start.Environment["M39_MAX_SESSIONS"] = maxSessions.ToString(System.Globalization.CultureInfo.InvariantCulture);
        start.Environment["M39_WAIT_MINUTES"] = "0";
        start.Environment["M39_CHECK_MINUTES"] = "1";

        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(60)), "the driver did not finish within a minute");

        var result = new Result(process.ExitCode, stdout.Result + stderr.Result, Read("gh.log"), Read("claude.log"));
        Assert.True(Read("refused.log") == "", "the fake gh refused a call: " + Read("refused.log"));
        return result;
    }

    private string Read(string name)
    {
        var path = Path.Combine(_fake, name);
        return File.Exists(path) ? File.ReadAllText(path) : "";
    }

    private static void Executable(string path, string text)
    {
        File.WriteAllText(path, text.ReplaceLineEndings("\n"));
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
    }

    private static string DriverPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "scripts", "m39-build", "run-areas.sh")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return Path.Combine(dir!.FullName, "scripts", "m39-build", "run-areas.sh");
    }

    private sealed record Result(int ExitCode, string Stdout, string Gh, string Claude);

    // Answers each REST call the driver makes from the files Area() wrote; any other call is refused and logged.
    private const string FakeGh = """
        #!/usr/bin/env bash
        args="$*"
        printf '%s\n' "$args" >> "$FAKE_DIR/gh.log"
        case "$args" in
          *"-X PUT "*"/merge"*|*"-X POST "*) exit 0 ;;
          "api repos/Consultologist/Consultologist-Blazor --jq .full_name") echo Consultologist/Consultologist-Blazor ;;
          *"/rules/branches/"*) echo pull_request,required_status_checks,non_fast_forward ;;
          *"/issues?labels=m39-area"*)
            nn=$(grep -o 'M39 build, area [0-9][0-9]:' <<<"$args" | grep -o '[0-9][0-9]:$' | tr -d :)
            cat "$FAKE_DIR/issue-$nn" 2>/dev/null || true ;;
          *"/pulls?state=open"*)
            nn=$(grep -o 'm39-area-[0-9][0-9]' <<<"$args" | grep -o '[0-9][0-9]$')
            cat "$FAKE_DIR/pr-$nn" 2>/dev/null || true ;;
          *"/files?per_page=100"*) echo src/Consultologist.Api/Example.cs ;;
          *"/check-runs?per_page=100"*) printf 'test\tcompleted\tsuccess\n' ;;
          "api repos/Consultologist/Consultologist-Blazor/issues/"[0-9]*" --jq "*) echo "" ;;
          *) printf '%s\n' "$args" >> "$FAKE_DIR/refused.log"; exit 1 ;;
        esac
        """;

    // A checkout on a feature branch, level with origin/main: every query answers "nothing differs".
    private const string FakeGit = """
        #!/usr/bin/env bash
        case "$*" in
          *"branch --show-current"*) echo work ;;
        esac
        exit 0
        """;

    private const string FakeClaude = """
        #!/usr/bin/env bash
        printf '%s\n' "$*" >> "$FAKE_DIR/claude.log"
        exit 0
        """;
}
