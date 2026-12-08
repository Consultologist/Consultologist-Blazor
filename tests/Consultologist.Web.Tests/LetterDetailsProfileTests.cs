using Bunit;
using ApiKeys = Consultologist.Api.Auth.AccountSettingKeys;
using Consultologist.Web.Pages;
using Consultologist.Web.Services.Accounts;
using Consultologist.Web.Services.Workflow;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Consultologist.Web.Tests;

/// <summary>
/// #1509 (Task 21; part 09 § 7.1; D13): the Letter details card, a profile card for the three fields a 31 package reads
/// as <c>profile.*</c>. A blank value is not set, so saving one deletes the setting.
/// </summary>
public class LetterDetailsProfileTests : ClientRenderTestContext
{
    public LetterDetailsProfileTests() => WithEngineAdmitting31();

    private static AccountIdentity Entra() =>
        new("entra-external-id", "https://login.microsoftonline.com/x", "sub-1", DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);

    private void WithSaved(string? credentials = null, string? organisation = null, string? closing = null)
    {
        AccountService.GetCurrentAccountAsync().Returns(new AccountMeResponse(
            "user-1", "A Clinician", "clinician@example.com", "Active", Entra(), new[] { Entra() }));
        Set(LetterDetails.CredentialsKey, credentials);
        Set(LetterDetails.OrganisationKey, organisation);
        Set(LetterDetails.ClosingKey, closing);
    }

    private void Set(string key, string? value) =>
        AccountService.GetSettingAsync(key).Returns(value == null
            ? null
            : new AccountSettingResponse(key, value, "text/plain", DateTimeOffset.UtcNow));

    private IRenderedComponent<Profile> RenderProfile() => Render<Profile>();

