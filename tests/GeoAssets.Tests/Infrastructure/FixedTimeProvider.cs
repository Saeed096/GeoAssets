namespace GeoAssets.Tests.Infrastructure;

/// <summary>A clock that moves only when the test moves it.</summary>
public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    private DateTimeOffset _utcNow = utcNow;

    public override DateTimeOffset GetUtcNow() => _utcNow;

    public void Advance(TimeSpan time) => _utcNow += time;
}
