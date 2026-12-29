using Microsoft.AspNetCore.Mvc;

namespace GeoAssets.Web.Shared.Localization;

/// <summary>
/// <c>POST /language</c> (D-014, F-11.AC-02, AC-03): stores the chosen language in the language cookie and
/// returns the user to the page they were on. Open to guests (architecture §2: sign-in, language switch and
/// static assets are the only anonymous endpoints). The form carries an antiforgery token, which the
/// antiforgery middleware checks because the endpoint reads the form.
/// </summary>
public static class LanguageEndpoint
{
    public const string Path = "/language";

    public sealed class LanguageForm
    {
        public string? Language { get; set; }
        public string? ReturnUrl { get; set; }
    }

    public static IEndpointRouteBuilder MapLanguageSwitch(this IEndpointRouteBuilder app)
    {
        app.MapPost(Path, ([FromForm] LanguageForm form, HttpContext context) =>
        {
            var language = LocalizationSetup.Find(form.Language);
            if (language is null)
            {
                return Results.BadRequest();
            }

            LanguageCookie.Append(context.Response, language);
            // 303: the browser follows with a GET, so a reload does not post again.
            return new SeeOther(SafeReturnUrl(form.ReturnUrl));
        }).AllowAnonymous();
        return app;
    }

    /// <summary>Only a path on this site ("/x?y#z"); anything else returns to the home page (no open redirect).</summary>
    public static string SafeReturnUrl(string? returnUrl)
    {
        if (string.IsNullOrEmpty(returnUrl) || returnUrl[0] != '/')
        {
            return "/";
        }
        // "//host" and "/\host" are other sites to a browser.
        if (returnUrl.Length > 1 && (returnUrl[1] == '/' || returnUrl[1] == '\\'))
        {
            return "/";
        }
        if (returnUrl.Any(char.IsControl))
        {
            return "/";
        }
        // A Location header is ASCII: percent-encode anything else (an Arabic search text, for example).
        var encoded = new System.Text.StringBuilder(returnUrl.Length);
        Span<byte> bytes = stackalloc byte[4];
        foreach (var rune in returnUrl.EnumerateRunes())
        {
            if (rune.IsAscii)
            {
                encoded.Append((char)rune.Value);
                continue;
            }
            var length = rune.EncodeToUtf8(bytes);
            foreach (var b in bytes[..length])
            {
                encoded.Append('%').Append(b.ToString("X2", System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        return encoded.ToString();
    }

    private sealed class SeeOther(string location) : IResult
    {
        public Task ExecuteAsync(HttpContext httpContext)
        {
            httpContext.Response.StatusCode = StatusCodes.Status303SeeOther;
            httpContext.Response.Headers.Location = location;
            return Task.CompletedTask;
        }
    }
}
