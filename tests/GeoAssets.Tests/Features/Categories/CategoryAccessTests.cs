using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Categories;

/// <summary>TC-32 — Only administrators reach category management (T-09; F-03.AC-09, F-01; BR-1). See docs/06-testing/TC-32-categories-administrators-only.md.</summary>
[Trait("TC", "TC-32")]
public sealed class CategoryAccessTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/categories")]
    [InlineData("/categories/new")]
    [InlineData("/categories/{id}/edit")]
    public async Task TC32_A_viewer_who_types_the_address_is_refused(string address)
    {
        var category = await SavedAsync();
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);

        using var response = await viewer.GetAsync(address.Replace("{id}", $"{category.Id}"), Cancel);

        Assert.Equal("/access-denied", response.PathOf());
        Assert.DoesNotContain("href=\"/categories\"", await viewer.GetPageAsync("/"));
    }

    [Theory]
    [InlineData("/categories/new")]
    [InlineData("/categories/{id}/edit")]
    [InlineData("/categories/{id}/delete")]
    public async Task TC32_A_direct_post_by_a_viewer_is_refused_and_changes_nothing(string address)
    {
        var category = await SavedAsync();
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        var sneaked = MigratedDatabase.Unique("sneaked");

        using var response = await viewer.PostFormAsync(address.Replace("{id}", $"{category.Id}"), await viewer.GetPageAsync("/"),
            ("nameAr", sneaked), ("nameEn", sneaked));

        Assert.Equal("/access-denied", response.PathOf());
        await AssertUnchangedAsync(category, sneaked);
    }

    [Theory]
    [InlineData("/categories/new")]
    [InlineData("/categories/{id}/edit")]
    [InlineData("/categories/{id}/delete")]
    public async Task TC32_A_post_without_the_antiforgery_token_is_refused(string address)
    {
        var category = await SavedAsync();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        var sneaked = MigratedDatabase.Unique("sneaked");

        using var response = await admin.PostAsync(address.Replace("{id}", $"{category.Id}"),
            new FormUrlEncodedContent(new Dictionary<string, string> { ["nameAr"] = sneaked, ["nameEn"] = sneaked }), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertUnchangedAsync(category, sneaked);
    }

    private async Task<Category> SavedAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        return category;
    }

    private async Task AssertUnchangedAsync(Category category, string sneaked)
    {
        Assert.Equal(category.NameAr, await data.QueryAsync(db => db.Categories.Where(c => c.Id == category.Id).Select(c => c.NameAr).SingleAsync(Cancel)));
        Assert.False(await data.QueryAsync(db => db.Categories.AnyAsync(c => c.NameAr == sneaked, Cancel)));
    }
}
