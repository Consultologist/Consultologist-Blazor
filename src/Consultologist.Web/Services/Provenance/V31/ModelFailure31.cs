using System.Text.Json;
using Consultologist.PackageFormat.V31.Run;

namespace Consultologist.Web.Services.Provenance.V31;

/// <summary>
/// #1556 ruling 3 (D11, D12; part 09 §§ 3.4, 6.2): what the Create and History pages show beside a job's sentence when a
/// model-service failure ended a step: the failure's kind, read from the node rows the page already lists, the link to that
/// kind's section of the Help page and, where the sentence says to tell the operator, a new email to the support address
/// holding only the job id and the kind. Pure.
/// </summary>
public static class ModelFailure31
{
    /// <summary>The ten words that name a cause (D6; #1560 ruling 1, D1), in the rulings' order.</summary>
    public static IReadOnlyList<string> Kinds => ModelFailureKinds.All;

    /// <summary>
    /// D11: the kind of the first node row whose <c>failure</c> is an object; null when no row's is (a record written before
    /// <c>failure</c> existed, a job that failed for another reason, rows that could not be listed), or when that row's kind
    /// is not one of <see cref="Kinds"/>. The caller gives the rows in key order (<see cref="RowKeyOrder31"/>).
    /// </summary>
    public static string? KindOf(IEnumerable<JsonElement> nodeRows)
    {
        ArgumentNullException.ThrowIfNull(nodeRows);
        foreach (var row in nodeRows)
        {
            if (row.ValueKind == JsonValueKind.Object
                && row.TryGetProperty("failure", out var failure)
                && failure.ValueKind == JsonValueKind.Object)
            {
                return failure.TryGetProperty("kind", out var kind) && kind.ValueKind == JsonValueKind.String && IsKnown(kind.GetString())
                    ? kind.GetString()
                    : null;
            }
        }

        return null;
    }

    /// <summary>Whether <paramref name="kind"/> is one of the ten, as written (the words are lower case).</summary>
    public static bool IsKnown(string? kind) => kind is not null && ModelFailureKinds.All.Contains(kind, StringComparer.Ordinal);

    /// <summary>
    /// Whether the kind's sentence says <i>Tell the operator.</i> (S09-020, S09-021, S09-022, S09-024, and S09-025 for
    /// <c>cut-off</c>, #1560 ruling 1, D2).
    /// </summary>
    public static bool TellsTheOperator(string kind) =>
        kind is ModelFailureKinds.Access or ModelFailureKinds.NotFound or ModelFailureKinds.Filtered or ModelFailureKinds.Rejected
            or ModelFailureKinds.CutOff;

    /// <summary>D12: <i>What this means</i>, root-absolute so it works under <c>&lt;base href&gt;</c>.</summary>
    public static string HelpHref(string kind) => $"/help#model-error-{kind}";

    /// <summary>
    /// D12: <i>Email the operator</i>, to <see cref="Contact.SupportAddress"/>, the job id and the kind filled in, each
    /// URL-encoded; no other text. #1560 ruling 3 (D9): the body's line break is <c>%0D%0A</c>.
    /// </summary>
    public static string MailHref(string jobId, string kind)
    {
        var id = Uri.EscapeDataString(jobId);
        return $"mailto:{Contact.SupportAddress}?subject=Consultologist%20job%20{id}&body=Job%3A%20{id}%0D%0AError%3A%20{Uri.EscapeDataString(kind)}";
    }

    /// <summary>
    /// The sentence the clinician reads for <paramref name="kind"/>, as the engine says it: S09-010 for <c>capacity</c>, S09-011's
    /// three forms for <c>server-error</c>, <c>timeout</c> and <c>connection</c> (<paramref name="count"/> in place of the number
    /// of minutes or attempts, which the Help page can't know), S09-020 to S09-025 for the six no retry changes.
    /// </summary>
    public static string Sentence(string kind, string count) => kind switch
    {
        ModelFailureKinds.Capacity => HistorySentences31.RunAgainLater($"The model service stayed busy for {count} minutes."),
        ModelFailureKinds.ServerError => HistorySentences31.RunAgainLater($"The model service returned an error {count} times in a row."),
        ModelFailureKinds.Timeout => HistorySentences31.RunAgainLater($"The model service timed out {count} times in a row."),
        ModelFailureKinds.Connection => HistorySentences31.RunAgainLater($"The model service couldn't be reached {count} times in a row."),
        _ => RunSentences.ModelFailure(kind),
    };
}
