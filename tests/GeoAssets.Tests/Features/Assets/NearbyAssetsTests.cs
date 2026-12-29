using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-50 — Which assets are nearby: the query of the live check and of the save (T-13; F-07.AC-03, AC-04, AC-05, AC-07; BR-4, BR-5). See docs/06-testing/TC-50-nearby-assets.md.</summary>
[Trait("TC", "TC-50")]
public sealed class NearbyAssetsTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>In several directions and in the south and north of the Kingdom: a degree is not the same length everywhere.</summary>
    [Theory]
    [InlineData(9.9, true)]
    [InlineData(10, true)]
    [InlineData(10.1, false)]
    public async Task TC50_BR4_10_m_is_included_and_10_1_m_is_not(double metres, bool near)
    {
        foreach (var (lat, lng) in new[] { (24.7136, 46.6753), (16.8892, 42.5511), (31.3317, 37.3428) })
        {
            foreach (var direction in new[] { 0, 45, 90, 200, 315 })
            {
                var category = await NewCategoryAsync();
                var asset = await NearbyAsset.AddAsync(data, category, lat, lng, metres, direction);

                var nearby = await NearbyAsync(new { lat, lng, categoryId = category });

                Assert.Equal(near ? [asset] : Array.Empty<long>(), nearby.Select(NumberOf));
            }
        }
    }

    [Fact]
    public async Task TC50_The_answer_has_number_name_status_and_distance_nearest_first()
    {
        var category = await NewCategoryAsync();
        var far = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 9.44, name: "Pole <far>", status: AssetStatus.OutOfService);
        var same = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 0);

        var nearby = await NearbyAsync(new { lat = 24.7136, lng = 46.6753, categoryId = category });

        Assert.Equal([same, far], nearby.Select(NumberOf));
        Assert.Equal(["number", "name", "status", "distanceM"], nearby[1].EnumerateObject().Select(p => p.Name));
        Assert.Equal("Pole <far>", nearby[1].GetProperty("name").GetString());
        Assert.Equal(3, nearby[1].GetProperty("status").GetInt32());
        Assert.Equal(9.4, nearby[1].GetProperty("distanceM").GetDouble());
        Assert.Equal(0, nearby[0].GetProperty("distanceM").GetDouble());
    }

    [Fact]
    public async Task TC50_BR4_BR5_Another_category_and_a_deleted_asset_are_never_nearby()
    {
        int category = await NewCategoryAsync(), other = await NewCategoryAsync();
        await NearbyAsset.AddAsync(data, other, 24.7136, 46.6753, 1);
        var deleted = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 1);
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.AssetNumber == deleted, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });

        Assert.Empty(await NearbyAsync(new { lat = 24.7136, lng = 46.6753, categoryId = category }));
    }

    /// <summary>For the edit page (T-14; F-07.AC-02): the asset itself is not its own neighbour.</summary>
    [Fact]
    public async Task TC50_The_excluded_asset_is_skipped_and_only_that_one()
    {
        var category = await NewCategoryAsync();
        var itself = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 0);
        var other = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 5);

        var nearby = await NearbyAsync(new { lat = 24.7136, lng = 46.6753, categoryId = category, assetNumber = itself });

        Assert.Equal([other], nearby.Select(NumberOf));
    }

    /// <summary>An empty list would say that nothing is near, which nobody checked.</summary>
    [Fact]
    public async Task TC50_Without_a_category_the_answer_does_not_say_that_nothing_is_near()
    {
        using var response = await RegisterLocationTests.CheckAsync(_admin, new { lat = 24.7136, lng = 46.6753 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var answer = await response.Content.ReadFromJsonAsync<JsonElement>(Cancel);
        Assert.Equal(JsonValueKind.Null, answer.GetProperty("nearby").ValueKind);
    }

    private async Task<int> NewCategoryAsync() => (await RegisterForm.NewAsync(data)).CategoryId;

    private async Task<JsonElement[]> NearbyAsync(object body)
    {
        using var response = await RegisterLocationTests.CheckAsync(_admin, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var answer = await response.Content.ReadFromJsonAsync<JsonElement>(Cancel);
        Assert.True(answer.TryGetProperty("nearby", out var nearby), "the answer has no \"nearby\"");
        return [.. nearby.EnumerateArray()];
    }

    private static long NumberOf(JsonElement asset) => asset.GetProperty("number").GetInt64();
}
