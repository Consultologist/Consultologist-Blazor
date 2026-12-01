using System.Text.Json;
using Bunit;
using Consultologist.PackageFormat.V31.Run;
using Consultologist.Web.Services;
using Consultologist.Web.Services.Provenance.V31;
using Consultologist.Web.Shared;
using Consultologist.Web.Shared.History31;
using Microsoft.Extensions.DependencyInjection;

namespace Consultologist.Web.Tests.V31;

/// <summary>
/// #1556 ruling 3 (D11, D12): the two links beside a model-service failure's sentence on Create and History, chosen by the
/// failed node row's <c>failure.kind</c>. <i>What this means</i> opens that kind's section of the Help page by a
/// root-absolute link (it works under <c>&lt;base href&gt;</c>); <i>Email the operator</i>, only where the sentence says to
/// tell the operator, opens a new email to the support address, never the intake mailbox, with only the job id and the kind.
/// </summary>
public class ModelFailureLinks31Tests : ClientRenderTestContext
{
    private const string JobId = "31aa0000bbbb1111cccc2222dddd3333";

    /// <summary>The intake mailbox (<c>EmailIntake__MailboxAddress</c>): an email to it from an active account starts a job.</summary>
    private const string IntakeMailbox = "consults@consultologist.ai";

    private static readonly string[] TellTheOperator = ["access", "not-found", "filtered", "rejected", "cut-off"];

    private static readonly string[] NoMail = ["too-long", "capacity", "server-error", "timeout", "connection"];

    public static TheoryData<string> AllKinds => new(ModelFailureKinds.All);

    private IRenderedComponent<ModelFailureLinks31> RenderLinks(string? kind, string? jobId = JobId) =>
        Render<ModelFailureLinks31>(parameters => parameters.Add(p => p.Kind, kind).Add(p => p.JobId, jobId));

