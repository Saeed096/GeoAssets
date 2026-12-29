using System.Text.Json;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Assets;

/// <summary>
/// The assets of the map as GeoJSON (T-11; F-08.AC-02, AC-04). It takes the parameters of the list and uses the same
/// <see cref="AssetFilter"/>, so both always hold the same assets (BR-11).
/// </summary>
public static class MapPoints
{
    public const string Path = "/api/assets/points";

    private const string ContentType = "application/geo+json";

    public static void AddMapPoints(this IServiceCollection services) => services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
        options.MimeTypes = [ContentType];
    });

    /// <summary>Only the points are compressed: they hold no secret, unlike pages with an antiforgery token.</summary>
    public static void UseMapPointsCompression(this WebApplication app) =>
        app.UseWhen(context => context.Request.Path.StartsWithSegments(Path), branch => branch.UseResponseCompression());

    public static void MapMapPoints(this IEndpointRouteBuilder app) =>
        app.MapGet(Path, HandleAsync).RequireAuthorization(Policies.SignedIn);

    private static async Task<IResult> HandleAsync(HttpContext context, GeoAssetsDbContext db)
    {
        var points = await AssetFilter.Read(context.Request.Query).Matching(db.Assets).AsNoTracking()
            .OrderBy(a => a.AssetNumber)
            .Select(a => new { a.AssetNumber, a.Status, a.Location })
            .ToListAsync(context.RequestAborted);

        // Written by hand to stay small: number and status only (interfaces.md §2).
        using var buffer = new MemoryStream();
        await using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartObject();
            json.WriteString("type", "FeatureCollection");
            json.WriteStartArray("features");
            foreach (var point in points)
            {
                json.WriteStartObject();
                json.WriteString("type", "Feature");
                json.WriteStartObject("geometry");
                json.WriteString("type", "Point");
                json.WriteStartArray("coordinates");
                json.WriteNumberValue(Coordinate(point.Location.X));
                json.WriteNumberValue(Coordinate(point.Location.Y));
                json.WriteEndArray();
                json.WriteEndObject();
                json.WriteStartObject("properties");
                json.WriteNumber("n", point.AssetNumber);
                json.WriteNumber("s", (short)point.Status);
                json.WriteEndObject();
                json.WriteEndObject();
            }

            json.WriteEndArray();
            json.WriteEndObject();
        }

        context.Response.Headers.CacheControl = "no-store";
        return Results.Bytes(buffer.ToArray(), ContentType);
    }

    /// <summary>Six decimals are about 0.1 m.</summary>
    public static decimal Coordinate(double degrees) => (decimal)Math.Round(degrees, 6);
}
