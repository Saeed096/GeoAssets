using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Categories;

/// <summary>A new category (T-09; F-03.AC-02, AC-03).</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class CreateModel : CategoryFormModel
{
    public CreateModel(GeoAssetsDbContext db, IStringLocalizer<SharedResource> t)
        : base(db, t) => Title = t["Categories.Add"];

    public Task<IActionResult> OnGetAsync(CancellationToken cancellationToken) => FormAsync(cancellationToken);

    public Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return FormAsync(cancellationToken);
        }

        var category = new Category { NameAr = NameAr!, NameEn = NameEn! };
        Db.Categories.Add(category);
        return SaveAsync(category, "Categories.NoticeAdded", cancellationToken);
    }
}
