using System.Globalization;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Shared.Data;

/// <summary>
/// The name and the order of categories in the interface language (F-03.AC-07, AC-08; BR-23 rule 10).
/// Every screen that lists categories uses it, so the order is the same everywhere.
/// </summary>
public static class CategoryLanguage
{
    private static bool IsEnglish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

    public static string Name(this Category category) => IsEnglish ? category.NameEn : category.NameAr;

    /// <summary>Alphabetical by the rules of the language (ICU), not by character codes: أ إ ا are one letter, آ comes first as in dictionaries, and case does not matter.</summary>
    public static IQueryable<Category> InLanguageOrder(this IQueryable<Category> categories) => IsEnglish
        ? categories.OrderBy(c => EF.Functions.Collate(c.NameEn, "en-x-icu"))
        : categories.OrderBy(c => EF.Functions.Collate(c.NameAr, "ar-x-icu"));
}
