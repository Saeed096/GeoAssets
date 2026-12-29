using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-21 — The session: idle timeout, renewal, cookie and restart (T-07; F-13.AC-04; D-015). See docs/06-testing/TC-21-session.md.</summary>
[Trait("TC", "TC-21")]
public sealed class SessionTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private readonly FixedTimeProvider _clock = new(DateTimeOffset.UtcNow);
    private WebApplicationFactory<Program> _app = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        _app = data.App.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(_clock)));
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC21_The_session_ends_after_30_minutes_without_activity()
    {
        var browser = await _app.SignedInAsync(UserRole.Viewer);

        // Every page starts the 30 minutes again, also early ones: the warning in the page counts from there.
        _clock.Advance(TimeSpan.FromMinutes(10));
        await browser.GetPageAsync("/");
        _clock.Advance(TimeSpan.FromMinutes(29));
        await browser.GetPageAsync("/");

        _clock.Advance(TimeSpan.FromMinutes(31));
        using var response = await browser.GetAsync("/", Cancel);
        response.AssertSentToSignIn();
    }

    [Fact]
    public async Task TC21_Stay_signed_in_renews_the_session()
    {
        var browser = await _app.SignedInAsync(UserRole.Viewer);
        var page = await browser.GetPageAsync("/");

        _clock.Advance(TimeSpan.FromMinutes(10));
        Assert.Equal(HttpStatusCode.NoContent, await KeepAliveAsync(browser, page));
        _clock.Advance(TimeSpan.FromMinutes(29));
        Assert.Equal(HttpStatusCode.NoContent, await KeepAliveAsync(browser, page));
        _clock.Advance(TimeSpan.FromMinutes(31));
        Assert.Equal(HttpStatusCode.Unauthorized, await KeepAliveAsync(browser, page));
    }

    [Fact]
    public async Task TC21_Renewal_needs_the_antiforgery_token()
    {
        var browser = await _app.SignedInAsync(UserRole.Viewer);

        using var response = await browser.PostAsync("/session/keep-alive", null, Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TC21_Background_data_does_not_renew_the_session_or_lose_its_browser_cache()
    {
        var browser = await _app.SignedInAsync(UserRole.Viewer);
        browser.DefaultRequestHeaders.Remove("Accept");
        _clock.Advance(TimeSpan.FromMinutes(20));

        using var response = await browser.GetAsync("/health", Cancel);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task TC21_Signed_in_pages_warn_5_minutes_before_the_end_and_guest_pages_do_not()
    {
        const string script = "<script defer src=\"/js/session-timeout.js\" data-timeout=\"1800\" data-warn=\"300\"></script>";

        Assert.Contains(script, await (await _app.SignedInAsync(UserRole.Viewer)).GetPageAsync("/"));
        Assert.DoesNotContain("session-timeout.js", await _app.Browser().GetPageAsync("/sign-in"));
        Assert.DoesNotContain("session-timeout.js", await _app.Browser().GetPageAsync("/session-ended"));
    }

    [Fact]
    public async Task TC21_The_session_ended_page_closes_a_session_that_is_still_open()
    {
        var browser = await _app.SignedInAsync(UserRole.Viewer);

        Assert.DoesNotContain("id=\"nav-user\"", await browser.GetPageAsync("/session-ended"));

        using var response = await browser.GetAsync("/", Cancel);
        response.AssertSentToSignIn();
    }

    [Fact]
    public async Task TC21_The_cookie_is_secure_and_holds_nothing_readable()
    {
        var user = await _app.AddUserAsync(UserRole.Viewer);

        using var response = await _app.Browser().SignInAsync(user.Username);

        var cookie = SessionCookie(response);
        Assert.EndsWith("; path=/; secure; samesite=strict; httponly", cookie); // no expiry date: it ends with the browser
        Assert.DoesNotContain(user.Username, cookie);
    }

    [Fact]
    public async Task TC21_Sessions_survive_a_new_container_that_keeps_the_keys_folder()
    {
        var keys = Directory.CreateTempSubdirectory("geoassets-t07-keys-").FullName;
        var otherKeys = Directory.CreateTempSubdirectory("geoassets-t07-keys-").FullName;
        try
        {
            string cookie;
            await using (var first = WithKeys(keys))
            {
                var user = await first.AddUserAsync(UserRole.Viewer);
                using var response = await first.Browser().SignInAsync(user.Username);
                cookie = SessionCookie(response).Split(';')[0];
            }

            Assert.NotEmpty(Directory.GetFiles(keys, "key-*.xml"));
            Assert.Equal(HttpStatusCode.OK, await OpenHomeAsync(keys, cookie));
            Assert.Equal(HttpStatusCode.Redirect, await OpenHomeAsync(otherKeys, cookie));
        }
        finally
        {
            Directory.Delete(keys, recursive: true);
            Directory.Delete(otherKeys, recursive: true);
        }
    }

    private WebApplicationFactory<Program> WithKeys(string folder) =>
        data.App.WithWebHostBuilder(builder => builder.UseSetting("DataProtection:KeysFolder", folder));

    private async Task<HttpStatusCode> OpenHomeAsync(string keysFolder, string cookie)
    {
        await using var app = WithKeys(keysFolder);
        var browser = app.Browser();
        browser.DefaultRequestHeaders.Add("Cookie", cookie);
        using var response = await browser.GetAsync("/", Cancel);
        return response.StatusCode;
    }

    private static string SessionCookie(HttpResponseMessage response) =>
        Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("__Host-geoassets=", StringComparison.Ordinal));

    /// <summary>What session-timeout.js sends.</summary>
    private static async Task<HttpStatusCode> KeepAliveAsync(HttpClient browser, string page)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/session/keep-alive");
        request.Headers.Accept.ParseAdd("*/*");
        request.Headers.Add("RequestVerificationToken", TestUsers.AntiforgeryToken(page));
        using var response = await browser.SendAsync(request, Cancel);
        return response.StatusCode;
    }
}
