using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Shared.Localization;

/// <summary>
/// TC-07 — Arabic by default; the language switch posts to /language, keeps the place and is remembered by the
/// language cookie, before and after sign-in (T-03; D-014; F-11.AC-01, AC-02, AC-03, AC-09, AC-10).
/// See docs/06-testing/TC-07-language-cookie-and-switch.md.
/// </summary>
[Trait("TC", "TC-07")]
public sealed partial class LanguageSwitchTests(PostGisDatabase database) : IAsyncLifetime
{
    private const string AdminName = "سارة العتيبي";

    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC07_First_visit_is_Arabic_whatever_the_browser_or_address_asks()
    {
        var client = Guest();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/?culture=en&ui-culture=en");
        request.Headers.Add("Accept-Language", "en-US,en;q=0.9");

        var html = await ReadOkAsync(await client.SendAsync(request, Ct));

        // BR-21: no cookie means Arabic. Accept-Language and the T-02 ?culture= are ignored (D-014, D-025).
        Assert.Matches("<html lang=\"ar\" dir=\"rtl\"[ >]", html);
    }

    [Fact]
    public async Task TC07_Switch_sets_a_one_year_cookie_and_returns_to_the_same_page()
    {
        var client = Guest();
        var page = await ReadOkAsync(await client.GetAsync("/?page=2&q=%D8%A3%D8%B5%D9%84", Ct));
        Assert.Contains("name=\"returnUrl\" value=\"/?page=2&amp;q=%D8%A3%D8%B5%D9%84\"", page);

        var response = await PostSwitchAsync(client, page, "en", "/?page=2&q=%D8%A3%D8%B5%D9%84");

        Assert.Equal(HttpStatusCode.SeeOther, response.StatusCode);
        Assert.Equal("/?page=2&q=%D8%A3%D8%B5%D9%84", response.Headers.Location?.OriginalString);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("lang=", StringComparison.Ordinal));
        // Persistent (survives closing the browser), whole site, HTTPS only, sent on normal navigation, readable by scripts.
        Assert.Equal("lang=en; max-age=31536000; path=/; secure; samesite=lax", cookie.ToLowerInvariant());

        var english = await ReadOkAsync(await client.GetAsync("/", Ct));
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", english);
        Assert.Contains("<title>Home — GeoAssets</title>", english);

