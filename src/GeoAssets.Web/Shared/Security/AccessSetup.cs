using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

namespace GeoAssets.Web.Shared.Security;

/// <summary>How long a session lives without activity (data-model.md, design question 3).</summary>
public sealed record SessionTimes(TimeSpan IdleTimeout, TimeSpan WarnBefore);

/// <summary>Registers sign-in, the session cookie and the access policies (D-015).</summary>
public static class AccessSetup
{
    public const string SignInPath = "/sign-in";
    public const string AccessDeniedPath = "/access-denied";
    public const string ChangePasswordPath = "/change-password";
    public const string ReturnUrlParameter = "returnUrl";

    public static void AddGeoAssetsAccess(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var times = new SessionTimes(
            builder.Configuration.GetValue("Session:IdleTimeout", TimeSpan.FromMinutes(30)),
            builder.Configuration.GetValue("Session:WarnBefore", TimeSpan.FromMinutes(5)));
        services.AddSingleton(times);
        services.AddSingleton<SecurityLog>();
        services.AddSingleton<SignInLimiter>();
        services.AddScoped<SessionEvents>();

        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
        {
            // "__Host-": the browser accepts it only over HTTPS, for this host and the whole site.
            options.Cookie.Name = "__Host-geoassets";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.IsEssential = true;
            options.ExpireTimeSpan = times.IdleTimeout;
            options.SlidingExpiration = true;
            options.LoginPath = SignInPath;
            options.AccessDeniedPath = AccessDeniedPath;
            options.ReturnUrlParameter = ReturnUrlParameter;
            options.EventsType = typeof(SessionEvents);
        });
        services.AddAuthorization(Policies.Configure);
        // Development also runs on http://localhost, where "Always" makes every page with a form fail.
        services.AddAntiforgery(options => options.Cookie.SecurePolicy =
            builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always);

        // The keys that encrypt the cookies. In Docker they are on a volume, so a new container keeps everyone signed in.
        var protection = services.AddDataProtection().SetApplicationName("GeoAssets");
        var folder = builder.Configuration["DataProtection:KeysFolder"];
        if (!string.IsNullOrWhiteSpace(folder))
        {
            protection.PersistKeysToFileSystem(new DirectoryInfo(folder));
        }
    }
}
