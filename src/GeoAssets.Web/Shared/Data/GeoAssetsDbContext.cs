using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Data;

/// <summary>
/// The one EF Core context (architecture §1, D-010). T-01 enables PostGIS only;
/// tables, sequences and the soft-delete filter are added by T-04.
/// </summary>
public sealed class GeoAssetsDbContext(DbContextOptions<GeoAssetsDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
    }
}
