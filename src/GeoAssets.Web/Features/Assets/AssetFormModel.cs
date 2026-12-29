using System.ComponentModel.DataAnnotations;
using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Photos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using NetTopologySuite.Geometries;
using Npgsql;

namespace GeoAssets.Web.Features.Assets;

/// <summary>
/// The form of an asset and its rules, for registering (T-12) and editing (T-14): F-04, F-05, F-07; BR-3, BR-4, BR-9, BR-12.
/// Drawn by _AssetForm.cshtml. Every check runs here on save, whatever the browser checked before.
/// The fields are read from the form only: the address of the edit page also holds the filter of the list, with the same names.
/// </summary>
public abstract class AssetFormModel(GeoAssetsDbContext db, PhotoStore photos, IStringLocalizer<SharedResource> t) : PageModel
{
    [BindProperty, FromForm]
    [Required(ErrorMessage = "Register.NameRequired")]
    [StringLength(100, ErrorMessage = "Register.NameLength")]
    public string? Name { get; set; }

    [BindProperty, FromForm]
    public string? Category { get; set; }

    [BindProperty, FromForm]
    public string? Status { get; set; }

    [BindProperty, FromForm]
    public string? Lat { get; set; }

    [BindProperty, FromForm]
    public string? Lng { get; set; }

    [BindProperty]
    public IFormFile? Photo { get; set; }

    [BindProperty, FromForm]
    public string? Notes { get; set; }

    /// <summary>"Save anyway" in the nearby warning. It answers that warning only: every other check still runs.</summary>
    [BindProperty, FromForm]
    public bool SaveAnyway { get; set; }

    public NearbyWarning Nearby { get; private set; } = NearbyWarning.None;

    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public abstract string CancelAddress { get; }

    /// <summary>What the form holds when nothing in it is wrong.</summary>
    protected sealed record Entered(string Name, int CategoryId, AssetStatus Status, Point Location, string? Notes, byte[]? Photo, string? Extension);

    /// <summary>Null when something is wrong; the reasons are at their fields then.</summary>
    protected async Task<Entered?> ReadAsync(CancellationToken cancellationToken)
    {
        // A browser counts a new line as one character but sends two, so it is one again before the length is checked.
        Notes = Notes?.ReplaceLineEndings("\n");
        if (Notes?.Length > 1000)
        {
            Refuse(nameof(Notes), "Register.NotesLength");
        }

        if (!int.TryParse(Category, NumberStyles.None, CultureInfo.InvariantCulture, out var categoryId))
        {
            Refuse(nameof(Category), "Register.CategoryRequired");
        }
        else if (!await db.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken))
        {
            Refuse(nameof(Category), "Register.CategoryGone");
        }

        if (!short.TryParse(Status, NumberStyles.None, CultureInfo.InvariantCulture, out var status) || !Enum.IsDefined((AssetStatus)status))
        {
            Refuse(nameof(Status), "Register.StatusRequired");
        }

        var location = AssetLocation.Read(Lat, Lng);
        if (location is null)
        {
            Refuse(nameof(Lat), "Register.LocationRequired");
        }
        else if (!await db.IsInsideKingdomAsync(location, cancellationToken))
        {
            Refuse(nameof(Lat), "Register.LocationOutside");
        }

        var (photo, extension) = await ReadPhotoAsync(cancellationToken);
        if (!ModelState.IsValid)
        {
            return null;
        }

        if (photo is { } original && (photo = PhotoImage.Rewrite(original)) is null)
        {
            Refuse(nameof(Photo), "Register.PhotoDamaged");
            return null;
        }

        return new(Name!, categoryId, (AssetStatus)status, location!, Notes, photo, extension);
    }

    /// <summary>The form again with the warning, or null when nothing is near or the administrator already chose "Save anyway" (BR-4).</summary>
    protected async Task<PageResult?> WarnAsync(Entered entered, long? except, CancellationToken cancellationToken)
    {
        if (SaveAnyway || await db.NearbyAsync(entered.Location, entered.CategoryId, except, cancellationToken) is not { Count: > 0 } nearby)
        {
            return null;
        }

        var page = await RefusedAsync(cancellationToken);
        Nearby = new(nearby, Categories.FirstOrDefault(c => c.Id == entered.CategoryId)?.Name(), PhotoLost: Photo is not null);
        return page;
    }

    /// <summary>
    /// Saves the row and its new photo together or not at all, also when the browser leaves.
    /// Returns the form when another administrator deleted the category after the check in <see cref="ReadAsync"/>.
    /// </summary>
    protected async Task<PageResult?> SaveAsync(Asset asset, Entered entered)
    {
        var added = entered.Photo is null ? null : photos.Save(entered.Photo, entered.Extension!);
        asset.PhotoFile = added ?? asset.PhotoFile;
        try
        {
            await db.SaveChangesAsync(CancellationToken.None);
            return null;
        }
        catch (Exception ex)
        {
            if (added is not null)
            {
                photos.Delete(added);
            }

            if (ex is DbUpdateException { InnerException: PostgresException { ConstraintName: "fk_assets_category" } })
            {
                Refuse(nameof(Category), "Register.CategoryGone");
                return await RefusedAsync(CancellationToken.None);
            }

            throw;
        }
    }

    /// <summary>BR-9: the size and the type, by the content of the file. The picture itself is opened only when the rest of the form is correct.</summary>
    private async Task<(byte[]? File, string? Extension)> ReadPhotoAsync(CancellationToken cancellationToken)
    {
        if (Photo is null)
        {
            return (null, null);
        }

        if (Photo.Length <= PhotoImage.MaxBytes)
        {
            using var file = new MemoryStream((int)Photo.Length);
            await Photo.CopyToAsync(file, cancellationToken);
            var bytes = file.ToArray();
            if (PhotoImage.ExtensionOf(bytes) is { } extension)
            {
                return (bytes, extension);
            }
        }

        Refuse(nameof(Photo), "Register.PhotoRefused");
        return (null, null);
    }

    private void Refuse(string field, string reason) => ModelState.AddModelError(field, t[reason]);

    protected async Task<PageResult> RefusedAsync(CancellationToken cancellationToken)
    {
        // A browser never fills a file field again, so a good photo must be chosen again.
        if (Photo is not null && ModelState[nameof(Photo)]?.Errors.Count is null or 0)
        {
            Refuse(nameof(Photo), "Register.PhotoAgain");
        }

        return await FormAsync(cancellationToken);
    }

    /// <summary>The page with the values that were typed.</summary>
    protected async Task<PageResult> FormAsync(CancellationToken cancellationToken)
    {
        Categories = await db.Categories.AsNoTracking().InLanguageOrder().ToListAsync(cancellationToken);
        if (Categories.All(c => c.Id.ToString(CultureInfo.InvariantCulture) != Category))
        {
            Category = null;
        }

        if (AssetLocation.Read(Lat, Lng) is null)
        {
            (Lat, Lng) = (null, null);
        }

        return Page();
    }
}
