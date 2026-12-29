using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeoAssets.Web.Features.Assets;

/// <summary>An active asset of the same category close to a location. The distance is in metres, to one decimal, as it is shown.</summary>
public sealed record NearbyAsset(long Number, string Name, AssetStatus Status, double DistanceM);

/// <summary>What the dialog of the warning shows (F-07). <paramref name="PhotoLost"/>: the browser sent a photo with the form and cannot send it again.</summary>
public sealed record NearbyWarning(IReadOnlyList<NearbyAsset> Assets, string? Category, bool PhotoLost)
{
    /// <summary>The closed dialog, which js/asset-form.js fills.</summary>
    public static readonly NearbyWarning None = new([], null, false);
}

/// <summary>The one search behind the warning (T-13; F-07; BR-4): the live check, the save, and the edit page (T-14).</summary>
public static class NearbyAssets
{
    /// <summary>
    /// 10 m, included (BR-4). The extra millimetre is for floating-point rounding only: without it, an asset at exactly 10 m
    /// is sometimes a billionth of a metre too far.
    /// </summary>
    private const double Metres = 10.001;

    /// <summary>Nearest first. Deleted assets are left out by the query filter (BR-5). <paramref name="except"/> is the number of the asset that is edited.</summary>
    public static async Task<IReadOnlyList<NearbyAsset>> NearbyAsync(
        this GeoAssetsDbContext db, Point location, int categoryId, long? except, CancellationToken cancellationToken)
    {
        // The database measures, on the geography type, so these are true metres (D-008, D-010).
        var found = await db.Assets
            .Where(a => a.CategoryId == categoryId && a.Location.IsWithinDistance(location, Metres) && (except == null || a.AssetNumber != except))
            .Select(a => new { a.AssetNumber, a.Name, a.Status, Distance = a.Location.Distance(location) })
            .OrderBy(a => a.Distance).ThenBy(a => a.AssetNumber)
            .ToListAsync(cancellationToken);
        return [.. found.Select(a => new NearbyAsset(a.AssetNumber, a.Name, a.Status, Math.Round(a.Distance, 1)))];
    }
}
