using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Photos;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Assets;

/// <summary>
/// Edits an active asset (T-14; F-05, F-07.AC-02). The fields and the checks are in <see cref="AssetFormModel"/>.
/// The number comes from the route only, and the number and the date are never read from the form (BR-2, BR-13).
/// </summary>
[Authorize(Policy = Policies.Admin)]
public sealed class EditModel(GeoAssetsDbContext db, PhotoStore photos, IStringLocalizer<SharedResource> t, ILogger<EditModel> logger)
    : AssetFormModel(db, photos, t)
{
    /// <summary>TempData: the number of the asset whose changes were just saved, for the message on its page.</summary>
    public const string EditedNumber = "Assets.EditedNumber";

    private readonly GeoAssetsDbContext _db = db;
    private readonly PhotoStore _photos = photos;

    /// <summary>The version of the row that the form shows (data-model answer 4). Text, so that a wrong value is an old version, not a message at a field.</summary>
    [BindProperty, FromForm]
    public string? Version { get; set; }

    /// <summary>Remove the photo without a new one. A new photo replaces the old one in any case.</summary>
    [BindProperty, FromForm]
    public bool? RemovePhoto { get; set; }

    /// <summary>The asset as it is saved now. The page is never drawn without it.</summary>
    public Asset? Asset { get; private set; }

    /// <summary>Someone else changed the asset after this form was opened.</summary>
    public bool IsConflict { get; private set; }

    public ListPlace Place { get; private set; } = new(new(), 1);

    public override string CancelAddress => Place.Details(Asset!.AssetNumber);

    public async Task<IActionResult> OnGetAsync([FromRoute] long number, CancellationToken cancellationToken)
    {
        if (await FindAsync(number, cancellationToken) is not { } asset)
        {
            return Gone(number);
        }

        (Name, Category, Status, Notes) = (asset.Name, Text(asset.CategoryId), Text((short)asset.Status), asset.Notes);
        // Every digit, so that a save without a new location does not move the asset.
        (Lat, Lng) = (Text(asset.Location.Y), Text(asset.Location.X));
        Version = Text(asset.Version);
        return await FormAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync([FromRoute] long number, CancellationToken cancellationToken)
    {
        if (await FindAsync(number, cancellationToken) is not { } asset)
        {
            return Gone(number);
        }

        // First of all: the checks below compare with the saved values, and nothing typed on old values can be saved.
        if (Version != Text(asset.Version))
        {
            return await ConflictAsync(cancellationToken);
        }

        if (await ReadAsync(cancellationToken) is not { } entered)
        {
            return await RefusedAsync(cancellationToken);
        }

        var isMoved = asset.Location.X != entered.Location.X || asset.Location.Y != entered.Location.Y;
        if ((isMoved || asset.CategoryId != entered.CategoryId) && await WarnAsync(entered, except: number, cancellationToken) is { } warning)
        {
            return warning;
        }

        var oldPhoto = asset.PhotoFile;
        (asset.Name, asset.CategoryId, asset.Status, asset.Notes) = (entered.Name, entered.CategoryId, entered.Status, entered.Notes);
        if (isMoved)
        {
            asset.Location = entered.Location;
        }

        if (RemovePhoto == true)
        {
            asset.PhotoFile = null;
        }

        try
        {
            if (await SaveAsync(asset, entered) is { } refused)
            {
                await ReloadAsync(number, cancellationToken);
                return refused;
            }
        }
        // Someone else saved or deleted the asset after it was read above.
        catch (DbUpdateConcurrencyException)
        {
            return await ReloadAsync(number, cancellationToken) ? await ConflictAsync(cancellationToken) : Gone(number);
        }

        if (oldPhoto is not null && oldPhoto != asset.PhotoFile)
        {
            DeleteOldPhoto(oldPhoto, number);
        }

        TempData[EditedNumber] = Text(number);
        return Redirect(Place.Details(number));
    }

    private async Task<Asset?> FindAsync(long number, CancellationToken cancellationToken)
    {
        Place = ListPlace.Read(Request.Query);
        return Asset = await _db.Assets.SingleOrDefaultAsync(a => a.AssetNumber == number, cancellationToken);
    }

    /// <summary>After a failed save the page shows the row as it is, not as it was going to be. False when it is gone.</summary>
    private async Task<bool> ReloadAsync(long number, CancellationToken cancellationToken)
    {
        _db.ChangeTracker.Clear();
        return await FindAsync(number, cancellationToken) is not null;
    }

    private async Task<IActionResult> ConflictAsync(CancellationToken cancellationToken)
    {
        IsConflict = true;
        ModelState.Clear(); // the fields are not the problem
        return await FormAsync(cancellationToken);
    }

    /// <summary>The same message as after a delete that finds nothing (T-15).</summary>
    private RedirectResult Gone(long number)
    {
        TempData[DeleteAsset.GoneNumber] = Text(number);
        return Redirect(Place.List);
    }

    /// <summary>The changes are saved already, so a file that cannot be deleted now is a line in the log, not an error page.</summary>
    private void DeleteOldPhoto(string name, long number)
    {
        try
        {
            _photos.Delete(name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(new EventId(1301, "OldPhotoNotDeleted"), ex, "The old photo {PhotoFile} of asset {AssetNumber} could not be deleted", name, number);
        }
    }

    private static string Text(IFormattable value) => value.ToString(null, CultureInfo.InvariantCulture);
}
