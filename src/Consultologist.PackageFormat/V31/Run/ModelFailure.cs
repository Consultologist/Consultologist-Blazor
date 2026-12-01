namespace Consultologist.PackageFormat.V31.Run;

/// <summary>
/// #1556 ruling 3 and #1560 ruling 1 (specVersion 31; part 08 § 4, part 09 § 3.4; D6): the ten words that name a
/// model-service failure's cause, one word for one cause everywhere: an attempt's error kind (<see cref="AgentOutcome.ErrorKind"/>),
/// a retry's <c>error</c> and a node row's <c>failure.kind</c>. The first four are tried again (<see cref="Capacity"/> as a
/// 429's wait, the next three as <c>serviceAttempts</c> counts them); the last six are final (<see cref="IsFinal"/>): no retry
/// changes them.
/// </summary>
public static class ModelFailureKinds
{
    /// <summary>The deployment answered 429: it is busy (S09-010 once its waits run out).</summary>
    public const string Capacity = "capacity";

    /// <summary>A 5xx answer (S09-011, "returned an error").</summary>
    public const string ServerError = "server-error";

    /// <summary>No answer in time (S09-011, "timed out").</summary>
    public const string Timeout = "timeout";

    /// <summary>No connection to the service (S09-011, "couldn't be reached").</summary>
    public const string Connection = "connection";

    /// <summary>A 401 or a 403: the service refused the engine's access (S09-020).</summary>
    public const string Access = "access";

    /// <summary>A 404: the service couldn't find something the workflow needs (S09-021).</summary>
    public const string NotFound = "not-found";

    /// <summary>The content filter blocked the step: a 400 with code <c>content_filter</c>, or a 200 it ended (S09-022).</summary>
    public const string Filtered = "filtered";

    /// <summary>A 400 saying the text is too long for the model (S09-023).</summary>
    public const string TooLong = "too-long";

    /// <summary>Any other 4xx: the service rejected the step's request (S09-024).</summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// #1560 ruling 1 (D1): a 200 whose reply the model didn't finish, its status <c>incomplete</c> for
    /// <c>max_output_tokens</c>: the reply was cut off at its length limit, and is never used (S09-025).
    /// </summary>
    public const string CutOff = "cut-off";

    /// <summary>The ten words, in the rulings' order, <see cref="CutOff"/> the last.</summary>
    public static IReadOnlyList<string> All { get; } =
        [Capacity, ServerError, Timeout, Connection, Access, NotFound, Filtered, TooLong, Rejected, CutOff];

    /// <summary>Whether <paramref name="kind"/> is final: one of the last six, which fail the step at once.</summary>
    public static bool IsFinal(string? kind) => kind is Access or NotFound or Filtered or TooLong or Rejected or CutOff;
}

/// <summary>
/// #1556 ruling 3 (part 08 § 4; D10): the model-service failure that ended a step: its <paramref name="Kind"/>
/// (<see cref="ModelFailureKinds"/>) and the last answer's HTTP <paramref name="Status"/>, null when there was no response
/// (#1560 ruling 3: a 408 time-out has its status). Never the service's message or any text.
/// </summary>
public sealed record ModelFailure(string Kind, int? Status);
