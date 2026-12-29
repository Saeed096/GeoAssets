using System.Net;
using System.Net.Http.Headers;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-40 — A photo is sent to signed-in users only, and never for a deleted asset (T-11; F-08.AC-06; F-13; D-012; BR-5). See docs/06-testing/TC-40-asset-photo.md.</summary>
[Trait("TC", "TC-40")]
public sealed class AssetPhotoTests : IClassFixture<MigratedDatabase>, IDisposable
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

    private readonly MigratedDatabase _data;
    private readonly WebApplicationFactory<Program> _app;
    private readonly string _root = Directory.CreateTempSubdirectory("geoassets-t11-").FullName;

    public AssetPhotoTests(MigratedDatabase data)
    {
        _data = data;
        var folder = Directory.CreateDirectory(Path.Combine(_root, "photos")).FullName;
        File.WriteAllBytes(Path.Combine(folder, "one.png"), Png);
        File.WriteAllBytes(Path.Combine(folder, "two.jpg"), [0xFF, 0xD8, 0xFF]);
        File.WriteAllText(Path.Combine(_root, "secret.png"), "outside the photo folder");
        _app = data.App.WithWebHostBuilder(builder => builder.UseSetting("Photos:Folder", folder));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("one.png", "image/png")]
    [InlineData("two.jpg", "image/jpeg")]
    public async Task TC40_A_signed_in_user_gets_the_photo_with_its_type(string file, string type)
    {
        var number = await AddAsync(file);
        var viewer = await _app.SignedInAsync(UserRole.Viewer);

        using var response = await viewer.GetAsync($"/photos/{number}", Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(type, response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["nosniff"], response.Headers.GetValues("X-Content-Type-Options"));
        Assert.Equal(await File.ReadAllBytesAsync(Path.Combine(_root, "photos", file), Cancel), await response.Content.ReadAsByteArrayAsync(Cancel));
    }

    /// <summary>The browser may keep the photo, but it asks again each time, so the permission is checked again.</summary>
    [Fact]
    public async Task TC40_A_kept_photo_is_checked_again_at_every_use()
    {
        var number = await AddAsync("one.png");
        var viewer = await _app.SignedInAsync(UserRole.Viewer);
        viewer.DefaultRequestHeaders.Remove("Accept"); // an image, not a page: a page renews the session and is never kept
        using var first = await viewer.GetAsync($"/photos/{number}", Cancel);
        Assert.True(first.Headers.CacheControl is { NoCache: true, Private: true });

        async Task<HttpStatusCode> AgainAsync(HttpClient browser)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"/photos/{number}");
            request.Headers.IfNoneMatch.Add(first.Headers.ETag!);
            using var response = await browser.SendAsync(request, Cancel);
            return response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.NotModified, await AgainAsync(viewer));
        Assert.Equal(HttpStatusCode.Redirect, await AgainAsync(_app.Browser()));
        await DeleteAsync(number);
        Assert.Equal(HttpStatusCode.NotFound, await AgainAsync(viewer));
    }

    [Fact]
    public async Task TC40_A_guest_gets_no_photo()
    {
        var number = await AddAsync("one.png");
        var guest = _app.Browser();
        using var page = await guest.GetAsync($"/photos/{number}", Cancel);
        page.AssertSentToSignIn();

        guest.DefaultRequestHeaders.Remove("Accept");
        guest.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("image/*"));
        using var image = await guest.GetAsync($"/photos/{number}", Cancel);
        Assert.Equal(HttpStatusCode.Unauthorized, image.StatusCode);
        Assert.Empty(await image.Content.ReadAsByteArrayAsync(Cancel));
    }

    [Theory]
    [InlineData(null)] // no photo
    [InlineData("lost.png")] // the file is gone
    [InlineData("../secret.png")] // never outside the folder
    public async Task TC40_Without_a_photo_file_the_answer_is_not_found(string? file)
    {
        var viewer = await _app.SignedInAsync(UserRole.Viewer);

        using var response = await viewer.GetAsync($"/photos/{await AddAsync(file)}", Cancel);
        using var unknown = await viewer.GetAsync("/photos/999999999", Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private async Task<long> AddAsync(string? photo)
    {
        var category = MigratedDatabase.NewCategory();
        await _data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id);
        asset.PhotoFile = photo;
        await _data.SaveAsync(asset);
        return asset.AssetNumber;
    }

    private Task<int> DeleteAsync(long number) => _data.QueryAsync(async db =>
    {
        (await db.Assets.SingleAsync(a => a.AssetNumber == number, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
        return await db.SaveChangesAsync(Cancel);
    });

    public void Dispose()
    {
        _app.Dispose();
        Directory.Delete(_root, recursive: true);
    }
}
