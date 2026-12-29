using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticAssets;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-20 — Nothing opens without the right sign-in, role and active account (T-07; F-01, F-13; BR-1, BR-18). See docs/06-testing/TC-20-access-control.md.</summary>
[Trait("TC", "TC-20")]
public sealed class AccessControlTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private GeoAssetsAppFactory App => data.App;

    [Theory]
    [InlineData("/")]
    [InlineData("/assets?q=%D8%A3%D8%B5%D9%84")] // not built yet: the address reveals nothing
    [InlineData("/dev/nds-check")]
    [InlineData("/health")]
    [InlineData("/access-denied")]
    [InlineData("/change-password")]
    public async Task TC20_A_guest_is_sent_to_sign_in_and_back_to_the_page_afterwards(string address)
    {
        using var response = await App.Browser().GetAsync(address, Cancel);

        response.AssertSentToSignIn();
        Assert.Equal("/sign-in?returnUrl=" + Uri.EscapeDataString(address), response.PathOf());
    }

    [Fact]
    public async Task TC20_A_script_request_gets_401_or_403_instead_of_a_page()
    {
        await using var app = WithAdminPages();
        var guest = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        using var unsigned = await guest.GetAsync("/", Cancel);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);

        var viewer = await app.SignedInAsync(UserRole.Viewer);
        viewer.DefaultRequestHeaders.Remove("Accept");
        using var refused = await viewer.GetAsync("/dev/nds-check", Cancel);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    /// <summary>The whole list of what opens without sign-in. A new entry here needs a decision.</summary>
    [Fact]
    public async Task TC20_Only_the_agreed_addresses_are_open_and_every_other_one_names_its_policy()
    {
        await using var app = App.WithWebHostBuilder(b => b.UseEnvironment("Development")); // also the development pages
        var endpoints = app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<StaticAssetDescriptor>() is null)
            // Added by MapStaticAssets in Development only: new files under wwwroot. It names no policy, so the default one locks it.
            .Where(e => e.RoutePattern.RawText != "{**path:file}").ToList();

        var open = endpoints.Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is not null).Select(AddressOf).Distinct().Order();
        Assert.Equal(["/Error", "/language", "/session-ended", "/sign-in"], open);

        string[] policies = [Policies.SignedIn, Policies.Admin, Policies.PasswordChange];
        Assert.All(endpoints.Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is null), endpoint =>
            Assert.Contains(endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>(), a => policies.Contains(a.Policy)));

        var guest = app.Browser();
        foreach (var address in endpoints.Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is null).Select(AddressOf).Distinct())
        {
            using var get = await guest.GetAsync(address, Cancel);
            Assert.True(get.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.MethodNotAllowed, $"GET {address}: {get.StatusCode}");
            using var post = await guest.PostAsync(address, new FormUrlEncodedContent([]), Cancel);
            Assert.True(post.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.MethodNotAllowed, $"POST {address}: {post.StatusCode}");
        }
    }

    [Fact]
    public async Task TC20_Style_files_open_without_sign_in()
    {
        using var response = await App.Browser().GetAsync("/lib/nds/css/nds.css", Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>The administrator pages come with T-08 onwards. Until then two development pages stand in for them.</summary>
    [Fact]
    public async Task TC20_A_viewer_is_refused_on_an_administrator_page_also_by_a_direct_post()
    {
        await using var app = WithAdminPages();
        var viewer = await app.SignedInAsync(UserRole.Viewer);
        var home = await viewer.GetPageAsync("/");

        using var get = await viewer.GetAsync("/dev/language-check", Cancel);
        Assert.Equal("/access-denied", get.PathOf());
        using var post = await viewer.PostFormAsync("/dev/language-check", home, ("Name", "x"), ("Category", "tree"), ("Status", "good"));
        Assert.Equal("/access-denied", post.PathOf());

        var administrator = await app.SignedInAsync(UserRole.Administrator);
        var page = await administrator.GetPageAsync("/dev/language-check");
        using var saved = await administrator.PostFormAsync("/dev/language-check", page, ("Name", "x"), ("Category", "tree"), ("Status", "good"));
        Assert.Contains("role=\"status\"", await saved.Content.ReadAsStringAsync(Cancel));
    }

    [Theory]
    [InlineData("ar", "لا تملك صلاحية فتح هذه الصفحة", "الذهاب إلى لوحة المؤشرات")]
    [InlineData("en", "You do not have permission to open this page", "Go to the dashboard")]
    public async Task TC20_The_refusal_page_says_what_to_do_next_in_both_languages(string language, string heading, string next)
    {
        var viewer = await App.SignedInAsync(UserRole.Viewer);
        (await viewer.PostFormAsync("/language", await viewer.GetPageAsync("/"), ("language", language), ("returnUrl", "/"))).Dispose();

        using var response = await viewer.GetAsync("/access-denied", Cancel);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains(heading, html);
        Assert.Contains(next, html);
        await AssertSamePrototypeSectionAsync("access-denied.html", html);
    }

    [Theory]
    [InlineData("ar", "انتهت جلستك", "تسجيل الدخول مرة أخرى")]
    [InlineData("en", "Your session has ended", "Sign in again")]
    public async Task TC20_The_session_ended_page_says_what_to_do_next_in_both_languages(string language, string heading, string next)
    {
        var guest = App.Browser();
        (await guest.PostFormAsync("/language", await guest.GetPageAsync("/session-ended"), ("language", language), ("returnUrl", "/session-ended"))).Dispose();

        var html = await guest.GetPageAsync("/session-ended");

        Assert.Contains(heading, html);
        Assert.Contains(next, html);
        Assert.Contains("href=\"/sign-in\"", html);
        await AssertSamePrototypeSectionAsync("session-ended.html", html);
    }

    [Theory]
    [InlineData("deactivated")]
    [InlineData("role")]
    [InlineData("stamp")] // a password reset
    public async Task TC20_A_change_to_the_account_ends_the_session_at_the_next_request(string change)
    {
        var name = TestUsers.UniqueName();
        var browser = await App.SignedInAsync(UserRole.Administrator, name);
        await browser.GetPageAsync("/");

        await App.QueryAsync(db => change switch
        {
            // The stamp is left as it is, so each check is proved on its own.
            "deactivated" => db.Users.Where(u => u.Username == name).ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false), Cancel),
            "role" => db.Users.Where(u => u.Username == name).ExecuteUpdateAsync(s => s.SetProperty(u => u.Role, UserRole.Viewer), Cancel),
            _ => db.Users.Where(u => u.Username == name).ExecuteUpdateAsync(s => s.SetProperty(u => u.SecurityStamp, Guid.NewGuid()), Cancel),
        });

        using var response = await browser.GetAsync("/", Cancel);
        response.AssertSentToSignIn();
        // The session does not come back when the account is restored.
        await App.QueryAsync(db => db.Users.Where(u => u.Username == name)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, true).SetProperty(u => u.Role, UserRole.Administrator), Cancel));
        using var later = await browser.GetAsync("/", Cancel);
        later.AssertSentToSignIn();
    }

    private WebApplicationFactory<Program> WithAdminPages() => App.WithWebHostBuilder(builder => builder
        .UseEnvironment("Development")
        .ConfigureTestServices(services => services.Configure<RazorPagesOptions>(options =>
        {
            options.Conventions.AuthorizePage("/Dev/LanguageCheck", Policies.Admin);
            options.Conventions.AuthorizePage("/Dev/NdsCheck", Policies.Admin);
        })));

    private static string AddressOf(RouteEndpoint endpoint) => "/" + endpoint.RoutePattern.RawText?.TrimStart('/');

    private static async Task AssertSamePrototypeSectionAsync(string screen, string html)
    {
        const string section = "<section class=\"nds-content-section nds-status-section\"";
        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", screen), Cancel);
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, section, "section")),
            MarkupSkeleton.Of(MarkupSkeleton.Element(html, section, "section")));
    }
}