        var back = await PostSwitchAsync(client, english, "ar", "/");
        Assert.Equal(HttpStatusCode.SeeOther, back.StatusCode);
        Assert.Matches("<html lang=\"ar\" dir=\"rtl\"[ >]", await ReadOkAsync(await client.GetAsync("/", Ct)));
    }

    [Fact]
    public async Task TC07_The_choice_belongs_to_the_device_before_and_after_sign_in()
    {
        // Chosen as a guest, then used signed in: the cookie is not tied to the account (BR-21, D-014).
        var guest = Guest();
        var switched = await PostSwitchAsync(guest, await ReadOkAsync(await guest.GetAsync("/", Ct)), "en", "/");
        var cookie = switched.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("lang=", StringComparison.Ordinal)).Split(';')[0];

        var signedIn = TestShellUser.CreateClient(_app, AdminName, "Admin");
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.Add("Cookie", cookie);
        var html = await ReadOkAsync(await signedIn.SendAsync(request, Ct));
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
        Assert.Contains("Administrator", html);

        // Chosen signed in (this client follows the 303 and keeps the cookie), then used as a guest after sign-out.
        var adminClient = TestShellUser.CreateClient(_app, AdminName, "Admin");
        var afterSwitch = await ReadOkAsync(await PostSwitchAsync(adminClient, await ReadOkAsync(await adminClient.GetAsync("/", Ct)), "en", "/"));
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", afterSwitch);
        Assert.Contains("Administrator", afterSwitch);
        using var guestRequest = new HttpRequestMessage(HttpMethod.Get, "/");
        guestRequest.Headers.Add("Cookie", cookie);
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", await ReadOkAsync(await Guest().SendAsync(guestRequest, Ct)));
    }

    [Fact]
    public async Task TC07_Switch_without_the_antiforgery_token_is_refused()
    {
        var client = Guest();
        await client.GetAsync("/", Ct);

        var response = await client.PostAsync("/language", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["language"] = "en",
            ["returnUrl"] = "/",
        }), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(response.Headers.TryGetValues("Set-Cookie", out var cookies) && cookies.Any(c => c.StartsWith("lang=", StringComparison.Ordinal)));
    }

    [Theory]
    [InlineData("https://other.example/", "/")]
    [InlineData("//other.example/", "/")]
    [InlineData("/\\other.example/", "/")]
    [InlineData("assets", "/")]
    [InlineData("", "/")]
    [InlineData("/assets?q=أصل#map", "/assets?q=%D8%A3%D8%B5%D9%84#map")]
    public async Task TC07_Switch_only_returns_to_a_page_of_this_site(string returnUrl, string expected)
    {
        var client = Guest();
        var response = await PostSwitchAsync(client, await ReadOkAsync(await client.GetAsync("/", Ct)), "en", returnUrl);

        Assert.Equal(HttpStatusCode.SeeOther, response.StatusCode);
        Assert.Equal(expected, response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task TC07_Unknown_language_is_refused()
    {
        var client = Guest();
        var response = await PostSwitchAsync(client, await ReadOkAsync(await client.GetAsync("/", Ct)), "fr", "/");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TC07_Switch_is_an_NDS_main_nav_button_that_names_the_other_language_in_its_own_script()
    {
        var html = await ReadOkAsync(await Guest().GetAsync("/", Ct));
        var item = MarkupSkeleton.Element(html, "<li class=\"nds-nav-item nds-icon-only\" id=\"nav-language\">", "li");

        // NDS canon #mainnav-language (design-system/ui-shell/main-nav.md) with a button for the form post:
        // the button is the item's first child, focusable by keyboard (AX-4), named in English with lang="en" (AX-6).
        Assert.Equal(
            [
                "li class=\"nds-nav-item nds-icon-only\" id=\"nav-language\"",
                "button class=\"nds-nav-link nds-btn nds-subtle nds-indicator\" type=\"submit\"",
                "i class=\"nds-icon nds-hgi-translation\"",
                "/i",
                "span class=\"nds-label\" data-hidden=\"sm md sr\"",
                "/span",
                "/button",
                "form id=\"language-form\"",
                "input type=\"hidden\"",
                "input type=\"hidden\"",
                "input type=\"hidden\"",
                "/form",
                "/li",
            ],
            MarkupSkeleton.Of(item));
        Assert.Contains("title=\"English\" lang=\"en\"", item);
        Assert.Contains("<form id=\"language-form\" method=\"post\" action=\"/language\" hidden>", item);
        Assert.Contains("name=\"__RequestVerificationToken\"", item);
        Assert.DoesNotContain("tabindex", item);
        Assert.Contains("<script defer src=\"/js/language-switch.js\"></script>", html);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>An HTTPS guest client that keeps cookies and does not follow redirects.</summary>
    private HttpClient Guest() =>
        _app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });

    private static async Task<string> ReadOkAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync(Ct);
    }

    /// <summary>Posts the page's language form, with its antiforgery token, as the browser would.</summary>
    private static Task<HttpResponseMessage> PostSwitchAsync(HttpClient client, string page, string language, string returnUrl)
    {
        var token = TokenPattern().Match(page).Groups[1].Value;
        Assert.False(string.IsNullOrEmpty(token), "antiforgery token not found in the language form");
        return client.PostAsync("/language", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["language"] = language,
            ["returnUrl"] = returnUrl,
            ["__RequestVerificationToken"] = token,
        }), Ct);
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}
