using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;

namespace GeoAssets.Web.Shared.Security;

/// <summary>Sign-out, and the "stay signed in" request of js/session-timeout.js. Both need the antiforgery token.</summary>
public static class SessionEndpoints
{
    public const string SignOutPath = "/sign-out";
    public const string KeepAlivePath = "/session/keep-alive";

    public static void MapSession(this IEndpointRouteBuilder app)
    {
        app.MapPost(SignOutPath, async (HttpContext context, IAntiforgery antiforgery, SecurityLog log) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context))
            {
                return Results.BadRequest();
            }

            await context.SignOutAsync();
            log.SignedOut(context.User.Identity?.Name);
            return Results.Redirect(AccessSetup.SignInPath);
        }).RequireAuthorization(Policies.PasswordChange);

        // The request itself renews the session (SessionEvents.CheckSlidingExpiration).
        app.MapPost(KeepAlivePath, async (HttpContext context, IAntiforgery antiforgery) =>
            await antiforgery.IsRequestValidAsync(context) ? Results.NoContent() : Results.BadRequest())
            .RequireAuthorization(Policies.PasswordChange);
    }
}
