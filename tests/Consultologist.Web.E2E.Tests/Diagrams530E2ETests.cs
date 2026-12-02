using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1570 (area 18, ruling 3; D6): the 5-30 diagrams in the browser, under the production content-security-policy, with
/// Mermaid 12 and ELK. A package diagram is made by <c>WorkflowDagDiagram.Generate</c> in the test (see
/// <see cref="Fixtures530"/>) and drawn by the app's own <c>consultologistMermaid.render</c>; a run diagram is made by the
/// app itself (<c>RunDagDiagram.Build</c>) from a job the Api mock serves, on History. Each must draw without an error or
/// a layout fallback, have a real size, show its labels and states, and raise no policy violation. No pixels are compared.
/// </summary>
[Collection(BrowserCollection.Name)]
public class Diagrams530E2ETests
{
    private readonly BrowserFixture _fixture;

    public Diagrams530E2ETests(BrowserFixture fixture) => _fixture = fixture;

    private static async Task AssertRealSizeAsync(ILocator svg)
    {
        var box = await svg.BoundingBoxAsync();
        Assert.NotNull(box);
        Assert.True(box!.Width > 50 && box.Height > 50, $"The diagram is {box.Width} x {box.Height}.");
    }

    private static async Task AssertNoViolationsAsync(IPage page)
    {
        // A late violation (after the drawing) is not missed: read the list again once the network is idle
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        var violations = await ProductionPolicy.ViolationsAsync(page);
        Assert.True(violations.Length == 0, "Content-Security-Policy violations: " + string.Join("; ", violations));
    }

