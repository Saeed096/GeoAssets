using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Security;
using GeoAssets.Web.Shared.Time;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Assets;

public sealed record AssetRow(long Number, string Name, Category Category, AssetStatus Status, DateTimeOffset RegisteredAt);

/// <param name="Address">The list without this filter; the others stay.</param>
/// <param name="Html">The label with its dates as <c>&lt;time&gt;</c>: NDS cuts a long chip label, but never one that holds a <c>&lt;time&gt;</c>.</param>
public sealed record AppliedFilter(string Label, string Address, IHtmlContent? Html = null);

/// <summary>Active assets, 25 per page, with search and filters from the address (T-10; F-09).</summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class ListModel(GeoAssetsDbContext db, IStringLocalizer<SharedResource> t) : PageModel
{
    public const int PageSize = 25;

    public AssetFilter Filter { get; private set; } = new();

    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public IReadOnlyList<AssetRow> Assets { get; private set; } = [];

    public int Total { get; private set; }

    public int PageNumber { get; private set; }

    public int PageCount { get; private set; }

    /// <summary>What a delete just did (T-15). Shown once.</summary>
    public string? DeletedNumber { get; private set; }

    public string? GoneNumber { get; private set; }

    /// <summary>For the links to the details and to the map, which lead back to this page.</summary>
    public ListPlace Place => new(Filter, PageNumber);

    public int First => (PageNumber - 1) * PageSize + 1;

    // The query is read by hand: "page" is also the name of a Razor Pages route value.
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        DeletedNumber = TempData[DeleteAsset.DeletedNumber] as string;
        GoneNumber = TempData[DeleteAsset.GoneNumber] as string;
        Filter = AssetFilter.Read(Request.Query);
        Categories = await db.Categories.AsNoTracking().InLanguageOrder().ToListAsync(cancellationToken);
        Total = await Filter.Matching(db.Assets).CountAsync(cancellationToken);
        PageCount = Math.Max(1, (Total + PageSize - 1) / PageSize);
        _ = int.TryParse(Request.Query["page"], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var page);
        PageNumber = Math.Clamp(page, 1, PageCount);
        Assets = await Filter.Ordered(db.Assets).AsNoTracking()
            .Skip((PageNumber - 1) * PageSize).Take(PageSize)
            .Select(a => new AssetRow(a.AssetNumber, a.Name, a.Category!, a.Status, a.RegisteredAt))
            .ToListAsync(cancellationToken);
    }

    public static string Address(AssetFilter filter) => "/assets" + filter.ToQuery();

    /// <param name="page">A page number, or the NDS placeholder <c>{page}</c>.</param>
    public string PageAddress(object page) => Address(Filter) + (Filter.IsActive ? "&" : "?") + "page=" + page;

    /// <summary>With a comma between the thousands and Western digits in both languages, as in the prototypes.</summary>
    public static string Count(int number) => number.ToString("N0", CultureInfo.InvariantCulture);

    /// <summary>What went wrong with the typed dates, or null.</summary>
    public string? DateProblem =>
        Filter.IsFromRefused ? t["Assets.DateRefused", Filter.FromTyped].Value
        : Filter.IsToRefused ? t["Assets.DateRefused", Filter.ToTyped].Value
        : Filter.From > Filter.To ? t["Assets.RangeReversed"].Value
        : null;

    public IEnumerable<AppliedFilter> AppliedFilters()
    {
        foreach (var category in Categories.Where(c => Filter.Categories.Contains(c.Id)))
        {
            yield return new(t["Assets.AppliedCategory", category.Name()], Address(Filter with { Categories = [.. Filter.Categories.Where(id => id != category.Id)] }));
        }

        foreach (var status in Filter.Statuses.Order())
        {
            yield return new(t["Assets.AppliedStatus", t[$"AssetStatus.{status}"].Value], Address(Filter with { Statuses = [.. Filter.Statuses.Where(s => s != status)] }));
        }

        if (Filter.From is not null || Filter.To is not null)
        {
            yield return new(Days(SaudiDate.Format), Address(Filter with { From = null, To = null }), new HtmlString(Days(day => SaudiDate.Html(day).Value!)));
        }
    }

    private string Days(Func<DateOnly, string> show) => (Filter.From, Filter.To) switch
    {
        ({ } from, { } to) => t["Assets.AppliedDates", show(from), show(to)].Value,
        ({ } from, null) => t["Assets.AppliedFrom", show(from)].Value,
        (null, { } to) => t["Assets.AppliedTo", show(to)].Value,
        _ => "",
    };
}
