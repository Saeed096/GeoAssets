using System.Net;
using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Users;

/// <summary>TC-27 — The account rules hold on the server (T-08; F-02; BR-14 to BR-19). See docs/06-testing/TC-27-account-rules.md.</summary>
[Trait("TC", "TC-27")]
public sealed class AccountRulesTests(PostGisDatabase database) : IAsyncLifetime
{
    private const string NewPassword = "New-Password-1";

    private GeoAssetsAppFactory _app = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // A database per test: BR-15 depends on every administrator in it.
    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC27_BR14_An_account_is_deactivated_and_reactivated_and_nothing_deletes_it()
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var user = await _app.AddUserAsync(UserRole.Viewer);

        (await PostAsync(admin, user.Id, "deactivate")).Dispose();
        Assert.False((await FindAsync(user.Id)).IsActive);
        using var refused = await _app.Browser().SignInAsync(user.Username);
        Assert.Contains("هذا الحساب موقوف", await refused.Content.ReadAsStringAsync(Cancel));

        (await PostAsync(admin, user.Id, "activate")).Dispose();
        Assert.True((await FindAsync(user.Id)).IsActive);
        using var signedIn = await _app.Browser().SignInAsync(user.Username);
        Assert.Equal("/", signedIn.PathOf());

        using var delete = await PostAsync(admin, user.Id, "delete");
        Assert.Contains(delete.StatusCode, new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed });
        Assert.True((await FindAsync(user.Id)).IsActive);
    }

    [Theory]
    [InlineData("deactivate")]
    [InlineData("role")]
    [InlineData("state in the form")]
    [InlineData("reset")] // BR-19 and FP-21: "any other user", so no self-service password change
    public async Task TC27_BR16_Your_own_account_is_refused_also_by_a_direct_request(string attempt)
    {
        await _app.AddUserAsync(UserRole.Administrator); // so that BR-15 is not the reason
        var (me, browser) = await AdministratorAsync();

        using var response = attempt switch
        {
            "deactivate" => await PostAsync(browser, me.Id, "deactivate"),
            "role" => await PostAsync(browser, me.Id, "edit", ("username", me.Username), ("role", "Viewer")),
            "state in the form" => await PostAsync(browser, me.Id, "edit", ("username", me.Username), ("isActive", "false")),
            _ => await PostAsync(browser, me.Id, "reset-password", ("password", NewPassword)),
        };

        var html = response.StatusCode == HttpStatusCode.OK
            ? await response.Content.ReadAsStringAsync(Cancel)
            : await browser.GetPageAsync(response.PathOf());
        Assert.Contains(attempt == "reset" ? "لا يمكنك إعادة تعيين كلمة مرورك" : "لا يمكنك إيقاف حسابك أو تغيير دورك بنفسك", AlertIn(html));
        AssertUnchanged(me, await FindAsync(me.Id));
    }

    [Fact]
    public async Task TC27_BR16_The_controls_of_your_own_account_are_unavailable_but_the_name_can_change()
    {
        await _app.AddUserAsync(UserRole.Administrator);
        var (me, browser) = await AdministratorAsync();

        var form = await browser.GetPageAsync($"/users/{me.Id}/edit");
        Assert.Matches("<select id=\"user-role\"[^>]* disabled", form);
        Assert.Matches("<input type=\"checkbox\" id=\"user-active\"[^>]* disabled", form);
        var list = await browser.GetPageAsync("/users");
        Assert.DoesNotContain($"action=\"/users/{me.Id}/", list);

        // What a browser sends: disabled fields are left out.
        var newName = TestUsers.UniqueName("me");
        using var saved = await PostAsync(browser, me.Id, "edit", ("username", newName));

        var after = await FindAsync(me.Id);
        Assert.Equal((newName, me.Role, true, me.SecurityStamp), (after.Username, after.Role, after.IsActive, after.SecurityStamp));
        Assert.Contains($"<span class=\"nds-persona-name\" dir=\"auto\">{newName}</span>", await browser.GetPageAsync("/users"));
    }

    /// <summary>
    /// With real accounts, BR-16 already protects the last administrator, except in two cases: simultaneous requests, and a test
    /// administrator (synthetic-) at the keyboard. A test account does not count: loading the test data again switches it off.
    /// </summary>
    [Theory]
    [InlineData("deactivate")]
    [InlineData("role")]
    [InlineData("state in the form")]
    public async Task TC27_BR15_A_test_administrator_cannot_remove_the_last_real_one(string attempt)
    {
        var last = await _app.AddUserAsync(UserRole.Administrator, "last.real");
        await _app.AddUserAsync(UserRole.Administrator, "stopped", active: false);
        var browser = await _app.SignedInAsync(UserRole.Administrator, "synthetic-admin-01");
        await _app.AddUserAsync(UserRole.Administrator, "synthetic-admin-02");

        using var response = attempt switch
        {
            "deactivate" => await PostAsync(browser, last.Id, "deactivate"),
            "role" => await PostAsync(browser, last.Id, "edit", ("username", last.Username), ("role", "Viewer"), ("isActive", "true")),
            _ => await PostAsync(browser, last.Id, "edit", ("username", last.Username), ("role", "Administrator"), ("isActive", "false")),
        };

        var html = response.StatusCode == HttpStatusCode.OK
            ? await response.Content.ReadAsStringAsync(Cancel)
            : await browser.GetPageAsync(response.PathOf());
        Assert.Contains("يجب أن يبقى مدير نشط واحد على الأقل", AlertIn(html));
        AssertUnchanged(last, await FindAsync(last.Id));

        // Test administrators themselves can be stopped while another active administrator remains.
        var test = await _app.FindUserAsync("synthetic-admin-02");
        (await PostAsync(browser, test.Id, "deactivate")).Dispose();
        Assert.False((await FindAsync(test.Id)).IsActive);
    }

    [Theory]
    [InlineData("deactivate")]
    [InlineData("role")]
    public async Task TC27_BR15_Holds_when_two_administrators_remove_each_other_at_the_same_moment(string attempt)
    {
        // Several rounds: one could pass by luck.
        for (var round = 0; round < 8; round++)
        {
            var (first, firstBrowser) = await AdministratorAsync();
            var (second, secondBrowser) = await AdministratorAsync();
            // Only these two are active administrators.
            await _app.QueryAsync(db => db.Users.Where(u => u.Id != first.Id && u.Id != second.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false), Cancel));
            var firstPage = await firstBrowser.GetPageAsync("/users");
            var secondPage = await secondBrowser.GetPageAsync("/users");

            var responses = await Task.WhenAll(
                RemoveAsync(firstBrowser, firstPage, second),
                RemoveAsync(secondBrowser, secondPage, first));

            Assert.DoesNotContain(responses, r => r.StatusCode == HttpStatusCode.InternalServerError);
            var remaining = await _app.QueryAsync(db => db.Users.CountAsync(u => u.IsActive && u.Role == UserRole.Administrator, Cancel));
            Assert.Equal(1, remaining);
        }

        Task<HttpResponseMessage> RemoveAsync(HttpClient browser, string page, User target) => attempt == "deactivate"
            ? browser.PostFormAsync($"/users/{target.Id}/deactivate", page)
            : browser.PostFormAsync($"/users/{target.Id}/edit", page, ("username", target.Username), ("role", "Viewer"), ("isActive", "true"));
    }

    [Theory]
    [InlineData("deactivate")]
    [InlineData("role")]
    [InlineData("reset")]
    public async Task TC27_BR18_A_change_of_state_role_or_password_ends_the_open_sessions_of_the_user(string change)
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var name = TestUsers.UniqueName();
        var session = await _app.SignedInAsync(UserRole.Viewer, name);
        var before = await _app.FindUserAsync(name);
        await session.GetPageAsync("/");

        (change switch
        {
            "deactivate" => await PostAsync(admin, before.Id, "deactivate"),
            "role" => await PostAsync(admin, before.Id, "edit", ("username", name), ("role", "Administrator"), ("isActive", "true")),
            _ => await PostAsync(admin, before.Id, "reset-password", ("password", NewPassword)),
        }).Dispose();

        Assert.NotEqual(before.SecurityStamp, (await FindAsync(before.Id)).SecurityStamp);
        using var next = await session.GetAsync("/", Cancel);
        next.AssertSentToSignIn();
        await admin.GetPageAsync("/users"); // the administrator's own session goes on
    }

    [Fact]
    public async Task TC27_BR18_A_reactivated_account_does_not_bring_an_old_session_back()
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var name = TestUsers.UniqueName();
        var session = await _app.SignedInAsync(UserRole.Viewer, name);
        var id = (await _app.FindUserAsync(name)).Id;

        (await PostAsync(admin, id, "deactivate")).Dispose();
        (await PostAsync(admin, id, "activate")).Dispose();

        using var next = await session.GetAsync("/", Cancel);
        next.AssertSentToSignIn();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)] // the one-time password of the setup or of "recover" is replaced, so nothing is left to change (D-017)
    public async Task TC27_BR19_A_reset_replaces_the_password_and_never_shows_it(bool hadOneTimePassword)
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var user = await _app.AddUserAsync(UserRole.Viewer, mustChangePassword: hadOneTimePassword);

        using var response = await PostAsync(admin, user.Id, "reset-password", ("password", NewPassword));

        var html = await admin.GetPageAsync(response.PathOf());
        Assert.Contains(user.Username, AlertIn(html));
        Assert.DoesNotContain(NewPassword, html);
        var after = await FindAsync(user.Id);
        Assert.Equal(PasswordVerificationResult.Success, UserPasswords.Verify(after.PasswordHash, NewPassword));
        using var old = await _app.Browser().SignInAsync(user.Username);
        Assert.Equal(HttpStatusCode.OK, old.StatusCode);
        using var signedIn = await _app.Browser().SignInAsync(user.Username, NewPassword);
        Assert.Equal("/", signedIn.PathOf());
        await (await SignedInAgainAsync(user.Username)).GetPageAsync("/");
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567")]
    public async Task TC27_BR19_A_password_that_breaks_the_rule_opens_the_dialog_again_with_the_reason(string password)
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);
        var user = await _app.AddUserAsync(UserRole.Viewer);

        using var response = await PostAsync(admin, user.Id, "reset-password", ("password", password));

        var html = await admin.GetPageAsync(response.PathOf());
        var dialog = MarkupSkeleton.Element(html, $"<dialog id=\"reset-{user.Id}\"", "dialog");
        Assert.Contains("data-open-on-load", dialog);
        Assert.Contains($"id=\"reset-{user.Id}-password-error\"", dialog);
        AssertUnchanged(user, await FindAsync(user.Id));
    }

    [Theory]
    [InlineData("deactivate")]
    [InlineData("activate")]
    [InlineData("reset-password")]
    public async Task TC27_An_account_that_does_not_exist_is_not_found(string action)
    {
        var admin = await _app.SignedInAsync(UserRole.Administrator);

        using var response = await PostAsync(admin, 999999, action, ("password", NewPassword));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TC27_Account_changes_are_logged_with_who_and_whom_and_never_a_password()
    {
        var (me, admin) = await AdministratorAsync();
        var name = TestUsers.UniqueName("logged");
        (await admin.PostFormAsync("/users/new", await admin.GetPageAsync("/users/new"), ("username", name), ("password", NewPassword), ("role", "Viewer"))).Dispose();
        var id = (await _app.FindUserAsync(name)).Id;
        (await PostAsync(admin, id, "reset-password", ("password", NewPassword + "2"))).Dispose();
        (await PostAsync(admin, id, "edit", ("username", name), ("role", "Administrator"), ("isActive", "true"))).Dispose();
        (await PostAsync(admin, id, "deactivate")).Dispose();
        (await PostAsync(admin, id, "activate")).Dispose();
        (await PostAsync(admin, id, "edit", ("username", name + "-x"), ("role", "Administrator"), ("isActive", "true"))).Dispose();
        (await PostAsync(admin, me.Id, "deactivate")).Dispose();

        var created = Assert.Single(Events("AccountCreated"));
        Assert.Equal((me.Username, name, "Viewer"), (Field(created, "By"), Field(created, "Username"), Field(created, "Role")));
        Assert.Equal(["Password", "Role: Administrator", "Deactivated", "Reactivated", $"Username, was {name}"], Events("AccountChanged").Select(e => Field(e, "Change")));
        Assert.All(Events("AccountChanged"), e => Assert.Equal(me.Username, Field(e, "By")));
        var refused = Assert.Single(Events("AccountChangeRefused"));
        Assert.Equal((me.Username, "OwnAccount"), (Field(refused, "Username"), Field(refused, "Reason")));
        Assert.All(_app.Logs.Lines, line => Assert.DoesNotContain(NewPassword, line));
    }

    private List<JsonElement> Events(string name) =>
        [.. _app.Logs.Lines.Select(l => JsonDocument.Parse(l).RootElement)
            .Where(e => e.TryGetProperty("event", out var value) && value.GetString() == name)];

    private static string? Field(JsonElement line, string name) => line.GetProperty("fields").GetProperty(name).ToString();

    private async Task<(User User, HttpClient Browser)> AdministratorAsync()
    {
        var name = TestUsers.UniqueName("admin");
        var browser = await _app.SignedInAsync(UserRole.Administrator, name);
        return (await _app.FindUserAsync(name), browser);
    }

    private async Task<HttpClient> SignedInAgainAsync(string username)
    {
        var browser = _app.Browser();
        (await browser.SignInAsync(username, NewPassword)).Dispose();
        return browser;
    }

    private Task<User> FindAsync(int id) => _app.QueryAsync(db => db.Users.AsNoTracking().SingleAsync(u => u.Id == id, Cancel));

    /// <summary>A direct post, as from a hand-made request with a valid token.</summary>
    private static async Task<HttpResponseMessage> PostAsync(HttpClient browser, int id, string action, params (string, string)[] values) =>
        await browser.PostFormAsync($"/users/{id}/{action}", await browser.GetPageAsync("/users"), values);

    private static string AlertIn(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-alert", "div");

    private static void AssertUnchanged(User before, User after) => Assert.Equal(
        (before.Username, before.PasswordHash, before.Role, before.IsActive, before.SecurityStamp),
        (after.Username, after.PasswordHash, after.Role, after.IsActive, after.SecurityStamp));
}
