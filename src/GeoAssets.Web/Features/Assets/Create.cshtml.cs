using System.ComponentModel.DataAnnotations;
using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Photos;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Npgsql;

namespace GeoAssets.Web.Features.Assets;

/// <summary>Registers an asset (T-12, T-13; F-04, F-07; BR-4, BR-12). Every check runs here on save, whatever the browser checked before.</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class CreateModel(GeoAssetsDbContext db, PhotoStore photos, IStringLocalizer<SharedResource> t) : PageModel
{
    public const string Address = "/assets/new";

    /// <summary>TempData: the number of the asset that was just saved, for the message on its page.</summary>
    public const string SavedNumber = "Assets.SavedNumber";

    [BindProperty]
    [Required(ErrorMessage = "Register.NameRequired")]
    [StringLength(100, ErrorMessage = "Register.NameLength")]
    public string? Name { get; set; }

    [BindProperty]
    public string? Category { get; set; }

    [BindProperty]
    public string? Status { get; set; }

    [BindProperty]
    public string? Lat { get; set; }

    [BindProperty]
    public string? Lng { get; set; }

    [BindProperty]
    public IFormFile? Photo { get; set; }

    [BindProperty]
    public string? Notes { get; set; }

    /// <summary>"Save anyway" in the nearby warning. It answers that warning only: every other check still runs.</summary>
    [BindProperty]
    public bool SaveAnyway { get; set; }

    public NearbyWarning Nearby { get; private set; } = NearbyWarning.None;

    public IReadOnlyList<Category> Categories { get; private set; } = [];

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadCategoriesAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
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
            return await RefusedAsync(cancellationToken);
        }

        if (photo is { } original && (photo = PhotoImage.Rewrite(original)) is null)
        {
            Refuse(nameof(Photo), "Register.PhotoDamaged");
            return await RefusedAsync(cancellationToken);
        }

        if (!SaveAnyway && await db.NearbyAsync(location!, categoryId, except: null, cancellationToken) is { Count: > 0 } nearby)
        {
            var page = await RefusedAsync(cancellationToken);
            Nearby = new(nearby, Categories.FirstOrDefault(c => c.Id == categoryId)?.Name(), PhotoLost: Photo is not null);
            return page;
        }

        var asset = new Asset
        {
            Name = Name!,
            CategoryId = categoryId,
            Status = (AssetStatus)status,
            Location = location!,
            Notes = Notes,
            PhotoFile = photo is null ? null : photos.Save(photo, extension!),
        };
        db.Assets.Add(asset);
        try
        {
            // Not cancelled when the browser leaves: the row and its photo are saved together or not at all.
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            if (asset.PhotoFile is not null)
            {
                photos.Delete(asset.PhotoFile);
            }

            // Another administrator deleted the category after the check above.
            if (ex is DbUpdateException { InnerException: PostgresException { ConstraintName: "fk_assets_category" } })
            {
                Refuse(nameof(Category), "Register.CategoryGone");
                return await RefusedAsync(cancellationToken);
            }

            throw;
        }

        var number = asset.AssetNumber.ToString(CultureInfo.InvariantCulture);
        TempData[SavedNumber] = number;
        return Redirect("/assets/" + number);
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

    private async Task<PageResult> RefusedAsync(CancellationToken cancellationToken)
    {
        // A browser never fills a file field again, so a good photo must be chosen again.
        if (Photo is not null && ModelState[nameof(Photo)]?.Errors.Count is null or 0)
        {
            Refuse(nameof(Photo), "Register.PhotoAgain");
        }

        await LoadCategoriesAsync(cancellationToken);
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

    private async Task LoadCategoriesAsync(CancellationToken cancellationToken) =>
        Categories = await db.Categories.AsNoTracking().InLanguageOrder().ToListAsync(cancellationToken);
}
