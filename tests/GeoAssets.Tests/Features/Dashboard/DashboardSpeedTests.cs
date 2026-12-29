using System.Diagnostics;
using GeoAssets.Tests.Features.SyntheticData;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.SyntheticData;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Features.Dashboard;

/// <summary>TC-60 — The dashboard opens within 3 seconds with 10,000 assets (T-16; F-10.AC-07; F-14.AC-04). See docs/06-testing/TC-60-dashboard-speed.md.</summary>
[Trait("TC", "TC-60")]
public sealed class DashboardSpeedTests(LoadedDatabase loaded, ITestOutputHelper output) : IClassFixture<LoadedDatabase>
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(3);

    [Fact]
    public async Task TC60_The_dashboard_opens_within_3_seconds_and_counts_all_10000_assets()
    {
        var viewer = await loaded.Data.App.SignedInAsync(UserRole.Viewer);
        var times = new List<TimeSpan>();
        for (var i = 0; i < 11; i++)
        {
            var clock = Stopwatch.StartNew();
            var html = await viewer.GetPageAsync("/");
            times.Add(clock.Elapsed);

            var seen = DashboardView.Read(html);
            Assert.Equal(SyntheticAssets.Count, seen.Total);
            Assert.Equal(SyntheticAssets.Count, seen.Statuses.Sum(s => s.Count));
            Assert.Equal(SyntheticAssets.Count, seen.Categories.Sum(c => c.Count));
        }

        var later = times[1..].Order().ToList();
        output.WriteLine($"first {times[0].TotalMilliseconds:0} ms, median {later[5].TotalMilliseconds:0} ms, slowest {later[^1].TotalMilliseconds:0} ms");
        Assert.True(times.Max() < Limit, $"slowest: {times.Max()}");
    }
}
