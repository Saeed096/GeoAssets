using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-63 — The photo of an asset is kept, replaced or removed, and its old file goes only after the save (T-14; F-05.AC-05; BR-9; D-012, D-034). See docs/06-testing/TC-63-edit-photo.md.</summary>
[Trait("TC", "TC-63")]
public sealed class EditPhotoTests : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private readonly MigratedDatabase _data;
    private readonly WebApplicationFactory<Program> _app;
    private readonly string _folder = Directory.CreateTempSubdirectory("geoassets-t14-").FullName;
    private HttpClient _admin = null!;

    public EditPhotoTests(MigratedDatabase data)
    {
        _data = data;
        _app = data.App.WithWebHostBuilder(builder => builder.UseSetting("Photos:Folder", _folder));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await _app.SignedInAsync(UserRole.Administrator);

    public async ValueTask DisposeAsync()
    {
        _admin.Dispose();
        await _app.DisposeAsync();
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task TC63_A_save_without_a_new_photo_keeps_the_photo()
    {
        var (number, old) = await AddWithPhotoAsync();
        var form = await EditForm.OpenAsync(_admin, number);
        var html = await _admin.GetPageAsync(form.Page);
        Assert.Contains("الصورة الحالية", MarkupSkeleton.Element(html, "<div class=\"nds-file-list\" id=\"photo-current\"", "div"));
        // NDS puts a new photo in the first list and shows only the first row there, so that list must start empty.
        Assert.EndsWith("id=\"photo-files\" aria-live=\"polite\"></div>", MarkupSkeleton.Element(html, "<div class=\"nds-file-list\"", "div"));
        Assert.Contains("استبدال الصورة", html);

        await (form with { Name = "اسم جديد" }).SaveEditAsync(_admin);

        Assert.Equal(old, (await EditForm.RowAsync(_data, number)).PhotoFile);
        Assert.Equal([old], Files());
    }

    /// <summary>The browser keeps a photo and asks "is it still this one?" with its tag. After a replacement the answer is the new photo.</summary>
    [Fact]
    public async Task TC63_A_new_photo_replaces_the_old_one_and_a_browser_does_not_show_the_old_one_again()
    {
        var (number, old) = await AddWithPhotoAsync();
        using var before = await _admin.GetAsync($"/photos/{number}", Cancel);
        var tag = before.Headers.ETag!;
        using (var same = await AskAgainAsync(number, tag))
        {
            Assert.Equal(HttpStatusCode.NotModified, same.StatusCode);
        }

        // "Remove" was pressed before the new photo was chosen: the new photo wins.
        await ((await EditForm.OpenAsync(_admin, number)).WithoutPhoto() with { Photo = Picture(SKColors.Blue, SKEncodedImageFormat.Png), PhotoName = "b.png" }).SaveEditAsync(_admin);

        var name = (await EditForm.RowAsync(_data, number)).PhotoFile!;
        Assert.NotEqual(old, name);
        Assert.Equal([name], Files());
        using var after = await AskAgainAsync(number, tag);
        Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.True(after.Headers.CacheControl!.NoCache);
        using var shown = SKBitmap.Decode(await after.Content.ReadAsByteArrayAsync(Cancel));
        Assert.Equal(SKColors.Blue, shown.GetPixel(5, 5));
    }

    [Fact]
    public async Task TC63_A_removed_photo_is_gone_from_the_asset_and_the_disk()
    {
        var (number, _) = await AddWithPhotoAsync();

        await (await EditForm.OpenAsync(_admin, number)).WithoutPhoto().SaveEditAsync(_admin);

        Assert.Null((await EditForm.RowAsync(_data, number)).PhotoFile);
        Assert.Empty(Files());
        using var photo = await _admin.GetAsync($"/photos/{number}", Cancel);
        Assert.Equal(HttpStatusCode.NotFound, photo.StatusCode);
        Assert.DoesNotContain($"/photos/{number}", await _admin.GetPageAsync($"/assets/{number}"));
        var edit = await _admin.GetPageAsync(EditForm.AddressOf(number));
        Assert.DoesNotContain("الصورة الحالية", edit);
        Assert.Contains("اختر صورة", edit);
    }

    [Fact]
    public async Task TC63_An_asset_without_a_photo_gets_one()
    {
        var asset = await EditForm.AddAsync(_data);

        await ((await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Photo = Picture(SKColors.Red) }).SaveEditAsync(_admin);

        Assert.Equal([(await EditForm.RowAsync(_data, asset.AssetNumber)).PhotoFile], Files());
    }

    [Theory]
    [InlineData("a wrong name", false)]
    [InlineData("a wrong name", true)]
    [InlineData("a PDF", false)]
    [InlineData("a damaged photo", false)]
    [InlineData("an old version", false)]
    [InlineData("an old version", true)]
    [InlineData("a deleted category", false)]
    [InlineData("a deleted category", true)]
    [InlineData("a database error", false)]
    [InlineData("a database error", true)]
    public async Task TC63_A_refused_or_failed_save_keeps_the_old_photo_and_leaves_no_new_file(string failure, bool remove)
    {
        await _data.QueryAsync(db => db.Database.ExecuteSqlRawAsync(
            """
            CREATE OR REPLACE FUNCTION fail_for_test() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF NEW.name = 'a deleted category' THEN RAISE foreign_key_violation USING CONSTRAINT = 'fk_assets_category'; END IF;
              IF NEW.name = 'a database error' THEN RAISE EXCEPTION 'made by TC-63'; END IF;
              RETURN NEW;
            END $$;
            CREATE OR REPLACE TRIGGER fail_for_test BEFORE UPDATE ON assets FOR EACH ROW EXECUTE FUNCTION fail_for_test();
            """, Cancel));
        var (number, old) = await AddWithPhotoAsync();
        var form = (await EditForm.OpenAsync(_admin, number)) with { Name = failure };
        form = remove ? form.WithoutPhoto() : form with { Photo = Picture(SKColors.Blue) };
        form = failure switch
        {
            "a wrong name" => form with { Name = "" },
            "a PDF" => form with { Photo = "%PDF-1.7 ..."u8.ToArray() },
            "a damaged photo" => form with { Photo = [0xFF, 0xD8, 0xFF, 0] },
            "an old version" => form with { More = [.. form.More.Select(m => m.Name == "version" ? ("version", "1") : m)] },
            _ => form,
        };
        var before = await EditForm.RowAsync(_data, number);

        using var response = await form.PostAsync(_admin);

        Assert.Equal(failure == "a database error" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, response.StatusCode);
        await EditForm.AssertUnchangedAsync(_data, before);
        Assert.Equal([old], Files());
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var html = await response.Content.ReadAsStringAsync(Cancel);
            Assert.Contains("الصورة الحالية", html); // it still has one
            Assert.Equal(remove ? "true" : "", EditForm.Hidden(html, "removePhoto")); // and the choice to remove it is kept
        }
    }

    /// <summary>The save already worked, so a file that cannot be deleted now is a line in the log, not an error page.</summary>
    [Fact]
    public async Task TC63_An_old_file_that_cannot_be_deleted_does_not_turn_a_good_save_into_an_error()
    {
        var (number, old) = await AddWithPhotoAsync();
        var form = await EditForm.OpenAsync(_admin, number);

        // On Windows an open file cannot be deleted. On Linux it can, and then this test only repeats the one above.
        await using (new FileStream(Path.Combine(_folder, old), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            await form.WithoutPhoto().SaveEditAsync(_admin);
        }

        Assert.Null((await EditForm.RowAsync(_data, number)).PhotoFile);
    }

    private async Task<HttpResponseMessage> AskAgainAsync(long number, System.Net.Http.Headers.EntityTagHeaderValue tag)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/photos/{number}");
        request.Headers.IfNoneMatch.Add(tag);
        return await _admin.SendAsync(request, Cancel);
    }

    private async Task<(long Number, string File)> AddWithPhotoAsync()
    {
        var number = await ((await RegisterForm.NewAsync(_data)) with { Photo = Picture(SKColors.Red) }).SaveAsync(_admin);
        return (number, (await EditForm.RowAsync(_data, number)).PhotoFile!);
    }

    private string[] Files() => [.. Directory.GetFiles(_folder).Select(f => Path.GetFileName(f))];

    private static byte[] Picture(SKColor colour, SKEncodedImageFormat format = SKEncodedImageFormat.Jpeg)
    {
        using var bitmap = new SKBitmap(20, 20);
        bitmap.Erase(colour);
        using var file = bitmap.Encode(format, 95);
        return file.ToArray();
    }
}
