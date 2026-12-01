using System.Globalization;

namespace Consultologist.Api.Agents;

/// <summary>
/// #1560 ruling 3 (D8): what a 31 attempt throws in place of an answer of the model service whose HTTP status the table
/// doesn't name (1xx, 3xx, above 599; <see cref="AgentAttempt.Of"/> maps it to nothing). It names only the status and the
/// original exception's type, and has no inner exception: the service's message could hold patient text, so it never
/// reaches Durable's history or a log. The job ends with A06-010.
/// </summary>
public sealed class ModelServiceAnswerException(int? status, string exceptionType)
    : Exception(string.Format(CultureInfo.InvariantCulture, "The model service answered with HTTP status {0} ({1}).", status, exceptionType))
{
    /// <summary>The answer's HTTP status.</summary>
    public int? Status { get; } = status;

    /// <summary>The full name of the exception's type the answer came as.</summary>
    public string ExceptionType { get; } = exceptionType;
}
