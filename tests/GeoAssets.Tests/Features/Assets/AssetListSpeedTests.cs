using System.Diagnostics;
using GeoAssets.Tests.Features.SyntheticData;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.SyntheticData;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-36 — Search and filters answer within 2 seconds with 10,000 assets (T-10; F-09.AC-15; F-14). See docs/06-testing/TC-36-search-speed.md.</summary>
[Trait("TC", "TC-36")]
public sealed class AssetListSpeedTests(LoadedDatabase loaded, ITestOutputHelper output) : IClassFixture<LoadedDatabase>
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);

    [Fact]
    public async Task TC36_The_page_opens_within_2_seconds_for_every_kind_of_search()
    {
        var viewer = await loaded.Data.App.SignedInAsync(UserRole.Viewer);
        var searches = new (string What, string Address, bool Finds)[]
        {
            ("no filter", "/assets", true),
            ("last page", "/assets?page=400", true),
            ("asset number", "/assets?q=٤٢", true),
            ("one word", "/assets?q=النخيل", true),
            ("one letter", "/assets?q=ا", true),
            ("several words", "/assets?q=الرياض الملك إنارة", true),
            ("words without a match", "/assets?q=النظم المالية", false),
            ("status and dates", "/assets?status=2&status=3&from=01/06/2025&to=30/06/2026", true),
            ("search and all filters", "/assets?q=حي&category=1&category=2&category=3&status=1&status=2&from=01/01/2025&to=31/12/2026", true),
        };
        var first = await TimeAsync(viewer, searches[0].Address, true);
        output.WriteLine($"first request after the start: {first.TotalMilliseconds:0} ms");
        Assert.True(first < Limit, $"first request: {first}");
        Assert.Contains($"{SyntheticAssets.Count:N0}", await viewer.GetPageAsync("/assets"));

        foreach (var (what, address, finds) in searches)
        {
            var times = new List<TimeSpan>();
            for (var i = 0; i < 10; i++)
            {
                times.Add(await TimeAsync(viewer, address, finds));
            }

            times.Sort();
            output.WriteLine($"{what}: median {times[5].TotalMilliseconds:0} ms, slowest {times[^1].TotalMilliseconds:0} ms");
            Assert.True(times[^1] < Limit, $"{what}: {times[^1]}");
        }
    }

    /// <summary>From the request to the whole page.</summary>
    private static async Task<TimeSpan> TimeAsync(HttpClient browser, string address, bool finds)
    {
        var clock = Stopwatch.StartNew();
        var html = await browser.GetPageAsync(address);
        clock.Stop();
        Assert.Equal(finds, html.Contains("<time "));
        return clock.Elapsed;
    }
}