    [Fact]
    public void TheTenKinds_AreTheEngines()
    {
        Assert.Equal(ModelFailureKinds.All, ModelFailure31.Kinds);
        Assert.Equal(10, ModelFailure31.Kinds.Count);
        Assert.Equal("cut-off", ModelFailure31.Kinds[^1]);
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void EachKind_LinksItsHelpSection(string kind)
    {
        var links = RenderLinks(kind);

        var help = links.Find("a.model-failure-help");
        Assert.Equal($"/help#model-error-{kind}", help.GetAttribute("href"));
        Assert.Equal($"/help#model-error-{kind}", ModelFailure31.HelpHref(kind));
        Assert.Equal("What this means", help.TextContent.Trim());
    }

    [Fact]
    public void TheMailLink_ShowsOnlyWhereTheSentenceSaysToTellTheOperator()
    {
        foreach (var kind in TellTheOperator)
        {
            Assert.True(ModelFailure31.TellsTheOperator(kind), kind);
            var mail = RenderLinks(kind).Find("a.model-failure-mail");
            Assert.Equal("Email the operator", mail.TextContent.Trim());
            Assert.Equal(ModelFailure31.MailHref(JobId, kind), mail.GetAttribute("href"));
        }

        foreach (var kind in NoMail)
        {
            Assert.False(ModelFailure31.TellsTheOperator(kind), kind);
            var links = RenderLinks(kind);
            Assert.Empty(links.FindAll("a.model-failure-mail"));
            Assert.Single(links.FindAll("a.model-failure-help"));
        }

        // each sentence that says "Tell the operator." is one of these five, and no other kind's says it
        foreach (var kind in ModelFailureKinds.All.Where(ModelFailureKinds.IsFinal))
        {
            Assert.Equal(RunSentences.ModelFailure(kind).EndsWith("Tell the operator.", StringComparison.Ordinal), ModelFailure31.TellsTheOperator(kind));
        }
    }

    [Theory]
    [InlineData("access")]
    [InlineData("not-found")]
    [InlineData("filtered")]
    [InlineData("rejected")]
    [InlineData("cut-off")]
    public void TheMailLink_GoesToSupport_NeverToTheIntakeMailbox(string kind)
    {
        Assert.Equal("support@consultologist.ai", Contact.SupportAddress);
        Assert.DoesNotContain(IntakeMailbox, Contact.SupportAddress, StringComparison.OrdinalIgnoreCase);

        var href = RenderLinks(kind).Find("a.model-failure-mail").GetAttribute("href")!;
        Assert.StartsWith("mailto:support@consultologist.ai?", href, StringComparison.Ordinal);
        Assert.DoesNotContain(IntakeMailbox, href, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(IntakeMailbox, Uri.UnescapeDataString(href), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TheFooter_KeepsTheHelloAddress()
    {
        // ruling 3: only the links beside a model-service failure write to the support address; the footer's Contact
        // (as the account banner's, AccountStatusBannerTests) keeps hello@, and neither is the intake mailbox
        Services.AddSingleton<Microsoft.Extensions.Configuration.IConfiguration>(
            new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());

        var mailto = Render<Footer>().FindAll("[href^='mailto:']").Select(a => a.GetAttribute("href")).ToList();

        Assert.Equal(["mailto:hello@consultologist.ai"], mailto);
    }

    [Fact]
    public void TheMailLink_IsD12sForm_WithTheJobIdAndTheKindEncoded()
    {
        Assert.Equal(
            $"mailto:support@consultologist.ai?subject=Consultologist%20job%20{JobId}&body=Job%3A%20{JobId}%0D%0AError%3A%20access",
            ModelFailure31.MailHref(JobId, "access"));
        // an id or a kind that holds a character a URL gives meaning to is encoded, so it can't add a recipient or a field
        Assert.Equal(
            "mailto:support@consultologist.ai?subject=Consultologist%20job%20a%26cc%3Dx%40y&body=Job%3A%20a%26cc%3Dx%40y%0D%0AError%3A%20not-found",
            ModelFailure31.MailHref("a&cc=x@y", "not-found"));
    }

    [Fact]
    public void TheMailLink_FillsInOnlyTheJobIdAndTheKind()
    {
        // a failed job whose record holds a patient's name in a node's label (Record31Fixtures' "Plan for Margaret Okafor")
        Services.AddSingleton<TimeProvider>(new FixedClock(new DateTimeOffset(2026, 11, 16, 16, 0, 0, TimeSpan.Zero)));
        var job = Record31Fixtures.Job();
        var header = job.Header with
        {
            JobId = JobId,
            Status = "Failed",
            RuntimeFailureError = RunSentences.ModelFailure("filtered"),
        };
        var rows = job.Rows
            .Select(row => row.Key == "node.plan" ? WithFailure(row, "filtered", 400) : row)
            .ToList();

        var view = Render<RecordView31>(parameters => parameters
            .Add(p => p.Detail, header)
            .Add(p => p.Record, Record31.From(header, rows))
            .Add(p => p.Texts, new RowText31(AIService, JobId)));

        var href = view.Find(".history31-header a.model-failure-mail").GetAttribute("href")!;
        var query = href["mailto:support@consultologist.ai?".Length..];
        var fields = query.Split('&').Select(part => part.Split('=', 2)).ToDictionary(pair => pair[0], pair => Uri.UnescapeDataString(pair[1]));

        Assert.Equal(["subject", "body"], fields.Keys);
        Assert.Equal($"Consultologist job {JobId}", fields["subject"]);
        // #1560 ruling 3 (D9): the body's line break is a mail's own, CRLF
        Assert.EndsWith($"&body=Job%3A%20{JobId}%0D%0AError%3A%20filtered", href, StringComparison.Ordinal);
        Assert.Equal($"Job: {JobId}\r\nError: filtered", fields["body"]);
        foreach (var word in new[] { "Margaret", "Okafor", "Plan for", "node.plan", "Sample" })
        {
            Assert.DoesNotContain(word, Uri.UnescapeDataString(href), StringComparison.OrdinalIgnoreCase);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("5xx")]
    [InlineData("error")]
    [InlineData("Access")]
    public void AnUnknownOrMissingKind_RendersNothing(string? kind)
    {
        var links = RenderLinks(kind);

        Assert.Equal(string.Empty, links.Markup.Trim());
    }

    [Fact]
    public void AMailLink_NeedsAJobId()
    {
        var links = RenderLinks("access", jobId: null);

        Assert.Single(links.FindAll("a.model-failure-help"));
        Assert.Empty(links.FindAll("a.model-failure-mail"));
    }

    // ----- KindOf (D11): the first node row whose failure is an object --------------------------------------------------

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    [Fact]
    public void KindOf_IsTheFirstRowWhoseFailureIsAnObject()
    {
        JsonElement[] rows =
        [
            Json("""{"status":"Completed","failure":null}"""),
            Json("""{"status":"Completed"}"""),
            Json("""{"status":"Failed","failure":{"kind":"access","status":401}}"""),
            Json("""{"status":"Failed","failure":{"kind":"rejected","status":422}}"""),
        ];

        Assert.Equal("access", ModelFailure31.KindOf(rows));
    }

    [Fact]
    public void KindOf_IsNull_ForNoFailure_AnOldRow_OrAKindItDoesNotKnow()
    {
        Assert.Null(ModelFailure31.KindOf([]));
        Assert.Null(ModelFailure31.KindOf([Json("""{"status":"Failed","failure":null}""")]));
        // a row written before failure existed
        Assert.Null(ModelFailure31.KindOf([Json("""{"status":"Failed","stateReason":"The model service returned an error 5 times in a row. Run the workflow again later."}""")]));
        Assert.Null(ModelFailure31.KindOf([Json("""{"failure":{"kind":"5xx","status":503}}""")]));
        Assert.Null(ModelFailure31.KindOf([Json("""{"failure":{"kind":7,"status":503}}""")]));
        Assert.Null(ModelFailure31.KindOf([Json("""{"failure":"access"}"""), Json("[]"), Json("null")]));
    }

    /// <summary>The row with <c>failure</c> set, as the engine writes it after a final failure.</summary>
    internal static Consultologist.Web.Services.AI.RecordRowRef WithFailure(Consultologist.Web.Services.AI.RecordRowRef row, string kind, int? status)
    {
        var json = System.Text.Json.Nodes.JsonNode.Parse(row.Row.GetRawText())!.AsObject();
        json["status"] = "Failed";
        json["failure"] = new System.Text.Json.Nodes.JsonObject { ["kind"] = kind, ["status"] = status };
        return row with { Row = JsonSerializer.SerializeToElement(json) };
    }
}
