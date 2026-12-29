using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Users;

/// <summary>TC-28 — Only administrators reach user management (T-08; F-02.AC-11, F-01; BR-1). See docs/06-testing/TC-28-users-administrators-only.md.</summary>
[Trait("TC", "TC-28")]
public sealed class UserAccessTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/users")]
    [InlineData("/users/new")]
    [InlineData("/users/{id}/edit")]
    public async Task TC28_A_viewer_who_types_the_address_is_refused(string address)
    {
        var target = await data.App.AddUserAsync(UserRole.Viewer);
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);

        using var response = await viewer.GetAsync(address.Replace("{id}", $"{target.Id}"), Cancel);

        Assert.Equal("/access-denied", response.PathOf());
    }

    [Theory]
    [InlineData("/users/new")]
    [InlineData("/users/{id}/edit")]
    [InlineData("/users/{id}/activate")]
    [InlineData("/users/{id}/deactivate")]
    [InlineData("/users/{id}/reset-password")]
    public async Task TC28_A_direct_post_by_a_viewer_is_refused_and_changes_nothing(string address)
    {
        var target = await data.App.AddUserAsync(UserRole.Viewer, active: address.EndsWith("/activate") is false);
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        var home = await viewer.GetPageAsync("/");
        var newName = TestUsers.UniqueName("sneaked");

        using var response = await viewer.PostFormAsync(address.Replace("{id}", $"{target.Id}"), home,
            ("username", newName), ("password", "New-Password-1"), ("role", "Administrator"), ("isActive", "true"));

        Assert.Equal("/access-denied", response.PathOf());
        var after = await data.App.FindUserAsync(target.Username);
        Assert.Equal((target.Role, target.IsActive, target.PasswordHash), (after.Role, after.IsActive, after.PasswordHash));
        Assert.False(await data.App.QueryAsync(db => db.Users.AnyAsync(u => u.Username == newName, Cancel)));
    }

    [Theory]
    [InlineData("new")]
    [InlineData("{id}/edit")]
    [InlineData("{id}/activate")]
    [InlineData("{id}/deactivate")]
    [InlineData("{id}/reset-password")]
    public async Task TC28_A_post_without_the_antiforgery_token_is_refused(string address)
    {
        var target = await data.App.AddUserAsync(UserRole.Viewer);
        var admin = await data.App.SignedInAsync(UserRole.Administrator);

        using var response = await admin.PostAsync("/users/" + address.Replace("{id}", $"{target.Id}"),
            new FormUrlEncodedContent(new Dictionary<string, string> { ["password"] = "New-Password-1", ["username"] = "x", ["role"] = "Viewer" }), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(target.SecurityStamp, (await data.App.FindUserAsync(target.Username)).SecurityStamp);
    }
}
