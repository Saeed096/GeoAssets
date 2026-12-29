using GeoAssets.Web.Shared.Data;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Security;

/// <summary>Sign-out, and the "stay signed in" request of js/session-timeout.js. Both need the antiforgery token.</summary>
public static class SessionEndpoints
{
    public const string SignOutPath = "/sign-out";
    public const string KeepAlivePath = "/session/keep-alive";

    public static void MapSession(this IEndpointRouteBuilder app)
    {
        app.MapPost(SignOutPath, async (HttpContext context, IAntiforgery antiforgery, GeoAssetsDbContext db, SecurityLog log) =>
        {
            if (!await antiforgery.IsRequestValidAsync(context))
            {
                return Results.BadRequest();
            }

            // The cookie holds the whole session, so a copy of it would go on. A new stamp ends every session of the user (D-037, BUG-21).
            // Not cancelled when the browser leaves: a sign-out that was asked for must happen.
            var id = Session.UserId(context.User);
            await db.Users.Where(u => u.Id == id)
                .ExecuteUpdateAsync(set => set.SetProperty(u => u.SecurityStamp, Guid.NewGuid()), CancellationToken.None);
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
