using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.Dev;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Features.Dev;

/// <summary>
/// TC-15 — The map library, fonts and icons come from the app itself (T-05; D-011; F-08.AC-01 partial).
/// See docs/06-testing/TC-15-map-files-self-hosted.md.
/// </summary>
[Trait("TC", "TC-15")]
public sealed partial class MapFilesTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static readonly string WebRoot = Path.Combine(RepositoryRoot.Path, "src", "GeoAssets.Web", "wwwroot");

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    /// <summary>SHA-256 with LF line endings, of the files taken from npm on 2026-12-28 (sourceMappingURL line removed).</summary>
    [Theory]
    [InlineData("maplibre-gl.mjs", "3088055b5d9d164399cc1f616e66be2e0bf37adafc9a5dab1a46f6434a173f9a")]
    [InlineData("maplibre-gl-worker.mjs", "fd8b754fbcb0c1b898013403b3c6291851cf5770978e94bbfe1f19439f96c762")]
    [InlineData("maplibre-gl.css", "f93fe18e5d97ae0253cd2466781e5fb0f44504f89506b8d7a6eb5913c10a5f08")]
    [InlineData("pmtiles.js", "ca16879182f180bd18648457701ec7106d2159944dca107fd17afc4110c79056")]
    [InlineData("basemaps.js", "5beeab0e0d2208f6b6332dfc7b518bf9da0349a4b457659f4b7df370a1d29695")]
    public async Task TC15_Library_file_is_the_pinned_one_and_is_served(string file, string sha256)
    {
        var served = await Client().GetByteArrayAsync("/lib/map/" + file, Cancel);

        var normalized = System.Text.Encoding.Latin1.GetBytes(
            System.Text.Encoding.Latin1.GetString(served).Replace("\r\n", "\n", StringComparison.Ordinal));
        Assert.Equal(sha256, Convert.ToHexStringLower(SHA256.HashData(normalized)));
    }

    [Theory]
    [InlineData("fonts/Noto Sans Regular/1536-1791.pbf")] // Arabic letters
    [InlineData("fonts/Noto Sans Medium/65024-65279.pbf")] // joined Arabic letter forms
    [InlineData("fonts/Noto Sans Italic/0-255.pbf")]
    [InlineData("sprites/light.json")]
    [InlineData("sprites/light@2x.png")]
    public async Task TC15_Fonts_and_icons_are_served(string file)
    {
        var served = await Client().GetByteArrayAsync("/lib/map/" + Uri.EscapeDataString(file).Replace("%2F", "/"), Cancel);

        Assert.Equal(await File.ReadAllBytesAsync(Path.Combine(WebRoot, "lib", "map", file), Cancel), served);
    }

    /// <summary>D-031. The test host does not send the compressed copies, so the build's own list is checked.</summary>
    [Fact]
    public async Task TC15_The_build_makes_a_compressed_copy_of_every_font()
    {
        var list = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "GeoAssets.Web.staticwebassets.endpoints.json"), Cancel);
        var fonts = Directory.GetFiles(Path.Combine(WebRoot, "lib", "map", "fonts"), "*.pbf", SearchOption.AllDirectories);

        Assert.NotEmpty(fonts);
        Assert.All(fonts, font => Assert.Contains($"{Path.GetFileName(Path.GetDirectoryName(font))}/{Path.GetFileName(font)}.gz\"", list));
    }

    [Fact]
    public async Task TC15_The_map_code_names_no_other_site_except_the_OpenStreetMap_credit()
    {
        var code = "";
        foreach (var file in new[] { "map-check.js", "basemap-style.js", "kingdom-outline.js" })
        {
            code += await File.ReadAllTextAsync(Path.Combine(WebRoot, "js", file), Cancel);
        }

        Assert.Equal(["https://www.openstreetmap.org/copyright"], ExternalAddress().Matches(code).Select(m => m.Value));
    }

    private HttpClient Client() =>
        data.App.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    [GeneratedRegex("https?://[^\"'\\s>]+")]
    private static partial Regex ExternalAddress();
}

