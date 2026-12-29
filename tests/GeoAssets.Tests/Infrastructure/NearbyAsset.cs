using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>An asset at an exact distance from a point (T-13). The database places it, in true metres.</summary>
public static class NearbyAsset
{
    /// <summary>Returns the number of the new asset.</summary>
    public static async Task<long> AddAsync(
        MigratedDatabase data, int categoryId, double lat, double lng, double metres, double direction = 90, string name = "عمود إنارة", AssetStatus status = AssetStatus.Good)
    {
        var asset = new Asset { Name = name, CategoryId = categoryId, Status = status, Location = MigratedDatabase.PointAt(lng, lat) };
        await data.SaveAsync(asset);
        await data.QueryAsync(db => db.Database.ExecuteSqlAsync(
            $"UPDATE assets SET location = ST_Project(location, {metres}, radians({direction})) WHERE id = {asset.Id}", TestContext.Current.CancellationToken));
        return asset.AssetNumber;
    }
}
