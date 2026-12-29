using System.Globalization;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;

namespace GeoAssets.Web.Shared.Time;

/// <summary>
/// The one date format of the interface (BR-13, F-11.AC-08): Gregorian <c>DD/MM/YYYY</c> in Saudi time, the
/// same in Arabic and English, with Western digits as in the approved prototypes. It never uses the request
/// culture, so an Arabic page can never show a Hijri (Umm al-Qura) date or other digits.
/// </summary>
public static class SaudiDate
{
    public const string Pattern = "dd/MM/yyyy";

    /// <summary>The Saudi calendar day of <paramref name="instant"/>, as DD/MM/YYYY.</summary>
    public static string Format(DateTimeOffset instant) =>
        SaudiTime.ToSaudi(instant).ToString(Pattern, CultureInfo.InvariantCulture);

    public static string Format(DateOnly day) => day.ToString(Pattern, CultureInfo.InvariantCulture);

    /// <summary>A typed DD/MM/YYYY, or null when it is not a day. The first and last year .NET knows are refused: their Saudi midnight can fall outside its range.</summary>
    public static DateOnly? Parse(string typed) =>
        DateOnly.TryParseExact(typed, Pattern, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) && day.Year is > 1 and < 9999
            ? day
            : null;

    /// <summary>Midnight at the start of <paramref name="day"/> in Saudi Arabia, as UTC for the database.</summary>
    public static DateTimeOffset StartOf(DateOnly day)
    {
        var midnight = day.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(midnight, SaudiTime.Zone.GetUtcOffset(midnight)).ToUniversalTime();
    }

    /// <summary>
    /// <c>&lt;time datetime="YYYY-MM-DD" dir="ltr"&gt;DD/MM/YYYY&lt;/time&gt;</c>: a machine-readable date for
    /// assistive technology; dir="ltr" keeps the day/month/year order inside right-to-left text.
    /// </summary>
    public static IHtmlContent Html(DateTimeOffset instant) =>
        Html(DateOnly.FromDateTime(SaudiTime.ToSaudi(instant).DateTime));

    public static HtmlString Html(DateOnly day)
    {
        var iso = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new HtmlString($"<time datetime=\"{iso}\" dir=\"ltr\">{HtmlEncoder.Default.Encode(Format(day))}</time>");
    }
}
