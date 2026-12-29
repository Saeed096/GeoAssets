using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Assets;

/// <summary>One active asset with all its data (T-11; F-08.AC-06 to AC-08). A deleted asset is not found (BR-5).</summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class DetailsModel(GeoAssetsDbContext db) : PageModel
{
    /// <summary>Null when there is no active asset with this number.</summary>
    public Asset? Asset { get; private set; }

    /// <summary>The user comes from registering this asset (F-04.AC-12, AC-13). Shown once.</summary>
    public bool JustSaved { get; private set; }

    /// <summary>The user comes from editing this asset (T-14). Shown once.</summary>
    public bool JustEdited { get; private set; }

    public ListPlace Place { get; private set; } = new(new(), 1);

    public async Task OnGetAsync(long number, CancellationToken cancellationToken)
    {
        Place = ListPlace.Read(Request.Query);
        Asset = await db.Assets.AsNoTracking().Include(a => a.Category).SingleOrDefaultAsync(a => a.AssetNumber == number, cancellationToken);
        if (Asset is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        var text = number.ToString(CultureInfo.InvariantCulture);
        JustSaved = TempData[CreateModel.SavedNumber] as string == text;
        JustEdited = TempData[EditModel.EditedNumber] as string == text;
    }
}
