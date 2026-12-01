using System.ClientModel;
using System.ClientModel.Primitives;
using System.Globalization;
using System.Text.Json;
using Consultologist.Api.Models;
using Consultologist.PackageFormat.V31.Run;
using OpenAI.Responses;

namespace Consultologist.Api.Agents;

/// <summary>
/// #1503 (specVersion 31, area 06; part 09 § 3.4; D7): how one attempt of an agent call ended: the reply and its tokens; or
/// a 429 (<see cref="AgentOutcomeKind.Throttled"/>) or another service failure, with the wait the service asked for in
/// milliseconds when it named one, the failure's kind (#1556 ruling 3, D6: a word of <see cref="ModelFailureKinds"/>) and
/// the answer's HTTP <paramref name="Status"/> (null when there was no response), never its content.
/// </summary>
public sealed record AgentAttempt(AgentOutcomeKind Kind, string? Text, ConsultTokenUsage? Tokens, int? RetryAfterMilliseconds, string? ErrorKind, int? Status = null)
{
    /// <summary>
    /// #1556 ruling 3 (Step 1's reading): the codes a 400 carries in its body's <c>error.code</c> that name a cause, matched
    /// exactly; any other code, or none, is <c>rejected</c>. <c>content_filter</c>: the troubleshooting page, the content-filter
    /// page and the Responses how-to; <c>context_length_exceeded</c>: the Responses API's 400 for an input over the model's
    /// context window, as Microsoft Q&amp;A shows it.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> CodesOf400 = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["content_filter"] = ModelFailureKinds.Filtered,
        ["context_length_exceeded"] = ModelFailureKinds.TooLong,
    };

    /// <summary>
    /// The attempt <paramref name="failure"/> ends, or null when it is the host's own cancellation (of
    /// <paramref name="cancellation"/>) or not the model service's answer (it then propagates, as it does today). #1556 ruling 3:
    /// HTTP 429 is throttled, with the response's <c>retry-after-ms</c> or else its <c>retry-after</c> (seconds, or an HTTP date
    /// from <paramref name="now"/>); a 5xx response is <c>server-error</c>, with the same wait; a 401 or a 403 is
    /// <c>access</c>; a 404 <c>not-found</c>; a 400 is <c>filtered</c> or <c>too-long</c> when its <c>error.code</c> is one of
    /// <see cref="CodesOf400"/>, else <c>rejected</c>; #1560 ruling 3 (D7): a 408 is <c>timeout</c>, with no wait read; any
    /// other 4xx is <c>rejected</c> (409, 413 and 425 too). Each carries its HTTP status; only the status and that code are
    /// read, never the message, the body or a header but the wait. A time-out (a cancellation not of
    /// <paramref name="cancellation"/>) is <c>timeout</c> and no connection (an <see cref="HttpRequestException"/> with no
    /// status, bare or as the SDK wraps it) <c>connection</c>, with no status. An answer with a status the table doesn't
    /// name (1xx, 3xx, above 599) is null here: the attempt throws <see cref="ModelServiceAnswerException"/> in its place.
    /// #1560 ruling 1 (D5): the SDK's error on a response status it doesn't know (<see cref="IsUnknownResponseStatus"/>, and
    /// only that error, never wrapped) is <c>server-error</c>, status 200, with no tokens. An empty reply
    /// (<see cref="IsEmptyReply"/>) is not a failure: it is <see cref="EmptyReply"/>, a completed attempt with empty text,
    /// which the runner validates as it validates any reply.
    /// </summary>
    public static AgentAttempt? Of(Exception failure, CancellationToken cancellation, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(failure);
        if (cancellation.IsCancellationRequested)
            return null;
        if (IsEmptyReply(failure))
            return EmptyReply;

        switch (failure)
        {
            case ClientResultException { Status: 429 } throttled:
                return new AgentAttempt(AgentOutcomeKind.Throttled, null, null, RetryAfter(throttled.GetRawResponse(), now), null, 429);
            case ClientResultException { Status: >= 500 and <= 599 } failed:
                return new AgentAttempt(AgentOutcomeKind.ServiceFailure, null, null, RetryAfter(failed.GetRawResponse(), now), ModelFailureKinds.ServerError, failed.Status);
            case ClientResultException { Status: 401 or 403 } refused:
                return Failure(ModelFailureKinds.Access, refused.Status);
            case ClientResultException { Status: 404 }:
                return Failure(ModelFailureKinds.NotFound, 404);
            case ClientResultException { Status: 408 }:
                // #1560 ruling 3 (D7): the service timed out; no header is read for the wait, so the activity's back-off applies
                return Failure(ModelFailureKinds.Timeout, 408);
            case ClientResultException { Status: 400 } bad:
                return Failure(CodeOf(bad.GetRawResponse()) is { } code && CodesOf400.TryGetValue(code, out var kind) ? kind : ModelFailureKinds.Rejected, 400);
            case ClientResultException { Status: >= 400 and <= 499 } other:
                return Failure(ModelFailureKinds.Rejected, other.Status);
            case ClientResultException { Status: 0 } wrapped when wrapped.InnerException is { } inner && !IsUnknownResponseStatus(inner):
                return Of(inner, cancellation, now);
            case HttpRequestException { StatusCode: null }:
                return Failure(ModelFailureKinds.Connection, null);
            case OperationCanceledException or TimeoutException:
                return Failure(ModelFailureKinds.Timeout, null);
            case ArgumentOutOfRangeException when IsUnknownResponseStatus(failure):
                // #1560 ruling 1 (D5): the engine never got the reply, so there are no tokens
                return Failure(ModelFailureKinds.ServerError, 200);
            default:
                return null;
        }
    }

    /// <summary>
    /// #1560 rulings 1 and 2 (D3): the attempt a response with HTTP 200 ends, when it is not a reply, read before any of its
    /// text, the first that holds: any <c>content_filters</c> entry that blocks it (<see cref="IsBlocked"/>) is
    /// <c>filtered</c>, whatever its status; status <c>completed</c> is a reply (null); <c>incomplete</c> for
    /// <c>max_output_tokens</c> is <c>cut-off</c>, and for <c>content_filter</c> <c>filtered</c>; anything else
    /// (<c>failed</c>, <c>cancelled</c>, <c>queued</c>, <c>in_progress</c>, no status or a null one, <c>incomplete</c> for
    /// another reason or none) is <c>server-error</c>. Each has status 200; only the status, the reason and each entry's
    /// <c>blocked</c> are read, never <c>output</c>.
    /// </summary>
    internal static AgentAttempt? OfResponse(ResponseResult response)
    {
        ArgumentNullException.ThrowIfNull(response);
        if (IsBlocked(response))
            return Failure(ModelFailureKinds.Filtered, 200);
        if (response.Status == ResponseStatus.Completed)
            return null;
        if (response.Status == ResponseStatus.Incomplete)
        {
            var reason = response.IncompleteStatusDetails?.Reason;
            if (reason == ResponseIncompleteStatusReason.MaxOutputTokens)
                return Failure(ModelFailureKinds.CutOff, 200);
            if (reason == ResponseIncompleteStatusReason.ContentFilter)
                return Failure(ModelFailureKinds.Filtered, 200);
        }

        return Failure(ModelFailureKinds.ServerError, 200);
    }

    /// <summary>
    /// #1560 ruling 2 (D6): whether the response's <c>content_filters</c> is an array holding an object whose
    /// <c>blocked</c> is the JSON value <c>true</c>. Nothing else of an entry is read. A member that is missing or not in that
    /// form (<c>null</c>, a string, an object, entries that are not objects, <c>blocked</c> as a string or a number), or that
    /// cannot be read, is not a block, and the response is judged by its status.
    /// </summary>
    private static bool IsBlocked(ResponseResult response)
    {
        try
        {
            // the SDK has no property for Azure's content_filters; its patch holds the member as the service sent it
#pragma warning disable SCME0001 // Patch is marked for evaluation; a change to it fails this class's tests
            if (!response.Patch.TryGetJson("$.content_filters"u8, out var json))
                return false;
#pragma warning restore SCME0001
            using var filters = JsonDocument.Parse(json);
            return filters.RootElement.ValueKind == JsonValueKind.Array
                   && filters.RootElement.EnumerateArray().Any(entry => entry.ValueKind == JsonValueKind.Object
                       && entry.TryGetProperty("blocked", out var blocked) && blocked.ValueKind == JsonValueKind.True);
        }
        catch (Exception)
        {
            // not in the documented form: not a block
            return false;
        }
    }

    /// <summary>
    /// #1560 ruling 1 (D5): whether <paramref name="failure"/> is the SDK's error on a response whose status is a word it
    /// doesn't know, told by where it was thrown, never by its message: exactly an <see cref="ArgumentOutOfRangeException"/>,
    /// with no inner exception, thrown by <c>OpenAI.Responses.ResponseStatusExtensions.ToResponseStatus</c> in the SDK's
    /// assembly. Any other (an output item's unknown status, one of our own, one wrapped, one with no throw site) is not.
    /// Its message, <c>ParamName</c> and <c>ActualValue</c> are never read.
    /// </summary>
    internal static bool IsUnknownResponseStatus(Exception failure) =>
        failure.GetType() == typeof(ArgumentOutOfRangeException)
        && failure.InnerException == null
        && failure.TargetSite is { Name: "ToResponseStatus", DeclaringType: { } site }
        && string.Equals(site.FullName, "OpenAI.Responses.ResponseStatusExtensions", StringComparison.Ordinal)
        && site.Assembly == typeof(ResponseResult).Assembly;

    /// <summary>
    /// An empty reply, as a completed attempt with empty text: model output, which the runner's format validation,
    /// <c>failIfEmpty</c> and <c>onInvalid</c> decide, never an engine fault ("never throw on model output").
    /// </summary>
    public static AgentAttempt EmptyReply { get; } = new(AgentOutcomeKind.Completed, "", null, null, null);

    /// <summary>
    /// What <see cref="AgentSectionGenerator.SendPromptAsync"/> throws when the response carries no assistant text. It throws a
    /// bare <see cref="InvalidOperationException"/> with this message and nothing else marks the case, so, with
    /// <c>SendPromptAsync</c> left unchanged for 5–30, the message is matched exactly (a test pins it to that method's source).
    /// </summary>
    internal const string EmptyReplyMessage = "No assistant response found";

    /// <summary>Whether <paramref name="failure"/> is <see cref="AgentSectionGenerator.SendPromptAsync"/>'s empty reply.</summary>
    internal static bool IsEmptyReply(Exception failure) =>
        failure.GetType() == typeof(InvalidOperationException)
        && failure.InnerException == null
        && string.Equals(failure.Message, EmptyReplyMessage, StringComparison.Ordinal);

    private static AgentAttempt Failure(string kind, int? status) => new(AgentOutcomeKind.ServiceFailure, null, null, null, kind, status);

    /// <summary>
    /// The <c>error.code</c> of <paramref name="response"/>'s body when it is a string, else null: a body that is empty, not
    /// JSON, or of another shape has none, and reading it never throws. The code is only matched against
    /// <see cref="CodesOf400"/>; nothing of the body is kept.
    /// </summary>
    private static string? CodeOf(PipelineResponse? response)
    {
        try
        {
            if (response?.Content is not { } content || content.ToMemory().IsEmpty)
                return null;
            using var body = JsonDocument.Parse(content.ToMemory());
            return body.RootElement.ValueKind == JsonValueKind.Object
                   && body.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object
                   && error.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.String
                ? code.GetString()
                : null;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            // not JSON, or a body the transport did not buffer: no code, so rejected
            return null;
        }
    }

    /// <summary>The wait the response names, in milliseconds: <c>retry-after-ms</c>, else <c>retry-after</c>; null for none or one unreadable.</summary>
    private static int? RetryAfter(PipelineResponse? response, DateTimeOffset now)
    {
        if (response == null)
            return null;

        if (response.Headers.TryGetValue("retry-after-ms", out var milliseconds)
            && double.TryParse(milliseconds, NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) && ms >= 0)
        {
            return Clamp(ms);
        }

        if (response.Headers.TryGetValue("retry-after", out var after) && after is { Length: > 0 })
        {
            if (double.TryParse(after, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds >= 0)
                return Clamp(seconds * 1000);
            if (DateTimeOffset.TryParse(after, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at))
                return Clamp(Math.Max(0, (at - now).TotalMilliseconds));
        }

        return null;
    }

    private static int Clamp(double milliseconds) => milliseconds >= int.MaxValue ? int.MaxValue : (int)Math.Ceiling(milliseconds);
}

