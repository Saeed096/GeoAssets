using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Shared;

/// <summary>
/// TC-01 — HTTPS only, and the app starts on a migrated PostGIS database (T-01; F-13.AC-05).
/// See docs/06-testing/TC-01-https-and-database-startup.md.
/// </summary>
[Trait("TC", "TC-01")]
public sealed class HttpsAndDatabaseStartupTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC01_Http_request_is_redirected_to_https()
    {
        var client = _app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost"),
            AllowAutoRedirect = false,
        });

        var response = await client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.Equal("https://localhost/", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task TC01_Https_request_serves_the_arabic_first_sign_in_page()
    {
        var client = _app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        var response = await client.GetAsync("/sign-in", TestContext.Current.CancellationToken);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<html lang=\"ar\" dir=\"rtl\"", html);
    }

    [Fact]
    public async Task TC01_App_starts_on_a_migrated_postgis_database()
    {
        var client = await _app.SignedInAsync(UserRole.Viewer); // /health needs sign-in since T-07

        var health = await client.GetStringAsync("/health", TestContext.Current.CancellationToken);
        var migrations = await _app.AppliedMigrationsAsync();
        var postgisVersion = await _app.WithDbContextAsync(db =>
            db.Database.SqlQueryRaw<string>("SELECT extversion AS \"Value\" FROM pg_extension WHERE extname = 'postgis'").SingleAsync());

        Assert.Equal("Healthy", health);
        Assert.Contains(migrations, m => m.EndsWith("_InitialPostGis", StringComparison.Ordinal));
        Assert.StartsWith("3.", postgisVersion);
    }

    [Fact]
    public void TC01_Test_database_image_matches_the_compose_file()
    {
        var compose = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "deploy", "docker-compose.yml"));

        Assert.Contains("image: " + PostGisDatabase.Image, compose);
    }
}
