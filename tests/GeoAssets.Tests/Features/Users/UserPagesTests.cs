using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Users;

/// <summary>TC-26 — The users list and the create and edit forms (T-08; F-02; BR-17, BR-21, BR-22). See docs/06-testing/TC-26-users-list-and-forms.md.</summary>
[Trait("TC", "TC-26")]
public sealed partial class UserPagesTests(PostGisDatabase database) : IAsyncLifetime
{
    private const string NewPassword = "New-Password-1";

    private GeoAssetsAppFactory _app = null!;
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _admin = await _app.SignedInAsync(UserRole.Administrator, "the.admin");
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC26_The_list_shows_name_role_and_state_as_text()
    {
        var viewer = await _app.AddUserAsync(UserRole.Viewer, "k.alshehri");
        var stopped = await _app.AddUserAsync(UserRole.Administrator, "n.alharbi", active: false);

        var html = await _admin.GetPageAsync("/users");

        Assert.Equal(["the.admin", "أنت", "مدير النظام", "نشط"], Texts(Row(html, "the.admin"))[..4]);
        Assert.Equal(["k.alshehri", "مشاهد", "نشط"], Texts(Row(html, "k.alshehri"))[..3]);
        Assert.Equal(["n.alharbi", "مدير النظام", "موقوف"], Texts(Row(html, "n.alharbi"))[..3]);
        Assert.Contains($"action=\"/users/{viewer.Id}/deactivate\"", html);
        Assert.Contains($"action=\"/users/{stopped.Id}/activate\"", html);
        Assert.Contains($"action=\"/users/{viewer.Id}/reset-password\"", html);
        Assert.DoesNotContain("AQAAAA", html); // the start of every password hash
    }

