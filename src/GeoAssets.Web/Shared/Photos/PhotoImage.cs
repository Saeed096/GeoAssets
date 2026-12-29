using SkiaSharp;

namespace GeoAssets.Web.Shared.Photos;

/// <summary>
/// Checks an uploaded photo and writes it again, so only the picture itself is stored: no hidden content, no place where it was taken
/// (BR-9, D-012). The only class that uses SkiaSharp (D-034).
/// </summary>
public static class PhotoImage
{
    public const int MaxBytes = 5 * 1024 * 1024;

    /// <summary>A small file can hold a huge picture. This keeps the memory of one save in bounds; phone photos are far below it.</summary>
    private const long MaxPixels = 50_000_000;

    /// <summary>The long side of a stored photo. A larger one makes the details page too slow (D-040).</summary>
    private const int MaxSide = 1600;

    private const int JpegQuality = 90;

    /// <summary>".jpg" or ".png" by the first bytes of the file, never by its name. Null for any other type.</summary>
    public static string? ExtensionOf(ReadOnlySpan<byte> file) =>
        file.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? ".jpg"
        : file.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? ".png"
        : null;

    /// <summary>The same picture in the same type, upright and at most <see cref="MaxSide"/> pixels long. Null when it cannot be opened completely or is too large.</summary>
    public static byte[]? Rewrite(byte[] file)
    {
        using var data = SKData.CreateCopy(file);
        using var codec = SKCodec.Create(data);
        if (codec is null || (long)codec.Info.Width * codec.Info.Height > MaxPixels)
        {
            return null;
        }

        var opaque = codec.Info.AlphaType == SKAlphaType.Opaque;
        using var picture = new SKBitmap(new SKImageInfo(
            codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, opaque ? SKAlphaType.Opaque : SKAlphaType.Premul, SKColorSpace.CreateSrgb()));
        if (codec.GetPixels(picture.Info, picture.GetPixels()) != SKCodecResult.Success)
        {
            return null;
        }

        using var smaller = Smaller(picture);
        using var upright = Upright(smaller ?? picture, codec.EncodedOrigin);
        using var written = (upright ?? smaller ?? picture).Encode(ExtensionOf(file) == ".png" ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg, JpegQuality);
        return written?.ToArray();
    }

    /// <summary>The picture with its long side at <see cref="MaxSide"/> and the same proportions. Null when it is not longer than that.</summary>
    private static SKBitmap? Smaller(SKBitmap picture)
    {
        var side = Math.Max(picture.Width, picture.Height);
        if (side <= MaxSide)
        {
            return null;
        }

        int Scaled(int length) => Math.Max(1, (int)Math.Round((double)length * MaxSide / side));
        return picture.Resize(
            picture.Info.WithSize(Scaled(picture.Width), Scaled(picture.Height)), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
    }

    /// <summary>A phone writes how it was held beside the picture. That note is not kept, so the picture itself is turned. Null when nothing has to turn.</summary>
    private static SKBitmap? Upright(SKBitmap picture, SKEncodedOrigin origin)
    {
        if (origin == SKEncodedOrigin.TopLeft)
        {
            return null;
        }

        // The last four of the eight positions lie on their side.
        var lies = origin >= SKEncodedOrigin.LeftTop;
        var info = lies ? picture.Info.WithSize(picture.Height, picture.Width) : picture.Info;
        float w = info.Width, h = info.Height;
        var turned = new SKBitmap(info);
        using var canvas = new SKCanvas(turned);
        canvas.Clear(SKColors.Transparent);
        canvas.SetMatrix(origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, w, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, w, -1, 0, h, 0, 0, 1),
            _ => new SKMatrix(0, 1, 0, -1, 0, h, 0, 0, 1), // LeftBottom
        });
        canvas.DrawBitmap(picture, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
        return turned;
    }
}
