using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-22 — The first administrator and the forced password change (T-07; F-01.AC-07; BR-20; D-017). See docs/06-testing/TC-22-first-administrator.md.</summary>
[Trait("TC", "TC-22")]
public sealed class FirstAdministratorTests(PostGisDatabase database) : IAsyncLifetime
{
    private const string SetupPassword = "Setup-Password-1";
    private const string NewPassword = "كلمة مرور جديدة 1";

    private readonly string _file = Path.GetTempFileName();
    private GeoAssetsAppFactory _root = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _root = await GeoAssetsAppFactory.CreateAsync(database);

    public async ValueTask DisposeAsync()
    {
        await _root.DisposeAsync();
        File.Delete(_file);
    }

    /// <summary>Starts the app on this test's database with this setup password file.</summary>
    private async Task<WebApplicationFactory<Program>> StartAsync(string? password = SetupPassword, string username = "admin")
    {
        await File.WriteAllTextAsync(_file, password + "\n", Cancel);
        var app = _root.WithWebHostBuilder(builder => builder
            .UseSetting("Setup:AdminUsername", username)
            .UseSetting("Setup:AdminPasswordFile", password is null ? _file + "-missing" : _file));
        _ = app.Services;
        return app;
    }

    private static Task<List<User>> UsersAsync(WebApplicationFactory<Program> app) =>
        app.QueryAsync(db => db.Users.AsNoTracking().ToListAsync(Cancel));

    [Fact]
    public async Task TC22_A_clean_start_creates_exactly_one_administrator_once()
    {
        await using (var app = await StartAsync())
        {
            var user = Assert.Single(await UsersAsync(app));
            Assert.Equal("admin", user.Username);
            Assert.Equal(UserRole.Administrator, user.Role);
            Assert.True(user.IsActive);
            Assert.True(user.MustChangePassword);
            Assert.Equal(PasswordVerificationResult.Success, UserPasswords.Verify(user.PasswordHash, SetupPassword));
        }

        // Starting again with another name and password changes nothing.
        await using var again = await StartAsync("Another-Password-1", "admin2");
        var same = Assert.Single(await UsersAsync(again));
        Assert.Equal(PasswordVerificationResult.Success, UserPasswords.Verify(same.PasswordHash, SetupPassword));
        Assert.DoesNotContain(_root.Logs.Lines, l => l.Contains(SetupPassword) || l.Contains("Another-Password-1"));
    }

    [Theory]
    [InlineData(null)] // no file
    [InlineData("")]
    [InlineData("short-1")]
    public async Task TC22_Without_a_usable_password_file_nobody_is_created_and_the_log_says_why(string? password)
    {
        await using var app = await StartAsync(password);

        Assert.Empty(await UsersAsync(app));
        Assert.Contains(_root.Logs.Lines, l => l.Contains("\"event\":\"NoAdministrator\"") && l.Contains("\"level\":\"Warning\""));
        await app.Browser().GetPageAsync("/sign-in"); // the app still runs
    }

    [Theory]
    [InlineData("synthetic-admin-01", 2)] // test data is not an administrator of the organization
    [InlineData("sara", 1)]
    public async Task TC22_Synthetic_administrators_do_not_count(string existing, int expected)
    {
        await using (var app = await StartAsync(password: null))
        {
            await app.AddUserAsync(UserRole.Administrator, existing);
        }

        await using var next = await StartAsync();
        Assert.Equal(expected, (await UsersAsync(next)).Count);
    }

    [Fact]
    public async Task TC22_A_viewer_who_has_the_setup_name_is_left_alone()
    {
        await using (var app = await StartAsync(password: null))
        {
            await app.AddUserAsync(UserRole.Viewer, "ADMIN");
        }

        await using var next = await StartAsync();
        Assert.Equal(UserRole.Viewer, Assert.Single(await UsersAsync(next)).Role);
        Assert.Contains(_root.Logs.Lines, l => l.Contains("\"event\":\"NoAdministrator\"") && l.Contains("admin"));
    }

    [Fact]
    public async Task TC22_The_first_sign_in_opens_only_the_new_password_page_until_it_is_done()
    {
        await using var app = await StartAsync();
        var browser = app.Browser();
        var otherSession = app.Browser();
        (await otherSession.SignInAsync("admin", SetupPassword)).Dispose();
        using var signIn = await browser.SignInAsync("admin", SetupPassword, "/sign-in?returnUrl=%2Fassets");
        Assert.Equal("/change-password", signIn.PathOf());

        foreach (var address in new[] { "/", "/assets", "/health", "/access-denied" })
        {
            using var response = await browser.GetAsync(address, Cancel);
            Assert.Equal("/change-password", response.PathOf());
        }

        var page = await browser.GetPageAsync("/change-password");
        using var changed = await ChangeAsync(browser, page, NewPassword, NewPassword);
        Assert.Equal("/", changed.PathOf());
        await browser.GetPageAsync("/");

        // The one-time password no longer works, other sessions ended, and the new one needs no change.
        using var other = await otherSession.GetAsync("/change-password", Cancel);
        other.AssertSentToSignIn();
        using var old = await app.Browser().SignInAsync("admin", SetupPassword);
        Assert.Equal(HttpStatusCode.OK, old.StatusCode);
        using var fresh = await app.Browser().SignInAsync("admin", NewPassword);
        Assert.Equal("/", fresh.PathOf());
    }

    [Theory]
    [InlineData("Short-1", "Short-1", "اكتب كلمة مرور من 8 إلى 128 حرفًا.")]
    [InlineData("New-Password-1", "New-Password-2", "كلمتا المرور غير متطابقتين.")]
    [InlineData(SetupPassword, SetupPassword, "اختر كلمة مرور مختلفة عن الحالية.")]
    [InlineData("", "", "الحقل «كلمة المرور الجديدة» مطلوب.")]
    public async Task TC22_A_new_password_that_breaks_a_rule_is_refused_with_the_reason(string password, string repeat, string message)
    {
        await using var app = await StartAsync();
        var browser = app.Browser();
        (await browser.SignInAsync("admin", SetupPassword)).Dispose();

        using var response = await ChangeAsync(browser, await browser.GetPageAsync("/change-password"), password, repeat);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync(Cancel));
        Assert.True((await app.FindUserAsync("admin")).MustChangePassword);
    }

    /// <summary>Changing your own password at any time stays out of scope (FP-21).</summary>
    [Fact]
    public async Task TC22_The_page_is_not_a_password_change_for_everyone()
    {
        await using var app = await StartAsync();
        var user = await app.AddUserAsync(UserRole.Viewer);
        var browser = app.Browser();
        (await browser.SignInAsync(user.Username)).Dispose();

        using var get = await browser.GetAsync("/change-password", Cancel);
        using var post = await ChangeAsync(browser, await browser.GetPageAsync("/"), NewPassword, NewPassword);

        Assert.Equal("/", get.PathOf());
        Assert.Equal("/", post.PathOf());
        using var signIn = await app.Browser().SignInAsync(user.Username);
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
    }

    private static Task<HttpResponseMessage> ChangeAsync(HttpClient browser, string page, string password, string repeat) =>
        browser.PostFormAsync("/change-password", page, ("newPassword", password), ("repeatPassword", repeat));
}