    [Fact]
    public async Task TC26_The_list_rows_and_the_new_user_form_match_the_prototypes()
    {
        var viewer = await _app.AddUserAsync(UserRole.Viewer, "k.alshehri");
        await _app.AddUserAsync(UserRole.Viewer, "n.alharbi", active: false);
        var html = await _admin.GetPageAsync("/users");
        var prototype = await PrototypeAsync("users.html");

        foreach (var (name, prototypeName) in new[] { ("the.admin", "s.alotaibi"), ("k.alshehri", "k.alshehri"), ("n.alharbi", "n.alharbi") })
        {
            Assert.Equal(MarkupSkeleton.Of(Row(prototype, prototypeName)), MarkupSkeleton.Of(Row(html, name)));
        }

        const string form = "<form class=\"nds-form\"";
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(await PrototypeAsync("user-form.html"), form, "form")),
            // The antiforgery token is the only addition.
            MarkupSkeleton.Of(MarkupSkeleton.Element(await _admin.GetPageAsync("/users/new"), form, "form")).Where(t => t != "input type=\"hidden\""));
        Assert.DoesNotContain("type=\"password\"", await _admin.GetPageAsync($"/users/{viewer.Id}/edit"));
    }

    [Fact]
    public async Task TC26_With_more_than_50_accounts_the_list_is_paged_and_every_account_appears_once()
    {
        for (var i = 0; i < 51; i++)
        {
            await _app.AddUserAsync(UserRole.Viewer, $"user.{i:00}");
        }

        var pages = new[] { await _admin.GetPageAsync("/users"), await _admin.GetPageAsync("/users?page=2"), await _admin.GetPageAsync("/users?page=3") };

        Assert.Equal([25, 25, 2], pages.Select(p => EditLinkPattern().Count(p)));
        Assert.Equal(52, pages.SelectMany(p => EditLinkPattern().Matches(p)).Select(m => m.Value).Distinct().Count());
        Assert.Contains("href=\"/users?page=2\"", pages[0]);
        Assert.Contains("26–50", pages[1]);
        // A page that does not exist shows the nearest one.
        Assert.Contains("51–52", await _admin.GetPageAsync("/users?page=99"));
        Assert.Contains("1–25", await _admin.GetPageAsync("/users?page=-1"));
        Assert.Contains("1–25", await _admin.GetPageAsync("/users?page=abc"));
    }

    [Theory]
    [InlineData(UserRole.Administrator)]
    [InlineData(UserRole.Viewer)]
    public async Task TC26_A_new_account_is_active_and_can_sign_in_at_once(UserRole role)
    {
        using var response = await CreateAsync("  New.User ", NewPassword, role.ToString());

        Assert.StartsWith("/users", response.PathOf());
        Assert.Contains("New.User", Alert(await _admin.GetPageAsync(response.PathOf())));
        Assert.DoesNotContain("role=\"status\"", MainOf(await _admin.GetPageAsync("/users"))); // the message shows once
        var user = await _app.FindUserAsync("New.User");
        Assert.Equal((role, true, false), (user.Role, user.IsActive, user.MustChangePassword));
        Assert.Equal(PasswordVerificationResult.Success, UserPasswords.Verify(user.PasswordHash, NewPassword));
        using var signIn = await _app.Browser().SignInAsync("new.user", NewPassword);
        Assert.Equal("/", signIn.PathOf());
    }

    [Fact]
    public async Task TC26_A_username_that_exists_in_any_letter_case_is_refused_next_to_the_field()
    {
        var existing = await _app.AddUserAsync(UserRole.Viewer, "Sara");
        var other = await _app.AddUserAsync(UserRole.Viewer, "Omar");

        using var created = await CreateAsync(" sARA ", NewPassword, "Viewer");
        using var renamed = await EditAsync(other.Id, ("username", "SARA"), ("role", "Viewer"), ("isActive", "true"));

        foreach (var response in new[] { created, renamed })
        {
            var html = await response.Content.ReadAsStringAsync(Cancel);
            Assert.Contains("اسم المستخدم مستخدم من قبل", FieldError(html, "user-username"));
            Assert.DoesNotContain(NewPassword, html);
        }

        Assert.Equal("Sara", (await _app.FindUserAsync("Sara")).Username);
        Assert.Equal(existing.Id, (await _app.FindUserAsync("Sara")).Id);
        Assert.Equal("Omar", (await _app.QueryAsync(db => db.Users.SingleAsync(u => u.Id == other.Id, Cancel))).Username);
        // Changing only the letter case of your own name is not a clash.
        using var sameName = await EditAsync(other.Id, ("username", "OMAR"), ("role", "Viewer"), ("isActive", "true"));
        Assert.StartsWith("/users", sameName.PathOf());
    }

    [Fact]
    public async Task TC26_Two_simultaneous_accounts_with_one_name_give_one_account_and_one_clear_message()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => CreateAsync("same.name", NewPassword, "Viewer")));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Redirect);
        Assert.All(responses.Where(r => r.StatusCode != HttpStatusCode.Redirect), r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await _app.QueryAsync(db => db.Users.CountAsync(u => u.UsernameNormalized == "same.name", Cancel)));
    }

    [Theory]
    [InlineData("", NewPassword, "Viewer", "user-username", "أدخل اسم المستخدم")]
    [InlineData("   ", NewPassword, "Viewer", "user-username", "أدخل اسم المستخدم")]
    [InlineData("a-name-that-is-longer-than-the-fifty-characters-allowed", NewPassword, "Viewer", "user-username", "50")]
    [InlineData("Synthetic-admin-01", NewPassword, "Viewer", "user-username", "synthetic-")]
    [InlineData("valid.name", "", "Viewer", "user-password", "كلمة المرور")]
    [InlineData("valid.name", "1234567", "Viewer", "user-password", "8")]
    [InlineData("valid.name", NewPassword, "", "user-role", "اختر الدور")]
    [InlineData("valid.name", NewPassword, "9", "user-role", "اختر الدور")]
    public async Task TC26_A_wrong_value_is_explained_next_to_its_field_and_nothing_is_saved(
        string username, string password, string role, string field, string message)
    {
        using var response = await CreateAsync(username, password, role);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(message, FieldError(await response.Content.ReadAsStringAsync(Cancel), field));
        Assert.Equal(1, await _app.QueryAsync(db => db.Users.CountAsync(Cancel)));
    }

    [Fact]
    public async Task TC26_Name_role_and_state_can_be_edited()
    {
        var user = await _app.AddUserAsync(UserRole.Viewer, "old.name");
        var form = await _admin.GetPageAsync($"/users/{user.Id}/edit");
        Assert.Contains("value=\"old.name\"", form);

        using var response = await EditAsync(user.Id, ("username", "new.name"), ("role", "Administrator"), ("isActive", "false"));

        Assert.StartsWith("/users", response.PathOf());
        var after = await _app.QueryAsync(db => db.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id, Cancel));
        Assert.Equal(("new.name", UserRole.Administrator, false), (after.Username, after.Role, after.IsActive));
        Assert.Equal(user.PasswordHash, after.PasswordHash);
    }

    [Fact]
    public async Task TC26_A_new_name_reaches_an_open_session_at_the_next_request()
    {
        var user = await _app.AddUserAsync(UserRole.Viewer, "before");
        var session = _app.Browser();
        (await session.SignInAsync("before")).Dispose();

        (await EditAsync(user.Id, ("username", "after"), ("role", "Viewer"), ("isActive", "true"))).Dispose();

        // A new name is not a change of rights: the session goes on, under the name that the log and the header must show.
        Assert.Contains("<span class=\"nds-persona-name\" dir=\"auto\">after</span>", await session.GetPageAsync("/"));
    }

    [Fact]
    public async Task TC26_An_account_that_does_not_exist_is_not_found()
    {
        using var response = await _admin.GetAsync("/users/999999/edit", Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TC26_The_pages_are_fully_in_English_after_the_switch()
    {
        var user = await _app.AddUserAsync(UserRole.Viewer, "k.alshehri");
        await _app.AddUserAsync(UserRole.Viewer, "n.alharbi", active: false);
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/users"), ("language", "en"), ("returnUrl", "/users"))).Dispose();

        foreach (var page in new[] { "/users", "/users/new", $"/users/{user.Id}/edit" })
        {
            var html = await _admin.GetPageAsync(page);
            Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
            Assert.DoesNotMatch("[\u0600-\u06FF]", MainOf(html));
            Assert.DoesNotMatch(@"Users\.[A-Z]", MainOf(html)); // a missing text shows its key
        }

        using var refused = await CreateAsync("K.ALSHEHRI", "short", "");
        Assert.DoesNotMatch("[\u0600-\u06FF]", MainOf(await refused.Content.ReadAsStringAsync(Cancel)));
    }

    private async Task<HttpResponseMessage> CreateAsync(string username, string password, string role) =>
        await _admin.PostFormAsync("/users/new", await _admin.GetPageAsync("/users/new"), ("username", username), ("password", password), ("role", role));

    private async Task<HttpResponseMessage> EditAsync(int id, params (string, string)[] values) =>
        await _admin.PostFormAsync($"/users/{id}/edit", await _admin.GetPageAsync($"/users/{id}/edit"), values);

    private static Task<string> PrototypeAsync(string screen) =>
        File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", screen), Cancel);

    private static string MainOf(string html) => html[html.IndexOf("id=\"main-content\"", StringComparison.Ordinal)..];

    private static string Row(string html, string username) =>
        Assert.Single(RowPattern().Matches(html), m => m.Value.Contains($">{username}</span>")).Value;

    private static string Alert(string html) => MarkupSkeleton.Element(MainOf(html), "<div class=\"nds-alert", "div");

    private static string FieldError(string html, string field)
    {
        var match = Regex.Match(html, $"id=\"{field}-error\">([^<]*)<");
        Assert.True(match.Success, $"no error next to {field}");
        Assert.Matches($"id=\"{field}\"[^>]*aria-invalid=\"true\"[^>]*aria-describedby=\"[^\"]*{field}-error", html);
        return match.Groups[1].Value;
    }

    private static List<string> Texts(string html) =>
        [.. Regex.Replace(html, "<[^>]+>", "\n").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];

    [GeneratedRegex("<tr>.*?</tr>", RegexOptions.Singleline)]
    private static partial Regex RowPattern();

    [GeneratedRegex("href=\"/users/\\d+/edit\"")]
    private static partial Regex EditLinkPattern();
}
