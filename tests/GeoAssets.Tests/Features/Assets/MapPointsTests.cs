using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.Assets;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>One database with assets that differ in name, category, status and date. Some are deleted.</summary>
public sealed class MapAssets(PostGisDatabase database) : IAsyncLifetime
{
    public GeoAssetsAppFactory App { get; private set; } = null!;

    public HttpClient Viewer { get; private set; } = null!;

    public int Lights { get; private set; }

    public Asset First { get; private set; } = null!;

    public long Deleted { get; private set; }

    public async ValueTask InitializeAsync()
    {
        App = await GeoAssetsAppFactory.CreateAsync(database);
        Viewer = await App.SignedInAsync(UserRole.Viewer);
        await App.QueryAsync(async db =>
        {
            Category lights = new() { NameAr = "أعمدة إنارة", NameEn = "Street lights" }, benches = new() { NameAr = "مقاعد", NameEn = "Benches" };
            db.AddRange(lights, benches);
            await db.SaveChangesAsync();
            Lights = lights.Id;

            string[] names = ["إدارة النظم الجغرافية", "النظم الإدارية الجغرافية", "عمود إنارة 7", "Park bench 100%"];
            var assets = Enumerable.Range(0, 64).Select(i =>
            {
                var asset = MigratedDatabase.NewAsset(i % 3 == 0 ? benches.Id : lights.Id, names[i % names.Length]);
                asset.Status = (AssetStatus)(1 + i % 5 % 3);
                asset.Location = MigratedDatabase.PointAt(39.1925051 + i / 100.0, 21.4858);
                return asset;
            }).ToList();
            foreach (var asset in assets.Where((_, i) => i % 9 == 8))
            {
                asset.MarkDeleted(DateTimeOffset.UtcNow);
            }

            db.AddRange(assets);
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlAsync($"UPDATE assets SET registered_at = timestamptz '2026-03-01 12:00+03' + (id % 20) * interval '1 day'");
            (First, Deleted) = (assets[0], assets[8].AssetNumber);
            return 0;
        });
    }

    public ValueTask DisposeAsync() => App.DisposeAsync();
}

/// <summary>TC-38 — The map points are exactly the result of the list (T-11; F-08.AC-02, AC-04; F-09.AC-12; BR-5, BR-6, BR-11). See docs/06-testing/TC-38-map-points.md.</summary>
[Trait("TC", "TC-38")]
public sealed partial class MapPointsTests(MapAssets assets) : IClassFixture<MapAssets>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("")]
    [InlineData("?q=النظم الجغرافية")]
    [InlineData("?q=الجغرافية ادارة النظم")] // several words, another order, another alef
    [InlineData("?q=park 100%25")]
    [InlineData("?q=٧")] // asset number 7, and names that hold 7
    [InlineData("?category={lights}")]
    [InlineData("?status=3")]
    [InlineData("?status=2&status=3")]
    [InlineData("?from=05/03/2026&to=09/03/2026")]
    [InlineData("?q=النظم&category={lights}&status=1&status=2&from=03/03/2026&to=18/03/2026")]
    [InlineData("?from=soon&status=1")] // a refused date is not applied on either side
    [InlineData("?page=2")]
    public async Task TC38_BR11_The_map_holds_exactly_the_assets_of_the_whole_list(string query)
    {
        query = query.Replace("{lights}", $"{assets.Lights}");

        var list = await ListedAsync("/assets" + query);

        Assert.NotEmpty(list);
        Assert.DoesNotContain(assets.Deleted, list);
        // Both ways to the points: the address the page gives to the map, and the same parameters typed by hand (interfaces.md).
        var page = WebUtility.HtmlDecode(await assets.Viewer.GetPageAsync("/assets" + query));
        Assert.Equal(list.Order(), (await PointsAsync(PointsAddress().Match(page).Groups[1].Value)).Order());
        Assert.Equal(list.Order(), (await PointsAsync(MapPoints.Path + query)).Order());
    }

    [Fact]
    public async Task TC38_A_search_without_a_match_gives_an_empty_map()
    {
        Assert.Empty(await PointsAsync(MapPoints.Path + "?q=النظم المالية"));
    }

    [Fact]
    public async Task TC38_A_point_holds_the_saved_place_the_number_and_the_status_only()
    {
        var json = await assets.Viewer.GetStringAsync(MapPoints.Path, Cancel);

        Assert.Contains(
            $$$"""{"type":"Feature","geometry":{"type":"Point","coordinates":[39.192505,21.4858]},"properties":{"n":{{{assets.First.AssetNumber}}},"s":1}}""",
            json);
        Assert.DoesNotContain("النظم", Regex.Unescape(json));
    }

    [Fact]
    public async Task TC38_The_points_are_sent_compressed_and_are_not_kept_by_the_browser()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, MapPoints.Path);
        request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));

        using var response = await assets.Viewer.SendAsync(request, Cancel);

        Assert.Equal(["gzip"], response.Content.Headers.ContentEncoding);
        Assert.Equal("application/geo+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.CacheControl?.NoStore);
        await using var unpacked = new GZipStream(await response.Content.ReadAsStreamAsync(Cancel), CompressionMode.Decompress);
        using var json = await JsonDocument.ParseAsync(unpacked, cancellationToken: Cancel);
        Assert.Equal("FeatureCollection", json.RootElement.GetProperty("type").GetString());
    }

    [Fact]
    public async Task TC38_A_guest_gets_no_points()
    {
        var guest = assets.App.Browser();
        using var page = await guest.GetAsync(MapPoints.Path, Cancel);
        page.AssertSentToSignIn();

        guest.DefaultRequestHeaders.Remove("Accept");
        using var script = await guest.GetAsync(MapPoints.Path, Cancel);
        Assert.Equal(HttpStatusCode.Unauthorized, script.StatusCode);
        Assert.Empty(await script.Content.ReadAsByteArrayAsync(Cancel));
    }

    private async Task<List<long>> PointsAsync(string address)
    {
        using var json = JsonDocument.Parse(await assets.Viewer.GetStringAsync(address, Cancel));
        return [.. json.RootElement.GetProperty("features").EnumerateArray().Select(f => f.GetProperty("properties").GetProperty("n").GetInt64())];
    }

    /// <summary>The asset numbers on every page of the list.</summary>
    private async Task<List<long>> ListedAsync(string address)
    {
        var numbers = new List<long>();
        address = Regex.Replace(address, "[?&]page=\\d+", "");
        for (var page = 1; ; page++)
        {
            var html = await assets.Viewer.GetPageAsync($"{address}{(address.Contains('?') ? '&' : '?')}page={page}");
            numbers.AddRange(NumberCell().Matches(html).Select(m => long.Parse(m.Groups[1].Value)));
            if (!html.Contains("data-total-pages=") || html.Contains($"data-total-pages=\"{page}\""))
            {
                return numbers;
            }
        }
    }

    [GeneratedRegex("data-points=\"([^\"]+)\"")]
    private static partial Regex PointsAddress();

    [GeneratedRegex("<tr>\\s*<td>(\\d+)</td>")]
    private static partial Regex NumberCell();
}
