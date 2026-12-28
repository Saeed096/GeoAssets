using NetTopologySuite.Geometries;

namespace GeoAssets.Web.Shared.Data.Entities;

/// <summary>The border used by the inside-the-Kingdom check, <c>ST_Covers(area, point)</c> (BR-3, D-018). One row.</summary>
public sealed class KingdomBoundary
{
    public int Id { get; private set; }

    /// <summary>Name, snapshot date and licence of the data.</summary>
    public string Source { get; private set; } = string.Empty;

    public MultiPolygon Area { get; private set; } = null!;
}
