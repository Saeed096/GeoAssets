using GeoAssets.Web.Shared.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Security;

/// <summary>Checks the user again on every request (BR-18), and decides what a refused request gets.</summary>
public sealed class SessionEvents(GeoAssetsDbContext db, SecurityLog log) : CookieAuthenticationEvents
{
    /// <summary>One lookup by primary key: the account must be active, with the role and security stamp it had at sign-in (D-015).</summary>
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        // The error page must open when the database is the problem. It is shown as to a guest; the session stays.
        if (context.HttpContext.Features.Get<IExceptionHandlerFeature>() is not null)
        {
            context.RejectPrincipal();
            return;
        }

        var principal = context.Principal!;
        var id = Session.UserId(principal);
        var user = await db.Users.AsNoTracking().Where(u => u.Id == id)
            .Select(u => new { u.Username, u.IsActive, u.Role, u.SecurityStamp })
            .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
        if (user is { IsActive: true } && principal.IsInRole(Session.RoleName(user.Role)) && user.SecurityStamp == Session.Stamp(principal))
        {
            // A new name (T-08) is not a change of rights, so the session goes on. The header and the log must show the new one:
            // the old name can belong to someone else by now.
            if (principal.Identity?.Name != user.Username)
            {
                Session.Rename(principal, user.Username);
                context.ShouldRenew = true;
            }

            return;
        }

        log.SessionRevoked(principal.Identity?.Name);
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }

    /// <summary>
    /// Every page starts the idle time again, so the warning in the page and the server agree. Other requests (map data, photos)
    /// do not: a renewed cookie would stop the browser from caching them. Work inside a page renews through the keep-alive endpoint.
    /// </summary>
    public override Task CheckSlidingExpiration(CookieSlidingExpirationContext context)
    {
        context.ShouldRenew = IsPage(context.Request) || context.Request.Path == SessionEndpoints.KeepAlivePath;
        return Task.CompletedTask;
    }

    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        // Only for addresses that exist, so that every scan or missing icon does not fill the log.
        if (context.HttpContext.GetEndpoint() is not null)
        {
            log.AccessRefused(null, context.Request);
        }

        if (!IsPage(context.Request))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        // A refused post cannot be repeated after sign-in, so only a GET address is kept.
        context.Response.Redirect(HttpMethods.IsGet(context.Request.Method)
            ? $"{AccessSetup.SignInPath}?{AccessSetup.ReturnUrlParameter}={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}"
            : AccessSetup.SignInPath);
        return Task.CompletedTask;
    }

    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        var mustChangePassword = Session.MustChangePassword(context.HttpContext.User);
        if (!mustChangePassword)
        {
            log.AccessRefused(context.HttpContext.User.Identity?.Name, context.Request);
        }

        if (!IsPage(context.Request))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        context.Response.Redirect(mustChangePassword ? AccessSetup.ChangePasswordPath : AccessSetup.AccessDeniedPath);
        return Task.CompletedTask;
    }

    /// <summary>A browser asks for a page with "text/html"; scripts and images do not.</summary>
    private static bool IsPage(HttpRequest request) =>
        request.Headers.Accept.ToString().Contains("text/html", StringComparison.OrdinalIgnoreCase);
}
