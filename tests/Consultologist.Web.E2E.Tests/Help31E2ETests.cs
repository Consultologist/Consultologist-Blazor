using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1570 (ruling 1): the Help page's model-error section shows only when the engine admits 31, and a link to it scrolls
/// there once it has appeared, on a first load and from a 31 job's page, in the served app. A viewport short enough that
/// the sections sit below the fold makes the scroll visible.
/// </summary>
[Collection(BrowserCollection.Name)]
public class Help31E2ETests
{
    private readonly BrowserFixture _fixture;

    public Help31E2ETests(BrowserFixture fixture) => _fixture = fixture;

    private async Task<IPage> NewPageAsync(Api31 api)
    {
        var page = await _fixture.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 600 } });
        try
        {
            await ApiMock.Install31Async(page, api);
            return page;
        }
        catch
        {
            await page.CloseAsync();
            throw;
        }
    }

    /// <summary>The 31 job's page: a failed job whose node row carries a model failure of kind <c>timeout</c>.</summary>
    private static Api31 ApiWithATimedOutJob() => new()
    {
        Engine = Api31.EngineAdmitting31,
        Job = Fixtures31.Job
            .Replace("\"status\": \"Completed\"", "\"status\": \"Failed\"")
            .Replace("\"success\": true", "\"success\": false, \"runtimeFailureError\": \"The model service timed out 5 times in a row. Run the workflow again later.\""),
        Rows = """
            { "rows": [ { "key": "node.plan", "section": "node", "row": {
              "nodeId": "node.plan", "itemId": null, "kind": "agent", "status": "Failed", "stateReason": null, "outputHash": null,
              "label": "Plan for Margaret Okafor", "producer": "generated", "inputHash": "sha256:a0", "hashVersion": 7,
              "tokens": null, "notSent": [], "itemName": null, "positionName": false,
              "runDependent": false, "modelDerived": true, "profileCarrying": false, "runNeutralHash": null, "runSpots": [],
              "renders": [], "macros": [], "units": [], "invalid": null, "retries": [], "failure": { "kind": "timeout" },
              "profileReads": [], "function": null, "depth": 0 } } ] }
            """,
    };

    [Fact]
    public async Task AFirstLoadAtAModelErrorsLink_ScrollsToItsSection()
    {
        // the engine answers late, so the section appears after the load: only the page's own scroll can reach it
        var gate = new TaskCompletionSource();
        var page = await NewPageAsync(new Api31 { Engine = Api31.EngineAdmitting31, EngineGate = gate.Task });

        try
        {
            await page.GotoAsync($"{_fixture.BaseUrl}/help#model-error-cut-off", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await Assertions.Expect(page.Locator("h1")).ToBeVisibleAsync(new() { Timeout = 30_000 });
            await Assertions.Expect(page.Locator("#model-errors")).ToHaveCountAsync(0);
            gate.SetResult();

            await Assertions.Expect(page.Locator("#model-error-cut-off")).ToBeInViewportAsync(new() { Timeout = 30_000 });
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    [Fact]
    public async Task TheLinkFromA31Job_ScrollsToItsSection()
    {
        var api = ApiWithATimedOutJob();
        var page = await NewPageAsync(api);
        try
        {
            await page.GotoAsync($"{_fixture.BaseUrl}/history/{Fixtures31.JobId}", new() { WaitUntil = WaitUntilState.DOMContentLoaded });

            var link = page.Locator("a.model-failure-help");
            await link.WaitForAsync(new() { Timeout = 30_000 });
            // Help's own read of the engine is held until its page has loaded, so the section appears after the move
            var gate = new TaskCompletionSource();
            api.EngineGate = gate.Task;
            await link.ClickAsync();

            await page.WaitForURLAsync("**/help#model-error-timeout");
            Assert.EndsWith("/help#model-error-timeout", page.Url);
            await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("How Consultologist works");
            await Assertions.Expect(page.Locator("#model-errors")).ToHaveCountAsync(0);
            gate.SetResult();
            await Assertions.Expect(page.Locator("#model-error-timeout")).ToBeInViewportAsync(new() { Timeout = 30_000 });
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    [Fact]
    public async Task WithoutTheEngine_TheSectionIsAbsent()
    {
        var page = await NewPageAsync(new Api31());

        try
        {
            // the section's absence is only meaningful once the engine read has failed (this Playwright has no
            // RunAndWaitForRequestFailedAsync: the same wait is a request-failed handler set before the navigation)
            var engineFailed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            page.RequestFailed += (_, request) =>
            {
                if (request.Url.Contains("/Public/Engine"))
                {
                    engineFailed.TrySetResult();
                }
            };
            await page.GotoAsync($"{_fixture.BaseUrl}/help", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await engineFailed.Task.WaitAsync(TimeSpan.FromSeconds(30));
            await page.WaitForSelectorAsync("#glossary", new() { Timeout = 30_000 });

            await Assertions.Expect(page.Locator("h1")).ToBeVisibleAsync();
            await Assertions.Expect(page.Locator("#model-errors")).ToHaveCountAsync(0);
            // #1575 (the final review): the failed request is seen before the app has handled it, and a section drawn
            // on a failed read would appear just after; so the page is given time to render it, then checked again
            await page.WaitForTimeoutAsync(2_000);
            Assert.Equal(0, await page.Locator("#model-errors").CountAsync());
        }
        finally
        {
            await page.CloseAsync();
        }
    }
}
