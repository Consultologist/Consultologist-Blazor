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
/// <c>error.code</c> only; #1560 rulings 1 and 2 (D3, D5, D6): a 200 is a reply only when its status is <c>completed</c>
/// and no <c>content_filters</c> entry blocks it, else <c>filtered</c>, <c>cut-off</c> or <c>server-error</c>, read before its
/// text; what is not the service's answer, and the host's own cancellation, propagate. And the back-off when the service
/// names no wait.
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
    [InlineData(408, null, "service", "timeout")]
    [InlineData(409, null, "service", "rejected")]
    [InlineData(413, null, "service", "rejected")]
    [InlineData(422, null, "service", "rejected")]
    [InlineData(425, null, "service", "rejected")]
    public void EachCause_IsItsKind_WithItsStatus(int status, string? code, string kind, string? errorKind)
    {
        // #1556 ruling 3 (D6, D14): the ruling's table row by row; only the status and a code of the fixed list are read.
        // #1560 ruling 3 (D7): a 408 is a time-out, with its status; 409, 413 and 425 are rejected
        var failure = code == null ? Failed(status) : FailedWith(status, $$$"""{"error":{"code":"{{{code}}}","message":"Fictional."}}""");

        var attempt = AgentAttempt.Of(failure, CancellationToken.None, Now)!;

        Assert.Equal(kind == "throttled" ? AgentOutcomeKind.Throttled : AgentOutcomeKind.ServiceFailure, attempt.Kind);
        Assert.Equal(errorKind, attempt.ErrorKind);
        Assert.Equal(status, attempt.Status);
        Assert.Null(attempt.Text);
    }

    [Fact]
    public void A408_IsATimeOut_WithItsStatus_AndNoWait_EvenWithARetryAfter()
    {
        // #1560 ruling 3 (D7): no header is read for a 408's wait; the activity's back-off applies, as for a time-out
        var attempt = AgentAttempt.Of(Failed(408, ("retry-after-ms", "1500"), ("retry-after", "9")), CancellationToken.None, Now);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Timeout, 408), attempt);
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

    [Theory]
    [MemberData(nameof(TableWithTexts))]
    public void EachResponse_IsReadByItsStatus_BeforeItsText(string status, string details, string? kind, string text)
    {
        // #1560 ruling 1 (D3): the ruling's table row by row, each with each partial text: only a completed response is a
        // reply; any other is its kind, with status 200 and no text
        var attempt = AgentAttempt.OfResponse(ResponseOf(Members(status, details, Output(text))));

        if (kind == null)
            Assert.Null(attempt);
        else
            Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, kind, 200), attempt);
    }

    [Theory]
    [MemberData(nameof(EveryStatus))]
    public void ABlockedReply_IsFiltered_WhateverItsStatus(string status, string details)
    {
        // #1560 ruling 2 (D3, D6): a content_filters entry with blocked: true is checked first
        const string blocked = """[{"blocked":true,"source_type":"completion","content_filter_results":{"violence":{"filtered":true,"severity":"high"}}}]""";

        var attempt = AgentAttempt.OfResponse(ResponseOf(Members(status, details, Output(WholeSentence), blocked)));

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Filtered, 200), attempt);
    }

    [Fact]
    public void SeveralEntries_OneBlocked_IsFiltered()
    {
        var attempt = AgentAttempt.OfResponse(ResponseOf(Members(Completed, "null", Output(WholeSentence),
            """[{"blocked":false,"source_type":"prompt"},{"blocked":true}]""")));

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.Filtered, 200), attempt);
    }

    [Fact]
    public void ALabelledResult_IsNotABlock()
    {
        // Review Focus 1: in annotation mode an entry labels the text and blocked stays false; the response is judged by its status
        const string labelled = """[{"blocked":false,"source_type":"prompt","content_filter_results":{"self_harm":{"filtered":true,"severity":"medium"}}},{"blocked":false,"source_type":"completion","content_filter_results":{"violence":{"filtered":true,"severity":"low"}}}]""";

        Assert.Null(AgentAttempt.OfResponse(ResponseOf(Members(Completed, "null", Output(WholeSentence), labelled))));
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.ServerError, 200),
            AgentAttempt.OfResponse(ResponseOf(Members("\"status\":\"failed\"", "null", Output(WholeSentence), labelled))));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("null")]
    [InlineData("\"x\"")]
    [InlineData("""{"blocked":true}""")]
    [InlineData("""[{"blocked":"true"}]""")]
    [InlineData("""[7,null,"blocked"]""")]
    [InlineData("""[{"blocked":1}]""")]
    public void AContentFiltersNotInTheDocumentedForm_IsNotABlock(string? contentFilters)
    {
        // Review Focus 2 (D6): no exception, not a block; the response is judged by its status
        Assert.Null(AgentAttempt.OfResponse(ResponseOf(Members(Completed, "null", Output(WholeSentence), contentFilters))));
        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.ServerError, 200),
            AgentAttempt.OfResponse(ResponseOf(Members("\"status\":\"failed\"", "null", Output(WholeSentence), contentFilters))));
    }

    [Fact]
    public void AStatusWordTheSdkDoesNotKnow_IsAServerError()
    {
        // #1560 ruling 1 (D5): the SDK throws while it reads the status, so there is no reply and no tokens
        var failure = UnknownStatus();

        var attempt = AgentAttempt.Of(failure, CancellationToken.None, Now);

        Assert.Equal(new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, null, ModelFailureKinds.ServerError, 200), attempt);
        Assert.DoesNotContain("paused", System.Text.Json.JsonSerializer.Serialize(attempt), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AnyOtherArgumentOutOfRange_Propagates()
    {
        // D5: only the SDK's error on the response's own status; an output item's unknown status is another error
        var itemStatus = Assert.Throws<ArgumentOutOfRangeException>(() => ResponseOf(Members(Completed, "null",
            """[{"type":"message","id":"msg_1","status":"odd","role":"assistant","content":[]}]""")));
        Assert.Null(AgentAttempt.Of(itemStatus, CancellationToken.None, Now));
        // one thrown by our own code, with the same words
        Assert.Null(AgentAttempt.Of(new ArgumentOutOfRangeException("value", "paused", "Unknown ResponseStatus value."), CancellationToken.None, Now));
        // the SDK's error, wrapped as an inner exception
        var real = UnknownStatus();
        Assert.Null(AgentAttempt.Of(new InvalidOperationException("Fictional.", real), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new ArgumentOutOfRangeException("Fictional.", real), CancellationToken.None, Now));
        Assert.Null(AgentAttempt.Of(new ClientResultException("Fictional.", null, real), CancellationToken.None, Now));
    }

    [Fact]
    public void AnUnknownStatusWord_WhileTheHostCancels_Propagates()
    {
        // Review Focus 4: the host's cancellation wins
        Assert.Null(AgentAttempt.Of(UnknownStatus(), new CancellationToken(canceled: true), Now));
    }

    [Fact]
    public void TheUnknownStatusWord_IsRecognisedByItsThrowSite()
    {
        // D5: the type, no inner exception, and the SDK's method that read the status
        var failure = UnknownStatus();

        Assert.True(AgentAttempt.IsUnknownResponseStatus(failure));
        Assert.Equal("ToResponseStatus", failure.TargetSite!.Name);
        Assert.Equal("OpenAI.Responses.ResponseStatusExtensions", failure.TargetSite.DeclaringType!.FullName);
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
        ResponseOf(Members($"\"status\":\"{status}\"", incompleteDetails, output, usage: usage));

    /// <summary>
    /// #1560 ruling 1: a response with HTTP 200 as the SDK reads it from JSON, with <paramref name="members"/> (its
    /// <c>status</c>, <c>incomplete_details</c>, <c>output</c>, <c>content_filters</c>, <c>usage</c>: see <see cref="Members"/>)
    /// beside the members every response has.
    /// </summary>
    internal static OpenAI.Responses.ResponseResult ResponseOf(string members) =>
        ModelReaderWriter.Read<OpenAI.Responses.ResponseResult>(BinaryData.FromString(
            $$$"""{"id":"resp_1","object":"response","created_at":1763301600,"model":"fictional","parallel_tool_calls":true,"tool_choice":"auto","tools":[],{{{members}}}}"""))!;

    /// <summary>
    /// A response's members: <paramref name="status"/> as written (<c>"status":"completed"</c>, <c>"status":null</c>, or empty
    /// for none), its <c>incomplete_details</c>, its <c>output</c>, and its <c>content_filters</c> and <c>usage</c> when given.
    /// </summary>
    internal static string Members(string status, string details, string output, string? contentFilters = null, string? usage = null) =>
        string.Join(",", new[]
        {
            status, $"\"incomplete_details\":{details}", $"\"output\":{output}",
            contentFilters == null ? "" : $"\"content_filters\":{contentFilters}", usage == null ? "" : $"\"usage\":{usage}",
        }.Where(m => m.Length > 0));

    /// <summary>A response's <c>output</c>: none for empty <paramref name="text"/>, else one message holding it.</summary>
    internal static string Output(string text) => text.Length == 0
        ? "[]"
        : $$$"""[{"type":"message","id":"msg_1","status":"incomplete","role":"assistant","content":[{"type":"output_text","text":{{{System.Text.Json.JsonSerializer.Serialize(text)}}},"annotations":[]}]}]""";

    /// <summary>What <c>status</c> says of a completed response.</summary>
    internal const string Completed = "\"status\":\"completed\"";

    /// <summary>#1560 ruling 1's partial text that is valid on its own: a whole sentence.</summary>
    internal const string WholeSentence = "Margaret Okafor has metastatic disease.";

    /// <summary>#1560 ruling 1's partial text that is complete JSON, valid for <c>section_plan</c>.</summary>
    internal const string SectionPlanJson = """{"sections":[{"title":"Margaret Okafor has metastatic disease.","kind":"narrative"}]}""";

    /// <summary>#1560 ruling 1's partial text that is complete JSON, valid for <c>judgement</c>.</summary>
    internal const string JudgementJson = """{"answer":true,"reason":"Margaret Okafor has metastatic disease."}""";

    /// <summary>#1560 ruling 1: the text an unfinished reply may hold: none; a fragment; a whole sentence; complete JSON.</summary>
    internal static readonly string[] PartialTexts = ["", "Margaret Okafor's plan is to", WholeSentence, SectionPlanJson];

    /// <summary>
    /// #1560 ruling 1 (D3): the ruling's table, row by row: the response's <c>status</c> member, its
    /// <c>incomplete_details</c>, and the kind (null: a reply).
    /// </summary>
    internal static readonly (string Status, string Details, string? Kind)[] Table =
    [
        (Completed, "null", null),
        ("\"status\":\"incomplete\"", """{"reason":"max_output_tokens"}""", ModelFailureKinds.CutOff),
        ("\"status\":\"incomplete\"", """{"reason":"content_filter"}""", ModelFailureKinds.Filtered),
        ("\"status\":\"incomplete\"", """{"reason":"other"}""", ModelFailureKinds.ServerError),
        ("\"status\":\"incomplete\"", "null", ModelFailureKinds.ServerError),
        ("\"status\":\"failed\"", "null", ModelFailureKinds.ServerError),
        ("\"status\":\"cancelled\"", "null", ModelFailureKinds.ServerError),
        ("\"status\":\"queued\"", "null", ModelFailureKinds.ServerError),
        ("\"status\":\"in_progress\"", "null", ModelFailureKinds.ServerError),
        ("", "null", ModelFailureKinds.ServerError),
        ("\"status\":null", "null", ModelFailureKinds.ServerError),
    ];

    public static TheoryData<string, string, string?, string> TableWithTexts()
    {
        var data = new TheoryData<string, string, string?, string>();
        foreach (var (status, details, kind) in Table)
            foreach (var text in PartialTexts)
                data.Add(status, details, kind, text);
        return data;
    }

    /// <summary>The table's rows that are not a reply, each with each partial text.</summary>
    public static TheoryData<string, string, string, string> UnfinishedWithTexts()
    {
        var data = new TheoryData<string, string, string, string>();
        foreach (var (status, details, kind) in Table.Where(row => row.Kind != null))
            foreach (var text in PartialTexts)
                data.Add(status, details, kind!, text);
        return data;
    }

    /// <summary>#1560 ruling 2: a response of each status the engine can read: completed, incomplete with each reason, failed, none, null.</summary>
    public static TheoryData<string, string> EveryStatus() => new()
    {
        { Completed, "null" },
        { "\"status\":\"incomplete\"", """{"reason":"max_output_tokens"}""" },
        { "\"status\":\"incomplete\"", """{"reason":"content_filter"}""" },
        { "\"status\":\"incomplete\"", """{"reason":"other"}""" },
        { "\"status\":\"incomplete\"", "null" },
        { "\"status\":\"failed\"", "null" },
        { "", "null" },
        { "\"status\":null", "null" },
    };

    /// <summary>
    /// #1560 ruling 1 (D5): what the real SDK throws reading a response whose status is a word it doesn't know
    /// (<c>paused</c>), caught.
    /// </summary>
    internal static ArgumentOutOfRangeException UnknownStatus() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ResponseOf(Members("\"status\":\"paused\"", "null", "[]")));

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
