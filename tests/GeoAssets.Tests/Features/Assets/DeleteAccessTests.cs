using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-56 — Only administrators delete assets (T-15; F-06.AC-08, F-01, F-13; BR-1). See docs/06-testing/TC-56-delete-administrators-only.md.</summary>
[Trait("TC", "TC-56")]
public sealed class DeleteAccessTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC56_A_viewer_sees_no_delete_and_a_direct_post_is_refused()
    {
        var number = await AddAsync();
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        foreach (var page in new[] { $"/assets?q={number}", $"/assets/{number}" })
        {
            var html = await viewer.GetPageAsync(page);
            Assert.Contains($"{number}", html);
            Assert.DoesNotContain($"delete-{number}", html);
            Assert.DoesNotContain("nds-hgi-delete-02", html);
        }

        using var response = await viewer.PostFormAsync($"/assets/{number}/delete", await viewer.GetPageAsync("/"));

        Assert.Equal("/access-denied", response.PathOf());
        await AssertActiveAsync(number);
    }

    [Fact]
    public async Task TC56_A_guest_is_sent_to_sign_in()
    {
        var number = await AddAsync();
        var guest = data.App.Browser();

        using var response = await guest.PostFormAsync($"/assets/{number}/delete", await guest.GetPageAsync("/sign-in"));

        response.AssertSentToSignIn();
        await AssertActiveAsync(number);
    }

    [Fact]
    public async Task TC56_A_delete_without_the_antiforgery_token_is_refused()
    {
        var number = await AddAsync();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);

        using var response = await admin.PostAsync($"/assets/{number}/delete", new FormUrlEncodedContent([]), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertActiveAsync(number);
    }

    /// <summary>A link or a typed address must never delete.</summary>
    [Fact]
    public async Task TC56_Opening_the_address_deletes_nothing()
    {
        var number = await AddAsync();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);

        using var response = await admin.GetAsync($"/assets/{number}/delete", Cancel);

        Assert.False(response.IsSuccessStatusCode);
        await AssertActiveAsync(number);
    }

    private async Task<long> AddAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(asset);
        return asset.AssetNumber;
    }

    private async Task AssertActiveAsync(long number) =>
        Assert.True(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.AssetNumber == number && a.DeletedAt == null, Cancel)));
}
