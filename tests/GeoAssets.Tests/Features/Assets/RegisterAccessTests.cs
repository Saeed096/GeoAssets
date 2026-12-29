using System.Net;
using System.Net.Http.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-48 — Only administrators register assets (T-12; F-04.AC-16; F-01; BR-1). See docs/06-testing/TC-48-register-administrators-only.md.</summary>
[Trait("TC", "TC-48")]
public sealed class RegisterAccessTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC48_A_viewer_is_refused_on_the_page_the_save_and_the_live_check()
    {
        var form = await RegisterForm.NewAsync(data);
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);

        using var page = await viewer.GetAsync(RegisterForm.Address, Cancel);
        using var save = await form.PostAsync(viewer, await viewer.GetPageAsync("/"));
        var home = await viewer.GetPageAsync("/");
        viewer.DefaultRequestHeaders.Remove("Accept"); // a script, not a page
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/assets/check-location") { Content = JsonContent.Create(new { lat = 24.7136, lng = 46.6753 }) };
        request.Headers.Add("RequestVerificationToken", TestUsers.AntiforgeryToken(home));
        using var check = await viewer.SendAsync(request, Cancel);

        Assert.Equal("/access-denied", page.PathOf());
        Assert.Equal("/access-denied", save.PathOf());
        Assert.Equal(HttpStatusCode.Forbidden, check.StatusCode);
        await AssertNothingSavedAsync(form);
    }

    [Fact]
    public async Task TC48_A_guest_is_refused_on_the_page_the_save_and_the_live_check()
    {
        var form = await RegisterForm.NewAsync(data);
        var guest = data.App.Browser();

        using var page = await guest.GetAsync(RegisterForm.Address, Cancel);
        using var save = await form.PostAsync(guest, await guest.GetPageAsync("/sign-in"));
        guest.DefaultRequestHeaders.Remove("Accept");
        using var check = await guest.PostAsJsonAsync("/api/assets/check-location", new { lat = 24.7136, lng = 46.6753 }, Cancel);

        page.AssertSentToSignIn();
        save.AssertSentToSignIn();
        Assert.Equal(HttpStatusCode.Unauthorized, check.StatusCode);
        await AssertNothingSavedAsync(form);
    }

    [Fact]
    public async Task TC48_A_save_without_the_antiforgery_token_is_refused()
    {
        var form = await RegisterForm.NewAsync(data);
        var admin = await data.App.SignedInAsync(UserRole.Administrator);

        using var response = await admin.PostAsync(RegisterForm.Address, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["name"] = "x", ["category"] = $"{form.CategoryId}", ["status"] = "1", ["lat"] = form.Lat!, ["lng"] = form.Lng!,
        }), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertNothingSavedAsync(form);
    }

    /// <summary>interfaces.md: the address is /assets/new, in the menu and in the button of the list.</summary>
    [Fact]
    public async Task TC48_Administrators_find_the_form_in_the_menu_and_in_the_list_and_viewers_do_not()
    {
        var admin = await (await data.App.SignedInAsync(UserRole.Administrator)).GetPageAsync("/assets");
        var viewer = await (await data.App.SignedInAsync(UserRole.Viewer)).GetPageAsync("/assets");
        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "assets.html"), Cancel);

        const string hero = "<section class=\"nds-hero-section";
        Assert.Contains("href=\"/assets/new\"", MarkupSkeleton.Element(admin, "<aside class=\"nds-sidemenu\"", "aside"));
        Assert.Contains("href=\"/assets/new\"", MarkupSkeleton.Element(admin, hero, "section"));
        Assert.Equal(MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, hero, "section")), MarkupSkeleton.Of(MarkupSkeleton.Element(admin, hero, "section")));
        Assert.DoesNotContain("/assets/new", viewer);
        Assert.DoesNotContain("/assets/register", admin);
    }

    private async Task AssertNothingSavedAsync(RegisterForm form) =>
        Assert.False(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.CategoryId == form.CategoryId, Cancel)));
}
