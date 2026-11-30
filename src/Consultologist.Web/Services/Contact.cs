namespace Consultologist.Web.Services;

/// <summary>
/// #1556 ruling 3 (D12): the address a clinician writes to about a job that failed. Kept in this one constant. The footer and
/// the account banner keep <c>hello@consultologist.ai</c>; never the intake mailbox (<c>EmailIntake__MailboxAddress</c>,
/// <c>consults@consultologist.ai</c>), where an email from an active account becomes a consult's draft and starts a job.
/// </summary>
public static class Contact
{
    /// <summary>Where <i>Email the operator</i> opens a new email.</summary>
    public const string SupportAddress = "support@consultologist.ai";
}
