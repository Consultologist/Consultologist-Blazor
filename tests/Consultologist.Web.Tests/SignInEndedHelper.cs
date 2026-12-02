using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace Consultologist.Web.Tests;

/// <summary>#1570 (ruling 2): the exception a sign-in that has ended throws, built as the V31 start-check tests build it.</summary>
internal static class SignInEndedHelper
{
    public static AccessTokenNotAvailableException SignInEnded(NavigationManager navigation) =>
        new(
            navigation,
            new AccessTokenResult(
                AccessTokenResultStatus.RequiresRedirect, null!, "authentication/login",
                new InteractiveRequestOptions { Interaction = InteractionType.GetToken, ReturnUrl = "/profile" }),
            null);

    /// <summary>The entries the navigation manager has been sent to the sign-in route.</summary>
    public static int LoginEntries(NavigationManager navigation) =>
        ((Bunit.TestDoubles.BunitNavigationManager)navigation).History.Count(h => h.Uri.Contains("authentication/login"));
}
