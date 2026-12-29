using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Photos;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Assets;

/// <summary>Registers an asset (T-12, T-13; F-04, F-07; BR-4, BR-12). The fields and the checks are in <see cref="AssetFormModel"/>.</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class CreateModel(GeoAssetsDbContext db, PhotoStore photos, IStringLocalizer<SharedResource> t) : AssetFormModel(db, photos, t)
{
    public const string Address = "/assets/new";

    /// <summary>TempData: the number of the asset that was just saved, for the message on its page.</summary>
    public const string SavedNumber = "Assets.SavedNumber";

    private readonly GeoAssetsDbContext _db = db;

    public override string CancelAddress => "/assets";

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken) => await FormAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (await ReadAsync(cancellationToken) is not { } entered)
        {
            return await RefusedAsync(cancellationToken);
        }

        if (await WarnAsync(entered, except: null, cancellationToken) is { } warning)
        {
            return warning;
        }

        var asset = new Asset
        {
            Name = entered.Name,
            CategoryId = entered.CategoryId,
            Status = entered.Status,
            Location = entered.Location,
            Notes = entered.Notes,
        };
        _db.Assets.Add(asset);
        if (await SaveAsync(asset, entered) is { } refused)
        {
            return refused;
        }

        var number = asset.AssetNumber.ToString(CultureInfo.InvariantCulture);
        TempData[SavedNumber] = number;
        return Redirect("/assets/" + number);
    }
}
