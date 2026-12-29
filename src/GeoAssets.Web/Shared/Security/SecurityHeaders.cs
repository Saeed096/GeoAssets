namespace GeoAssets.Web.Shared.Security;

/// <summary>
/// The second layer against foreign content (T-19, BUG-20; F-13.AC-06): the browser runs scripts and loads files only from this system,
/// and no other site can show the pages in a frame.
/// </summary>
public static class SecurityHeaders
{
    // style-src: NDS and the map set style attributes. img-src: the preview of a chosen photo (blob:), and small pictures inside the style files (data:).
    private const string Policy =
        "default-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

    public static void UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            // When the answer starts, because the error handler clears the headers that were set before it.
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;
                headers.ContentSecurityPolicy = Policy;
                headers.XContentTypeOptions = "nosniff";
                headers["Referrer-Policy"] = "same-origin";
                return Task.CompletedTask;
            });
            return next(context);
        });
}
