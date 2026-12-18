using System.Security.Claims;

namespace GeoAssets.Web.Shared.Layout;

/// <summary>Who the layout shell is drawn for: guest, administrator or viewer.</summary>
/// <remarks>
/// BR-1 is shown here only (T-02, visual). The server enforces it per page and endpoint in T-07;
/// a hidden menu item is never the protection.
/// </remarks>
public sealed record ShellUser(bool IsSignedIn, bool IsAdmin, string DisplayName)
{
    public const string AdminRole = "Admin";
    public const string ViewerRole = "Viewer";

    public static ShellUser From(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return new ShellUser(false, false, "");
        }

        var name = principal.FindFirstValue(ClaimTypes.GivenName) ?? principal.Identity.Name ?? "";
        return new ShellUser(true, principal.IsInRole(AdminRole), name);
    }
}
