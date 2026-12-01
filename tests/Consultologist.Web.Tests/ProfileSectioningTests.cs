using Bunit;
using Consultologist.Web.Pages;
using Consultologist.Web.Services.Accounts;
using Consultologist.Web.Services.Workflow;
using NSubstitute;
using Xunit;

namespace Consultologist.Web.Tests;

/// <summary>
/// #682: the profile cards are grouped under four titled sections with the
/// identity/activation cluster first — a scannable page, not one flat scroll.
/// </summary>
public class ProfileSectioningTests : ClientRenderTestContext
{
    private static AccountIdentity Entra() =>
        new("entra-external-id", "https://login.microsoftonline.com/x", "sub-1", DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);

    private void WithAccount() =>
        AccountService.GetCurrentAccountAsync().Returns(new AccountMeResponse(
            "user-1", "A Clinician", "clinician@example.com", "Active", Entra(), new[] { Entra() },
            AccountKind: "organisation"));

    private void With31() =>
        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null, PreviewSpecVersions: [31]));

    [Fact]
    public void ProfileIsGroupedIntoFourTitledSections_ActivationFirst()
    {
        WithAccount();
        With31();

        var page = Render<Profile>();

        var titles = page.FindAll(".profile-group__title").Select(t => t.TextContent.Trim()).ToList();
        Assert.Equal(new[] { "Identity & activation", "Delivery", "Workflow preferences", "Account" }, titles);

        // A representative card from each group is still rendered (classes preserved).
        Assert.NotEmpty(page.FindAll(".marketplace-card"));      // Identity & activation
        Assert.NotEmpty(page.FindAll(".delivery-address-card")); // Delivery
        Assert.NotEmpty(page.FindAll(".signature-card"));        // Workflow preferences
        Assert.NotEmpty(page.FindAll(".usage-card"));            // Account
        Assert.NotEmpty(page.FindAll(".time-zone-card"));        // Account, with 31
    }

    [Fact]
    public void Without31_TheSectionsHoldNeitherCard_AndTheRestKeepsItsOrder()
    {
        WithAccount();

        var page = Render<Profile>();

        Assert.Empty(page.FindAll(".letter-details-card"));
        Assert.Empty(page.FindAll(".time-zone-card"));
        Assert.Equal(new[] { "Identity & activation", "Delivery", "Workflow preferences", "Account" },
            page.FindAll(".profile-group__title").Select(t => t.TextContent.Trim()).ToList());
        Assert.NotEmpty(page.FindAll(".signature-card"));
        Assert.NotEmpty(page.FindAll(".usage-card"));
    }

    [Fact]
    public void TheLetterDetailsCard_SitsUnderWorkflowPreferences_AfterTheSignatureCard()
    {
        WithAccount();
        With31();

        var page = Render<Profile>();

        var next = page.Find(".signature-card").NextElementSibling;
        Assert.NotNull(next);
        Assert.Contains("letter-details-card", next!.ClassName);
        Assert.Equal("Workflow preferences",
            page.Find(".signature-card").ParentElement!.QuerySelector(".profile-group__title")!.TextContent.Trim());
    }
}
