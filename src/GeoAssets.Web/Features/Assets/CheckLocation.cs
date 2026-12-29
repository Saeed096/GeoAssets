using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Antiforgery;

namespace GeoAssets.Web.Features.Assets;

/// <summary>
/// The live check while an administrator picks a location (T-12, T-13; F-04.AC-10, F-07). It only helps: the save checks again (BR-3, BR-4).
/// Without a category "nearby" is null, because an empty list would say that nothing is near.
/// </summary>
public static class CheckLocation
{
    public const string Path = "/api/assets/check-location";

    private sealed record Place(double? Lat, double? Lng, int? CategoryId, long? AssetNumber);

    public static void MapCheckLocation(this IEndpointRouteBuilder app) =>
        app.MapPost(Path, HandleAsync).RequireAuthorization(Policies.Admin);

    private static async Task<IResult> HandleAsync(Place place, HttpContext context, IAntiforgery antiforgery, GeoAssetsDbContext db)
    {
        if (!await antiforgery.IsRequestValidAsync(context)
            || AssetLocation.At(place.Lat ?? double.NaN, place.Lng ?? double.NaN) is not { } location)
        {
            return Results.BadRequest();
        }

        return Results.Json(new
        {
            insideKingdom = await db.IsInsideKingdomAsync(location, context.RequestAborted),
            nearby = place.CategoryId is { } category ? await db.NearbyAsync(location, category, place.AssetNumber, context.RequestAborted) : null,
        });
    }
}
