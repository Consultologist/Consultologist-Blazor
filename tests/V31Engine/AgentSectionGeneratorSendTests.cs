#pragma warning disable OPENAI001
using System.ClientModel;
using Azure.AI.Extensions.OpenAI;
using Azure.Core;
using NSubstitute;
using Consultologist.Api.Agents;
using Consultologist.Api.Models;
using Consultologist.PackageFormat.V31.Run;
using OpenAI.Responses;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1556 ruling 3 (D7, D8): the agent client's one send, which 31's attempt and 5–30's <see cref="AgentSectionGenerator.SendPromptAsync"/>
/// share. A 31 attempt sends once, whatever the service answers, reads a response that is not finished (#1560 rulings 1
/// and 2) as its kind before its text is taken, and logs the kind, the status and the exception's type, never the
/// exception; 5–30 still send a 400 again without the agent's version, and read a response as they do. Content is fictional (Margaret Okafor, Dr A. Sample).
/// </summary>
public class AgentSectionGeneratorSendTests
{
    private const string Patient = "Margaret Okafor, 61, has metastatic disease";

    private const string Reply = """[{"type":"message","id":"msg_1","status":"completed","role":"assistant","content":[{"type":"output_text","text":"A reply for Dr A. Sample.","annotations":[]}]}]""";

    private readonly List<AgentReference> _sent = [];
    private readonly CapturingLogger<AgentSectionGenerator> _log = new();