    // ----- package diagrams ------------------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(Fixtures530.PackageNames), MemberType = typeof(Fixtures530))]
    public async Task APackageDiagram_DrawsUnderTheProductionPolicy(string name)
    {
        var package = Fixtures530.Package(name);
        var page = await _fixture.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        try
        {
            await ApiMock.InstallAsync(page);
            await ProductionPolicy.OpenAsync(page, _fixture.BaseUrl);
            var console = await MermaidProbe.WatchConsoleAsync(page);

            var svg = await MermaidProbe.DrawAsync(page, Fixtures530.Diagram(package));

            await AssertRealSizeAsync(svg);
            foreach (var label in package.Labels)
            {
                await Assertions.Expect(svg).ToContainTextAsync(label);
            }

            Assert.Empty(MermaidProbe.LayoutFallbacks(console));
            await AssertNoViolationsAsync(page);
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    /// <summary>The walk is built as the Api builds it: a 30 package's diagram is the <c>dag.mmd</c> stored beside it.</summary>
    [Theory]
    [InlineData("example-nested-note")]
    [InlineData("example-macros")]
    public void ThePackageDiagramOfA30Package_IsItsStoredDiagram(string name)
    {
        var package = Fixtures530.Package(name);

        Assert.Equal(package.Stored, Fixtures530.Diagram(package));
    }

    // ----- run diagrams ----------------------------------------------------------------------------------------------

    /// <summary>History under the policy, the run's row selected and its run diagram open.</summary>
    private async Task<(IPage Page, ConcurrentQueue<string> Console)> OpenRunDiagramAsync(Fixtures530.RunShape run)
    {
        var page = await _fixture.Browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        try
        {
            await ApiMock.InstallAsync(page, run.Detail);
            await ProductionPolicy.OpenAsync(page, $"{_fixture.BaseUrl}/history");
            var console = await MermaidProbe.WatchConsoleAsync(page);

            await page.ClickAsync("tbody tr", new() { Timeout = 30_000 });
            await page.ClickAsync(".run-dag-button", new() { Timeout = 30_000 });
            await page.WaitForSelectorAsync(".run-dag-panel .dag-view__canvas svg", new() { Timeout = 30_000 });
            return (page, console);
        }
        catch
        {
            // the test closes the page it is given; one that never reached it is closed here
            await page.CloseAsync();
            throw;
        }
    }

    [Theory]
    [MemberData(nameof(Fixtures530.RunNames), MemberType = typeof(Fixtures530))]
    public async Task ARunDiagram_ShowsItsBoxesAndStates_UnderTheProductionPolicy(string name)
    {
        var run = Fixtures530.Run(name);
        var (page, console) = await OpenRunDiagramAsync(run);

        try
        {
            var svg = page.Locator(".run-dag-panel .dag-view__canvas svg");
            Assert.Empty(await page.Locator(".dag-view .muted-text").AllAsync());
            await AssertRealSizeAsync(svg);

            // each box carries its state's class: the class Mermaid gives the node's <g>, set by RunDagDiagram's `class` lines
            foreach (var (state, box) in run.States)
            {
                var node = page.Locator(".run-dag-panel g.node").Filter(new() { HasText = box }).First;
                await Assertions.Expect(node).ToHaveClassAsync(new Regex($@"(^|\s){state}(\s|$)"));
            }

            foreach (var text in run.Texts)
            {
                await Assertions.Expect(svg).ToContainTextAsync(text);
            }

            // a skipped or pruned box has dashed edges; a run without one draws none
            var dotted = page.Locator(".run-dag-panel path.edge-pattern-dotted");
            if (run.Dashed)
            {
                await Assertions.Expect(dotted.First).ToBeAttachedAsync();
            }
            else
            {
                Assert.Equal(0, await dotted.CountAsync());
            }

            Assert.Empty(MermaidProbe.LayoutFallbacks(console));
            await AssertNoViolationsAsync(page);
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    /// <summary>The dialog's controls: the close button and Escape close it, and focus returns to the button that opened it.</summary>
    [Fact]
    public async Task TheRunDiagramsControls_CloseItAndReturnFocus()
    {
        var (page, console) = await OpenRunDiagramAsync(Fixtures530.Run("chain-completed"));
        try
        {
            var panel = page.Locator(".run-dag-panel");

            await page.ClickAsync(".run-dag-close");
            await Assertions.Expect(panel).ToHaveCountAsync(0);
            await AssertFocusOnOpenerAsync(page);

            await page.ClickAsync(".run-dag-button");
            await page.WaitForSelectorAsync(".run-dag-panel .dag-view__canvas svg", new() { Timeout = 30_000 });
            await page.Keyboard.PressAsync("Escape");
            await Assertions.Expect(panel).ToHaveCountAsync(0);
            await AssertFocusOnOpenerAsync(page);

            Assert.Empty(MermaidProbe.LayoutFallbacks(console));
            await AssertNoViolationsAsync(page);
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    /// <summary>A click on the backdrop, outside the panel, closes the dialog and returns focus; a click on the panel's title does not.</summary>
    [Fact]
    public async Task AClickOutsideTheRunDiagram_ClosesIt()
    {
        var (page, _) = await OpenRunDiagramAsync(Fixtures530.Run("chain-completed"));
        try
        {
            var panel = page.Locator(".run-dag-panel");

            // inside the panel: stays open
            await page.Locator(".run-dag-panel__title").ClickAsync();
            await Assertions.Expect(panel).ToHaveCountAsync(1);

            var overlayBox = await page.Locator(".run-dag-overlay").BoundingBoxAsync();
            var panelBox = await panel.BoundingBoxAsync();
            Assert.NotNull(overlayBox);
            Assert.NotNull(panelBox);
            var x = overlayBox!.X + 2;
            var y = overlayBox.Y + 2;
            Assert.True(
                x < panelBox!.X || x > panelBox.X + panelBox.Width || y < panelBox.Y || y > panelBox.Y + panelBox.Height,
                "The point clicked is inside the panel.");

            await page.Mouse.ClickAsync(x, y);

            await Assertions.Expect(panel).ToHaveCountAsync(0);
            await AssertFocusOnOpenerAsync(page);
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    /// <summary>Tab and Shift+Tab never leave the panel, and the close button is reached.</summary>
    [Fact]
    public async Task KeyboardFocus_StaysInsideTheRunDiagram()
    {
        var (page, _) = await OpenRunDiagramAsync(Fixtures530.Run("chain-completed"));
        try
        {
            const string inside = "() => { const p = document.querySelector('.run-dag-panel'); return !!p && (p === document.activeElement || p.contains(document.activeElement)); }";
            const string onClose = "() => (document.activeElement?.className ?? '').includes('run-dag-close')";
            var reachedClose = false;

            foreach (var key in new[] { "Tab", "Shift+Tab" })
            {
                for (var i = 1; i <= 12; i++)
                {
                    await page.Keyboard.PressAsync(key);
                    Assert.True(await page.EvaluateAsync<bool>(inside), $"Focus left the run diagram after {key} press {i}.");
                    reachedClose |= await page.EvaluateAsync<bool>(onClose);
                }
            }

            Assert.True(reachedClose, "The close button was never reached by the keyboard.");
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    private static async Task AssertFocusOnOpenerAsync(IPage page)
    {
        // focus returns after the close renders: wait for it, then say what holds it
        await page.WaitForFunctionAsync(
            "() => (document.activeElement?.className ?? '').includes('run-dag-button') && (document.activeElement?.getAttribute('aria-label') ?? '').startsWith('Show run diagram')",
            null, new() { Timeout = 10_000 });
        Assert.Contains("run-dag-button", await page.EvaluateAsync<string>("() => document.activeElement?.className ?? ''"));
        Assert.StartsWith("Show run diagram", await page.EvaluateAsync<string>("() => document.activeElement?.getAttribute('aria-label') ?? ''"));
    }
}
