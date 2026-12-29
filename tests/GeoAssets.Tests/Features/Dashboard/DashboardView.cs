using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;

namespace GeoAssets.Tests.Features.Dashboard;

/// <summary>The names and numbers that a person reads on the dashboard (T-16).</summary>
public sealed partial record DashboardView(int Total, IReadOnlyList<(string Name, int Count)> Statuses, IReadOnlyList<(string Name, int Count)> Categories, int TableTotal)
{
    public static DashboardView Read(string html)
    {
        var cards = CardPattern().Matches(html).Select(m => (Text(m.Groups["name"].Value), Number(m.Groups["count"].Value))).ToList();
        Assert.Equal(4, cards.Count);
        var table = MarkupSkeleton.Element(html, "<table class=\"nds-table", "table");
        var total = Assert.Single(TotalPattern().Matches(table));
        return new(
            cards[0].Item2,
            cards[1..],
            [.. RowPattern().Matches(table).Select(m => (Text(m.Groups["name"].Value), Number(m.Groups["count"].Value)))],
            Number(total.Groups["count"].Value));
    }

    private static string Text(string html) => WebUtility.HtmlDecode(html).Trim();

    private static int Number(string text) => int.Parse(text, NumberStyles.AllowThousands, CultureInfo.InvariantCulture);

    [GeneratedRegex("<span class=\"nds-card-number\">(?<count>[0-9,]+)</span>\\s*<p class=\"nds-card-description\">(?<name>[^<]+)</p>")]
    private static partial Regex CardPattern();

    [GeneratedRegex("<tr>\\s*<td[^>]*>(?<name>[^<]+)</td>\\s*<td[^>]*>(?<count>[0-9,]+)</td>\\s*</tr>")]
    private static partial Regex RowPattern();

    [GeneratedRegex("<tfoot>\\s*<tr>\\s*<th scope=\"row\">[^<]+</th>\\s*<td[^>]*>(?<count>[0-9,]+)</td>")]
    private static partial Regex TotalPattern();
}
