using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Users;

/// <summary>What the users list tells after an action. It is kept for one page view in an encrypted cookie (TempData).</summary>
public sealed record UserMessages(string? Notice, string? Username, string? Refusal, int? RefusedResetId)
{
    public const int PageSize = 25;

    /// <summary>The action was done: a resource key with the username in it.</summary>
    public static void Done(ITempDataDictionary store, string notice, string username) =>
        (store["Notice"], store["Username"]) = (notice, username);

    /// <summary>The action was refused: a resource key.</summary>
    public static void Refused(ITempDataDictionary store, string refusal) => store["Refusal"] = refusal;

    /// <summary>The new password breaks the rule: the dialog of this account opens again.</summary>
    public static void RefusedPassword(ITempDataDictionary store, int id) => store["RefusedResetId"] = id;

    public static UserMessages Read(ITempDataDictionary store) =>
        new(store["Notice"] as string, store["Username"] as string, store["Refusal"] as string, store["RefusedResetId"] as int?);

    /// <summary>The page of the list that shows this account, so the administrator sees the result.</summary>
    public static async Task<string> ListAddressAsync(GeoAssetsDbContext db, string username, CancellationToken cancellationToken)
    {
        var name = User.NormalizeUsername(username);
        var before = await db.Users.CountAsync(u => string.Compare(u.UsernameNormalized, name) < 0, cancellationToken);
        return ListAddress(before / PageSize + 1);
    }

    public static string ListAddress(int page) => page == 1 ? "/users" : $"/users?page={page}";
}
