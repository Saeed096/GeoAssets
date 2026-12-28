using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Npgsql;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>One app on its own migrated database, shared by the tests of a class. Tests use unique names, so they do not affect each other.</summary>
public sealed class MigratedDatabase(PostGisDatabase database) : IAsyncLifetime
{
    public GeoAssetsAppFactory App { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        App = await GeoAssetsAppFactory.CreateAsync(database);
        _ = App.Services; // starts the app: migrations and the boundary load
    }

    public ValueTask DisposeAsync() => App.DisposeAsync();

    public static string Unique(string prefix) => prefix + " " + Guid.NewGuid().ToString("N")[..12];

    public static Point PointAt(double longitude, double latitude) => new(longitude, latitude) { SRID = 4326 };

    public static Category NewCategory() => new() { NameAr = Unique("تصنيف"), NameEn = Unique("Category") };

    public static Asset NewAsset(int categoryId, string name = "عمود إنارة") =>
        new() { Name = name, CategoryId = categoryId, Status = AssetStatus.Good, Location = PointAt(46.6753, 24.7136) };

    public Task<T> QueryAsync<T>(Func<GeoAssetsDbContext, Task<T>> action) => App.WithDbContextAsync(action);

    public Task<int> SaveAsync(params object[] entities) => QueryAsync(db =>
    {
        db.AddRange(entities);
        return db.SaveChangesAsync();
    });

    /// <summary>Runs raw SQL, past every check in the app, and returns the refusal of the database itself.</summary>
    public async Task<PostgresException> RefusedSqlAsync(string sql) =>
        await Assert.ThrowsAsync<PostgresException>(() => QueryAsync(db => db.Database.ExecuteSqlRawAsync(sql)));

    public async Task<PostgresException> RefusedSaveAsync(params object[] entities)
    {
        var refused = await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(entities));
        return Assert.IsType<PostgresException>(refused.InnerException);
    }
}
