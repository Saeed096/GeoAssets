// GeoAssets POC — application entry point (T-01).
// Stack: ASP.NET Core 10 Razor Pages + EF Core + Npgsql NetTopologySuite (D-008), PostgreSQL 18 + PostGIS (D-010).
using GeoAssets.Web.Features.Dev;
using GeoAssets.Web.Features.SyntheticData;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Development;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Logging;
using GeoAssets.Web.Shared.Time;

var builder = WebApplication.CreateBuilder(args);

// Local, git-ignored settings for running without Docker (D-016, D-023).
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Logging.AddSaudiJsonConsole();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddGeoAssetsDatabase(builder.Configuration);
builder.Services.AddScoped<SyntheticDataLoader>();
builder.Services.AddGeoAssetsLocalization();
// No sign-in yet (T-07). In Development only, a configured fake user shows the admin or viewer shell (T-02).
DevelopmentShellUser.Register(builder);
builder.Services.AddRazorPages(options => options.RootDirectory = "/Features").AddGeoAssetsDataAnnotationsLocalization();
// Development only: the map risk test (T-05).
builder.AddMapCheck();
builder.Services.AddHealthChecks().AddDbContextCheck<GeoAssetsDbContext>("database");
builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));

var app = builder.Build();

if (SaudiTime.UsesFixedOffsetFallback)
{
    app.Logger.LogWarning(new EventId(1000, "SaudiTimeFallback"), "Asia/Riyadh zone data not found; logs use a fixed +03:00 offset");
}

if (!app.Environment.IsDevelopment())
{
    // Users see a general message; details go to the log only (F-13.AC-07, architecture §2).
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// F-13.AC-05: every HTTP request is redirected to HTTPS.
app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAntiforgery();

// NDS files from design-system/assets/, linked into wwwroot/lib/nds/ at build time (D-024).
app.MapStaticAssets();
app.MapRazorPages();
// D-014: the language switch posts here; the choice is kept in the language cookie (T-03).
app.MapLanguageSwitch();
app.MapMapCheck();
// Healthy / Unhealthy only, no details (used by Docker and the tests).
app.MapHealthChecks("/health");

await app.MigrateDatabaseAsync();

if (args.Contains(SyntheticDataLoader.Command))
{
    // A server command (F-14, T-06): load the test data and stop, without starting the website.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<SyntheticDataLoader>().LoadAsync();
    return;
}

await app.RunAsync();

/// <summary>Visible to the integration tests (WebApplicationFactory).</summary>
public partial class Program;
