// GeoAssets POC — application entry point (T-01).
// Stack: ASP.NET Core 10 Razor Pages + EF Core + Npgsql NetTopologySuite (D-008), PostgreSQL 18 + PostGIS (D-010).
using GeoAssets.Web.Features.Account;
using GeoAssets.Web.Features.Assets;
using GeoAssets.Web.Features.Categories;
using GeoAssets.Web.Features.SyntheticData;
using GeoAssets.Web.Features.Users;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Logging;
using GeoAssets.Web.Shared.Photos;
using GeoAssets.Web.Shared.Security;
using GeoAssets.Web.Shared.Time;

var terminal = Console.Out;
if (args.Contains(AccessRecovery.Command) && !AccessRecovery.PrepareConsole(terminal))
{
    return 1;
}

var builder = WebApplication.CreateBuilder(args);

// Local, git-ignored settings for running without Docker (D-016, D-023).
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Logging.AddSaudiJsonConsole();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddGeoAssetsDatabase(builder.Configuration);
builder.Services.AddScoped<SyntheticDataLoader>();
builder.Services.AddGeoAssetsLocalization();
// Sign-in, session and access rules (T-07, D-015).
builder.AddGeoAssetsAccess();
builder.Services.AddScoped<SignInHandler>();
builder.Services.AddScoped<FirstAdministrator>();
builder.Services.AddScoped<AccessRecovery>();
builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/Features";
    if (!builder.Environment.IsDevelopment())
    {
        // The development pages have no address outside Development (TC-05, BUG-23).
        options.Conventions.AddFolderRouteModelConvention("/Dev", page => page.Selectors.Clear());
    }
}).AddMvcOptions(options => options.Filters.Add<RequestRules>()).AddGeoAssetsDataAnnotationsLocalization();
builder.Services.AddSingleton<PhotoStore>();
builder.Services.AddMapPoints();
builder.Services.AddHealthChecks().AddDbContextCheck<GeoAssetsDbContext>("database");
builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));

var app = builder.Build();

if (SaudiTime.UsesFixedOffsetFallback)
{
    app.Logger.LogWarning(new EventId(1000, "SaudiTimeFallback"), "Asia/Riyadh zone data not found; logs use a fixed +03:00 offset");
}

app.UseSecurityHeaders();

if (!app.Environment.IsDevelopment())
{
    // Users see a general message; details go to the log only (F-13.AC-07, architecture §2).
    // A new scope: otherwise the failed user check of the request would fail the error page too.
    app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandlingPath = "/Error", CreateScopeForErrors = true });
    app.UseHsts();
}

// F-13.AC-05: every HTTP request is redirected to HTTPS.
app.UseHttpsRedirection();
// F-11.AC-05: an unknown address or an expired form gives a page of the system, not of the browser. Scripts and images get no page.
app.UseWhen(context => SessionEvents.IsPage(context.Request), pages => pages.UseStatusCodePagesWithReExecute("/Error"));
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
// Deny by default: a page or endpoint without a policy, and an unknown address, need a signed-in user (T-07).
app.UseAuthorization();
app.UseAntiforgery();
app.UseMapPointsCompression();

// NDS files from design-system/assets/, linked into wwwroot/lib/nds/ at build time (D-024).
// Open to everyone, and answered before the user check: a style file needs no database lookup.
app.MapStaticAssets().ShortCircuit();
app.MapRazorPages();
// D-014: the language switch posts here; the choice is kept in the language cookie (T-03).
app.MapLanguageSwitch();
app.MapSession();
app.MapUserActions();
app.MapDeleteCategory();
app.MapDeleteAsset();
app.MapMapPoints();
app.MapCheckLocation();
app.MapBasemap();
app.MapAssetPhoto();
// Healthy / Unhealthy only, no details. Not on the list of open addresses, so it needs sign-in (T-07).
app.MapHealthChecks("/health").RequireAuthorization(Policies.SignedIn);

await app.MigrateDatabaseAsync();

if (args.Contains(SyntheticDataLoader.Command))
{
    // A server command (F-14, T-06): load the test data and stop, without starting the website.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<SyntheticDataLoader>().LoadAsync();
    return 0;
}

if (args.Contains(AccessRecovery.Command))
{
    // A server command (D-017, T-07): give an administrator access again and stop.
    await using var scope = app.Services.CreateAsyncScope();
    return await scope.ServiceProvider.GetRequiredService<AccessRecovery>().RunAsync(args, terminal);
}

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<FirstAdministrator>().CreateIfNoneAsync();
}

await app.RunAsync();
return 0;

/// <summary>Visible to the integration tests (WebApplicationFactory).</summary>
public partial class Program;
