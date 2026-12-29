using System.ComponentModel.DataAnnotations;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Npgsql;

namespace GeoAssets.Web.Features.Categories;

/// <summary>The two names and their rules, the same for a new category and a rename (T-09; BR-7).</summary>
public abstract class CategoryFormModel(GeoAssetsDbContext db, IStringLocalizer<SharedResource> t) : CategoryListModel(db)
{
    [BindProperty]
    [Required(ErrorMessage = "Categories.NameArRequired")]
    [StringLength(100, ErrorMessage = "Categories.NameLength")]
    public string? NameAr { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Categories.NameEnRequired")]
    [StringLength(100, ErrorMessage = "Categories.NameLength")]
    public string? NameEn { get; set; }

    public string Title { get; protected set; } = "";

    public string? ErrorOf(string field) => ModelState[field]?.Errors.FirstOrDefault()?.ErrorMessage;

    protected async Task<IActionResult> FormAsync(CancellationToken cancellationToken)
    {
        await LoadListAsync(cancellationToken);
        return Page();
    }

    /// <summary>Saves a new category, or the new names of a tracked one. A refused name shows the form again.</summary>
    protected async Task<IActionResult> SaveAsync(Category category, string notice, CancellationToken cancellationToken)
    {
        var used = await Db.Categories.AsNoTracking()
            .Where(c => c.Id != category.Id && (c.NameArNormalized == category.NameArNormalized || c.NameEnNormalized == category.NameEnNormalized))
            .ToListAsync(cancellationToken);
        if (used.Exists(c => c.NameArNormalized == category.NameArNormalized))
        {
            Refuse(nameof(NameAr), category.NameAr);
        }

        if (used.Exists(c => c.NameEnNormalized == category.NameEnNormalized))
        {
            Refuse(nameof(NameEn), category.NameEn);
        }

        if (!ModelState.IsValid)
        {
            return await FormAsync(cancellationToken);
        }

        try
        {
            await Db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Gone();
        }
        // Another request took the name between the check and the save.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "ux_categories_name_ar_normalized" })
        {
            Refuse(nameof(NameAr), category.NameAr);
            return await FormAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "ux_categories_name_en_normalized" })
        {
            Refuse(nameof(NameEn), category.NameEn);
            return await FormAsync(cancellationToken);
        }

        CategoryMessage.Done(TempData, notice, category.Name());
        return Redirect(Address);
    }

    protected RedirectResult Gone()
    {
        CategoryMessage.Gone(TempData);
        return Redirect(Address);
    }

    private void Refuse(string field, string name) => ModelState.AddModelError(field, t[$"Categories.{field}Taken", name]);
}
