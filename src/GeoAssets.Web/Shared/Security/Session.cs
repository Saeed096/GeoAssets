using System.Security.Claims;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GeoAssets.Web.Shared.Security;

/// <summary>The signed-in session: what its encrypted cookie holds, and how it starts (D-015).</summary>
public static class Session
{
    public const string AdminRole = "Admin";
    public const string ViewerRole = "Viewer";

    private const string StampClaim = "stamp";
    private const string MustChangePasswordClaim = "must-change-password";

    public static Task StartAsync(HttpContext context, User user)
    {
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, RoleName(user.Role)),
            new(StampClaim, user.SecurityStamp.ToString()),
        ];
        if (user.MustChangePassword)
        {
            claims.Add(new Claim(MustChangePasswordClaim, "true"));
        }

        return context.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }

    public static void Rename(ClaimsPrincipal user, string username)
    {
        var identity = (ClaimsIdentity)user.Identity!;
        identity.RemoveClaim(identity.FindFirst(ClaimTypes.Name));
        identity.AddClaim(new Claim(ClaimTypes.Name, username));
    }

    public static string RoleName(UserRole role) => role == UserRole.Administrator ? AdminRole : ViewerRole;

    public static int? UserId(ClaimsPrincipal user) => int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public static Guid? Stamp(ClaimsPrincipal user) => Guid.TryParse(user.FindFirstValue(StampClaim), out var stamp) ? stamp : null;

    public static bool MustChangePassword(ClaimsPrincipal user) => user.HasClaim(MustChangePasswordClaim, "true");
}
