using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.WebEncoders;

namespace GeoAssets.Web.Shared.Localization;

/// <summary>
/// Arabic first, English second (BR-21, BR-22). The server picks the culture; the layout writes
/// <c>lang</c> and <c>dir</c> from it (architecture §2).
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
            // D-025: until T-03, only "?culture=en" switches the language and nothing is remembered.
            // T-03 replaces this provider with the language cookie and POST /language (D-014).
            // The browser's Accept-Language is ignored on purpose: the first visit is always Arabic (BR-21).
            options.RequestCultureProviders = [new QueryStringRequestCultureProvider()];
        });
        return services;
    }
}
