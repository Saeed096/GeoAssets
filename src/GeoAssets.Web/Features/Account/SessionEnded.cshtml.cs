using System.Security.Claims;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GeoAssets.Web.Features.Account;

/// <summary>
/// The page the browser opens when the idle time ends. The browser's clock can be a moment early, so a session that is
/// still open is closed here; otherwise opening this page would renew it. Another site cannot use this to sign a user out:
/// the session cookie is SameSite=Strict.
/// </summary>
[AllowAnonymous]
public sealed class SessionEndedModel(SecurityLog log) : PageModel
{
    public async Task OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            await HttpContext.SignOutAsync();
            log.SignedOut(User.Identity.Name);
            HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());
        }
    }
}
