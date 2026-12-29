using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GeoAssets.Web.Features.Users;

/// <summary>The three actions behind the dialogs of the users list (T-08; F-02.AC-05, AC-06). There is no delete (BR-14).</summary>
public static class UserActions
{
    public static void MapUserActions(this IEndpointRouteBuilder app)
    {
        var account = app.MapGroup("/users/{id:int}").RequireAuthorization(Policies.Admin)
            .AddEndpointFilter(async (context, next) =>
                await context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>().IsRequestValidAsync(context.HttpContext)
                    ? await next(context)
                    : Results.BadRequest());

        account.MapPost("/activate", (int id, HttpContext context, AccountChanges accounts, GeoAssetsDbContext db, ITempDataDictionaryFactory store) =>
            SetActiveAsync(id, true, context, accounts, db, store));
        account.MapPost("/deactivate", (int id, HttpContext context, AccountChanges accounts, GeoAssetsDbContext db, ITempDataDictionaryFactory store) =>
            SetActiveAsync(id, false, context, accounts, db, store));
        account.MapPost("/reset-password", ResetPasswordAsync);
    }

    private static async Task<IResult> SetActiveAsync(
        int id, bool active, HttpContext context, AccountChanges accounts, GeoAssetsDbContext db, ITempDataDictionaryFactory store)
    {
        var (result, username) = await accounts.ApplyAsync(context.User, id, user => user.IsActive = active, context.RequestAborted);
        return await BackToListAsync(result, username, active ? "Users.NoticeActivated" : "Users.NoticeDeactivated", "Users.OwnAccount", context, db, store);
    }

    /// <summary>
    /// BR-19. The administrator gives the password to the user, so it is not a one-time password: only the setup and the
    /// "recover" command ask for a change at sign-in (D-017), and such a password is replaced here too.
    /// </summary>
    private static async Task<IResult> ResetPasswordAsync(
        int id, HttpContext context, AccountChanges accounts, GeoAssetsDbContext db, ITempDataDictionaryFactory store)
    {
        var password = (await context.Request.ReadFormAsync(context.RequestAborted))["password"].ToString();
        if (password.Length is < UserPasswords.MinLength or > UserPasswords.MaxLength)
        {
            var user = await db.Users.FindAsync([id], context.RequestAborted);
            if (user is null)
            {
                return Results.NotFound();
            }

            var messages = store.GetTempData(context);
            UserMessages.RefusedPassword(messages, id);
            messages.Save();
            return Results.Redirect(await UserMessages.ListAddressAsync(db, user.Username, context.RequestAborted));
        }

        // Before the transaction: the hash is slow on purpose, and nobody should wait for it at the lock.
        var hash = UserPasswords.Hash(password);
        var (result, username) = await accounts.ApplyAsync(context.User, id, user =>
        {
            user.PasswordHash = hash;
            user.MustChangePassword = false;
        }, context.RequestAborted);
        return await BackToListAsync(result, username, "Users.NoticePasswordReset", "Users.OwnPassword", context, db, store);
    }

    private static async Task<IResult> BackToListAsync(
        AccountChange result, string? username, string notice, string ownAccount, HttpContext context, GeoAssetsDbContext db, ITempDataDictionaryFactory store)
    {
        if (result == AccountChange.NotFound)
        {
            return Results.NotFound();
        }

        var messages = store.GetTempData(context);
        if (result == AccountChange.Saved)
        {
            UserMessages.Done(messages, notice, username!);
        }
        else
        {
            UserMessages.Refused(messages, result == AccountChange.OwnAccount ? ownAccount : "Users.LastAdministrator");
        }

        messages.Save();
        return Results.Redirect(await UserMessages.ListAddressAsync(db, username!, context.RequestAborted));
    }
}
