using System.Globalization;
using GeoAssets.Web.Shared.Time;

namespace GeoAssets.Tests.Shared.Time;

/// <summary>
/// TC-10 — One date format: Gregorian DD/MM/YYYY in Saudi time, the same in Arabic and English
/// (T-03; BR-13; F-11.AC-08 partial). See docs/06-testing/TC-10-saudi-date-format.md.
/// </summary>
[Trait("TC", "TC-10")]
public sealed class SaudiDateTests
{
    [Theory]
    [InlineData("ar")]
    [InlineData("ar-SA")] // Umm al-Qura (Hijri) calendar by default: must still give the Gregorian date
    [InlineData("en")]
    [InlineData("en-US")] // month first by default: must still give day first
    public void TC10_Dates_are_Gregorian_DD_MM_YYYY_with_Western_digits_in_every_language(string culture)
    {
        var (before, beforeUi) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);

            Assert.Equal("05/03/2026", SaudiDate.Format(new DateTimeOffset(2026, 3, 5, 9, 0, 0, TimeSpan.Zero)));
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (before, beforeUi);
        }
    }

    [Theory]
    [InlineData("2026-12-18T20:59:59Z", "18/12/2026")] // 23:59:59 in Riyadh
    [InlineData("2026-12-18T21:00:00Z", "19/12/2026")] // 00:00 in Riyadh: already the next Saudi day
    [InlineData("2026-12-31T22:30:00+00:00", "01/01/2027")]
    [InlineData("2026-12-19T01:00:00+05:00", "18/12/2026")] // any offset is converted to Saudi time first
    public void TC10_The_day_is_the_Saudi_calendar_day(string instant, string expected)
    {
        Assert.Equal(expected, SaudiDate.Format(DateTimeOffset.Parse(instant, CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void TC10_Html_gives_a_machine_readable_left_to_right_time_element()
    {
        var html = SaudiDate.Html(DateTimeOffset.Parse("2026-12-18T21:00:00Z", CultureInfo.InvariantCulture));

        using var writer = new StringWriter();
        html.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
        Assert.Equal("<time datetime=\"2026-12-19\" dir=\"ltr\">19/12/2026</time>", writer.ToString());
    }
}
