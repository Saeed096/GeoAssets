using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Categories;

/// <summary>What _List.cshtml shows: on its own page, and behind the add and rename dialogs (T-09).</summary>
public abstract class CategoryListModel(GeoAssetsDbContext db) : PageModel
{
    public const string Address = "/categories";

    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public CategoryMessage? Message { get; protected set; }

    protected GeoAssetsDbContext Db => db;

    protected async Task LoadListAsync(CancellationToken cancellationToken) =>
        Categories = await db.Categories.AsNoTracking().InLanguageOrder().ToListAsync(cancellationToken);
}
