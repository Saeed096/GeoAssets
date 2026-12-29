using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-45 — The location is inside the Kingdom: the live check, and the check on save that counts (T-12; F-04.AC-09, AC-10; BR-3). See docs/06-testing/TC-45-register-location.md.</summary>
[Trait("TC", "TC-45")]
public sealed class RegisterLocationTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>The live check is never called here: the save alone must refuse.</summary>
    [Theory]
    [InlineData("29.3697", "47.9783")] // Kuwait City
    [InlineData("26.2235", "50.5860")] // Bahrain
    [InlineData("21.0000", "37.5000")] // the middle of the Red Sea
    [InlineData("46.6753", "24.7136")] // Riyadh with the two numbers swapped
    public async Task TC45_BR3_A_location_outside_the_Kingdom_is_refused_on_save(string lat, string lng)
    {
        var form = (await RegisterForm.NewAsync(data)) with { Lat = lat, Lng = lng };

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains("هذا الموقع خارج المملكة العربية السعودية", MarkupSkeleton.Element(html, "<span class=\"nds-feedback-message\" id=\"asset-location-error\"", "span"));
        Assert.False(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.CategoryId == form.CategoryId, Cancel)));
    }

    [Theory]
    [InlineData("NaN", "46.6753")]
    [InlineData("24.7136", "Infinity")]
    [InlineData("1e400", "46.6753")]
    [InlineData("91", "46.6753")]
    [InlineData("24.7136", "-181")]
    [InlineData("24,7136", "46,6753")]
    [InlineData("here", "there")]
    public async Task TC45_A_value_that_is_no_location_counts_as_none(string lat, string lng)
    {
        var form = (await RegisterForm.NewAsync(data)) with { Lat = lat, Lng = lng };

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("id=\"asset-location-error\"", await response.Content.ReadAsStringAsync(Cancel));
        using var live = await CheckAsync(_admin, new { lat, lng });
        Assert.Equal(HttpStatusCode.BadRequest, live.StatusCode);
    }

    [Theory]
    [InlineData("29.2900", "34.9400")] // Haql
    [InlineData("16.7020", "42.1180")] // Farasan island
    [InlineData("22.5100", "53.9500")] // the Empty Quarter
    [InlineData("30.9753", "41.0231")] // Arar
    [InlineData("21.5500", "39.0000")] // the territorial sea off Jeddah (D-018)
    public async Task TC45_A_location_anywhere_inside_the_Kingdom_is_saved(string lat, string lng)
    {
        var form = (await RegisterForm.NewAsync(data)) with { Lat = lat, Lng = lng };

        Assert.NotNull(await RegisterForm.FindAsync(data, await form.SaveAsync(_admin)));
    }

    [Theory]
    [InlineData(24.7136, 46.6753, true)]
    [InlineData(29.3697, 47.9783, false)]
    public async Task TC45_The_live_check_answers_whether_the_point_is_inside(double lat, double lng, bool inside)
    {
        using var response = await CheckAsync(_admin, new { lat, lng, categoryId = 1 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var answer = await response.Content.ReadFromJsonAsync<JsonElement>(Cancel);
        // No "nearby" before T-13: an empty list would say that nothing is near.
        Assert.Equal(["insideKingdom"], answer.EnumerateObject().Select(p => p.Name));
        Assert.Equal(inside, answer.GetProperty("insideKingdom").GetBoolean());
    }

    [Fact]
    public async Task TC45_The_live_check_refuses_a_request_without_a_point_or_without_the_token()
    {
        using var empty = await CheckAsync(_admin, new { });
        using var half = await CheckAsync(_admin, new { lat = 24.7 });
        using var noToken = await _admin.PostAsJsonAsync("/api/assets/check-location", new { lat = 24.7136, lng = 46.6753 }, Cancel);

        Assert.All([empty, half, noToken], r => Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode));
    }

    internal static async Task<HttpResponseMessage> CheckAsync(HttpClient browser, object body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/assets/check-location") { Content = JsonContent.Create(body) };
        request.Headers.Add("RequestVerificationToken", TestUsers.AntiforgeryToken(await browser.GetPageAsync("/")));
        return await browser.SendAsync(request, Cancel);
    }
}
