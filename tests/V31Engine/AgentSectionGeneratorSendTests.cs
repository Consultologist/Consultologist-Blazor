#pragma warning disable OPENAI001
using Azure.AI.Extensions.OpenAI;
using Azure.Core;
using NSubstitute;
using Consultologist.Api.Agents;
using Consultologist.PackageFormat.V31.Run;
using OpenAI.Responses;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1556 ruling 3 (D7, D8): the agent client's one send, which 31's attempt and 5–30's <see cref="AgentSectionGenerator.SendPromptAsync"/>
/// share. A 31 attempt sends once, whatever the service answers, reads a response the content filter ended as
/// <c>filtered</c> before its text is taken, and logs the kind, the status and the exception's type, never the exception;
/// 5–30 still send a 400 again without the agent's version. Content is fictional (Margaret Okafor, Dr A. Sample).
/// </summary>
public class AgentSectionGeneratorSendTests
{
    private const string Patient = "Margaret Okafor, 61, has metastatic disease";

    private const string Reply = """[{"type":"message","id":"msg_1","status":"completed","role":"assistant","content":[{"type":"output_text","text":"A reply for Dr A. Sample.","annotations":[]}]}]""";

    private readonly List<AgentReference> _sent = [];
    private readonly CapturingLogger<AgentSectionGenerator> _log = new();

    [Fact]
    public async Task A31Attempt_SendsOnce_OnA400()
    {
        // the exception's message holds the text too, in the OpenAI SDK's format, as in production
        var failure = AgentAttemptTests.FailedWith(400, $$$"""{"error":{"code":"invalid_prompt","message":"{{{Patient}}}","param":"{{{Patient}}}"}}""",
            AgentAttemptTests.SdkMessage(400, "invalid_request_error", "invalid_prompt", Patient, Patient));
        Assert.Contains("Okafor", failure.ToString(), StringComparison.Ordinal);
        var generator = Generator(_ => throw failure);

        var attempt = await generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Rejected, 400), attempt);
        var sent = Assert.Single(_sent);
        Assert.Equal(("custom-json", "1"), (sent.Name, sent.Version));
        // the 31 path logs the kind, the status and the exception's type, never the exception or the service's message
        Assert.Contains(_log.Entries, e => e.Message.Contains("ErrorKind=rejected", StringComparison.Ordinal)
            && e.Message.Contains("Status=400", StringComparison.Ordinal)
            && e.Message.Contains("ExceptionType=System.ClientModel.ClientResultException", StringComparison.Ordinal));
        Assert.DoesNotContain("Okafor", _log.Everything, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendPromptAsync_StillSendsAgainWithoutTheVersion()
    {
        // 5–30's own second send, unchanged
        var generator = Generator(reference => reference.Version != null
            ? throw AgentAttemptTests.FailedWith(400, """{"error":{"code":"invalid_prompt","message":"Fictional."}}""")
            : AgentAttemptTests.Response("completed", "null", Reply));

        var reply = await generator.SendPromptAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal("A reply for Dr A. Sample.", reply.Text);
        Assert.Equal([("custom-json", "1"), ("custom-json", (string?)null)], _sent.Select(r => (r.Name, r.Version)));
    }

    [Fact]
    public async Task A31Attempt_ReadsAResponseTheFilterEnded_AsFiltered()
    {
        var generator = Generator(_ => AgentAttemptTests.Response("incomplete", """{"reason":"content_filter"}""", Reply));

        var attempt = await generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Filtered, 200), attempt);
        Assert.Single(_sent);
    }

    [Fact]
    public async Task A31Attempt_TheFilterEnded_KeepsItsTokens()
    {
        // the tokens were spent though there is no reply
        const string usage = """{"input_tokens":1234,"output_tokens":567,"total_tokens":1801,"input_tokens_details":{"cached_tokens":0},"output_tokens_details":{"reasoning_tokens":0}}""";
        var generator = Generator(_ => AgentAttemptTests.Response("incomplete", """{"reason":"content_filter"}""", Reply, usage));

        var attempt = await generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, new Consultologist.Api.Models.ConsultTokenUsage(1234, 567), null,
            ModelFailureKinds.Filtered, 200), attempt);
    }

    [Fact]
    public async Task A31Attempt_Replies_OrIsAnEmptyReply()
    {
        var replies = Generator(_ => AgentAttemptTests.Response("completed", "null", Reply));
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.Completed, "A reply for Dr A. Sample.", null, null, null, null),
            await replies.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None));

        var empty = Generator(_ => AgentAttemptTests.Response("completed", "null", "[]"));
        Assert.Equal(AgentAttempt.EmptyReply, await empty.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None));
    }

    private AgentSectionGenerator Generator(Func<AgentReference, ResponseResult> answer) =>
        new(_log, Substitute.For<TokenCredential>(), (reference, _, _) =>
        {
            _sent.Add(reference);
            return Task.FromResult(answer(reference));
        });
}