    /// <summary>#1549 (ruling 5, D15): an engine that admits 31, as a preview version by default.</summary>
    private void WithEngineAdmitting31(bool asPreview = true) =>
        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null,
            AcceptedSpecVersions: asPreview ? new[] { 5, 30 } : new[] { 30, 31 },
            PreviewSpecVersions: asPreview ? new[] { 31 } : Array.Empty<int>()));

    [Fact]
    public void Without31Admitted_TheCardIsAbsent_AndNoSettingIsReadOrWritten()
    {
        WithSaved(credentials: "MD");
        WorkflowService.GetEngineAsync().Returns((EngineView?)null);

        var page = RenderProfile();

        Assert.Empty(page.FindAll(".letter-details-card"));
        foreach (var key in new[] { LetterDetails.CredentialsKey, LetterDetails.OrganisationKey, LetterDetails.ClosingKey })
        {
            AccountService.DidNotReceive().GetSettingAsync(key);
            AccountService.DidNotReceive().SaveSettingAsync(key, Arg.Any<string>(), Arg.Any<string>());
            AccountService.DidNotReceive().DeleteSettingAsync(key);
        }
    }

    [Fact]
    public void With31Admitted_TheCardSaysItAppliesOnlyTo31()
    {
        WithSaved();

        var page = RenderProfile();

        var note = page.Find(".letter-details-card .applies-31-note");
        Assert.Equal("Only specVersion 31 workflows use these details.", note.TextContent.Trim());
        Assert.Equal("p", note.TagName.ToLowerInvariant());
    }

    private static string State(IRenderedComponent<Profile> page, string field) =>
        page.Find($".letter-{field}-state").TextContent.Trim();

    [Fact]
    public void TheCard_HasCredentials_Organisation_AndClosingLine_WithTheirControls()
    {
        WithSaved();

        var page = RenderProfile();

        var card = page.Find(".letter-details-card");
        Assert.Contains("Letter details", card.TextContent);
        Assert.Equal("input", page.Find(".letter-credentials-input").TagName.ToLowerInvariant());
        Assert.Equal("input", page.Find(".letter-organisation-input").TagName.ToLowerInvariant());
        Assert.Equal("textarea", page.Find(".letter-closing-input").TagName.ToLowerInvariant());
        Assert.Equal("Credentials", page.Find(".letter-credentials-input").GetAttribute("aria-label"));
        Assert.Equal("Organisation", page.Find(".letter-organisation-input").GetAttribute("aria-label"));
        Assert.Equal("Closing line", page.Find(".letter-closing-input").GetAttribute("aria-label"));
        Assert.Single(page.FindAll(".letter-details-card textarea"));
        Assert.Equal(2, page.FindAll(".letter-details-card input").Count);
    }

    [Fact]
    public void ItLoadsWhatIsSaved()
    {
        WithSaved("MD, FRCPC", "Sample Oncology Clinic", "Kind regards,\nDr A. Sample");

        var page = RenderProfile();

        Assert.Equal("MD, FRCPC", State(page, "credentials"));
        Assert.Equal("Sample Oncology Clinic", State(page, "organisation"));
        Assert.Equal("MD, FRCPC", page.Find(".letter-credentials-input").GetAttribute("value"));
        Assert.Equal("Sample Oncology Clinic", page.Find(".letter-organisation-input").GetAttribute("value"));
        Assert.Equal("Kind regards,\nDr A. Sample", page.Find(".letter-closing-input").GetAttribute("value")?.Replace("\r", ""));
        Assert.Contains("Dr A. Sample", State(page, "closing"));
    }

    [Fact]
    public void AnUnsetField_ReadsNotSet()
    {
        WithSaved(credentials: "MD");

        var page = RenderProfile();

        Assert.Equal("MD", State(page, "credentials"));
        Assert.Equal("Not set", State(page, "organisation"));
        Assert.Equal("Not set", State(page, "closing"));
    }

    [Fact]
    public async Task Saving_WritesEachChangedField_Trimmed_AsTextPlain()
    {
        WithSaved(organisation: "Sample Oncology Clinic");
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "  MD, FRCPC  " });
        await page.Find(".letter-closing-input").ChangeAsync(new() { Value = "\nKind regards,\nDr A. Sample  \n" });
        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.Received(1).SaveSettingAsync(LetterDetails.CredentialsKey, "MD, FRCPC", "text/plain");
        await AccountService.Received(1).SaveSettingAsync(LetterDetails.ClosingKey, "Kind regards,\nDr A. Sample", "text/plain");
        // The organisation did not change: it is not written.
        await AccountService.DidNotReceive().SaveSettingAsync(LetterDetails.OrganisationKey, Arg.Any<string>(), Arg.Any<string>());
        await AccountService.DidNotReceive().DeleteSettingAsync(Arg.Any<string>());
        Assert.Equal("MD, FRCPC", State(page, "credentials"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \t ")]
    public async Task SavingABlankOrWhitespaceValue_DeletesTheSetting(string blank)
    {
        WithSaved(credentials: "MD", organisation: "Sample Oncology Clinic", closing: "Regards");
        var page = RenderProfile();

        await page.Find(".letter-organisation-input").ChangeAsync(new() { Value = blank });
        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.Received(1).DeleteSettingAsync(LetterDetails.OrganisationKey);
        await AccountService.DidNotReceive().SaveSettingAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>());
        Assert.Equal("Not set", State(page, "organisation"));
        Assert.Equal("MD", State(page, "credentials"));
    }

    [Fact]
    public async Task SavingABlankValueOfAnUnsetField_WritesNothing()
    {
        WithSaved();
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "  " });
        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.DidNotReceive().DeleteSettingAsync(Arg.Any<string>());
        await AccountService.DidNotReceive().SaveSettingAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>());
    }

    [Fact]
    public void EachField_StopsAtItsLimit()
    {
        WithSaved();

        var page = RenderProfile();

        Assert.Equal("120", page.Find(".letter-credentials-input").GetAttribute("maxlength"));
        Assert.Equal("200", page.Find(".letter-organisation-input").GetAttribute("maxlength"));
        Assert.Equal("4000", page.Find(".letter-closing-input").GetAttribute("maxlength"));
    }

    [Fact]
    public async Task EachField_StopsAtItsLimit_AndShowsTheEnginesRefusalIfOneArrives()
    {
        WithSaved();
        const string refusal = "profile.credentials must be at most 120 characters.";
        AccountService.SaveSettingAsync(LetterDetails.CredentialsKey, Arg.Any<string>(), Arg.Any<string>())
            .Returns(Task.FromException(new HttpRequestException(refusal, null, System.Net.HttpStatusCode.BadRequest)));
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "MD" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Contains(refusal, page.Find(".letter-details-message").TextContent);
        Assert.Equal("Not set", State(page, "credentials"));
    }

    [Fact]
    public async Task ATransportFailure_SaysItCouldNotSave_NotTheRawMessage()
    {
        WithSaved();
        AccountService.SaveSettingAsync(LetterDetails.ClosingKey, Arg.Any<string>(), Arg.Any<string>())
            .Returns(Task.FromException(new HttpRequestException("Account setting save endpoint failed: ServiceUnavailable")));
        var page = RenderProfile();

        await page.Find(".letter-closing-input").ChangeAsync(new() { Value = "Regards" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Contains("We couldn't save your letter details", page.Find(".letter-details-message").TextContent);
    }

    private Microsoft.AspNetCore.Components.NavigationManager Navigation =>
        Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();

    private Exception SignInEnded() => SignInEndedHelper.SignInEnded(Navigation);

    private int Logins() => SignInEndedHelper.LoginEntries(Navigation);

    private static string SignInEndedMessage => Consultologist.Web.Services.Accounts.ProfileCardCopy.SignInEndedMessage;

    private void LoadThrows(string key, Exception exception) =>
        AccountService.GetSettingAsync(key).Returns<Task<AccountSettingResponse?>>(_ => throw exception);

    private void SaveThrows(string key, Exception exception) =>
        AccountService.SaveSettingAsync(key, Arg.Any<string>(), Arg.Any<string>()).Returns(Task.FromException(exception));

    private async Task Type(IRenderedComponent<Profile> page, string credentials, string organisation, string closing)
    {
        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = credentials });
        await page.Find(".letter-organisation-input").ChangeAsync(new() { Value = organisation });
        await page.Find(".letter-closing-input").ChangeAsync(new() { Value = closing });
    }

    private static string Value(IRenderedComponent<Profile> page, string selector) =>
        page.Find(selector).GetAttribute("value") ?? page.Find(selector).TextContent;

    [Fact]
    public void ASignInThatEndsWhileLoading_Redirects()
    {
        WithSaved();
        LoadThrows(LetterDetails.OrganisationKey, SignInEnded());

        RenderProfile();

        Assert.Equal(1, Logins());
    }

    [Fact]
    public async Task ASignInThatEndsWhileSaving_KeepsTheText_SaysSo_AndRedirectsOnlyOnTheClick()
    {
        WithSaved();
        SaveThrows(LetterDetails.CredentialsKey, SignInEnded());
        var page = RenderProfile();

        await Type(page, "MD", "Sample Oncology Clinic", "Regards");
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
        Assert.Contains(SignInEndedMessage, page.Find(".letter-details-message").TextContent);
        Assert.Equal(0, Logins());

        await page.Find(".letter-details-sign-in").ClickAsync(new());

        Assert.Equal(1, Logins());
    }

    [Fact]
    public async Task ASignInThatEndsOnADelete_KeepsTheCard()
    {
        WithSaved(credentials: "MD");
        AccountService.DeleteSettingAsync(LetterDetails.CredentialsKey).Returns(Task.FromException(SignInEnded()));
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Equal("", Value(page, ".letter-credentials-input"));
        Assert.Equal("MD", State(page, "credentials"));
        Assert.Contains(SignInEndedMessage, page.Find(".letter-details-message").TextContent);
        Assert.Equal(0, Logins());
        Assert.Single(page.FindAll(".letter-details-sign-in"));
    }

    [Fact]
    public async Task ASignInThatEndsBeforeAnyField_KeepsEveryInput_AndSavesNothing()
    {
        WithSaved();
        SaveThrows(LetterDetails.CredentialsKey, SignInEnded());
        var page = RenderProfile();

        await Type(page, "MD", "Sample Oncology Clinic", "Regards");
        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.DidNotReceive().SaveSettingAsync(LetterDetails.OrganisationKey, Arg.Any<string>(), Arg.Any<string>());
        await AccountService.DidNotReceive().SaveSettingAsync(LetterDetails.ClosingKey, Arg.Any<string>(), Arg.Any<string>());
        Assert.Equal("Not set", State(page, "credentials"));
        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
        Assert.Equal("Sample Oncology Clinic", Value(page, ".letter-organisation-input"));
        Assert.Equal("Regards", Value(page, ".letter-closing-input"));
    }

    [Fact]
    public async Task ASignInThatEndsBetweenTwoFields_ShowsWhatWasSaved_KeepsTheRest_AndSendsNoMore()
    {
        WithSaved();
        SaveThrows(LetterDetails.OrganisationKey, SignInEnded());
        var page = RenderProfile();

        await Type(page, "MD", "Sample Oncology Clinic", "Regards");
        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.Received(1).SaveSettingAsync(LetterDetails.CredentialsKey, "MD", Arg.Any<string>());
        await AccountService.DidNotReceive().SaveSettingAsync(LetterDetails.ClosingKey, Arg.Any<string>(), Arg.Any<string>());
        Assert.Equal("MD", State(page, "credentials"));
        Assert.Equal("Sample Oncology Clinic", Value(page, ".letter-organisation-input"));
        Assert.Equal("Regards", Value(page, ".letter-closing-input"));
        Assert.Contains(SignInEndedMessage, page.Find(".letter-details-message").TextContent);
        Assert.Equal(0, Logins());
    }

    [Fact]
    public void AnyOtherFailureWhileLoading_ShowsTheLoadMessage()
    {
        WithSaved();
        LoadThrows(LetterDetails.ClosingKey, new InvalidOperationException("secret-text"));

        var page = RenderProfile();

        Assert.Contains("We couldn't load your letter details.", page.Find(".letter-details-message").TextContent);
        Assert.DoesNotContain("secret-text", page.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnyOtherFailureWhileSaving_ShowsTheSaveMessage()
    {
        WithSaved();
        SaveThrows(LetterDetails.CredentialsKey, new InvalidOperationException("secret-text"));
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "MD" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Contains("We couldn't save your letter details.", page.Find(".letter-details-message").TextContent);
        Assert.DoesNotContain("secret-text", page.Markup, StringComparison.Ordinal);
        Assert.Equal(0, Logins());
    }

    [Fact]
    public async Task ACancelledRequest_IsNotReported()
    {
        WithSaved();
        LoadThrows(LetterDetails.CredentialsKey, new OperationCanceledException());
        var page = RenderProfile();

        Assert.Empty(page.FindAll(".letter-details-message"));

        SaveThrows(LetterDetails.CredentialsKey, new TaskCanceledException());
        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "MD" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Empty(page.FindAll(".letter-details-message"));
        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
    }

    [Fact]
    public void ATimedOutLoad_ShowsTheLoadMessage()
    {
        // The card passes no token, so a cancellation carrying a TimeoutException is the HttpClient's timeout: a failure.
        WithSaved();
        LoadThrows(LetterDetails.CredentialsKey, new TaskCanceledException("secret-text", new TimeoutException("secret-text")));

        var page = RenderProfile();

        Assert.Contains("We couldn't load your letter details.", page.Find(".letter-details-message").TextContent);
        Assert.DoesNotContain("secret-text", page.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ATimedOutSave_ShowsTheTimedOutMessage_AndKeepsTheText()
    {
        WithSaved();
        SaveThrows(LetterDetails.CredentialsKey, new TaskCanceledException("secret-text", new TimeoutException("secret-text")));
        var page = RenderProfile();

        await page.Find(".letter-credentials-input").ChangeAsync(new() { Value = "MD" });
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Contains(ProfileCardCopy.LetterDetailsSaveTimedOutMessage, page.Find(".letter-details-message").TextContent);
        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
        Assert.DoesNotContain("secret-text", page.Markup, StringComparison.Ordinal);
        Assert.Equal(0, Logins());
    }

    private static bool Disabled(IRenderedComponent<Profile> page, string selector) =>
        page.Find(selector).HasAttribute("disabled");

    private static readonly string[] AllControls =
        [".letter-credentials-input", ".letter-organisation-input", ".letter-closing-input", ".letter-details-save"];

    /// <summary>Reads before <paramref name="pendingRead"/> answer at once; that one waits for the test.</summary>
    private TaskCompletionSource<AccountSettingResponse?> HoldRead(int pendingRead)
    {
        WithSaved(credentials: "MD", organisation: "Sample Oncology Clinic", closing: "Kind regards");
        var read = new TaskCompletionSource<AccountSettingResponse?>();
        var key = new[] { LetterDetails.CredentialsKey, LetterDetails.OrganisationKey, LetterDetails.ClosingKey }[pendingRead - 1];
        AccountService.GetSettingAsync(key).Returns(read.Task);
        return read;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void WhileAReadIsPending_TheInputsAndSaveAreDisabled(int pendingRead)
    {
        var read = HoldRead(pendingRead);

        var page = RenderProfile();

        foreach (var selector in AllControls)
        {
            Assert.True(Disabled(page, selector), selector);
        }

        var keys = new[] { LetterDetails.CredentialsKey, LetterDetails.OrganisationKey, LetterDetails.ClosingKey };
        var values = new[] { "MD", "Sample Oncology Clinic", "Kind regards" };
        read.SetResult(new AccountSettingResponse(keys[pendingRead - 1], values[pendingRead - 1], "text/plain", DateTimeOffset.UtcNow));
        page.WaitForAssertion(() => Assert.False(Disabled(page, ".letter-details-save")));

        foreach (var selector in AllControls)
        {
            Assert.False(Disabled(page, selector), selector);
        }

        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
        Assert.Equal("Sample Oncology Clinic", Value(page, ".letter-organisation-input"));
        Assert.Equal("Kind regards", Value(page, ".letter-closing-input"));
    }

    [Fact]
    public async Task WhileAReadIsPending_SaveWritesNothing()
    {
        HoldRead(2);
        var page = RenderProfile();

        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.DidNotReceive().SaveSettingAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>());
        await AccountService.DidNotReceive().DeleteSettingAsync(Arg.Any<string>());
    }

    [Fact]
    public void AfterAFailedLoad_TheInputsAreEnabled()
    {
        WithSaved();
        LoadThrows(LetterDetails.OrganisationKey, new InvalidOperationException("secret-text"));

        var page = RenderProfile();

        Assert.Contains("We couldn't load your letter details.", page.Find(".letter-details-message").TextContent);
        foreach (var selector in AllControls)
        {
            Assert.False(Disabled(page, selector), selector);
        }
    }

    [Fact]
    public async Task ATimeoutWhileSaving_SaysSomeDetailsMayAlreadyBeSaved()
    {
        WithSaved();
        SaveThrows(LetterDetails.OrganisationKey, new TaskCanceledException("secret-text", new TimeoutException("secret-text")));
        var page = RenderProfile();

        await Type(page, "MD", "Sample Oncology Clinic", "Kind regards");
        await page.Find(".letter-details-save").ClickAsync(new());

        Assert.Contains(ProfileCardCopy.LetterDetailsSaveTimedOutMessage, page.Find(".letter-details-message").TextContent);
        Assert.Equal("MD", Value(page, ".letter-credentials-input"));
        Assert.Equal("Sample Oncology Clinic", Value(page, ".letter-organisation-input"));
        Assert.Equal("Kind regards", Value(page, ".letter-closing-input"));
        Assert.Empty(page.FindAll(".letter-details-sign-in"));
        Assert.DoesNotContain("secret-text", page.Markup, StringComparison.Ordinal);
        await AccountService.Received(1).SaveSettingAsync(LetterDetails.CredentialsKey, "MD", Arg.Any<string>());
    }

    [Fact]
    public void AForbiddenLoad_ShowsNoWarning_AndOffersNoEditing()
    {
        WithSaved();
        LoadThrows(LetterDetails.CredentialsKey, new HttpRequestException("x", null, System.Net.HttpStatusCode.Forbidden));

        var page = RenderProfile();

        var card = page.Find(".letter-details-card");
        Assert.Contains("Letter details", card.TextContent);
        Assert.Single(card.QuerySelectorAll(".applies-31-note"));
        Assert.Empty(page.FindAll(".letter-details-message"));
        Assert.Empty(page.FindAll(".letter-details-card input"));
        Assert.Empty(page.FindAll(".letter-details-card textarea"));
        Assert.Empty(page.FindAll(".letter-details-save"));
        Assert.Empty(page.FindAll(".letter-details-sign-in"));
    }

    [Fact]
    public async Task AFailedLoad_ShowsNoState_AndASaveWritesOnlyWhatWasTyped()
    {
        // Final review C3: the reads failed, so the card does not know what is set: no "Not set", and a Save deletes nothing.
        WithSaved();
        AccountService.GetSettingAsync(LetterDetails.OrganisationKey)
            .Returns<Task<AccountSettingResponse?>>(_ => throw new HttpRequestException("down"));
        var page = RenderProfile();

        Assert.Empty(page.FindAll(".letter-credentials-state"));
        Assert.Empty(page.FindAll(".letter-organisation-state"));
        Assert.Empty(page.FindAll(".letter-closing-state"));
        Assert.DoesNotContain("Not set", page.Find(".letter-details-card").TextContent, StringComparison.Ordinal);

        await page.Find(".letter-details-save").ClickAsync(new());

        await AccountService.DidNotReceive().DeleteSettingAsync(Arg.Any<string>());
        await AccountService.DidNotReceive().SaveSettingAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>());
        Assert.DoesNotContain("Your letter details are saved.", page.Markup, StringComparison.Ordinal);
        Assert.DoesNotContain("Not set", page.Find(".letter-details-card").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void TheLimits_MirrorTheApis()
    {
        Assert.Equal(ApiKeys.ProfileCredentials, LetterDetails.CredentialsKey);
        Assert.Equal(ApiKeys.ProfileOrganisation, LetterDetails.OrganisationKey);
        Assert.Equal(ApiKeys.ProfileClosing, LetterDetails.ClosingKey);

        // The Api's limits are internal consts of Account; its validator is the check: a value at the limit passes and one
        // character over is refused, for each key.
        foreach (var (key, limit) in new[]
        {
            (LetterDetails.CredentialsKey, LetterDetails.MaxCredentialsLength),
            (LetterDetails.OrganisationKey, LetterDetails.MaxOrganisationLength),
            (LetterDetails.ClosingKey, LetterDetails.MaxClosingLength),
        })
        {
            Assert.Null(Consultologist.Api.Account.ValidateProfileSetting(key, new string('x', limit)));
            Assert.NotNull(Consultologist.Api.Account.ValidateProfileSetting(key, new string('x', limit + 1)));
        }

        Assert.Equal(Consultologist.Api.Account.MaxCredentialsLength, LetterDetails.MaxCredentialsLength);
        Assert.Equal(Consultologist.Api.Account.MaxOrganisationLength, LetterDetails.MaxOrganisationLength);
        Assert.Equal(Consultologist.Api.Account.MaxClosingLength, LetterDetails.MaxClosingLength);
    }

    private const string Hint = "End a line with \\ or leave a blank line.";

    private void WithChosenSignature(string text) =>
        AccountService.GetSettingAsync(SignatureBlocks.SettingKey).Returns(new AccountSettingResponse(
            SignatureBlocks.SettingKey,
            SignatureBlocks.Serialize(new SignatureBlocks.SignatureBlockSet(
                new List<SignatureBlocks.SignatureBlock> { new("clinic", "Clinic", text, DateTimeOffset.UtcNow) }, "clinic")),
            SignatureBlocks.ContentType,
            DateTimeOffset.UtcNow));

    /// <summary>#1543 (ruling 2, D10): the closing's preview follows what is typed, through the 31 pipeline.</summary>
    [Fact]
    public void TheClosingsPreview_RendersWhatIsTyped_ThroughThe31Pipeline()
    {
        WithEngineAdmitting31();
        WithSaved();
        var page = RenderProfile();

        page.Find(".letter-closing-input").Change("Kind regards,\\\nDr A. Sample");
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(page.Find(".letter-closing-preview").InnerHtml, "<br"));

        page.Find(".letter-closing-input").Change("Kind regards,\nDr A. Sample");
        Assert.DoesNotContain("<br", page.Find(".letter-closing-preview").InnerHtml);
        Assert.Contains("Dr A. Sample", page.Find(".letter-closing-preview").TextContent);
    }

    [Fact]
    public void Without31Admitted_NoCardPreviewOrHintShows()
    {
        WithSaved(closing: "Kind regards,\nDr A. Sample");
        WithChosenSignature("Dr A. Sample\\\nSample Oncology Clinic");

        // The engine cannot be read, then an engine whose lists hold no 31.
        WorkflowService.GetEngineAsync().Returns((EngineView?)null);
        AssertNoCardPreviewOrHint(RenderProfile());

        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null,
            AcceptedSpecVersions: new[] { 5, 30 }, PreviewSpecVersions: Array.Empty<int>()));
        AssertNoCardPreviewOrHint(RenderProfile());
    }

    private static void AssertNoCardPreviewOrHint(IRenderedComponent<Profile> page)
    {
        Assert.Empty(page.FindAll(".letter-details-card"));
        Assert.Empty(page.FindAll(".letter-closing-preview"));
        Assert.Empty(page.FindAll(".letter-signature-preview"));
        Assert.Empty(page.FindAll(".letter-details-hint"));
        Assert.NotEmpty(page.FindAll(".signature-text-input"));
    }

    [Fact]
    public void With31InThePreviewVersions_ThePreviewsAndTheHintShow()
    {
        WithEngineAdmitting31(asPreview: true);
        WithSaved(closing: "Kind regards,\nDr A. Sample");
        WithChosenSignature("Dr A. Sample");

        var page = RenderProfile();

        Assert.Single(page.FindAll(".letter-closing-preview"));
        Assert.Single(page.FindAll(".letter-signature-preview"));
        Assert.Equal(2, page.FindAll(".letter-details-hint").Count);
    }

    [Fact]
    public void With31InTheAcceptedVersions_TheyShowToo()
    {
        WithEngineAdmitting31(asPreview: false);
        WithSaved(closing: "Kind regards,\nDr A. Sample");
        WithChosenSignature("Dr A. Sample");

        var page = RenderProfile();

        Assert.Single(page.FindAll(".letter-closing-preview"));
        Assert.Single(page.FindAll(".letter-signature-preview"));
        Assert.Equal(2, page.FindAll(".letter-details-hint").Count);
    }

    [Fact]
    public void WithTheEngineAccepting31_AndNoPreview_ThePreviewsAndTheHintShow()
    {
        // #1571: the engine after the bump lists 31 among the accepted versions and has no preview versions.
        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null,
            AcceptedSpecVersions: Enumerable.Range(5, 27).ToArray(), PreviewSpecVersions: Array.Empty<int>()));
        WithSaved(closing: "Kind regards,\nDr A. Sample");
        WithChosenSignature("Dr A. Sample");

        var page = RenderProfile();

        Assert.Single(page.FindAll(".letter-details-card"));
        Assert.Single(page.FindAll(".letter-closing-preview"));
        Assert.Single(page.FindAll(".letter-signature-preview"));
        Assert.Equal(2, page.FindAll(".letter-details-hint").Count);
    }

    [Fact]
    public void TheSignaturesPreview_RendersTheChosenBlock()
    {
        WithEngineAdmitting31();
        WithSaved();
        WithChosenSignature("Dr A. Sample\\\nSample Oncology Clinic");

        var page = RenderProfile();

        var preview = page.Find(".letter-signature-preview");
        Assert.Contains("Sample Oncology Clinic", preview.TextContent);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(preview.InnerHtml, "<br"));
    }

    [Fact]
    public void WithNoSignatureAndNoClosing_ThereIsNoPreview()
    {
        WithSaved();

        var page = RenderProfile();

        Assert.Empty(page.FindAll(".letter-closing-preview"));
        Assert.Empty(page.FindAll(".letter-signature-preview"));
        Assert.DoesNotContain("No content", page.Find(".letter-details-card").TextContent);
    }

    [Fact]
    public void TheHint_SaysHowToBreakALine()
    {
        WithEngineAdmitting31();
        WithSaved();

        var page = RenderProfile();

        Assert.Equal(Hint, page.Find(".letter-details-card .letter-details-hint").TextContent.Trim());
        Assert.Equal(Hint, page.Find(".signature-card .letter-details-hint").TextContent.Trim());
    }

    [Fact]
    public void APreviewsLinkWithAnotherScheme_IsText()
    {
        WithEngineAdmitting31();
        WithSaved(closing: "[see here](javascript:alert(1))");
        WithChosenSignature("[call](tel:+15550100) or [write](mailto:a@example.com)");

        var page = RenderProfile();

        var closing = page.Find(".letter-closing-preview");
        Assert.Empty(closing.QuerySelectorAll("a"));
        Assert.Contains("see here", closing.TextContent);
        var signature = page.Find(".letter-signature-preview");
        Assert.Equal(new[] { "mailto:a@example.com" }, signature.QuerySelectorAll("a").Select(a => a.GetAttribute("href")).ToArray());
        Assert.Contains("call", signature.TextContent);
    }
}
