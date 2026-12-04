using System.Text.Json;
using Bunit;
using Consultologist.PackageFormat;
using Consultologist.Web.Pages;
using Consultologist.Web.Services.Accounts;
using Consultologist.Web.Services.Workflow;
using Microsoft.AspNetCore.Components.Forms;
using NSubstitute;
using Xunit;

namespace Consultologist.Web.Tests;

/// <summary>
/// #859: Profile bulk import — the reverse of the multi-package export. An uploaded
/// export stages each package with an editable slug; importing publishes each as a
/// new package (FromUpload) and restores the consult pin so a restore never changes
/// what the account's consults run.
/// </summary>
public class ProfileBulkImportTests : ClientRenderTestContext
{
    private const string PinKey = "consult.workflowPackage";

    private static AccountIdentity Entra() =>
        new("entra-external-id", "https://login.microsoftonline.com/x", "sub-1", DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);

    private void WithAccount() =>
        AccountService.GetCurrentAccountAsync().Returns(new AccountMeResponse(
            "user-1", "A Clinician", "clinician@example.com", "Active", Entra(), new[] { Entra() },
            AccountKind: "organisation"));

    private static string Manifest(string name, string version) =>
        $$"""{"name":"{{name}}","version":"{{version}}","specVersion":7}""";

    private static byte[] TwoPackageExport() =>
        WorkflowPackageArchive.Zip(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["acct-a1b2/triage/manifest.json"] = Manifest("acct-a1b2/triage", "v2026.09.1"),
            ["acct-a1b2/triage/prompts/draft.md"] = "triage",
            ["acct-a1b2/discharge/manifest.json"] = Manifest("acct-a1b2/discharge", "v2026.08.1"),
            ["acct-a1b2/discharge/prompts/draft.md"] = "discharge",
        });

    private static void Upload(IRenderedComponent<Profile> page, byte[] bytes, string name) =>
        page.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromBinary(bytes, name));

    [Fact]
    public void UploadingAnExport_StagesEachPackage_WithASlugDerivedFromItsLeaf()
    {
        WithAccount();
        var page = Render<Profile>();

        Upload(page, TwoPackageExport(), "packages.zip");

        page.WaitForAssertion(() =>
        {
            var slugs = page.FindAll("input[aria-label^='Name for']");
            Assert.Equal(2, slugs.Count);
            Assert.Contains(slugs, s => s.GetAttribute("value") == "triage");
            Assert.Contains(slugs, s => s.GetAttribute("value") == "discharge");
        });
    }

    [Fact]
    public void Importing_PublishesEachFromUpload_PreservesThePin_AndShowsOutcomes()
    {
        WithAccount();
        AccountService.GetSettingAsync(PinKey).Returns(
            new AccountSettingResponse(PinKey, "acct-you/general@v2026.09.3", "text/plain", DateTimeOffset.UtcNow));

        var sent = new List<WorkflowPackagePublishRequest>();
        WorkflowService.PublishPackageAsync(Arg.Do<WorkflowPackagePublishRequest>(r => sent.Add(r)))
            .Returns(ci =>
            {
                var req = ci.Arg<WorkflowPackagePublishRequest>();
                return req.NewPackageSlug == "discharge"
                    ? new WorkflowPublishOutcome(null, new[] { "Schema 'x' matches no contract." })
                    : new WorkflowPublishOutcome(
                        new WorkflowPackagePublishResponse("acct-you/triage", "v2026.09.1", "acct-you/triage@v2026.09.1"),
                        Array.Empty<string>());
            });

        var page = Render<Profile>();
        Upload(page, TwoPackageExport(), "packages.zip");
        page.WaitForAssertion(() => Assert.NotEmpty(page.FindAll(".import-packages-submit")));
        page.Find(".import-packages-submit").Click();

        page.WaitForAssertion(() =>
        {
            Assert.Equal(2, sent.Count);
            Assert.All(sent, r => Assert.True(r.FromUpload));
            Assert.Contains(sent, r => r.NewPackageSlug == "triage");
            Assert.Contains(sent, r => r.NewPackageSlug == "discharge");
            // The pin is snapshotted and restored — a restore never moves it.
            AccountService.Received().SaveSettingAsync(PinKey, "acct-you/general@v2026.09.3", "text/plain");
            // Per-package outcomes render (one success ref, one failure finding).
            Assert.Contains("acct-you/triage@v2026.09.1", page.Markup);
            Assert.Contains("matches no contract", page.Markup);
        });
    }

    [Fact]
    public void ABadZip_ShowsAnError_AndStagesNothing()
    {
        WithAccount();
        var page = Render<Profile>();

        Upload(page, new byte[] { 1, 2, 3, 4 }, "bad.zip");

        page.WaitForAssertion(() =>
        {
            Assert.Contains("not a valid .zip", page.Find(".import-error").TextContent);
            Assert.Empty(page.FindAll("input[aria-label^='Name for']"));
        });
    }

    [Fact]
    public void AnExportHolding31_SaysTheReaderDoesNotReadIt_AndStagesNothing()
    {
        // #1571 (D2): a 31 package is admitted, and is not one the 5 to 30 reader reads
        WithAccount();
        var page = Render<Profile>();

        Upload(page, OnePackageExport(31), "packages.zip");

        page.WaitForAssertion(() =>
        {
            Assert.Equal(
                "A package in packages.zip could not be read: Workflow package an imported package is specVersion 31, which the specVersion 5 to 30 reader does not read.",
                Said(page.Find(".import-error").TextContent));
            Assert.Empty(page.FindAll("input[aria-label^='Name for']"));
        });
    }

    [Theory]
    [InlineData(4)]
    [InlineData(32)]
    public void AnExportHoldingAVersionTheEngineDoesNotAdmit_ListsWhatTheEngineRuns_AndStagesNothing(int specVersion)
    {
        // #1571: the refusal lists the versions the engine admits and runs, 5 to 31
        WithAccount();
        var page = Render<Profile>();

        Upload(page, OnePackageExport(specVersion), "packages.zip");

        page.WaitForAssertion(() =>
        {
            var error = Said(page.Find(".import-error").TextContent);
            Assert.StartsWith($"A package in packages.zip could not be read: Workflow package an imported package is specVersion {specVersion}; this engine runs specVersion 5 or 6 or ", error, StringComparison.Ordinal);
            Assert.EndsWith(" or 29 or 30 or 31. Pre-v5 packages are archived and not executable.", error, StringComparison.Ordinal);
            Assert.Empty(page.FindAll("input[aria-label^='Name for']"));
        });
    }

    private static byte[] OnePackageExport(int specVersion) =>
        WorkflowPackageArchive.Zip(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["acct-a1b2/triage/manifest.json"] = $$"""{"name":"acct-a1b2/triage","version":"v2026.12.1","specVersion":{{specVersion}}}""",
            ["acct-a1b2/triage/prompts/draft.md"] = "triage",
        });

    /// <summary>The message bar's text from the sentence's start (the bar's icon names itself before it).</summary>
    private static string Said(string text) => text[text.IndexOf("A package in ", StringComparison.Ordinal)..].Trim();
}
