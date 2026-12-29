using System.Buffers.Binary;
using System.Net;
using System.Text;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-46 — The photo is checked by its content and size, written again, and never left behind (T-12; F-04.AC-06; BR-9; D-012, D-034, D-040). See docs/06-testing/TC-46-register-photo.md.</summary>
[Trait("TC", "TC-46")]
public sealed class RegisterPhotoTests : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private const int MaxBytes = 5 * 1024 * 1024;
    private const string Hidden = "HIDDEN-PLACE-24.7136";

    private readonly MigratedDatabase _data;
    private readonly WebApplicationFactory<Program> _app;
    private readonly string _root = Directory.CreateTempSubdirectory("geoassets-t12-").FullName;
    private readonly string _folder;
    private HttpClient _admin = null!;

    public RegisterPhotoTests(MigratedDatabase data)
    {
        _data = data;
        _folder = Path.Combine(_root, "photos"); // not there yet: the first photo makes it
        _app = data.App.WithWebHostBuilder(builder => builder.UseSetting("Photos:Folder", _folder));
    }

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await _app.SignedInAsync(UserRole.Administrator);

    [Theory]
    [InlineData(SKEncodedImageFormat.Jpeg, "image/jpeg", ".jpg")]
    [InlineData(SKEncodedImageFormat.Png, "image/png", ".png")]
    public async Task TC46_A_photo_is_saved_under_a_random_name_and_shown_with_the_asset(SKEncodedImageFormat format, string type, string extension)
    {
        var number = await SaveAsync(Picture(format), "my-street.jpg");

        var name = (await RegisterForm.FindAsync(_data, number))!.PhotoFile!;
        Assert.Matches($"^[0-9a-f]{{32}}\\{extension}$", name);
        Assert.Equal([name], Files());
        using var photo = await _admin.GetAsync($"/photos/{number}", Cancel);
        Assert.Equal(type, photo.Content.Headers.ContentType?.MediaType);
        using var shown = SKBitmap.Decode(await photo.Content.ReadAsByteArrayAsync(Cancel));
        Assert.Equal((60, 40), (shown.Width, shown.Height));
        AssertRed(shown.GetPixel(10, 20));
        Assert.Contains($"src=\"/photos/{number}\"", await _admin.GetPageAsync($"/assets/{number}"));
    }

    /// <summary>D-012: hidden content and the place where the photo was taken are not stored. A phone writes the rotation beside the picture, so it must be applied.</summary>
    [Fact]
    public async Task TC46_Only_the_picture_is_stored_and_a_phone_photo_stands_upright()
    {
        var number = await SaveAsync([.. WithExif(Picture(SKEncodedImageFormat.Jpeg), orientation: 6), .. Encoding.ASCII.GetBytes(Hidden)]);

        var stored = await StoredAsync(number);
        Assert.DoesNotContain(Hidden, Encoding.Latin1.GetString(stored));
        Assert.DoesNotContain("Exif", Encoding.Latin1.GetString(stored));
        using var bitmap = SKBitmap.Decode(stored);
        Assert.Equal((40, 60), (bitmap.Width, bitmap.Height)); // turned by a quarter, clockwise
        AssertRed(bitmap.GetPixel(20, 10)); // the red left half is on top now
        AssertBlue(bitmap.GetPixel(20, 50));
    }

    /// <summary>D-040, BUG-25: a large photo makes the details page too slow. The long side becomes 1600 pixels, whichever side it is after the turn.</summary>
    [Theory]
    [InlineData(SKEncodedImageFormat.Jpeg, 4000, 3000, 1, 1600, 1200)]
    [InlineData(SKEncodedImageFormat.Png, 3000, 4000, 1, 1200, 1600)]
    [InlineData(SKEncodedImageFormat.Jpeg, 4000, 3000, 6, 1200, 1600)]
    [InlineData(SKEncodedImageFormat.Jpeg, 1601, 1, 1, 1600, 1)]
    [InlineData(SKEncodedImageFormat.Jpeg, 1600, 1200, 1, 1600, 1200)]
    public async Task TC46_BUG25_A_large_photo_is_stored_with_at_most_1600_pixels(
        SKEncodedImageFormat format, int width, int height, int orientation, int storedWidth, int storedHeight)
    {
        var photo = Picture(format, width, height);
        var number = await SaveAsync(orientation == 1 ? photo : WithExif(photo, (ushort)orientation));

        using var stored = SKBitmap.Decode(await StoredAsync(number));
        Assert.Equal((storedWidth, storedHeight), (stored.Width, stored.Height));
        AssertRed(stored.GetPixel(0, 0));
        AssertBlue(stored.GetPixel(storedWidth - 1, storedHeight - 1));
    }

    [Fact]
    public async Task TC46_A_transparent_PNG_stays_transparent_and_loses_its_hidden_text()
    {
        using var source = new SKBitmap(20, 20, SKColorType.Rgba8888, SKAlphaType.Unpremul);
        source.Erase(SKColors.Transparent);

        var number = await SaveAsync([.. Encoded(source, SKEncodedImageFormat.Png), .. Encoding.ASCII.GetBytes(Hidden)], "a.png");

        var stored = await StoredAsync(number);
        Assert.DoesNotContain(Hidden, Encoding.Latin1.GetString(stored));
        using var bitmap = SKBitmap.Decode(stored);
        Assert.Equal(0, bitmap.GetPixel(5, 5).Alpha);
    }

    [Fact]
    public async Task TC46_BR9_A_photo_of_exactly_5_MB_is_accepted()
    {
        var picture = Picture(SKEncodedImageFormat.Jpeg);
        Array.Resize(ref picture, MaxBytes);

        Assert.NotEmpty(await StoredAsync(await SaveAsync(picture)));
    }

    [Theory]
    [InlineData("one byte over 5 MB")]
    [InlineData("a PDF named .jpg")]
    [InlineData("a GIF named .png")]
    [InlineData("an empty file")]
    public async Task TC46_BR9_Another_type_or_size_is_refused_with_the_allowed_types_and_size(string which)
    {
        var (file, name) = which switch
        {
            "one byte over 5 MB" => (Resized(Picture(SKEncodedImageFormat.Jpeg), MaxBytes + 1), "a.jpg"),
            "a PDF named .jpg" => ("%PDF-1.7 ..."u8.ToArray(), "a.jpg"),
            "a GIF named .png" => ("GIF89a......"u8.ToArray(), "a.png"),
            _ => (Array.Empty<byte>(), "a.jpg"),
        };

        await AssertRefusedAsync(file, name, "ar", "اختر صورة واحدة بصيغة JPG أو PNG لا يزيد حجمها على 5 ميجابايت");
        await AssertRefusedAsync(file, name, "en", "choose one JPG or PNG photo of 5 MB or less");
    }

    /// <summary>The first bytes are right but the rest is not a picture, or it would need too much memory to open.</summary>
    [Theory]
    [InlineData("damaged")]
    [InlineData("cut off")]
    [InlineData("60 megapixels")]
    public async Task TC46_A_picture_that_cannot_be_opened_is_refused_and_the_message_says_what_to_do(string which)
    {
        var png = Picture(SKEncodedImageFormat.Png, 400, 400);
        byte[] file;
        if (which == "60 megapixels")
        {
            using var huge = new SKBitmap(10_000, 6_000, SKColorType.Gray8, SKAlphaType.Opaque);
            file = Encoded(huge, SKEncodedImageFormat.Png);
            Assert.InRange(file.Length, 1, MaxBytes);
        }
        else
        {
            file = which == "damaged" ? [.. png[..8], .. new byte[200]] : png[..(png.Length / 2)];
        }

        await AssertRefusedAsync(file, "a.png", "ar", "تعذّر فتح الصورة");
        await AssertRefusedAsync(file, "a.png", "en", "could not be opened");
    }

    [Theory]
    [InlineData("a refused form")]
    [InlineData("a deleted category")]
    [InlineData("a database error")]
    public async Task TC46_A_save_that_fails_leaves_no_photo_file(string failure)
    {
        await _data.QueryAsync(db => db.Database.ExecuteSqlRawAsync(
            """
            CREATE OR REPLACE FUNCTION fail_for_test() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
              IF NEW.name = 'a deleted category' THEN RAISE foreign_key_violation USING CONSTRAINT = 'fk_assets_category'; END IF;
              IF NEW.name = 'a database error' THEN RAISE EXCEPTION 'made by TC-46'; END IF;
              RETURN NEW;
            END $$;
            CREATE OR REPLACE TRIGGER fail_for_test BEFORE INSERT ON assets FOR EACH ROW EXECUTE FUNCTION fail_for_test();
            """, Cancel));
        var form = (await RegisterForm.NewAsync(_data)) with { Name = failure, Photo = Picture(SKEncodedImageFormat.Jpeg) };
        if (failure == "a refused form")
        {
            form = form with { Status = null };
        }

        using var response = await form.PostAsync(_admin);

        Assert.Equal(failure == "a database error" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, response.StatusCode);
        Assert.False(await _data.QueryAsync(db => db.Assets.AnyAsync(a => a.CategoryId == form.CategoryId, Cancel)));
        Assert.Empty(Files());
    }

    private async Task<long> SaveAsync(byte[] photo, string name = "a.jpg") =>
        await ((await RegisterForm.NewAsync(_data)) with { Photo = photo, PhotoName = name }).SaveAsync(_admin);

    private async Task<byte[]> StoredAsync(long number) =>
        await File.ReadAllBytesAsync(Path.Combine(_folder, (await RegisterForm.FindAsync(_data, number))!.PhotoFile!), Cancel);

    private async Task AssertRefusedAsync(byte[] file, string name, string language, string message)
    {
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", language), ("returnUrl", "/"))).Dispose();
        var form = (await RegisterForm.NewAsync(_data)) with { Photo = file, PhotoName = name };

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains(message, MarkupSkeleton.Element(html, "<span class=\"nds-feedback-message\" id=\"asset-photo-error\"", "span"));
        Assert.False(await _data.QueryAsync(db => db.Assets.AnyAsync(a => a.CategoryId == form.CategoryId, Cancel)));
        Assert.Empty(Files());
    }

    private string[] Files() => Directory.Exists(_folder) ? [.. Directory.GetFiles(_folder).Select(f => Path.GetFileName(f))] : [];

    /// <summary>Red on the left half, blue on the right half.</summary>
    private static byte[] Picture(SKEncodedImageFormat format, int width = 60, int height = 40)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.Blue);
        bitmap.Erase(SKColors.Red, new SKRectI(0, 0, width / 2, height));
        return Encoded(bitmap, format);
    }

    private static byte[] Encoded(SKBitmap bitmap, SKEncodedImageFormat format)
    {
        using var data = bitmap.Encode(format, 95);
        return data.ToArray();
    }

    private static byte[] Resized(byte[] file, int length)
    {
        Array.Resize(ref file, length);
        return file;
    }

    /// <summary>Puts an EXIF block after the first two bytes of a JPG, as a phone does: the rotation, and a text.</summary>
    private static byte[] WithExif(byte[] jpeg, ushort orientation)
    {
        byte[] exif =
        [
            .. "Exif\0\0"u8, .. "MM\0*"u8, 0, 0, 0, 8, // big-endian, the first directory at 8
            0, 1, 0x01, 0x12, 0, 3, 0, 0, 0, 1, 0, (byte)orientation, 0, 0, // one entry: Orientation
            0, 0, 0, 0, .. Encoding.ASCII.GetBytes(Hidden),
        ];
        var length = new byte[2];
        BinaryPrimitives.WriteUInt16BigEndian(length, (ushort)(exif.Length + 2));
        return [.. jpeg[..2], 0xFF, 0xE1, .. length, .. exif, .. jpeg[2..]];
    }

    private static void AssertRed(SKColor c) => Assert.True(c.Red > 200 && c.Blue < 60, c.ToString());

    private static void AssertBlue(SKColor c) => Assert.True(c.Blue > 200 && c.Red < 60, c.ToString());

    public async ValueTask DisposeAsync()
    {
        _admin.Dispose();
        await _app.DisposeAsync();
        Directory.Delete(_root, recursive: true);
    }
}
