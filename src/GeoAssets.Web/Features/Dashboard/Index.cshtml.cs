using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Dashboard;

/// <summary>Active assets in total, per status and per category, counted each time the page opens (T-16; F-10). The query filter leaves deleted assets out (BR-5, BR-10).</summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class IndexModel(GeoAssetsDbContext db) : PageModel
{
    public int Total { get; private set; }

    public IReadOnlyList<(AssetStatus Status, int Count)> Statuses { get; private set; } = [];

    public IReadOnlyList<(Category Category, int Count)> Categories { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        // One query for the three counts: a save between two queries could make the total differ from its parts.
        var groups = await db.Assets.GroupBy(a => new { a.CategoryId, a.Status })
            .Select(g => new { g.Key.CategoryId, g.Key.Status, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var categories = await db.Categories.AsNoTracking().InLanguageOrder().ToListAsync(cancellationToken);

        Total = groups.Sum(g => g.Count);
        Statuses = [.. Enum.GetValues<AssetStatus>().Select(status => (status, groups.Where(g => g.Status == status).Sum(g => g.Count)))];
        Categories = [.. categories.Select(category => (category, groups.Where(g => g.CategoryId == category.Id).Sum(g => g.Count)))];
    }

    /// <summary>As in the prototype: a comma between the thousands and Western digits in both languages.</summary>
    public static string Number(int count) => count.ToString("N0", CultureInfo.InvariantCulture);
}
