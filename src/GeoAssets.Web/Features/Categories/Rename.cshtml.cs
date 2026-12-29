using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Categories;

/// <summary>New names for a category (T-09; F-03.AC-04). Assets point to its id, so they keep it.</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class RenameModel(GeoAssetsDbContext db, IStringLocalizer<SharedResource> t) : CategoryFormModel(db, t)
{
    private readonly IStringLocalizer<SharedResource> _t = t;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        if (await Db.Categories.FindAsync([id], cancellationToken) is not { } category)
        {
            return Gone();
        }

        (NameAr, NameEn, Title) = (category.NameAr, category.NameEn, _t["Categories.RenameTitle", category.Name()]);
        return await FormAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (await Db.Categories.FindAsync([id], cancellationToken) is not { } category)
        {
            return Gone();
        }

        Title = _t["Categories.RenameTitle", category.Name()];
        if (!ModelState.IsValid)
        {
            return await FormAsync(cancellationToken);
        }

        (category.NameAr, category.NameEn) = (NameAr!, NameEn!);
        return await SaveAsync(category, "Categories.NoticeSaved", cancellationToken);
    }
}
