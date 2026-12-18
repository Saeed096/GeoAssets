namespace GeoAssets.Web.Shared.Time;

/// <summary>
/// Saudi Arabia time from a fixed time-zone conversion, never from the server clock's zone (D-008, D-022).
/// </summary>
public static class SaudiTime
{
    private const string FallbackId = "Asia/Riyadh (fixed +03:00)";

    /// <summary>True when the host had no zone data for Asia/Riyadh and a fixed UTC+03:00 zone is used.</summary>
    public static bool UsesFixedOffsetFallback { get; }

    /// <summary>Asia/Riyadh from the host's zone data, or a fixed UTC+03:00 zone when the data is missing.</summary>
    public static TimeZoneInfo Zone { get; }

    static SaudiTime()
    {
        // "Asia/Riyadh" works on Linux and on Windows with ICU; "Arab Standard Time" is the Windows id.
        foreach (var id in new[] { "Asia/Riyadh", "Arab Standard Time" })
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone))
            {
                Zone = zone;
                return;
            }
        }

        UsesFixedOffsetFallback = true;
        Zone = TimeZoneInfo.CreateCustomTimeZone(FallbackId, TimeSpan.FromHours(3), FallbackId, FallbackId);
    }

    public static DateTimeOffset ToSaudi(DateTimeOffset instant) => TimeZoneInfo.ConvertTime(instant, Zone);
}
