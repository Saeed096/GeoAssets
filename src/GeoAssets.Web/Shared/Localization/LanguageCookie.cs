using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace GeoAssets.Web.Shared.Localization;

/// <summary>
/// The language cookie of D-014: <c>lang=ar|en</c>, first-party, readable by scripts (HttpOnly off),
/// <c>SameSite=Lax</c>, <c>Secure</c>, valid one year. It belongs to the device, not to the user account,
/// so it works before and after sign-in (BR-21). Functional, not tracking: essential for the interface.
/// </summary>
public static class LanguageCookie
{
    public const string Name = "lang";
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(365);

    public static void Append(HttpResponse response, CultureInfo language) =>
        response.Cookies.Append(Name, language.TwoLetterISOLanguageName, new CookieOptions
        {
            Path = "/",
            MaxAge = Lifetime,
            Secure = true,
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
        });
}

/// <summary>Reads the language cookie. An unknown or missing value falls back to the default, Arabic.</summary>
public sealed class LanguageCookieCultureProvider : RequestCultureProvider
{
    public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        var language = LocalizationSetup.Find(httpContext.Request.Cookies[LanguageCookie.Name]);
        return Task.FromResult(language is null ? null : new ProviderCultureResult(language.Name));
    }
}
