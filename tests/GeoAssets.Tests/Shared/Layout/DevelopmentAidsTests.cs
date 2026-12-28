using System.Net;
using GeoAssets.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Shared.Layout;

/// <summary>
/// TC-05 — T-02's development aids (the configured fake shell user and the NDS check page) are off outside
/// Development, so nobody is signed in without signing in (T-02; F-01.AC-01, partial).
/// See docs/06-testing/TC-05-development-aids-off-outside-development.md.
/// </summary>
[Trait("TC", "TC-05")]
public sealed class DevelopmentAidsTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC05_Configured_shell_role_is_ignored_outside_development()
    {
        var client = _app.WithWebHostBuilder(b => b.UseSetting("DevelopmentShell:Role", "admin"))
            .CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        var html = await client.GetStringAsync("/", TestContext.Current.CancellationToken);

        Assert.DoesNotContain("nds-sidemenu", html);
        Assert.DoesNotContain("id=\"nav-user\"", html);
        Assert.DoesNotContain("سارة العتيبي", html);
    }

    [Theory]
    [InlineData("/dev/nds-check")]
    [InlineData("/dev/language-check")] // T-03
    [InlineData("/dev/map-check")] // T-05
    [InlineData("/dev/map-check/points")]
    [InlineData("/dev/map-check/boundary")]
    [InlineData("/dev/map-check/basemap.pmtiles")]
    public async Task TC05_Development_check_pages_are_not_found_outside_development(string path)
    {
        var client = _app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
