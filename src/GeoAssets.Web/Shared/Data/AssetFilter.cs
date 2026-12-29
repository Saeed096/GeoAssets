using System.Globalization;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Text;
using GeoAssets.Web.Shared.Time;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Data;

/// <summary>
/// The one filter of assets (T-10; F-09; BR-11). The list, the map points (T-11) and the dashboard (T-16) read it from the
/// address and use the same query, so they always hold the same assets. The parameter names are in docs/03-design/interfaces.md.
/// </summary>
public sealed record AssetFilter
{
    /// <summary>The longest asset name (BR-12). A longer search text matches nothing, so the address cannot ask for a query of any size.</summary>
    public const int MaxTextLength = 100;

    /// <summary>The search text as typed: an asset number, or words of a name.</summary>
    public string Text { get; private init; } = "";

    public IReadOnlyList<int> Categories { get; init; } = [];

    public IReadOnlyList<AssetStatus> Statuses { get; init; } = [];

    /// <summary>First and last registration day, both included, as Saudi calendar days (BR-13).</summary>
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    /// <summary>The dates as typed, to show them again.</summary>
    public string FromTyped { get; private init; } = "";

    public string ToTyped { get; private init; } = "";

    /// <summary>Something was typed that is not a date. It is not applied, and the page must say so.</summary>
    public bool IsFromRefused => From is null && FromTyped.Length > 0;

    public bool IsToRefused => To is null && ToTyped.Length > 0;

    public bool IsActive => ToQuery().Length > 0;

    public static AssetFilter Read(IQueryCollection query)
    {
        string from = query["from"].ToString().Trim(), to = query["to"].ToString().Trim();
        return new()
        {
            // PostgreSQL refuses the null character in a text.
            Text = query["q"].ToString().Replace('\0', '\uFFFD').Trim(),
            Categories = [.. Numbers(query["category"]).Distinct()],
            Statuses = [.. Numbers(query["status"]).Select(n => (AssetStatus)n).Where(Enum.IsDefined).Distinct()],
            From = SaudiDate.Parse(WesternDigits(from)),
            To = SaudiDate.Parse(WesternDigits(to)),
            FromTyped = from,
            ToTyped = to,
        };
    }

    /// <summary>This filter as an address, <c>?q=…</c>, or an empty text without any filter. The page number is not part of it.</summary>
    public string ToQuery()
    {
        var query = new QueryBuilder();
        if (Text.Length > 0)
        {
            query.Add("q", Text);
        }

        query.Add("category", Categories.Select(id => id.ToString(CultureInfo.InvariantCulture)));
        query.Add("status", Statuses.Select(status => ((short)status).ToString(CultureInfo.InvariantCulture)));
        if (From is { } from)
        {
            query.Add("from", SaudiDate.Format(from));
        }

        if (To is { } to)
        {
            query.Add("to", SaudiDate.Format(to));
        }

        return query.ToString();
    }

    /// <summary>The assets that match all of the filter, in no order: for counts and for the map.</summary>
    public IQueryable<Asset> Matching(IQueryable<Asset> assets)
    {
        if (Categories.Count > 0)
        {
            assets = assets.Where(a => Categories.Contains(a.CategoryId));
        }

        if (Statuses.Count > 0)
        {
            assets = assets.Where(a => Statuses.Contains(a.Status));
        }

        if (From is { } from)
        {
            var start = SaudiDate.StartOf(from);
            assets = assets.Where(a => a.RegisteredAt >= start);
        }

        if (To is { } to)
        {
            var end = SaudiDate.StartOf(to.AddDays(1));
            assets = assets.Where(a => a.RegisteredAt < end);
        }

        var phrase = SearchText.Normalize(Text);
        if (phrase.Length > MaxTextLength)
        {
            return assets.Where(_ => false);
        }

        if (AssetNumber(phrase) is { } number)
        {
            // A name may hold a number too, such as "Exit 9".
            return assets.Where(a => a.AssetNumber == number || a.NameSearch.Contains(phrase));
        }

        // BR-24 rules 1 and 2. EF escapes % and _ in Contains.
        foreach (var word in phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(WithoutArticle).Distinct())
        {
            assets = assets.Where(a => a.NameSearch.Contains(word));
        }

        return assets;
    }

    /// <summary>The same assets in the order of the list: the asset with the typed number, then names with the whole text (BR-24 rule 3), then the newest (BR-23 rule 9).</summary>
    public IQueryable<Asset> Ordered(IQueryable<Asset> assets)
    {
        assets = Matching(assets);
        var phrase = SearchText.Normalize(Text);
        var ordered = AssetNumber(phrase) is { } number ? assets.OrderByDescending(a => a.AssetNumber == number)
            : phrase.Length > 0 ? assets.OrderByDescending(a => a.NameSearch.Contains(phrase))
            : null;
        return (ordered?.ThenByDescending(a => a.RegisteredAt) ?? assets.OrderByDescending(a => a.RegisteredAt))
            .ThenByDescending(a => a.AssetNumber);
    }

    /// <summary>BR-23 rule 6.</summary>
    private static long? AssetNumber(string phrase) =>
        long.TryParse(WesternDigits(phrase), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>BR-24 rule 2. The word is already normalized, so «أل» and «ال» are the same.</summary>
    private static string WithoutArticle(string word) =>
        word.StartsWith("ال", StringComparison.Ordinal) && word.Skip(2).Count(char.IsLetter) >= 3 ? word[2..] : word;

    private static string WesternDigits(string text) =>
        string.Concat(text.Select(c => c is >= '٠' and <= '٩' ? (char)('0' + (c - '٠')) : c));

    private static IEnumerable<int> Numbers(IEnumerable<string?> values)
    {
        foreach (var value in values)
        {
            if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
            {
                yield return number;
            }
        }
    }
}