/// <summary>
/// #1503 (specVersion 31, area 06; D7): one attempt of an agent call, with no retry of its own: the orchestration waits and
/// calls again. <see cref="AgentSectionGenerator"/> is the engine's.
/// </summary>
public interface IAgentAttempts
{
    /// <summary>Sends <paramref name="userMessage"/> once to the agent and says how the attempt ended (<see cref="AgentAttempt.Of"/>).</summary>
    Task<AgentAttempt> TryPromptOnceAsync(string stage, string userMessage, string agentName, string agentVersion, CancellationToken cancellationToken);
}

/// <summary>
/// #1503 (specVersion 31, area 06; part 09 § 3.4): the back-off before an agent call's next attempt when the service named
/// no wait: 5 seconds on the first attempt, doubling, capped at 60 seconds, plus up to 20% jitter.
/// </summary>
public static class AgentBackoff
{
    private const int StartMilliseconds = 5000;
    private const int CapMilliseconds = 60_000;

    /// <summary>
    /// The wait after attempt <paramref name="attempt"/> (from 1) failed, in milliseconds, with <paramref name="jitter"/>
    /// (from 0 up to 1, as <see cref="Random.NextDouble"/> gives it) of a fifth of it added: 5,000 to 6,000 after the
    /// first, 10,000 to 12,000 after the second, never over 72,000.
    /// </summary>
    public static int Wait(int attempt, double jitter)
    {
        var doublings = Math.Clamp(attempt, 1, 32) - 1;
        var wait = Math.Min((long)StartMilliseconds << Math.Min(doublings, 4), CapMilliseconds);
        return (int)(wait + (long)(wait * 0.2 * Math.Clamp(jitter, 0, 1)));
    }
}
