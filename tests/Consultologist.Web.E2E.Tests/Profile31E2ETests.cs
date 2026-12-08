using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace Consultologist.Web.E2E.Tests;

/// <summary>
/// #1509 (Task 25; part 09 §§ 7.2, 8.1; D12, D14): the Profile page's time zone card and the Editor's read-only view of
/// a 31 package, in the served app. The zone list is the WASM runtime's own, which no bUnit test can see.
/// </summary>
[Collection(BrowserCollection.Name)]
public class Profile31E2ETests
{
    private const string BrowserZone = "America/Toronto";

    private readonly BrowserFixture _fixture;

    public Profile31E2ETests(BrowserFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Profile31_TheZoneList_IsNotEmpty_AndTheBrowserZoneButtonFillsIt()
    {
        await using var context = await _fixture.Browser.NewContextAsync(new() { TimezoneId = BrowserZone });
        var page = await context.NewPageAsync();
        var api = new Api31 { Engine = Api31.EngineAdmitting31 };
        await ApiMock.Install31Async(page, api);
        await page.GotoAsync($"{_fixture.BaseUrl}/profile", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.WaitForSelectorAsync(".time-zone-card", new() { Timeout = 30_000 });

        var select = page.Locator(".time-zone-select");
        Assert.Equal("", await select.InputValueAsync());
        // The placeholder and the zones: hundreds in a real runtime, and the browser's own among them.
        var zones = await select.Locator("option").CountAsync();
        Assert.True(zones > 100, $"the zone list holds {zones - 1} zones");
        await Assertions.Expect(select.Locator($"option[value='{BrowserZone}']")).ToHaveCountAsync(1);
        await Assertions.Expect(select.Locator("option[value='Europe/London']")).ToHaveCountAsync(1);

        await page.Locator("fluent-button.time-zone-browser").ClickAsync();
        await Assertions.Expect(select).ToHaveValueAsync(BrowserZone);
        await Assertions.Expect(page.Locator(".time-zone-message")).ToHaveCountAsync(0);
        // Filled, not saved: Save writes it.
        Assert.Equal(0, api.HitsWhere(name => name.StartsWith("PUT ", System.StringComparison.Ordinal)));
    }

    /// <summary>
    /// #1575 (ruling 1; the final review): while the cards' reads are pending, the browser won't let a value be typed or
    /// picked, so the load can't replace what was typed; once they answer, the saved values show.
    /// </summary>
    [Fact]
    public async Task WhileTheCardsLoad_NothingCanBeTypedOrPicked()
    {
        var page = await _fixture.Browser.NewPageAsync();
        var opened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // Only the cards' own reads are held: the page reads other settings before it draws the cards.
        var api = new Api31
        {
            Engine = Api31.EngineAdmitting31,
            SettingsGate = opened.Task,
            GatedSettings = new HashSet<string>(StringComparer.Ordinal)
            {
                "profile.credentials", "profile.organisation", "profile.closing", "account.timeZone",
            },
        };
        api.Settings["profile.credentials"] = "MD";
        api.Settings["account.timeZone"] = "Europe/London";
        await ApiMock.Install31Async(page, api);
        await page.GotoAsync($"{_fixture.BaseUrl}/profile", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.WaitForSelectorAsync(".letter-details-card", new() { Timeout = 30_000 });

        var credentials = page.Locator(".letter-credentials-input");
        var zone = page.Locator(".time-zone-select");
        await Assertions.Expect(credentials).ToBeDisabledAsync();
        await Assertions.Expect(zone).ToBeDisabledAsync();
        await Assert.ThrowsAnyAsync<TimeoutException>(() => credentials.FillAsync("typed", new() { Timeout = 1_000 }));
        await Assert.ThrowsAnyAsync<TimeoutException>(() => zone.SelectOptionAsync("America/Toronto", new() { Timeout = 1_000 }));

        opened.SetResult();

        await Assertions.Expect(credentials).ToBeEnabledAsync(new() { Timeout = 30_000 });
        await Assertions.Expect(credentials).ToHaveValueAsync("MD");
        await Assertions.Expect(zone).ToHaveValueAsync("Europe/London");
    }

    /// <summary>#1575 (ruling 1, D3): the "applies only to specVersion 31" notes are italic on both cards and on Help.</summary>
    [Fact]
    public async Task TheAppliesOnlyTo31Notes_AreStyled()
    {
        var page = await _fixture.Browser.NewPageAsync();
        await ApiMock.Install31Async(page, new Api31 { Engine = Api31.EngineAdmitting31 });
        await page.GotoAsync($"{_fixture.BaseUrl}/profile", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.WaitForSelectorAsync(".letter-details-card", new() { Timeout = 30_000 });

        foreach (var selector in new[] { ".time-zone-card .applies-31-note", ".letter-details-card .applies-31-note" })
        {
            await Assertions.Expect(page.Locator(selector)).ToHaveCSSAsync("font-style", "italic");
        }

        await page.GotoAsync($"{_fixture.BaseUrl}/help", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.WaitForSelectorAsync("#model-errors .applies-31-note", new() { Timeout = 30_000 });
        await Assertions.Expect(page.Locator("#model-errors .applies-31-note")).ToHaveCSSAsync("font-style", "italic");
    }

    [Fact]
    public async Task Editor31_OpensReadOnly_WithTheBar()
    {
        var page = await _fixture.Browser.NewPageAsync();
        await ApiMock.Install31Async(page, new Api31());
        await page.GotoAsync($"{_fixture.BaseUrl}/editor", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.WaitForSelectorAsync(".v31-package", new() { Timeout = 30_000 });

        await Assertions.Expect(page.Locator(".v31-package__bar")).ToHaveTextAsync(
            "This package uses the new format. You can view and download it; editing returns in a later release.");

        var files = page.Locator(".v31-package__file");
        await Assertions.Expect(files.First).ToHaveTextAsync("manifest.json");
        await Assertions.Expect(files.Filter(new() { HasTextString = "nodes/plan.md" })).ToHaveCountAsync(1);

        // Opening a source file shows it as stored, and nothing on the page edits it.
        await files.Filter(new() { HasTextString = "nodes/plan.md" }).ClickAsync();
        await Assertions.Expect(page.Locator(".v31-package__view pre")).ToHaveTextAsync("Plan the sections of the letter for Margaret Okafor.");
        await Assertions.Expect(page.Locator("textarea, fluent-text-area, [contenteditable='true']")).ToHaveCountAsync(0);
        await Assertions.Expect(page.Locator(".editor-layout")).ToHaveCountAsync(0);
        await Assertions.Expect(page.Locator("fluent-button, button", new() { HasTextString = "Publish" })).ToHaveCountAsync(0);
    }
}
