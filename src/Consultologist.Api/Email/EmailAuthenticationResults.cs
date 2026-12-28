using System.Text.RegularExpressions;

namespace Consultologist.Api.Email;

/// <summary>
/// The authentication floor for email intake (#158, docs/ASYNC_DELIVERY.md §2):
/// evaluated from the Authentication-Results header that Exchange Online
/// stamps on delivery. Only the FIRST such header counts — it is the one our
/// own receiving hop wrote; any later ones came with the message and are
/// attacker-controllable.
/// <para>
/// External mail passes on <c>dmarc=pass</c> alone. DMARC passes only when SPF
/// or DKIM passes for a domain aligned with the From address, which is the
/// address the sender gate then matches. An SPF and a DKIM pass on their own
/// say nothing about the From address: both can pass for a domain the sender
/// owns while From names another. <c>dmarc=bestguesspass</c> (no DMARC record
/// published) is not accepted either.
/// </para>
/// </summary>
internal static partial class EmailAuthenticationResults
{
    internal sealed record Verdict(string? Dmarc, string? Spf, string? Dkim, bool AuthenticatedInternal = false)
    {
        // Spf and Dkim are kept for the rejection log only; they never pass a message.
        public bool Passes =>
            AuthenticatedInternal
            || string.Equals(Dmarc, "pass", StringComparison.OrdinalIgnoreCase);
    }

    [GeneratedRegex(@"\b(spf|dkim|dmarc)=([a-z0-9]+)", RegexOptions.IgnoreCase)]
    private static partial Regex MethodResultPattern();

    internal static Verdict Evaluate(IEnumerable<GraphInternetMessageHeader> headers)
    {
        var headerList = headers as IReadOnlyList<GraphInternetMessageHeader> ?? headers.ToList();

        // Intra-tenant mail never gets SPF/DKIM/DMARC stamps — it arrives via
        // authenticated submission, marked X-MS-Exchange-Organization-AuthAs:
        // Internal. Trustworthy because EOP strips the Organization-* header
        // family from all external inbound mail, so outsiders cannot inject it.
        var authAs = headerList.FirstOrDefault(h =>
            string.Equals(h.Name, "X-MS-Exchange-Organization-AuthAs", StringComparison.OrdinalIgnoreCase));
        var authenticatedInternal = string.Equals(authAs?.Value.Trim(), "Internal", StringComparison.OrdinalIgnoreCase);

        var header = headerList.FirstOrDefault(h =>
            string.Equals(h.Name, "Authentication-Results", StringComparison.OrdinalIgnoreCase));

        return header == null
            ? new Verdict(null, null, null, authenticatedInternal)
            : Parse(header.Value) with { AuthenticatedInternal = authenticatedInternal };
    }

    internal static Verdict Parse(string headerValue)
    {
        string? dmarc = null, spf = null, dkim = null;

        foreach (Match match in MethodResultPattern().Matches(headerValue))
        {
            var method = match.Groups[1].Value.ToLowerInvariant();
            var result = match.Groups[2].Value.ToLowerInvariant();

            // First occurrence of each method wins — trailing property clauses
            // (e.g. header.d=..., smtp.mailfrom=...) never match the pattern.
            switch (method)
            {
                case "dmarc": dmarc ??= result; break;
                case "spf": spf ??= result; break;
                case "dkim": dkim ??= result; break;
            }
        }

        return new Verdict(dmarc, spf, dkim);
    }
}