    [Theory]
    [InlineData("content_filter", "filtered")]
    [InlineData("context_length_exceeded", "too-long")]
    [InlineData("invalid_prompt", "rejected")]
    [InlineData(null, "rejected")]
    public async Task A31Attempt_SendsOnce_OnA400(string? code, string kind)
    {
        // #1560 ruling 4 (D10): whatever a 400's code, known or not, a 31 attempt sends once, naming the agent's pinned
        // version, and never sends again. The exception's message holds the text too, in the OpenAI SDK's format, as in production
        var error = code == null ? $$$"""{"message":"{{{Patient}}}","param":"{{{Patient}}}"}""" : $$$"""{"code":"{{{code}}}","message":"{{{Patient}}}","param":"{{{Patient}}}"}""";
        var failure = AgentAttemptTests.FailedWith(400, $$$"""{"error":{{{error}}}}""",
            AgentAttemptTests.SdkMessage(400, "invalid_request_error", code ?? "", Patient, Patient));
        Assert.Contains("Okafor", failure.ToString(), StringComparison.Ordinal);
        var generator = Generator(_ => throw failure);

        var attempt = await generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, kind, 400), attempt);
        var sent = Assert.Single(_sent);
        Assert.Equal(("custom-json", "1"), (sent.Name, sent.Version));
        // the 31 path logs the kind, the status and the exception's type, never the exception or the service's message
        Assert.Contains(_log.Entries, e => e.Message.Contains($"ErrorKind={kind}", StringComparison.Ordinal)
            && e.Message.Contains("Status=400", StringComparison.Ordinal)
            && e.Message.Contains("ExceptionType=System.ClientModel.ClientResultException", StringComparison.Ordinal));
        Assert.DoesNotContain("Okafor", _log.Everything, StringComparison.Ordinal);
    }

    /// <summary>#1560 ruling 3: answers whose HTTP status the table doesn't name (1xx, 3xx, above 599), as the SDK or the transport throws them.</summary>
    public static TheoryData<int, string> UnnamedStatuses() => new()
    {
        { 101, nameof(ClientResultException) },
        { 302, nameof(ClientResultException) },
        { 600, nameof(ClientResultException) },
        { 0, nameof(ClientResultException) },
        { 302, nameof(HttpRequestException) },
    };

    [Theory]
    [MemberData(nameof(UnnamedStatuses))]
    public async Task AnAnswerWithAStatusTheTableDoesNotName_PropagatesWithNoWordOfTheServices(int status, string type)
    {
        // #1560 ruling 3 (D8): what propagates names only the status and the exception's type, with no inner exception, so
        // the service's message (here made-up patient text) never reaches Durable's history or a log
        var failure = Unnamed(status, type);
        Assert.Contains("Okafor", failure.ToString(), StringComparison.Ordinal);
        var generator = Generator(_ => throw failure);

        var thrown = await Assert.ThrowsAsync<ModelServiceAnswerException>(() =>
            generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None));

        Assert.Null(thrown.InnerException);
        Assert.Equal($"The model service answered with HTTP status {status} ({failure.GetType().FullName}).", thrown.Message);
        Assert.Equal(status, thrown.Status);
        Assert.Equal(failure.GetType().FullName, thrown.ExceptionType);
        Assert.Single(_sent);
        Assert.Contains(_log.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning
            && e.Message.Contains($"Status={status}", StringComparison.Ordinal)
            && e.Message.Contains($"ExceptionType={failure.GetType().FullName}", StringComparison.Ordinal));
        foreach (var word in new[] { "Okafor", "metastatic" })
        {
            Assert.DoesNotContain(word, thrown.ToString(), StringComparison.Ordinal);
            Assert.DoesNotContain(word, _log.Everything, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task TheHostsCancellation_AndAnyOtherError_PropagateAsTheyAre()
    {
        // #1560 ruling 3 (D8): the host's own cancellation and a configuration fault propagate as they are, whether or not
        // the host is cancelling
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var cancellation = new OperationCanceledException(cancelled.Token);
        Assert.Same(cancellation, await Assert.ThrowsAsync<OperationCanceledException>(() =>
            Generator(_ => throw cancellation).TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", cancelled.Token)));

        var configuration = new InvalidOperationException("Azure AI configuration missing. Set AzureAI__Endpoint, AgentName, and AgentVersion.");
        foreach (var token in new[] { CancellationToken.None, cancelled.Token })
        {
            Assert.Same(configuration, await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Generator(_ => throw configuration).TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", token)));
        }
    }

    /// <summary>#1560 ruling 3: the service's answers, as the SDK or the transport throws them, met while the host cancels.</summary>
    public static TheoryData<string> AnswersWhileCancelling() => ["302", "503", "HttpRequestException", "paused"];

    [Theory]
    [MemberData(nameof(AnswersWhileCancelling))]
    public async Task AnAnswerMetWhileTheHostCancels_EndsAsTheCancellationAlone(string answer)
    {
        // #1560 ruling 3 (D8; Review Focus 4): the cancellation wins, and nothing of the service's travels with it: no inner
        // exception, no word of its message (here made-up patient text, or the status word the SDK doesn't know)
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();
        var generator = answer switch
        {
            "302" => Generator(_ => throw Unnamed(302, nameof(ClientResultException))),
            "503" => Generator(_ => throw Unnamed(503, nameof(ClientResultException))),
            "HttpRequestException" => Generator(_ => throw Unnamed(302, nameof(HttpRequestException))),
            // the seam reads the response with the real SDK, which throws there, as the client's own send does
            _ => Generator(_ => AgentAttemptTests.ResponseOf(Paused)),
        };

        var thrown = await Assert.ThrowsAsync<OperationCanceledException>(() =>
            generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", cancelled.Token));

        Assert.Equal(typeof(OperationCanceledException), thrown.GetType());
        Assert.Null(thrown.InnerException);
        Assert.Equal(cancelled.Token, thrown.CancellationToken);
        Assert.Single(_sent);
        foreach (var word in new[] { "Okafor", "metastatic", "paused" })
        {
            Assert.DoesNotContain(word, thrown.ToString(), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(word, _log.Everything, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>An answer of <paramref name="status"/> whose message and body hold <see cref="Patient"/>, as <paramref name="type"/>.</summary>
    private static Exception Unnamed(int status, string type) => type == nameof(HttpRequestException)
        ? new HttpRequestException($"Response status code does not indicate success: {status} ({Patient}).", null, (System.Net.HttpStatusCode)status)
        : status == 0
            ? new ClientResultException(AgentAttemptTests.SdkMessage(status, "invalid_request_error", "", Patient, Patient),
                AgentAttemptTests.FailedWith(0, $$$"""{"error":{"message":"{{{Patient}}}"}}""").GetRawResponse()!, new InvalidOperationException($"Inner: {Patient}."))
            : AgentAttemptTests.FailedWith(status, $$$"""{"error":{"message":"{{{Patient}}}"}}""",
                AgentAttemptTests.SdkMessage(status, "invalid_request_error", "", Patient, Patient));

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

    [Theory]
    [MemberData(nameof(AgentAttemptTests.UnfinishedWithTexts), MemberType = typeof(AgentAttemptTests))]
    public async Task A31Attempt_NeverReadsTheTextOfAnUnfinishedReply(string status, string details, string kind, string text)
    {
        // #1560 ruling 1 (D3): the status is read before the text; an unfinished reply's text is never used, kept or logged
        var stage = "node.unfinished." + Guid.NewGuid().ToString("N");
        var generator = Generator(_ => AgentAttemptTests.ResponseOf(AgentAttemptTests.Members(status, details, AgentAttemptTests.Output(text), usage: Usage)));

        var (attempt, console) = await WithConsoleError(() => generator.TryPromptOnceAsync(stage, "Fictional prompt.", "custom-json", "1", CancellationToken.None));

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, new ConsultTokenUsage(120, 30), null, kind, 200), attempt);
        Assert.Single(_sent);
        Assert.Contains(_log.Entries, e => e.Message.Contains($"ErrorKind={kind}", StringComparison.Ordinal)
            && e.Message.Contains("Status=200", StringComparison.Ordinal));
        foreach (var word in new[] { "Okafor", "metastatic", "plan is to", "sections" })
            Assert.DoesNotContain(word, _log.Everything, StringComparison.Ordinal);
        // the diagnostics line of a reply (its length and digest) is not written for one that is not
        Assert.Contains($"[AgentPrompt] Stage={stage};", console, StringComparison.Ordinal);
        Assert.DoesNotContain($"[AgentResponse] Stage={stage};", console, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A31Attempt_OnAStatusWordTheSdkDoesNotKnow_IsAServerError_WithNoTokens()
    {
        // #1560 ruling 1 (D5): the engine never gets the reply, so it has no tokens; the error is logged by its type only
        // the seam reads the response with the real SDK, which throws there, as the client's own send does
        var generator = Generator(_ => AgentAttemptTests.ResponseOf(Paused));

        var attempt = await generator.TryPromptOnceAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.ServerError, 200), attempt);
        Assert.Single(_sent);
        Assert.Contains(_log.Entries, e => e.Message.Contains("ErrorKind=server-error", StringComparison.Ordinal)
            && e.Message.Contains("Status=200", StringComparison.Ordinal)
            && e.Message.Contains("ExceptionType=System.ArgumentOutOfRangeException", StringComparison.Ordinal));
        Assert.DoesNotContain("paused", _log.Everything, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(AgentAttemptTests.UnknownStatus().Message, _log.Everything, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AStatusWordTheSdkDoesNotKnow_IsRecognised_ThroughTheFoundryClient()
    {
        // D5: the Foundry client's own async send, over a transport that answers 200 with the status "paused": the error it
        // throws keeps its throw site, so the engine knows it
        var options = new Azure.AI.Projects.AIProjectClientOptions
        {
            Transport = new System.ClientModel.Primitives.HttpClientPipelineTransport(new HttpClient(new Answers(
                "{\"id\":\"resp_1\",\"object\":\"response\",\"created_at\":1763301600,\"model\":\"fictional\",\"parallel_tool_calls\":true,\"tool_choice\":\"auto\",\"tools\":[]," + Paused + "}"))),
            RetryPolicy = new System.ClientModel.Primitives.ClientRetryPolicy(0),
        };
        var client = new Azure.AI.Projects.AIProjectClient(new Uri("https://fictional.services.ai.azure.com/api/projects/fictional"), new FixedCredential(), options);

        var failure = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            AgentSectionGenerator.CreateAgentResponseAsync(client.ProjectOpenAIClient, new AgentReference("custom-json", "1"), "Fictional prompt.", CancellationToken.None));

        Assert.True(AgentAttempt.IsUnknownResponseStatus(failure));
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.ServerError, 200),
            AgentAttempt.Of(failure, CancellationToken.None, DateTimeOffset.UtcNow));
    }

    [Fact]
    public async Task ABlockedReply_ReadThroughTheRealClient_IsFiltered()
    {
        // #1560 ruling 2 (D6): the Foundry client's own send keeps Azure's content_filters for the engine to read; a completed
        // reply an entry blocks is filtered, and one an entry only labels is a reply
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Filtered, 200),
            AgentAttempt.OfResponse(await ThroughTheFoundryClient(WithFilters("true"))));
        Assert.Null(AgentAttempt.OfResponse(await ThroughTheFoundryClient(WithFilters("false"))));
    }

    /// <summary>A completed response with text, whose one <c>content_filters</c> entry has <c>blocked</c> <paramref name="blocked"/>.</summary>
    private static string WithFilters(string blocked) => AgentAttemptTests.Members(AgentAttemptTests.Completed, "null",
        AgentAttemptTests.Output("A reply for Dr A. Sample."), $$$"""[{"blocked":{{{blocked}}},"source_type":"completion"}]""");

    /// <summary>The response the Foundry client's own send reads from a transport that answers 200 with <paramref name="members"/>.</summary>
    private static Task<ResponseResult> ThroughTheFoundryClient(string members)
    {
        var options = new Azure.AI.Projects.AIProjectClientOptions
        {
            Transport = new System.ClientModel.Primitives.HttpClientPipelineTransport(new HttpClient(new Answers(
                "{\"id\":\"resp_1\",\"object\":\"response\",\"created_at\":1763301600,\"model\":\"fictional\",\"parallel_tool_calls\":true,\"tool_choice\":\"auto\",\"tools\":[]," + members + "}"))),
            RetryPolicy = new System.ClientModel.Primitives.ClientRetryPolicy(0),
        };
        var client = new Azure.AI.Projects.AIProjectClient(new Uri("https://fictional.services.ai.azure.com/api/projects/fictional"), new FixedCredential(), options);
        return AgentSectionGenerator.CreateAgentResponseAsync(client.ProjectOpenAIClient, new AgentReference("custom-json", "1"), "Fictional prompt.", CancellationToken.None);
    }

    /// <summary>A response whose status is a word the SDK doesn't know.</summary>
    private static readonly string Paused = AgentAttemptTests.Members("\"status\":\"paused\"", "null", AgentAttemptTests.Output(AgentAttemptTests.WholeSentence));

    /// <summary>A handler that answers every request 200 with <paramref name="body"/>.</summary>
    private sealed class Answers(string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json"),
            });
    }

    private sealed class FixedCredential : TokenCredential
    {
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            new("fictional", DateTimeOffset.UtcNow.AddHours(1));

        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            ValueTask.FromResult(GetToken(requestContext, cancellationToken));
    }

    [Fact]
    public async Task SendPromptAsync_ReadsAResponseAsItDoes()
    {
        // 5–30 unchanged: a response incomplete for its length still gives its text to a 5–30 caller
        var generator = Generator(_ => AgentAttemptTests.Response("incomplete", """{"reason":"max_output_tokens"}""",
            AgentAttemptTests.Output(AgentAttemptTests.WholeSentence), Usage));

        var reply = await generator.SendPromptAsync("node.plan", "Fictional prompt.", "custom-json", "1", CancellationToken.None);

        Assert.Equal(AgentAttemptTests.WholeSentence, reply.Text);
        Assert.Equal(new ConsultTokenUsage(120, 30), reply.Tokens);
        Assert.Single(_sent);
    }

    private const string Usage = """{"input_tokens":120,"output_tokens":30,"total_tokens":150,"input_tokens_details":{"cached_tokens":0},"output_tokens_details":{"reasoning_tokens":0}}""";

    /// <summary>
    /// <paramref name="run"/>'s result and what was written to <see cref="Console.Error"/> meanwhile (where the client writes
    /// its prompt and reply diagnostics), by any test: the caller looks only for its own stage.
    /// </summary>
    private static async Task<(T Result, string Console)> WithConsoleError<T>(Func<Task<T>> run)
    {
        var original = Console.Error;
        var captured = new StringWriter();
        Console.SetError(TextWriter.Synchronized(captured));
        try
        {
            var result = await run();
            return (result, captured.ToString());
        }
        finally
        {
            Console.SetError(original);
        }
    }

    private AgentSectionGenerator Generator(Func<AgentReference, ResponseResult> answer) =>
        new(_log, Substitute.For<TokenCredential>(), (reference, _, _) =>
        {
            _sent.Add(reference);
            return Task.FromResult(answer(reference));
        });
}
