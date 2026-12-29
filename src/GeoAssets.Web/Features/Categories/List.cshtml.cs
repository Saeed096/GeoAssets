using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;

namespace GeoAssets.Web.Features.Categories;

/// <summary>All categories, sorted in the interface language (T-09; F-03.AC-01, AC-08).</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class ListModel(GeoAssetsDbContext db) : CategoryListModel(db)
{
    public Task OnGetAsync(CancellationToken cancellationToken)
    {
        Message = CategoryMessage.Read(TempData);
        return LoadListAsync(cancellationToken);
    }
}