/// <summary>
/// TC-16 — The test map gets every active asset, the check boundary and the basemap parts
/// (T-05; F-08.AC-01, AC-02, AC-03, AC-05 partial). See docs/06-testing/TC-16-map-content.md.
/// </summary>
[Trait("TC", "TC-16")]
public sealed class MapCheckTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IDisposable
{
    private readonly string _basemap = Path.GetTempFileName();

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC16_Points_are_the_active_assets_with_number_and_status_only()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var kept = MigratedDatabase.NewAsset(category.Id);
        kept.Status = AssetStatus.OutOfService;
        kept.Location = MigratedDatabase.PointAt(39.1925051, 21.4858);
        var deleted = MigratedDatabase.NewAsset(category.Id);
        deleted.MarkDeleted(DateTimeOffset.UtcNow);
        await data.SaveAsync(kept, deleted);

        using var client = await DevelopmentAsync();
        var request = new HttpRequestMessage(HttpMethod.Get, MapCheckEndpoints.Path + "/points");
        request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
        using var response = await client.SendAsync(request, Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["gzip"], response.Content.Headers.ContentEncoding);
        await using var unpacked = new GZipStream(await response.Content.ReadAsStreamAsync(Cancel), CompressionMode.Decompress);
        using var json = await JsonDocument.ParseAsync(unpacked, cancellationToken: Cancel);
        var feature = Assert.Single(json.RootElement.GetProperty("features").EnumerateArray());
        Assert.Equal(
            $$$"""{"type":"Feature","geometry":{"type":"Point","coordinates":[39.192505,21.4858]},"properties":{"n":{{{kept.AssetNumber}}},"s":3}}""",
            feature.GetRawText());
    }

    [Fact]
    public async Task TC16_Boundary_is_the_one_the_location_check_uses()
    {
        using var client = await DevelopmentAsync();

        using var json = JsonDocument.Parse(await client.GetStringAsync(MapCheckEndpoints.Path + "/boundary", Cancel));

        Assert.Equal("MultiPolygon", json.RootElement.GetProperty("type").GetString());
    }

    [Fact]
    public async Task TC16_Basemap_is_read_in_parts()
    {
        await File.WriteAllBytesAsync(_basemap, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], Cancel);
        using var client = await DevelopmentAsync();
        var request = new HttpRequestMessage(HttpMethod.Get, MapCheckEndpoints.Path + "/basemap.pmtiles");
        request.Headers.Range = new RangeHeaderValue(2, 5);

        using var response = await client.SendAsync(request, Cancel);

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal([2, 3, 4, 5], await response.Content.ReadAsByteArrayAsync(Cancel));
    }

    [Theory]
    [InlineData("ar", "خريطة تفاعلية للأصول", "بحالة جيدة")]
    [InlineData("en", "Interactive asset map", "Good")]
    public async Task TC16_Page_texts_and_legend_follow_the_language(string language, string mapName, string status)
    {
        using var client = await DevelopmentAsync();
        (await client.PostFormAsync("/language", await client.GetPageAsync("/"), ("language", language), ("returnUrl", "/"))).Dispose();

        var html = WebUtility.HtmlDecode(await client.GetStringAsync(MapCheckEndpoints.Path, Cancel));

        Assert.Contains($"data-label=\"{mapName}\"", html);
        Assert.Contains($"<span class=\"nds-label\">{status}</span>", html);
        Assert.DoesNotContain("DevMap.", html);
    }

    private Task<HttpClient> DevelopmentAsync() => data.App
        .WithWebHostBuilder(builder => builder.UseEnvironment("Development").UseSetting(MapCheckEndpoints.BasemapFileSetting, _basemap))
        .SignedInAsync(UserRole.Viewer);

    public void Dispose() => File.Delete(_basemap);
}
