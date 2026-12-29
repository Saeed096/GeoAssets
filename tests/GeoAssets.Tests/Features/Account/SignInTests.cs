using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Identity;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-19 — Sign-in and sign-out (T-07; F-01; BR-17, BR-18). See docs/06-testing/TC-19-sign-in-and-sign-out.md.</summary>
[Trait("TC", "TC-19")]
public sealed class SignInTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private const string WrongInArabic = "اسم المستخدم أو كلمة المرور غير صحيحة";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private GeoAssetsAppFactory App => data.App;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TC19_Username_matches_in_any_letter_case(bool upper)
    {
        var user = await App.AddUserAsync(UserRole.Viewer, TestUsers.UniqueName("Mixed-Case"));
        var browser = App.Browser();

        using var response = await browser.SignInAsync(upper ? $" {user.Username.ToUpperInvariant()} " : user.Username.ToLowerInvariant());

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.PathOf());
        Assert.Contains(user.Username, await browser.GetPageAsync("/"));
    }

    [Fact]
    public async Task TC19_Development_without_HTTPS_can_open_the_form_and_other_environments_keep_it_secure()
    {
        // "dotnet run" on http://localhost; everywhere else HTTP is redirected (F-13.AC-05).
        await using var development = App.WithWebHostBuilder(b => b.UseSetting("environment", "Development").UseSetting("HTTPS_PORT", "-1"));
        using var client = development.CreateClient(new() { BaseAddress = new Uri("http://localhost") });
        using var open = await client.GetAsync("/sign-in", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, open.StatusCode);

        using var secure = await App.Browser().GetAsync("/sign-in", TestContext.Current.CancellationToken);
        Assert.All(secure.Headers.GetValues("Set-Cookie"), cookie => Assert.Contains("; secure", cookie));
    }

    [Fact]
    public async Task TC19_Password_is_case_sensitive()
    {
        var user = await App.AddUserAsync(UserRole.Viewer);

        using var response = await App.Browser().SignInAsync(user.Username, TestUsers.Password.ToLowerInvariant());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(WrongInArabic, await response.Content.ReadAsStringAsync(Cancel));
    }

    [Fact]
    public async Task TC19_Wrong_username_wrong_password_and_deactivated_with_wrong_password_look_the_same()
    {
        var user = await App.AddUserAsync(UserRole.Viewer);
        var deactivated = await App.AddUserAsync(UserRole.Viewer, active: false);

        var answers = new List<string>();
        foreach (var name in new[] { user.Username, TestUsers.UniqueName("nobody"), deactivated.Username })
        {
            using var response = await App.Browser().SignInAsync(name, "wrong-password");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync(Cancel);
            Assert.Contains(WrongInArabic, html);
            Assert.DoesNotContain("wrong-password", html);
            answers.Add(html.Replace(name, "NAME").Replace(TestUsers.AntiforgeryToken(html), "TOKEN"));
        }

        Assert.Single(answers.Distinct());
    }

    [Theory]
    [InlineData("ar", "هذا الحساب موقوف. تواصل مع مدير النظام.")]
    [InlineData("en", "This account is deactivated. Contact your system administrator.")]
    public async Task TC19_Deactivated_user_is_refused_with_a_clear_message(string language, string message)
    {
        var user = await App.AddUserAsync(UserRole.Administrator, active: false);
        var browser = App.Browser();
        await SwitchAsync(browser, "/sign-in", language);

        using var response = await browser.SignInAsync(user.Username);

        Assert.Contains(message, await response.Content.ReadAsStringAsync(Cancel));
        using var home = await browser.GetAsync("/", Cancel);
        home.AssertSentToSignIn();
    }

    [Fact]
    public async Task TC19_Empty_fields_get_a_message_each()
    {
        var browser = App.Browser();

        using var response = await browser.PostFormAsync("/sign-in", await browser.GetPageAsync("/sign-in"));

        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains("الحقل «اسم المستخدم» مطلوب.", html);
        Assert.Contains("الحقل «كلمة المرور» مطلوب.", html);
        Assert.Contains("aria-describedby=\"signin-username-error\"", html);
        Assert.Contains("aria-describedby=\"signin-password-error\"", html);
    }

    [Theory]
    [InlineData("/dev/nds-check?x=1", "/dev/nds-check?x=1")]
    [InlineData("https://other.example/", "/")]
    [InlineData("//other.example/", "/")]
    public async Task TC19_After_sign_in_the_user_reaches_the_page_they_asked_for_on_this_site_only(string asked, string reached)
    {
        var user = await App.AddUserAsync(UserRole.Viewer);

        using var response = await App.Browser().SignInAsync(user.Username, page: "/sign-in?returnUrl=" + Uri.EscapeDataString(asked));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(reached, response.PathOf());
    }

    [Fact]
    public async Task TC19_A_signed_in_user_is_not_asked_again()
    {
        using var response = await (await App.SignedInAsync(UserRole.Viewer)).GetAsync("/sign-in", Cancel);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.PathOf());
    }

    [Fact]
    public async Task TC19_A_sign_in_form_left_open_in_another_tab_reloads_instead_of_a_blank_error()
    {
        var user = await App.AddUserAsync(UserRole.Viewer);
        var browser = App.Browser();
        var otherTab = await browser.GetPageAsync("/sign-in");
        (await browser.SignInAsync(user.Username)).Dispose();

        using var response = await browser.PostFormAsync("/sign-in", otherTab, ("username", user.Username), ("password", TestUsers.Password));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/sign-in", response.PathOf());
    }

    [Fact]
    public async Task TC19_Sign_out_is_a_form_post_that_ends_the_session_and_keeps_the_language()
    {
        var user = await App.AddUserAsync(UserRole.Viewer);
        var browser = App.Browser();
        await SwitchAsync(browser, "/sign-in", "en");
        Assert.Contains("<html lang=\"en\" dir=\"ltr\"", await browser.GetPageAsync("/sign-in"));
        (await browser.SignInAsync(user.Username)).Dispose();
        var home = await browser.GetPageAsync("/");
        Assert.Contains("<html lang=\"en\" dir=\"ltr\"", home);
        Assert.Contains("<form id=\"sign-out-form\" method=\"post\" action=\"/sign-out\"", home);

        // Without the token, another site could sign the user out.
        using var refused = await browser.PostAsync("/sign-out", new FormUrlEncodedContent([]), Cancel);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        await browser.GetPageAsync("/");

        using var response = await browser.PostFormAsync("/sign-out", home);
        Assert.Equal("/sign-in", response.PathOf());
        Assert.Contains("<html lang=\"en\" dir=\"ltr\"", await browser.GetPageAsync("/sign-in"));
        using var after = await browser.GetAsync("/", Cancel);
        after.AssertSentToSignIn();
    }

    [Fact]
    public async Task TC19_Repeated_failures_limit_that_username_only()
    {
        // Its own app: the limit also counts the address, which every test shares.
        await using var app = App.WithWebHostBuilder(_ => { });
        var user = await app.AddUserAsync(UserRole.Viewer);
        var other = await app.AddUserAsync(UserRole.Viewer);
        for (var i = 0; i < SignInLimiter.FailuresPerUsername; i++)
        {
            using var failed = await app.Browser().SignInAsync(user.Username.ToUpperInvariant(), "wrong-password");
            Assert.Equal(HttpStatusCode.OK, failed.StatusCode);
        }

        using var limited = await app.Browser().SignInAsync(user.Username); // the right password
        using var otherUser = await app.Browser().SignInAsync(other.Username);

        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.Contains("محاولات خاطئة كثيرة. انتظر بضع دقائق ثم حاول مرة أخرى.", await limited.Content.ReadAsStringAsync(Cancel));
        Assert.Equal(HttpStatusCode.Redirect, otherUser.StatusCode);
    }

    [Fact]
    public async Task TC19_Simultaneous_guesses_do_not_pass_the_limit()
    {
        await using var app = App.WithWebHostBuilder(_ => { });
        var user = await app.AddUserAsync(UserRole.Viewer);
        var browser = app.Browser();
        var page = await browser.GetPageAsync("/sign-in");

        var answers = await Task.WhenAll(Enumerable.Range(0, SignInLimiter.FailuresPerUsername * 3)
            .Select(_ => browser.PostFormAsync("/sign-in", page, ("username", user.Username), ("password", "wrong-password"))));

        Assert.Equal(SignInLimiter.FailuresPerUsername, answers.Count(a => a.StatusCode == HttpStatusCode.OK));
    }

    [Fact]
    public async Task TC19_The_limit_counts_failures_per_address_too_and_ends_by_itself()
    {
        using var limiter = new SignInLimiter(perUsername: 2, perAddress: 3, window: TimeSpan.FromSeconds(1));
        limiter.AddFailure("a", "address-1");
        limiter.AddFailure("b", "address-1");
        Assert.True(limiter.IsAllowed("c", "address-1"));
        limiter.AddFailure("c", "address-1");

        Assert.False(limiter.IsAllowed("d", "address-1"));
        Assert.True(limiter.IsAllowed("d", "address-2"));

        await Task.Delay(TimeSpan.FromSeconds(2.5), Cancel);
        Assert.True(limiter.IsAllowed("d", "address-1"));
    }

    [Fact]
    public async Task TC19_An_older_password_hash_is_made_stronger_at_sign_in()
    {
        var user = await App.AddUserAsync(UserRole.Viewer); // hashed with the framework's default of 100,000 rounds

        (await App.Browser().SignInAsync(user.Username)).Dispose();

        var hash = (await App.FindUserAsync(user.Username)).PasswordHash;
        Assert.NotEqual(user.PasswordHash, hash);
        Assert.Equal(PasswordVerificationResult.Success, UserPasswords.Verify(hash, TestUsers.Password));
        // Identity format 3: bytes 1-4 the algorithm (2 = HMAC-SHA512), 5-8 the rounds, 9-12 the salt size.
        var bytes = Convert.FromBase64String(hash);
        Assert.Equal([1, 0, 0, 0, 2], bytes[..5]);
        Assert.Equal(220_000, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(5)));
        Assert.Equal(16, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(9)));
    }

    [Theory]
    [InlineData("ar", "تسجيل الدخول", "اسم المستخدم", "كلمة المرور")]
    [InlineData("en", "Sign in", "Username", "Password")]
    public async Task TC19_The_page_is_the_approved_form_in_both_languages(string language, string title, string username, string password)
    {
        var browser = App.Browser();
        await SwitchAsync(browser, "/sign-in", language);

        var html = await browser.GetPageAsync("/sign-in");

        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "sign-in.html"), Cancel);
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, "<form class=\"nds-form\"", "form")),
            MarkupSkeleton.Of(MarkupSkeleton.Element(html, "<form class=\"nds-form\"", "form")).Where(tag => tag != "input type=\"hidden\""));
        Assert.Contains($"<h1 class=\"nds-card-title\">{title}</h1>", html);
        Assert.Contains($"<span class=\"nds-label\">{username}</span>", html);
        Assert.Contains($"<span class=\"nds-label\">{password}</span>", html);
        Assert.Contains("action=\"/language\"", html);
        Assert.DoesNotContain("SignIn.", html); // a missing text shows its key
        Assert.DoesNotContain("tabindex", html);
    }

    private static async Task SwitchAsync(HttpClient browser, string page, string language) =>
        (await browser.PostFormAsync("/language", await browser.GetPageAsync(page), ("language", language), ("returnUrl", page))).Dispose();
}
