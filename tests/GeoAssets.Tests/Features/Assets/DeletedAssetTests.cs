using System.Net;
using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-55 — A deleted asset is hidden everywhere, and its number, category and photo file are kept (T-15; F-06.AC-02, AC-04 to AC-07; BR-2, BR-5, BR-6, BR-8; D-012). See docs/06-testing/TC-55-deleted-asset-is-hidden.md.</summary>
[Trait("TC", "TC-55")]
public sealed class DeletedAssetTests : IClassFixture<MigratedDatabase>, IDisposable
{
    private readonly MigratedDatabase _data;
    private readonly WebApplicationFactory<Program> _app;
    private readonly string _photos = Directory.CreateTempSubdirectory("geoassets-t15-").FullName;

    public DeletedAssetTests(MigratedDatabase data)
    {
        _data = data;
        File.WriteAllBytes(Path.Combine(_photos, "one.png"), [0x89, 0x50, 0x4E, 0x47, 1, 2, 3]);
        _app = data.App.WithWebHostBuilder(builder => builder.UseSetting("Photos:Folder", _photos));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(UserRole.Administrator)]
    [InlineData(UserRole.Viewer)]
    public async Task TC55_BR5_After_the_delete_the_asset_is_nowhere(UserRole role)
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var user = await _app.SignedInAsync(role);
        var name = MigratedDatabase.Unique("نافورة");
        var asset = await AddAsync(name);
        // The list, the search by name and by number, and each filter; the map takes the same ones.
        string[] filters = ["", $"?q={Uri.EscapeDataString(name)}", $"?q={asset.AssetNumber}", $"?category={asset.CategoryId}", "?status=1", $"?q={asset.AssetNumber}&show={asset.AssetNumber}"];
        foreach (var filter in filters)
        {
            Assert.Contains(name, await user.GetPageAsync("/assets" + filter));
            Assert.Contains(asset.AssetNumber, await PointsAsync(user, filter));
        }

        using (var photo = await user.GetAsync($"/photos/{asset.AssetNumber}", Cancel))
        {
            Assert.Equal(HttpStatusCode.OK, photo.StatusCode);
        }

        await DeleteAsync(admin, asset.AssetNumber);

        foreach (var filter in filters)
        {
            // The search box still holds the name, so look for the row: the link to the details.
            Assert.DoesNotContain($"/assets/{asset.AssetNumber}", await user.GetPageAsync("/assets" + filter));
            Assert.DoesNotContain(asset.AssetNumber, await PointsAsync(user, filter));
        }

        foreach (var address in new[] { $"/assets/{asset.AssetNumber}", $"/photos/{asset.AssetNumber}" })
        {
            using var response = await user.GetAsync(address, Cancel);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.DoesNotContain(name, await response.Content.ReadAsStringAsync(Cancel));
        }

        // D-012: the record is kept, so its photo is too.
        Assert.True(File.Exists(Path.Combine(_photos, "one.png")));
    }

    [Fact]
    public async Task TC55_BR2_The_number_is_never_given_again()
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var deleted = await AddAsync("نافورة");
        await DeleteAsync(admin, deleted.AssetNumber);

        var next = await AddAsync("نافورة");

        Assert.True(next.AssetNumber > deleted.AssetNumber);
        // Not even by hand: the kept row holds the number.
        var refused = await _data.RefusedSqlAsync($"UPDATE assets SET asset_number = {deleted.AssetNumber} WHERE asset_number = {next.AssetNumber}");
        Assert.Equal("23505", refused.SqlState);
    }

    [Fact]
    public async Task TC55_BR8_Its_category_still_cannot_be_deleted()
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var asset = await AddAsync("نافورة");
        await DeleteAsync(admin, asset.AssetNumber);

        using var response = await admin.PostFormAsync($"/categories/{asset.CategoryId}/delete", await admin.GetPageAsync("/categories"));

        Assert.Contains("مستخدم في أصول (نشطة أو محذوفة)", await admin.GetPageAsync("/categories"));
        Assert.True(await _data.QueryAsync(db => db.Categories.AnyAsync(c => c.Id == asset.CategoryId, Cancel)));
    }

    [Fact]
    public async Task TC55_BR6_Out_of_service_is_not_deleted()
    {
        var viewer = await _app.SignedInAsync(UserRole.Viewer);
        var asset = await AddAsync("نافورة", AssetStatus.OutOfService);
        var filter = $"?q={asset.AssetNumber}";

        Assert.Contains($"/assets/{asset.AssetNumber}", await viewer.GetPageAsync("/assets" + filter));
        Assert.Contains(asset.AssetNumber, await PointsAsync(viewer, filter));
        Assert.Contains("خارج الخدمة", await viewer.GetPageAsync($"/assets/{asset.AssetNumber}"));
    }

    private static async Task DeleteAsync(HttpClient admin, long number)
    {
        using var response = await admin.PostFormAsync($"/assets/{number}/delete", await admin.GetPageAsync($"/assets/{number}"));
        Assert.Equal("/assets", response.PathOf());
        Assert.Contains($"حُذف الأصل {number}.", await admin.GetPageAsync("/assets"));
    }

    private static async Task<List<long>> PointsAsync(HttpClient user, string filter)
    {
        using var json = JsonDocument.Parse(await user.GetPageAsync("/api/assets/points" + filter));
        return [.. json.RootElement.GetProperty("features").EnumerateArray().Select(f => f.GetProperty("properties").GetProperty("n").GetInt64())];
    }

    private async Task<Asset> AddAsync(string name, AssetStatus status = AssetStatus.Good)
    {
        var category = MigratedDatabase.NewCategory();
        await _data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id, name);
        (asset.PhotoFile, asset.Status) = ("one.png", status);
        await _data.SaveAsync(asset);
        return asset;
    }

    public void Dispose()
    {
        _app.Dispose();
        Directory.Delete(_photos, recursive: true);
    }
}
