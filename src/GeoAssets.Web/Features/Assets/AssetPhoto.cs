using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Photos;
using GeoAssets.Web.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace GeoAssets.Web.Features.Assets;

/// <summary>The photo of an asset, after the user check (T-11; F-08.AC-06; D-012). A deleted asset has none (BR-5).</summary>
public static class AssetPhoto
{
    public static string Address(long number) => $"/photos/{number}";

    public static void MapAssetPhoto(this IEndpointRouteBuilder app) =>
        app.MapGet("/photos/{number:long}", HandleAsync).RequireAuthorization(Policies.SignedIn);

    private static async Task<IResult> HandleAsync(long number, HttpContext context, GeoAssetsDbContext db, PhotoStore photos)
    {
        var name = await db.Assets.Where(a => a.AssetNumber == number).Select(a => a.PhotoFile).SingleOrDefaultAsync(context.RequestAborted);
        if (name is null || photos.Find(name) is not { } file)
        {
            return Results.NotFound();
        }

        // The browser keeps the photo but asks each time, so a deleted asset or an ended session stops it.
        context.Response.Headers.CacheControl = "private, no-cache";
        context.Response.Headers.XContentTypeOptions = "nosniff";
        // A new photo gets a new random name (D-012), so the name is the version.
        return Results.File(file.FullName, file.Extension == ".png" ? "image/png" : "image/jpeg",
            entityTag: new EntityTagHeaderValue($"\"{Path.GetFileNameWithoutExtension(name)}\""));
    }
}
