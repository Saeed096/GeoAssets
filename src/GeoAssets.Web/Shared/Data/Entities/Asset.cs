using GeoAssets.Web.Shared.Text;
using NetTopologySuite.Geometries;

namespace GeoAssets.Web.Shared.Data.Entities;

/// <summary>Stored in the database: never renumber. Labels come from the language resources.</summary>
public enum AssetStatus : short
{
    Good = 1,
    NeedsMaintenance = 2,
    OutOfService = 3,
}

/// <summary>
/// A field asset (F-04..F-10). Deleted assets are hidden by the global query filter (BR-5).
/// Never compute a distance with <see cref="Location"/> in .NET: NetTopologySuite works in degrees.
/// </summary>
public sealed class Asset
{
    private string _name = string.Empty;

    /// <summary>Internal key, not shown.</summary>
    public long Id { get; private set; }

    /// <summary>Given by the database sequence; never reused or changed (BR-2).</summary>
    public long AssetNumber { get; private set; }

    /// <summary>Kept exactly as typed (BR-23). Setting it also sets <see cref="NameSearch"/>.</summary>
    public required string Name
    {
        get => _name;
        set
        {
            _name = value;
            NameSearch = SearchText.Normalize(value);
        }
    }

    /// <summary>Search copy of the name (BR-23, BR-24). Never shown.</summary>
    public string NameSearch { get; private set; } = string.Empty;

    public required int CategoryId { get; set; }

    public Category? Category { get; private set; }

    public required AssetStatus Status { get; set; }

    /// <summary>One point, X = longitude, Y = latitude, SRID 4326 (BR-3).</summary>
    public required Point Location { get; set; }

    public string? Notes { get; set; }

    /// <summary>File name in the photo store (D-012), never a path.</summary>
    public string? PhotoFile { get; set; }

    /// <summary>Set by the database at registration; not editable (BR-13).</summary>
    public DateTimeOffset RegisteredAt { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    /// <summary>Test data, not a real asset (F-14).</summary>
    public bool IsSynthetic { get; set; }

    /// <summary>PostgreSQL <c>xmin</c>: a second concurrent save is refused (data-model answer 4).</summary>
    public uint Version { get; private set; }

    /// <summary>Soft delete (BR-5): the row and its number are kept.</summary>
    public void MarkDeleted(DateTimeOffset now)
    {
        IsDeleted = true;
        DeletedAt = now.ToUniversalTime();
    }
}
