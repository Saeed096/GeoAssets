using System.Globalization;
using GeoAssets.Web.Shared.Security;
using Microsoft.Net.Http.Headers;

namespace GeoAssets.Web.Features.Assets;

/// <summary>The basemap of the Kingdom, one file that the map reads in parts (T-11; D-011, D-029). How to make it: deploy/basemap/README.md.</summary>
public static class Basemap
{
    public const string Path = "/basemap/ksa.pmtiles";
    public const string FileSetting = "Basemap:File";

    public static void MapBasemap(this IEndpointRouteBuilder app) =>
        app.MapGet(Path, Handle).RequireAuthorization(Policies.SignedIn);

    private static IResult Handle(HttpContext context, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var file = new FileInfo(System.IO.Path.Combine(environment.ContentRootPath, configuration[FileSetting] ?? "basemap/ksa.pmtiles"));
        if (!file.Exists)
        {
            return Results.NotFound();
        }

        context.Response.Headers.CacheControl = "private";
        // The reader starts again when the ETag changes, so parts of two files are never mixed.
        var version = string.Create(CultureInfo.InvariantCulture, $"\"{file.Length:x}-{file.LastWriteTimeUtc.Ticks:x}\"");
        return Results.File(file.FullName, "application/vnd.pmtiles", lastModified: file.LastWriteTimeUtc,
            entityTag: new EntityTagHeaderValue(version), enableRangeProcessing: true);
    }
}
