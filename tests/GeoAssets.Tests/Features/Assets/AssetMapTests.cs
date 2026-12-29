using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.Assets;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-41 — The map on the assets page: basemap, controls, legend and texts (T-11; F-08.AC-01, AC-03, AC-09, AC-10, AC-13; D-005, D-011, D-029). See docs/06-testing/TC-41-map-on-the-assets-page.md.</summary>
[Trait("TC", "TC-41")]
public sealed partial class AssetMapTests : IClassFixture<MigratedDatabase>, IDisposable
{
    private readonly MigratedDatabase _data;
    private readonly WebApplicationFactory<Program> _app;
    private readonly string _basemap = Path.GetTempFileName();

    public AssetMapTests(MigratedDatabase data)
    {
        _data = data;
        File.WriteAllBytes(_basemap, [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]);
        _app = data.App.WithWebHostBuilder(builder => builder.UseSetting(Basemap.FileSetting, _basemap));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC41_The_basemap_is_read_in_parts_by_signed_in_users()
    {
        var viewer = await _app.SignedInAsync(UserRole.Viewer);
        viewer.DefaultRequestHeaders.Remove("Accept"); // a script, not a page

        using var response = await viewer.SendAsync(PartRequest(), Cancel);

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal([2, 3, 4, 5], await response.Content.ReadAsByteArrayAsync(Cancel));
        Assert.NotNull(response.Headers.ETag); // the reader notices a new basemap by it
        Assert.True(response.Headers.CacheControl?.Private);
    }

    [Fact]
    public async Task TC41_A_guest_gets_no_part_of_the_basemap()
    {
        var guest = _app.Browser();
        guest.DefaultRequestHeaders.Remove("Accept");

        using var response = await guest.SendAsync(PartRequest(), Cancel);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsByteArrayAsync(Cancel));
    }

    [Fact]
    public async Task TC41_Without_the_basemap_file_the_page_still_opens()
    {
        await using var app = _data.App.WithWebHostBuilder(builder => builder.UseSetting(Basemap.FileSetting, _basemap + "-missing"));
        var viewer = await app.SignedInAsync(UserRole.Viewer);

        using var response = await viewer.SendAsync(PartRequest(), Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("id=\"map\"", await viewer.GetPageAsync("/assets"));
    }

    /// <summary>D-029: the containers read the file from the folder next to the compose file, and cannot change it.</summary>
    [Fact]
    public async Task TC41_The_compose_file_gives_the_app_the_basemap_folder_read_only()
    {
        var compose = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "deploy", "docker-compose.yml"), Cancel);

        Assert.Contains("Basemap__File: /data/basemap/ksa.pmtiles", compose);
        Assert.Contains("- ./basemap:/data/basemap:ro", compose);
    }

    [Theory]
    [InlineData("ar", "خريطة تفاعلية للأصول", "كل الأصول النشطة", "لا توجد أصول على الخريطة", "الأصول في النتيجة الحالية")]
    [InlineData("en", "Interactive asset map", "All active assets", "No assets on the map", "Assets in the current result")]
    public async Task TC41_Texts_controls_and_legend_follow_the_language(string language, string canvas, string all, string none, string some)
    {
        var name = MigratedDatabase.Unique("أصل");
        var category = MigratedDatabase.NewCategory();
        await _data.SaveAsync(category);
        await _data.SaveAsync(MigratedDatabase.NewAsset(category.Id, name));
        var viewer = await _app.SignedInAsync(UserRole.Viewer);
        (await viewer.PostFormAsync("/language", await viewer.GetPageAsync("/"), ("language", language), ("returnUrl", "/"))).Dispose();

        var html = await viewer.GetPageAsync("/assets");

        Assert.Contains($"data-label=\"{canvas}\"", html);
        Assert.Contains(all, Card(html));
        Assert.Contains(none, Card(await viewer.GetPageAsync("/assets?q=nothing-has-this-name")));
        Assert.Contains(some, Card(await viewer.GetPageAsync("/assets?q=" + Uri.EscapeDataString(name))));
        Assert.DoesNotContain("Map.", Card(html)); // a missing text shows its key
        // Every control has a name (AX-6).
        var buttons = ButtonPattern().Matches(Card(html)).Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(3, buttons.Count);
        Assert.All(buttons, button => Assert.Matches("<span class=\"nds-label\">[^<]+</span>", button));
        // The legend: every status with its icon and text, and the group (AX-3).
        var legend = MarkupSkeleton.Element(html, "<div class=\"nds-flex nds-wrap\" role=\"group\"", "div");
        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "partials", "map-legend.html"), Cancel);
        Assert.Equal(MarkupSkeleton.Of(prototype), MarkupSkeleton.Of(legend));
        Assert.Equal(TextsOf(prototype, language), LabelPattern().Matches(legend).Select(m => m.Groups[1].Value));
    }

    private static string Card(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-card nds-stroke\" role=\"region\"", "div");

    private static IEnumerable<string> TextsOf(string prototype, string language) =>
        PrototypeLabelPattern().Matches(prototype).Select(m => m.Groups[language].Value);

    private static HttpRequestMessage PartRequest()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/basemap/ksa.pmtiles");
        request.Headers.Range = new RangeHeaderValue(2, 5);
        return request;
    }

    public void Dispose()
    {
        _app.Dispose();
        File.Delete(_basemap);
    }

    [GeneratedRegex("<button (.*?)</button>", RegexOptions.Singleline)]
    private static partial Regex ButtonPattern();

    [GeneratedRegex("<span class=\"nds-label\">([^<]*)</span>")]
    private static partial Regex LabelPattern();

    [GeneratedRegex("<span class=\"nds-label\" data-en=\"(?<en>[^\"]*)\">(?<ar>[^<]*)</span>")]
    private static partial Regex PrototypeLabelPattern();
}
