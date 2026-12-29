using System.Security.Claims;
using GeoAssets.Web.Shared.Security;

namespace GeoAssets.Web.Shared.Layout;

/// <summary>Who the layout shell is drawn for: guest, administrator or viewer.</summary>
/// <remarks>
/// BR-1 is only shown here. The server enforces it on every page and endpoint (Policies, T-07);
/// a hidden menu item is never the protection.
/// </remarks>
public sealed record ShellUser(bool IsSignedIn, bool IsAdmin, string DisplayName)
{
    public static ShellUser From(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return new ShellUser(false, false, "");
        }

        return new ShellUser(true, principal.IsInRole(Session.AdminRole), principal.Identity.Name ?? "");
    }
}
