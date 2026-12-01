using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1543 (ruling 7, D15), shared since #1570: a page's navigation document served with the
/// <c>content-security-policy</c> of <c>src/Consultologist.Web/staticwebapp.config.json</c>, read from the file at run
/// time. The local server does not send that header, so the navigation request is fulfilled with it added (a
/// <c>&lt;meta http-equiv&gt;</c> would not be the same: it ignores some directives). Every <c>securitypolicyviolation</c>
/// the document raises is collected in <c>window.__cspViolations</c>, which <see cref="ViolationsAsync"/> reads.
/// </summary>
internal static class ProductionPolicy
{
    /// <summary>The policy's value, as the production host sends it.</summary>
    public static string Read()
    {
        var config = Path.Combine(BrowserFixture.RepoRoot(), "src", "Consultologist.Web", "staticwebapp.config.json");
        return JsonDocument.Parse(File.ReadAllText(config)).RootElement
            .GetProperty("globalHeaders").GetProperty("content-security-policy").GetString()!;
    }

    /// <summary>
    /// Navigates <paramref name="page"/> to <paramref name="url"/> with the policy on the document response and the collector
    /// installed, and answers that response. <paramref name="policy"/> replaces the production one (the detector's own test
    /// serves a stricter one). Call after the page's other routes are installed: this route lets every other request through to them.
    /// </summary>
    public static async Task<IResponse> OpenAsync(IPage page, string url, string? policy = null)
    {
        policy ??= Read();
        await page.RouteAsync(request => true, async route =>
        {
            if (route.Request.ResourceType != "document" || !route.Request.IsNavigationRequest)
            {
                await route.FallbackAsync();
                return;
            }

            var response = await route.FetchAsync();
            var headers = response.Headers.ToDictionary(h => h.Key, h => h.Value, StringComparer.OrdinalIgnoreCase);
            headers["content-security-policy"] = policy;
            await route.FulfillAsync(new() { Response = response, Headers = headers });
        });
        await page.AddInitScriptAsync("""
            window.__cspViolations = [];
            document.addEventListener('securitypolicyviolation', e =>
                window.__cspViolations.push(e.violatedDirective + ' blocked=' + e.blockedURI + ' source=' + e.sourceFile));
            """);

        return (await page.GotoAsync(url, new() { WaitUntil = WaitUntilState.DOMContentLoaded }))!;
    }

    /// <summary>What the document has reported so far: each violation's directive, the blocked address and the source file.</summary>
    public static Task<string[]> ViolationsAsync(IPage page) => page.EvaluateAsync<string[]>("() => window.__cspViolations");
}
