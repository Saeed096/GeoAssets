using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Shared.Layout;

/// <summary>
/// TC-05 — The development pages do not exist outside Development, also for a signed-in administrator
/// (T-02; F-01.AC-01, partial). T-07 removed the fake shell user of T-02.
/// See docs/06-testing/TC-05-development-aids-off-outside-development.md.
/// </summary>
[Trait("TC", "TC-05")]
public sealed class DevelopmentAidsTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Theory]
    [InlineData("/dev/nds-check")]
    [InlineData("/dev/language-check")] // T-03
    [InlineData("/dev/map-check")] // T-05
    [InlineData("/dev/map-check/points")]
    [InlineData("/dev/map-check/boundary")]
    [InlineData("/dev/map-check/basemap.pmtiles")]
    public async Task TC05_Development_check_pages_are_not_found_outside_development(string path)
    {
        var client = await _app.SignedInAsync(UserRole.Administrator);

        var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
