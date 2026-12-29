using System.Globalization;
using GeoAssets.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace GeoAssets.Web.Features.Assets;

/// <summary>The one point of an asset (BR-3): read from a request, and checked against the border of the Kingdom by the database.</summary>
public static class AssetLocation
{
    public static Point? Read(string? lat, string? lng) =>
        double.TryParse(lat, NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
        && double.TryParse(lng, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? At(y, x) : null;

    /// <summary>Null when the numbers are not a place on earth. "Not a number" fails these comparisons too.</summary>
    public static Point? At(double lat, double lng) =>
        lat is >= -90 and <= 90 && lng is >= -180 and <= 180 ? new Point(lng, lat) { SRID = 4326 } : null;

    /// <summary>ST_Covers, so a point on the border is inside (D-018).</summary>
    public static Task<bool> IsInsideKingdomAsync(this GeoAssetsDbContext db, Point location, CancellationToken cancellationToken) =>
        db.KingdomBoundaries.AnyAsync(b => b.Area.Covers(location), cancellationToken);
}
