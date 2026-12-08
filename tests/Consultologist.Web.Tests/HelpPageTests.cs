using Bunit;
using Consultologist.PackageFormat.V31.Run;
using Consultologist.Web.Services;
using Consultologist.Web.Services.Workflow;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Consultologist.Web.Tests;

/// <summary>
/// #685: the public Help page explains the consult flow and — the product's
/// thesis — what verifiability means, in plain language, with a glossary.
/// </summary>
public class HelpPageTests : ClientRenderTestContext
{
    /// <summary>How long a test waits for a render that follows an engine answer; generous, so a loaded machine can't fail it.</summary>
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(30);

    private const string Scroll = "consultologistScrollToId";
    private const string Note = "This section applies only to consults run with a specVersion 31 workflow.";

    /// <summary>Most tests want the section, so the engine admits 31 unless a test says otherwise.</summary>
    public HelpPageTests() => Admit31();

    private void Admit31(bool asPreview = true) =>
        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null,
            AcceptedSpecVersions: asPreview ? new[] { 5, 30 } : new[] { 30, 31 },
            PreviewSpecVersions: asPreview ? new[] { 31 } : Array.Empty<int>()));

    [Fact]
    public void WithoutTheEngine_TheModelErrorsSectionIsAbsent()
    {
        WorkflowService.GetEngineAsync().Returns((EngineView?)null);

        var page = Render<Consultologist.Web.Pages.Help>();

        Assert.Empty(page.FindAll("#model-errors"));
        Assert.Empty(page.FindAll("[id^='model-error-']"));
        Assert.NotNull(page.Find("#glossary"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void With31Admitted_TheSectionShows_AndItsNoteComesBeforeItsIntroduction(bool asPreview)
    {
        Admit31(asPreview);

        var page = Render<Consultologist.Web.Pages.Help>();

        var first = page.Find("#model-errors p");
        Assert.Contains("applies-31-note", first.ClassName);
        Assert.Equal(Note, first.TextContent.Trim());
        Assert.Contains("Errors from the model service", page.Find("#model-errors h2").TextContent);
        Assert.Equal(first, page.FindAll("#model-errors p").First());
    }

    [Fact]
    public void WithTheEngineAccepting31_AndNoPreview_TheSectionShows_AsUnderThePreview()
    {
        // #1571: the engine after the bump lists 31 among the accepted versions and has no preview versions.
        WorkflowService.GetEngineAsync().Returns(new EngineView("abc", null, null,
            AcceptedSpecVersions: Enumerable.Range(5, 27).ToArray(), PreviewSpecVersions: Array.Empty<int>()));
        var accepted = Render<Consultologist.Web.Pages.Help>();

        Admit31(asPreview: true);
        var preview = Render<Consultologist.Web.Pages.Help>();

        Assert.Equal(Note, accepted.Find("#model-errors p").TextContent.Trim());
        Assert.Equal(preview.Find("#model-errors").TextContent, accepted.Find("#model-errors").TextContent);
    }

    [Fact]
    public void AFragment_IsScrolledTo_OnceTheSectionShows()
    {
        var engine = new TaskCompletionSource<EngineView?>(TaskCreationOptions.RunContinuationsAsynchronously);
        WorkflowService.GetEngineAsync().Returns(engine.Task);
        Services.GetRequiredService<NavigationManager>().NavigateTo("help#model-error-timeout");

        var page = Render<Consultologist.Web.Pages.Help>();
        Assert.Empty(JSInterop.Invocations[Scroll]);

        engine.SetResult(new EngineView("abc", null, null, PreviewSpecVersions: [31]));
        page.WaitForAssertion(() => Assert.NotEmpty(page.FindAll("#model-error-timeout")), Patience);

        page.WaitForAssertion(() => Assert.Single(JSInterop.Invocations[Scroll]), Patience);
        Assert.Equal("model-error-timeout", JSInterop.Invocations[Scroll].Single().Arguments[0]);
    }

    [Fact]
    public void ALaterFragment_IsScrolledTo()
    {
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("help");
        var page = Render<Consultologist.Web.Pages.Help>();
        Assert.Empty(JSInterop.Invocations[Scroll]);

        navigation.NavigateTo("help#model-errors");

        page.WaitForAssertion(() => Assert.Single(JSInterop.Invocations[Scroll]), Patience);
        Assert.Equal("model-errors", JSInterop.Invocations[Scroll].Single().Arguments[0]);
    }

    [Fact]
    public void AFragmentNamingNothing_DoesNothing()
    {
        var navigation = Services.GetRequiredService<NavigationManager>();

        // a fragment that fails the pattern is never passed on
        navigation.NavigateTo("help#x%20y");
        var page = Render<Consultologist.Web.Pages.Help>();
        page.WaitForState(() => page.FindAll("#model-errors").Count == 1, Patience);
        navigation.NavigateTo("help#a%20b");
        page.Render();
        Assert.Empty(JSInterop.Invocations[Scroll]);

        // a well-formed one naming no element is passed on; the answer is false and nothing else happens
        JSInterop.Setup<bool>(Scroll, "nothing").SetResult(false);
        navigation.NavigateTo("help#nothing");
        page.WaitForAssertion(() => Assert.Single(JSInterop.Invocations[Scroll]), Patience);
        Assert.NotEmpty(page.FindAll("#model-errors"));
    }

    [Fact]
    public void Help_ExplainsVerifiability_AndCarriesAGlossary()
    {
        var page = Render<Consultologist.Web.Pages.Help>();

        Assert.NotEmpty(page.FindAll("h1"));
        // What a Verify match proves, in plain language.
        Assert.Contains("byte-for-byte", page.Markup);
        // The glossary and its anchors the in-panel links point at.
        Assert.Contains("Workflow package", page.Markup);
        Assert.NotNull(page.Find("#verify"));
        Assert.NotNull(page.Find("#glossary"));
        // B7 #1006: the two custom-tier words, each defined.
        Assert.Contains("Custom shape, engine-validated", page.Find("#glossary").TextContent);
        Assert.Contains("Unattested", page.Find("#glossary").TextContent);
    }

    [Fact]
    public void Help_StatesTheCopyBackPath_IntoAnyEmr()
    {
        // #188: the copy-back parity, surfaced plainly — the note copies to the
        // clipboard and pastes into any EMR, no integration required.
        var page = Render<Consultologist.Web.Pages.Help>();

        Assert.NotNull(page.Find("#chart"));
        Assert.Contains("Copy note", page.Markup);
        Assert.Contains("any EMR", page.Markup);
        // The head-to-head comparison stays on the marketing site, not in-app.
        Assert.DoesNotContain("cleverconsult", page.Markup, StringComparison.OrdinalIgnoreCase);
    }

    // #1556 ruling 3 (D12): the section "What this means" opens, one per kind, each quoting the sentence the clinician reads
    // (the count, which the page can't know, as "…") and saying what happened, whether running again can help, and who to tell.
    public static TheoryData<string, string, string> ModelErrors => new()
    {
        { "capacity", "The model service stayed busy for ", " minutes. Run the workflow again later." },
        { "server-error", "The model service returned an error ", " times in a row. Run the workflow again later." },
        { "timeout", "The model service timed out ", " times in a row. Run the workflow again later." },
        { "connection", "The model service couldn't be reached ", " times in a row. Run the workflow again later." },
        { "access", RunSentences.ModelFailure("access"), "" },
        { "not-found", RunSentences.ModelFailure("not-found"), "" },
        { "filtered", RunSentences.ModelFailure("filtered"), "" },
        { "too-long", RunSentences.ModelFailure("too-long"), "" },
        { "rejected", RunSentences.ModelFailure("rejected"), "" },
        { "cut-off", "The model's reply for this step was cut off at its length limit. Tell the operator.", "" },
    };

    [Theory]
    [MemberData(nameof(ModelErrors))]
    public void EachModelError_HasItsSection(string kind, string sentenceStart, string sentenceEnd)
    {
        var page = Render<Consultologist.Web.Pages.Help>();

        var card = page.Find("section.content-card#model-errors");
        var section = card.QuerySelector($"#model-error-{kind}");
        Assert.NotNull(section);
        Assert.Single(page.FindAll($"#model-error-{kind}"));
        var quoted = section!.QuerySelector(".help-model-error__sentence")!.TextContent.Trim();
        Assert.StartsWith(sentenceStart, quoted, StringComparison.Ordinal);
        Assert.EndsWith(sentenceEnd, quoted, StringComparison.Ordinal);
        Assert.Equal(Consultologist.Web.Services.Provenance.V31.ModelFailure31.Sentence(kind, "…"), quoted);
        // plain words beyond the sentence, and no link inside the quoted sentence
        Assert.NotEmpty(section.QuerySelectorAll("p.panel-description"));
        Assert.Empty(section.QuerySelector(".help-model-error__sentence")!.QuerySelectorAll("a"));
        Assert.Contains("operator", section.TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCutOffSection_SaysTheUnfinishedReplyIsNeverUsed()
    {
        // #1560 ruling 1 (D1, D2): the reply reached its length limit before it was finished; it is never used, running
        // again with the same inputs will likely end the same way, and the clinician tells the operator
        var page = Render<Consultologist.Web.Pages.Help>();

        var section = page.Find("#model-errors #model-error-cut-off");
        Assert.Equal("The model's reply was cut off", section.QuerySelector("h3")!.TextContent.Trim());
        var meaning = section.QuerySelector("p.panel-description")!.TextContent;
        Assert.Contains("length limit before it was finished", meaning, StringComparison.Ordinal);
        Assert.Contains("is never used", meaning, StringComparison.Ordinal);
        Assert.Contains("will likely end the same way", meaning, StringComparison.Ordinal);
        Assert.EndsWith("Tell the operator.", meaning.Trim(), StringComparison.Ordinal);
    }

    [Fact]
    public void TheModelErrorsCard_HoldsTheTen_AndNamesTheSupportAddress()
    {
        var page = Render<Consultologist.Web.Pages.Help>();

        var card = page.Find("#model-errors");
        Assert.Equal(
            ModelFailureKinds.All.Select(kind => $"model-error-{kind}"),
            card.QuerySelectorAll("[id^='model-error-']").Select(element => element.Id));
        Assert.Contains(Contact.SupportAddress, card.TextContent, StringComparison.Ordinal);
        Assert.DoesNotContain("consults@consultologist.ai", page.Markup, StringComparison.OrdinalIgnoreCase);
        // no bare fragment link, which would go to the home page under <base href>
        Assert.Empty(page.FindAll("a[href^='#']"));
    }
}
