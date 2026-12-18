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

    /// <summary>
    /// <c>&lt;time datetime="YYYY-MM-DD" dir="ltr"&gt;DD/MM/YYYY&lt;/time&gt;</c>: a machine-readable date for
    /// assistive technology; dir="ltr" keeps the day/month/year order inside right-to-left text.
    /// </summary>
    public static IHtmlContent Html(DateTimeOffset instant)
    {
        var saudi = SaudiTime.ToSaudi(instant);
        var iso = saudi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new HtmlString($"<time datetime=\"{iso}\" dir=\"ltr\">{HtmlEncoder.Default.Encode(Format(instant))}</time>");
    }
}
