using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.WebEncoders;

namespace GeoAssets.Web.Shared.Localization;

/// <summary>
/// Arabic first, English second (BR-21, BR-22). The server picks the culture from the language cookie
/// (D-014); the layout writes <c>lang</c> and <c>dir</c> from it (architecture §2). T-03 replaced the
/// temporary <c>?culture=</c> query string of T-02 (D-025).
/// </summary>
public static class LocalizationSetup
{
    public static readonly CultureInfo Arabic = CultureInfo.GetCultureInfo("ar");
    public static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");

    public static IServiceCollection AddGeoAssetsLocalization(this IServiceCollection services)
    {
        services.AddLocalization();
        // Write Arabic as Arabic in the HTML, not as &#x...; entities (readable source, smaller pages).
        // Encoding of <, >, &, quotes is unchanged, so this is not a cross-site scripting risk.
        services.Configure<WebEncoderOptions>(options => options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(Arabic);
            options.SupportedCultures = [Arabic, English];
            options.SupportedUICultures = [Arabic, English];
            options.FallBackToParentCultures = false;
            options.FallBackToParentUICultures = false;
            // D-014: only the language cookie chooses the language. With no cookie the page is Arabic (BR-21).
            // The query string and the browser's Accept-Language are ignored on purpose.
            options.RequestCultureProviders = [new LanguageCookieCultureProvider()];
        });
        // Default model-binding messages ("The value '' is invalid.") come from the resource files,
        // so no framework English reaches an Arabic form (BR-22, AX-6).
        services.AddOptions<MvcOptions>().Configure<IStringLocalizerFactory>((options, factory) =>
            ValidationMessages.Localize(options.ModelBindingMessageProvider, factory.Create(typeof(SharedResource))));
        return services;
    }

    /// <summary>
    /// Data-annotation messages and display names are resource keys of SharedResource
    /// (for example <c>[Required(ErrorMessage = "Validation.Required")]</c>).
    /// </summary>
    public static IMvcBuilder AddGeoAssetsDataAnnotationsLocalization(this IMvcBuilder builder) =>
        builder.AddDataAnnotationsLocalization(options =>
            options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));

    /// <summary>The supported language for a code, or null (only "ar" and "en").</summary>
    public static CultureInfo? Find(string? code) => code switch
    {
        "ar" => Arabic,
        "en" => English,
        _ => null,
    };
}
