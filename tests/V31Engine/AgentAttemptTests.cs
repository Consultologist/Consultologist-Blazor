#pragma warning disable OPENAI001
using System.ClientModel;
using System.ClientModel.Primitives;
using Consultologist.Api.Agents;
using Consultologist.PackageFormat.V31.Run;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1503 (specVersion 31, area 06; part 09 § 3.4; D7): how one attempt of an agent call ends, from what the SDK throws: a 429
/// is throttled, with the response's <c>retry-after-ms</c> or <c>retry-after</c>; #1556 ruling 3 (D6, D8, D14): every other
/// answer of the service is a service failure of its kind, with its HTTP status, read from the status and a 400's
/// <c>error.code</c> only, and a 200 the content filter ended is <c>filtered</c>; what is not the service's answer, and the
/// host's own cancellation, propagate as today. And the back-off when the service names no wait.
/// </summary>
public class AgentAttemptTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 16, 14, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A429_IsThrottled_WithItsRetryAfterMs()
    {
        var attempt = AgentAttempt.Of(Failed(429, ("retry-after-ms", "1500"), ("retry-after", "9")), CancellationToken.None, Now);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.Throttled, null, null, 1500, null, 429), attempt);
    }

    [Fact]
    public void A429_IsThrottled_WithItsRetryAfter_InSecondsOrAsADate()
    {
        Assert.Equal(2000, AgentAttempt.Of(Failed(429, ("retry-after", "2")), CancellationToken.None, Now)!.RetryAfterMilliseconds);
        Assert.Equal(30_000, AgentAttempt.Of(Failed(429, ("retry-after", Now.AddSeconds(30).ToString("R"))), CancellationToken.None, Now)!.RetryAfterMilliseconds);
    }

    [Fact]
    public void A429_WithNoWait_IsThrottled_WithNone()
    {
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.Throttled, null, null, null, null, 429), AgentAttempt.Of(Failed(429), CancellationToken.None, Now));
    }

    [Theory]
    [InlineData(429, null, "throttled", null)]
    [InlineData(500, null, "service", "server-error")]
    [InlineData(503, null, "service", "server-error")]
    [InlineData(401, null, "service", "access")]
    [InlineData(403, null, "service", "access")]
    [InlineData(404, null, "service", "not-found")]
    [InlineData(400, "content_filter", "service", "filtered")]
    [InlineData(400, "context_length_exceeded", "service", "too-long")]
    [InlineData(400, "invalid_prompt", "service", "rejected")]
    [InlineData(400, null, "service", "rejected")]
    [InlineData(408, null, "service", "rejected")]
    [InlineData(409, null, "service", "rejected")]
    [InlineData(422, null, "service", "rejected")]
    [InlineData(425, null, "service", "rejected")]
    public void EachCause_IsItsKind_WithItsStatus(int status, string? code, string kind, string? errorKind)
    {
        // #1556 ruling 3 (D6, D14): the ruling's table row by row; only the status and a code of the fixed list are read
        var failure = code == null ? Failed(status) : FailedWith(status, $$$"""{"error":{"code":"{{{code}}}","message":"Fictional."}}""");

        var attempt = AgentAttempt.Of(failure, CancellationToken.None, Now)!;

        Assert.Equal(kind == "throttled" ? AgentOutcomeKind.Throttled : AgentOutcomeKind.ServiceFailure, attempt.Kind);
        Assert.Equal(errorKind, attempt.ErrorKind);
        Assert.Equal(status, attempt.Status);
        Assert.Null(attempt.Text);
    }

    [Fact]
    public void ATimeOutAndNoConnection_HaveNoStatus()
    {
        var timedOut = new TaskCanceledException("The operation was cancelled because it exceeded the configured timeout.", new TimeoutException());
        var refused = new HttpRequestException("Connection refused");

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, "timeout", null), AgentAttempt.Of(timedOut, CancellationToken.None, Now));
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, "connection", null), AgentAttempt.Of(refused, CancellationToken.None, Now));
    }

    [Theory]
    [InlineData("this is not JSON")]
    [InlineData("")]
    [InlineData("""{"error":{"code":400,"message":"Fictional."}}""")]
    [InlineData("""{"error":{"code":{"value":"content_filter"}}}""")]
    [InlineData("""{"error":"content_filter"}""")]
    [InlineData("""{"code":"content_filter"}""")]
    [InlineData("""["content_filter"]""")]
    [InlineData("""{"error":{"code":"content_filter""")]
    public void AFourHundredWhoseBodyIsNotWhatIsExpected_IsRejected(string body)
    {
        // Review Focus 2: no exception, and nothing of the body kept
        var attempt = AgentAttempt.Of(FailedWith(400, body), CancellationToken.None, Now);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, "rejected", 400), attempt);
    }

    [Fact]
    public void OnlyTheStatusAndTheCodeAreRead()
    {
        const string patient = "Margaret Okafor, 61, has metastatic disease";
        var failure = FailedWith(400, $$$"""{"error":{"code":"{{{patient}}}","message":"{{{patient}}} (fictional)","param":"{{{patient}}}","type":"invalid_request_error"}}""",
            SdkMessage(400, "invalid_request_error", patient, patient, $"{patient} (fictional)"), ("x-ms-detail", patient));
        // the exception itself holds the text, as the SDK's does: the test can bite
        Assert.Contains("Okafor", failure.ToString(), StringComparison.Ordinal);

        var attempt = AgentAttempt.Of(failure, CancellationToken.None, Now)!;

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, "rejected", 400), attempt);
        var serialised = System.Text.Json.JsonSerializer.Serialize(attempt);
        foreach (var word in new[] { "Margaret", "Okafor", "61", "metastatic", "disease" })
            Assert.DoesNotContain(word, serialised, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("""[{"type":"message","id":"msg_1","status":"incomplete","role":"assistant","content":[{"type":"output_text","text":"A partial reply for Dr A. Sample.","annotations":[]}]}]""")]
    [InlineData("[]")]
    public void AResponseTheFilterEnded_IsFiltered_NeverAnEmptyReply(string output)
    {
        // D8: HTTP 200, status incomplete, incomplete_details.reason content_filter: filtered, whatever text it holds
        var attempt = AgentAttempt.OfResponse(Response("incomplete", """{"reason":"content_filter"}""", output));

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, "filtered", 200), attempt);
    }

    [Fact]
    public void AResponseCompleted_OrIncompleteForItsLength_IsReadAsToday()
    {
        const string output = """[{"type":"message","id":"msg_1","status":"completed","role":"assistant","content":[{"type":"output_text","text":"A reply for Dr A. Sample.","annotations":[]}]}]""";

        Assert.Null(AgentAttempt.OfResponse(Response("completed", "null", output)));
        Assert.Null(AgentAttempt.OfResponse(Response("incomplete", """{"reason":"max_output_tokens"}""", output)));
    }

    [Fact]
    public void ATimeOut_IsAServiceFailure_Timeout()
    {
        var timedOut = new TaskCanceledException("The operation was cancelled because it exceeded the configured timeout.", new TimeoutException());

        Assert.Equal("timeout", AgentAttempt.Of(timedOut, CancellationToken.None, Now)!.ErrorKind);
        Assert.Equal(AgentOutcomeKind.ServiceFailure, AgentAttempt.Of(timedOut, CancellationToken.None, Now)!.Kind);
    }

    [Fact]
    public void NoConnection_IsAServiceFailure_Connection()
    {
        var refused = new HttpRequestException("Connection refused");

        Assert.Equal("connection", AgentAttempt.Of(refused, CancellationToken.None, Now)!.ErrorKind);
        // as System.ClientModel's transport wraps it
        Assert.Equal("connection", AgentAttempt.Of(new ClientResultException(refused.Message, null, refused), CancellationToken.None, Now)!.ErrorKind);
    }

    [Fact]
    public void AnythingElse_AndTheHostsOwnCancellation_Propagate()
    {
        // a status that is neither 4xx nor 5xx, and a ClientResultException with no response and nothing inside it
        Assert.Null(AgentAttempt.Of(Failed(302), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new ClientResultException("Fictional.", null, null), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new InvalidOperationException("Azure AI configuration missing"), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new HttpRequestException("Forbidden", null, System.Net.HttpStatusCode.Forbidden), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new TaskCanceledException(), new CancellationToken(canceled: true), Now));
    }

    [Fact]
    public void AnEmptyReply_IsACompletedAttempt_WithEmptyText()
    {
        // model output, never an engine fault: the runner's validation, failIfEmpty and onInvalid decide it
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.Completed, "", null, null, null),
            AgentAttempt.Of(new InvalidOperationException("No assistant response found"), CancellationToken.None, Now));
        // only that exception: not another type with the message, not one wrapping another failure, not the host's cancellation
        Assert.Null(AgentAttempt.Of(new ObjectDisposedException("No assistant response found"), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new InvalidOperationException("No assistant response found", new IOException()), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new InvalidOperationException("No assistant response found"), new CancellationToken(canceled: true), Now));
    }

    [Fact]
    public void TheEmptyReplyMessage_IsTheOneSendPromptAsyncThrows()
    {
        // SendPromptAsync is unchanged for 5-30 and marks the case only by this message: pinned to its source
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Consultologist.sln")))
            dir = dir.Parent;
        var source = File.ReadAllText(Path.Combine(dir!.FullName, "src", "Consultologist.Api", "Agents", "AgentSectionGenerator.cs"));

        Assert.Contains($"throw new InvalidOperationException(\"{AgentAttempt.EmptyReplyMessage}\");", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheBackoff_StartsAt5Seconds_Doubles_IsCappedAt60_WithUpTo20PercentJitter()
    {
        Assert.Equal(5000, AgentBackoff.Wait(1, 0));
        Assert.Equal(5999, AgentBackoff.Wait(1, 0.9999));
        Assert.Equal(10_000, AgentBackoff.Wait(2, 0));
        Assert.Equal(20_000, AgentBackoff.Wait(3, 0));
        Assert.Equal(40_000, AgentBackoff.Wait(4, 0));
        Assert.Equal(60_000, AgentBackoff.Wait(5, 0));
        Assert.Equal(60_000, AgentBackoff.Wait(500, 0));
        Assert.Equal(72_000, AgentBackoff.Wait(500, 1));
    }

    /// <summary>What the SDK throws for a response of <paramref name="status"/> with <paramref name="headers"/>.</summary>
    internal static ClientResultException Failed(int status, params (string Name, string Value)[] headers) =>
        new(new FakeResponse(status, "", headers));

    /// <summary>
    /// What the SDK throws for a response of <paramref name="status"/> whose body is <paramref name="body"/>; with
    /// <paramref name="message"/> as its message when given (the OpenAI SDK's carries the service's text: see
    /// <see cref="SdkMessage"/>), else System.ClientModel's own, which holds only the status.
    /// </summary>
    internal static ClientResultException FailedWith(int status, string body, string? message = null, params (string Name, string Value)[] headers) =>
        message == null ? new(new FakeResponse(status, body, headers)) : new(message, new FakeResponse(status, body, headers));

    /// <summary>
    /// The message the OpenAI SDK gives the exception for a failed answer, in its format: the status, the error's type and
    /// code, its <c>param</c> and its <c>message</c> — the service's own words, as a leak test must have them.
    /// </summary>
    internal static string SdkMessage(int status, string type, string code, string param, string message) =>
        $"HTTP {status} ({type}: {code})\n\nParameter: {param}\n\n{message}";

    /// <summary>
    /// A response with HTTP 200 as the SDK reads it from JSON: its <c>status</c>, <c>incomplete_details</c>, <c>output</c>
    /// and, when given, <c>usage</c>.
    /// </summary>
    internal static OpenAI.Responses.ResponseResult Response(string status, string incompleteDetails, string output, string? usage = null) =>
        ModelReaderWriter.Read<OpenAI.Responses.ResponseResult>(BinaryData.FromString(
            $$$"""{"id":"resp_1","object":"response","created_at":1763301600,"status":"{{{status}}}","incomplete_details":{{{incompleteDetails}}},"model":"fictional","output":{{{output}}},"parallel_tool_calls":true,"tool_choice":"auto","tools":[]{{{(usage == null ? "" : ",\"usage\":" + usage)}}}}"""))!;

    private sealed class FakeResponse(int status, string body, (string Name, string Value)[] headers) : PipelineResponse
    {
        public override int Status => status;

        public override string ReasonPhrase => "Fictional";

        public override Stream? ContentStream { get; set; }

        public override BinaryData Content => BinaryData.FromString(body);

        protected override PipelineResponseHeaders HeadersCore => new FakeHeaders(headers);

        public override BinaryData BufferContent(CancellationToken cancellationToken = default) => Content;

        public override ValueTask<BinaryData> BufferContentAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Content);

        public override void Dispose()
        {
        }
    }

    private sealed class FakeHeaders((string Name, string Value)[] headers) : PipelineResponseHeaders
    {
        public override bool TryGetValue(string name, out string? value)
        {
            value = headers.Where(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)).Select(h => h.Value).FirstOrDefault();
            return value != null;
        }

        public override bool TryGetValues(string name, out IEnumerable<string>? values)
        {
            var found = headers.Where(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)).Select(h => h.Value).ToList();
            values = found.Count > 0 ? found : null;
            return found.Count > 0;
        }

        public override IEnumerator<KeyValuePair<string, string>> GetEnumerator() =>
            headers.Select(h => KeyValuePair.Create(h.Name, h.Value)).GetEnumerator();
    }
}
