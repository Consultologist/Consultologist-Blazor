using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1510 (area 13, Task 1): draws a Mermaid text through the app's own interop
/// (<c>window.consultologistMermaid.render</c>, the call every diagram on the app's pages makes) in a page of the
/// served app, so a test proves the shipped Mermaid and its settings draw that text.
/// </summary>
internal static class MermaidProbe
{
    /// <summary>
    /// The SVG Mermaid draws for <paramref name="diagram"/>. The page must have loaded the app (any route will do:
    /// <c>index.html</c> loads the interop). Throws <see cref="InvalidOperationException"/> holding Mermaid's own
    /// message when the text does not render.
    /// </summary>
    public static async Task<string> RenderAsync(IPage page, string diagram)
    {
        await page.WaitForFunctionAsync("() => !!window.consultologistMermaid", null, new() { Timeout = 30_000 });

        var result = await page.EvaluateAsync<JsonElement>(
            """
            async text => {
                try {
                    return { svg: await window.consultologistMermaid.render(text) };
                } catch (e) {
                    return { error: String(e && e.message ? e.message : e) };
                }
            }
            """,
            diagram);

        if (result.TryGetProperty("error", out var error))
        {
            throw new InvalidOperationException("Mermaid did not render the diagram: " + error.GetString());
        }
        return result.GetProperty("svg").GetString() ?? string.Empty;
    }

    /// <summary>
    /// #1570: <see cref="RenderAsync"/>, then the SVG put on the page (in <c>#mermaid-probe</c>, replacing the last one), so a
    /// test can measure it and read its text. Returns the SVG's locator. Throws as <see cref="RenderAsync"/> does.
    /// </summary>
    public static async Task<ILocator> DrawAsync(IPage page, string diagram)
    {
        var svg = await RenderAsync(page, diagram);
        await page.EvaluateAsync(
            """
            svg => {
                let host = document.getElementById("mermaid-probe");
                if (!host) {
                    host = document.createElement("div");
                    host.id = "mermaid-probe";
                    document.body.appendChild(host);
                }
                host.innerHTML = svg;
            }
            """,
            svg);
        return page.Locator("#mermaid-probe > svg");
    }

    /// <summary>
    /// Starts collecting the console's messages, and makes Mermaid log its warnings (it logs nothing below <c>fatal</c> by
    /// default, and the interop initializes it before each render): a layout it lacks shows as its fallback warning.
    /// The page must have loaded the app.
    /// </summary>
    public static async Task<ConcurrentQueue<string>> WatchConsoleAsync(IPage page)
    {
        var console = new ConcurrentQueue<string>();
        page.Console += (_, message) => console.Enqueue(message.Type + ": " + message.Text);

        await page.WaitForFunctionAsync("() => !!window.consultologistMermaid", null, new() { Timeout = 30_000 });
        await page.EvaluateAsync(
            """
            async () => {
                await window.consultologistMermaid.ensure();
                const initialize = window.mermaid.initialize;
                window.mermaid.initialize = config => initialize.call(window.mermaid, { ...config, logLevel: "warn" });
            }
            """);
        return console;
    }

    /// <summary>The console messages that say a layout algorithm was missing and another used.</summary>
    public static string[] LayoutFallbacks(ConcurrentQueue<string> console) =>
        console.Where(m => m.Contains("Layout algorithm") || m.Contains("is not registered")).ToArray();
}
