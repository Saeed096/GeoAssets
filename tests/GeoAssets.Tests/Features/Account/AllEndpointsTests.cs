using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticAssets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Features.Account;

/// <summary>
/// TC-77 and TC-78 — Every address of the running app refuses whoever may not use it, and every post needs the antiforgery token
/// (T-19; F-13.AC-02; BR-1). The addresses come from the app itself, so a page that is added later is tested too.
/// See docs/06-testing/TC-77-every-address-refuses.md and TC-78-every-post-needs-the-token.md.
/// </summary>
public sealed partial class AllEndpointsTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    /// <summary>Open without sign-in (interfaces.md §1). TC-20 checks the same list against the metadata.</summary>
    private static readonly string[] Open = ["/Error", "/language", "/session-ended", "/sign-in"];

    /// <summary>What a viewer may use (interfaces.md). Every other address must refuse a viewer, so a new one fails here until someone decides.</summary>
    private static readonly string[] ForViewers =
    [
        "/", "/access-denied", "/api/assets/points", "/assets", "/assets/{number:long}", "/basemap/ksa.pmtiles", "/change-password",
        "/health", "/photos/{number:long}", "/session/keep-alive", "/sign-out",
    ];

    /// <summary>Development aids. Registered everywhere, but outside Development nobody finds anything there (TC-05).</summary>
    private static readonly string[] OnlyInDevelopment = ["/dev/language-check", "/dev/nds-check"];

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private sealed record Target(string Route, string Method, string Address)
    {
        public override string ToString() => $"{Method} {Route}";
    }

    [Fact]
    [Trait("TC", "TC-77")]
    public async Task TC77_Every_address_that_is_not_open_refuses_a_guest()
    {
        var rows = await AddRowsAsync();
        var targets = Targets(rows).Where(t => !Open.Contains(t.Route)).ToList();
        Assert.Contains(targets, t => t.Route == "/assets/{number:long}/delete");

        foreach (var target in targets)
        {
            var guest = data.App.Browser();
            using var page = await SendAsync(guest, target, await guest.GetPageAsync("/sign-in"));
            Assert.True(page.StatusCode == HttpStatusCode.Redirect && page.PathOf().StartsWith("/sign-in", StringComparison.Ordinal), $"{target}: {page.StatusCode}");

            guest.DefaultRequestHeaders.Remove("Accept"); // a script
            using var script = await SendAsync(guest, target, null);
            Assert.True(script.StatusCode == HttpStatusCode.Unauthorized, $"{target}, script: {script.StatusCode}");
        }

        await AssertUnchangedAsync(rows);
    }

    [Fact]
    [Trait("TC", "TC-77")]
    public async Task TC77_Every_address_that_is_not_for_viewers_refuses_a_viewer()
    {
        var rows = await AddRowsAsync();
        var all = Targets(rows);
        var targets = all.Where(t => !Open.Contains(t.Route) && !ForViewers.Contains(t.Route) && !OnlyInDevelopment.Contains(t.Route)).ToList();
        // Addresses that are gone must leave the lists too.
        Assert.Empty(Open.Concat(ForViewers).Concat(OnlyInDevelopment).Except(all.Select(t => t.Route)));
        Assert.Equal(
            [
                "/api/assets/check-location", "/assets/new", "/assets/{number:long}/delete", "/assets/{number:long}/edit",
                "/categories", "/categories/new", "/categories/{id:int}/delete", "/categories/{id:int}/edit",
                "/users", "/users/new", "/users/{id:int}/activate", "/users/{id:int}/deactivate", "/users/{id:int}/edit", "/users/{id:int}/reset-password",
            ],
            targets.Select(t => t.Route).Distinct().Order(StringComparer.Ordinal));

        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        var home = await viewer.GetPageAsync("/"); // a valid token, so only the role can be the reason of the refusal
        var asScript = await data.App.SignedInAsync(UserRole.Viewer);
        var scriptHome = await asScript.GetPageAsync("/");
        asScript.DefaultRequestHeaders.Remove("Accept");
        foreach (var target in targets)
        {
            using var page = await SendAsync(viewer, target, home);
            Assert.True(page.StatusCode == HttpStatusCode.Redirect && page.PathOf() == "/access-denied", $"{target}: {page.StatusCode} {page.Headers.Location}");
            using var script = await SendAsync(asScript, target, scriptHome);
            Assert.True(script.StatusCode == HttpStatusCode.Forbidden, $"{target}, script: {script.StatusCode}");
        }

        // Other methods open them today: BUG-23.
        foreach (var target in all.Where(t => OnlyInDevelopment.Contains(t.Route) && t.Method is ("GET" or "HEAD")))
        {
            using var response = await SendAsync(viewer, target, home);
            Assert.True(response.StatusCode == HttpStatusCode.NotFound, $"{target}: {response.StatusCode}");
        }

        await AssertUnchangedAsync(rows);
    }

    [Fact]
    [Trait("TC", "TC-78")]
    public async Task TC78_Every_post_without_the_antiforgery_token_is_refused_also_for_an_administrator()
    {
        var rows = await AddRowsAsync();
        // The error page (a failed post lands there) and the health check answer every method, but have no action and change nothing.
        var posts = Targets(rows).Where(t => t.Method == "POST" && t.Route is not ("/Error" or "/health")).ToList();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        foreach (var target in posts)
        {
            using var response = await SendAsync(admin, target, null);
            if (target.Route == "/sign-in")
            {
                Assert.Equal("/sign-in", response.PathOf()); // opens the page again instead of a blank error (T-07)
                continue;
            }

            Assert.True(response.StatusCode == HttpStatusCode.BadRequest, $"{target}: {response.StatusCode}");
        }

        await AssertUnchangedAsync(rows);
        await admin.GetPageAsync("/"); // not signed out either

        // The same requests with the token pass the check, so the missing token was the reason.
        foreach (var target in posts.Where(t => t.Route != "/sign-in"))
        {
            var other = await data.App.SignedInAsync(UserRole.Administrator);
            using var response = await SendAsync(other, target, await other.GetPageAsync("/"));
            Assert.True(response.StatusCode != HttpStatusCode.BadRequest, $"{target} with the token: {response.StatusCode}");
        }
    }

    private sealed record Rows(int CategoryId, long AssetNumber, int UserId);

    private async Task<Rows> AddRowsAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(asset);
        return new(category.Id, asset.AssetNumber, (await data.App.AddUserAsync(UserRole.Viewer)).Id);
    }

    private async Task AssertUnchangedAsync(Rows rows)
    {
        Assert.True(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.AssetNumber == rows.AssetNumber && a.Name == "عمود إنارة", Cancel)));
        Assert.True(await data.QueryAsync(db => db.Categories.AnyAsync(c => c.Id == rows.CategoryId, Cancel)));
        var user = await data.QueryAsync(db => db.Users.AsNoTracking().SingleAsync(u => u.Id == rows.UserId, Cancel));
        Assert.True(user.IsActive);
        Assert.NotEqual(PasswordVerificationResult.Failed, UserPasswords.Verify(user.PasswordHash, TestUsers.Password));
    }

    /// <summary>Every address and method that the app answers. A Razor page does not name its methods, so the common ones are tried.</summary>
    private List<Target> Targets(Rows rows) =>
        [.. data.App.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<StaticAssetDescriptor>() is null)
            // Added by MapStaticAssets when the app runs from its source folder: new files under wwwroot, for any signed-in user (TC-20).
            .Where(e => e.RoutePattern.RawText != "{**path:file}")
            .SelectMany(e =>
            {
                var route = "/" + e.RoutePattern.RawText?.TrimStart('/');
                var address = Parameter().Replace(route, m => m.Groups[1].Value switch
                {
                    "number" => rows.AssetNumber.ToString(CultureInfo.InvariantCulture),
                    "id" when route.StartsWith("/users/", StringComparison.Ordinal) => rows.UserId.ToString(CultureInfo.InvariantCulture),
                    "id" => rows.CategoryId.ToString(CultureInfo.InvariantCulture),
                    var other => throw new InvalidOperationException($"{route}: give the test a value for '{other}'"),
                });
                var methods = e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods is { Count: > 0 } named ? named : ["GET", "HEAD", "POST", "PUT", "DELETE"];
                return methods.Select(method => new Target(route, method, address));
            }).Distinct()];

    private static async Task<HttpResponseMessage> SendAsync(HttpClient browser, Target target, string? page)
    {
        using var request = new HttpRequestMessage(new HttpMethod(target.Method), target.Address);
        if (target.Method is "POST" or "PUT")
        {
            request.Content = target.Route.StartsWith("/api/", StringComparison.Ordinal)
                ? JsonContent.Create(new { lat = 24.7136, lng = 46.6753 })
                : new FormUrlEncodedContent([new("language", "ar"), new("name", "changed"), new("password", "Changed-Password-1")]);
        }

        if (page is not null)
        {
            request.Headers.Add("RequestVerificationToken", TestUsers.AntiforgeryToken(page));
        }

        return await browser.SendAsync(request, Cancel);
    }

    [GeneratedRegex(@"\{(\w+)[^}]*\}")]
    private static partial Regex Parameter();
}
