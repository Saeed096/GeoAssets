using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Assets;

/// <summary>The action behind the delete dialog of the list and of the details (T-15; F-06). The row, its number and its photo are kept (BR-2, BR-5; D-012).</summary>
public static class DeleteAsset
{
    /// <summary>TempData: the number of the asset, for the message on the list.</summary>
    public const string DeletedNumber = "Assets.DeletedNumber", GoneNumber = "Assets.GoneNumber";

    public static void MapDeleteAsset(this IEndpointRouteBuilder app) =>
        app.MapPost("/assets/{number:long}/delete", HandleAsync).RequireAuthorization(Policies.Admin);

    private static async Task<IResult> HandleAsync(
        long number, HttpContext context, IAntiforgery antiforgery, GeoAssetsDbContext db, TimeProvider time, ITempDataDictionaryFactory store)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest();
        }

        var isDeleted = await TryDeleteAsync(db, number, time, context.RequestAborted);
        var messages = store.GetTempData(context);
        var text = number.ToString(CultureInfo.InvariantCulture);
        if (isDeleted)
        {
            messages[DeletedNumber] = text;
        }
        // Not after a double press: the message of the first one, not shown yet, is the true one.
        else if (messages.Peek(DeletedNumber) as string != text)
        {
            messages[GoneNumber] = text;
        }

        messages.Save();
        return Results.Redirect(ListPlace.Read(context.Request.Query).List);
    }

    /// <returns>False when there is no active asset with this number.</returns>
    private static async Task<bool> TryDeleteAsync(GeoAssetsDbContext db, long number, TimeProvider time, CancellationToken cancellationToken)
    {
        while (await db.Assets.SingleOrDefaultAsync(a => a.AssetNumber == number, cancellationToken) is { } asset)
        {
            asset.MarkDeleted(time.GetUtcNow());
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return true;
            }
            // Another administrator changed or deleted it at the same moment: look again.
            catch (DbUpdateConcurrencyException)
            {
                db.ChangeTracker.Clear();
            }
        }

        return false;
    }
}
