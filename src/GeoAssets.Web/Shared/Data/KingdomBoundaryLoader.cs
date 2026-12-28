using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Data;

/// <summary>
/// Fills the empty <c>kingdom_boundary</c> table from a GeoJSON file after the migrations (T-04, D-018).
/// An official file can replace it without code changes: set <c>Database:KingdomBoundaryFile</c>, delete the row and restart.
/// </summary>
public static class KingdomBoundaryLoader
{
    public const string DefaultFile = "Shared/Data/Boundary/kingdom-boundary.geojson";

    public static async Task LoadIfEmptyAsync(
        GeoAssetsDbContext db, IConfiguration configuration, ILogger logger, CancellationToken cancellationToken = default)
    {
        if (await db.KingdomBoundaries.AnyAsync(cancellationToken))
        {
            return;
        }

        var configured = configuration["Database:KingdomBoundaryFile"];
        var file = Path.Combine(AppContext.BaseDirectory, string.IsNullOrWhiteSpace(configured) ? DefaultFile : configured);
        using var feature = JsonDocument.Parse(await File.ReadAllTextAsync(file, cancellationToken));
        var source = feature.RootElement.GetProperty("properties").GetProperty("source").GetString();
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new InvalidOperationException($"'{file}' has no properties.source: the origin and licence must be recorded (D-018).");
        }

        var geometry = feature.RootElement.GetProperty("geometry").GetRawText();

        // Without a correct border every location check would be wrong, so a bad file stops the start.
        // ON CONFLICT: two app instances may start together.
        var rows = await db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO kingdom_boundary (id, source, area)
             SELECT 1, {source}, ST_Multi(g)::geography
             FROM (SELECT ST_SetSRID(ST_GeomFromGeoJSON({geometry}), 4326) AS g) AS input
             WHERE ST_IsValid(g) AND NOT ST_IsEmpty(g) AND GeometryType(g) IN ('POLYGON', 'MULTIPOLYGON')
             ON CONFLICT (id) DO NOTHING
             """, cancellationToken);
        if (rows == 0 && !await db.KingdomBoundaries.AnyAsync(cancellationToken))
        {
            throw new InvalidOperationException($"'{file}' does not hold a valid polygon.");
        }

        logger.LogInformation(new EventId(1003, "KingdomBoundaryLoaded"), "Kingdom boundary loaded: {BoundarySource}", source);
    }
}
