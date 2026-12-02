namespace Consultologist.Web.Services.Accounts;

/// <summary>#1570 (ruling 2): the sentence the Profile cards show when a sign-in ends while they save.</summary>
public static class ProfileCardCopy
{
    public const string SignInEndedMessage =
        "Your sign-in has ended, so your changes may not all be saved. Copy anything you want to keep, then sign in again.";

    /// <summary>#1575 (ruling 1, D2): a timeout while saving Letter details, which writes up to three settings in turn.</summary>
    public const string LetterDetailsSaveTimedOutMessage =
        "Saving your letter details took too long, so some may already be saved. Check them, then try again.";
}
