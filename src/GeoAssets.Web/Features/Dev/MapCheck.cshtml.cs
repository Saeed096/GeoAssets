using System.Globalization;
using System.Text.Json;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace GeoAssets.Web.Features.Dev;

/// <summary>
/// Development only (T-05): the map risk test. Shows the self-hosted basemap, every active asset with clustering,
/// and measures itself on the device that opens it. T-11 builds the real map; this page then goes.
/// Answers 404 outside Development (TC-05).
/// </summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class MapCheckModel(IWebHostEnvironment environment) : PageModel
{
    public IActionResult OnGet() => environment.IsDevelopment() ? Page() : NotFound();
}

/// <summary>The data the test map reads. Mapped in Development only, and for signed-in users only (T-07).</summary>
public static class MapCheckEndpoints
{
    public const string Path = "/dev/map-check";

    /// <summary>The Kingdom extract cut with the command in deploy/basemap/README.md; not in git.</summary>
    public const string BasemapFileSetting = "Basemap:File";

    public static void AddMapCheck(this WebApplicationBuilder builder)
    {
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.MimeTypes = ["application/geo+json"];
            });
        }
    }

    public static void MapMapCheck(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        // Only the point data is compressed: it holds no secret, unlike pages with an antiforgery token.
        app.UseWhen(context => context.Request.Path.StartsWithSegments(Path), branch => branch.UseResponseCompression());

        app.MapGet(Path + "/points", async (GeoAssetsDbContext db, CancellationToken cancel) =>
        {
            var points = await db.Assets.AsNoTracking().OrderBy(a => a.AssetNumber)
                .Select(a => new { a.AssetNumber, a.Status, a.Location }).ToListAsync(cancel);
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

            return Results.Bytes(buffer.ToArray(), "application/geo+json");
        }).RequireAuthorization(Policies.SignedIn);

        // The line the location check uses (BR-3), to lay over the basemap's own border (D-018).
        app.MapGet(Path + "/boundary", async (GeoAssetsDbContext db, CancellationToken cancel) => Results.Text(
            await db.Database.SqlQuery<string>($"SELECT ST_AsGeoJSON(area, 6) AS \"Value\" FROM kingdom_boundary").SingleAsync(cancel),
            "application/geo+json")).RequireAuthorization(Policies.SignedIn);

        app.MapGet(Path + "/basemap.pmtiles", (IConfiguration configuration) =>
        {
            var file = new FileInfo(configuration[BasemapFileSetting] ?? "basemap/ksa.pmtiles");
            return file.Exists
                ? Results.File(file.FullName, "application/vnd.pmtiles", lastModified: file.LastWriteTimeUtc,
                    entityTag: new EntityTagHeaderValue(string.Create(CultureInfo.InvariantCulture, $"\"{file.Length:x}-{file.LastWriteTimeUtc.Ticks:x}\"")),
                    enableRangeProcessing: true)
                : Results.NotFound();
        }).RequireAuthorization(Policies.SignedIn);
    }

    /// <summary>Six decimals are about 0.1 m, and keep the answer small.</summary>
    private static decimal Coordinate(double degrees) => (decimal)Math.Round(degrees, 6);
}
