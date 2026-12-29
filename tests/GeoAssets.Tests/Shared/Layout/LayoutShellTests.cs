using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Shared.Layout;

/// <summary>
/// TC-03 — The NDS layout shell matches the approved prototypes, in Arabic (RTL) and English (LTR), with the
/// menu by role (T-02; F-11.AC-02, AC-04, AC-05, AC-10; F-01.AC-10, all partial).
/// See docs/06-testing/TC-03-layout-shell-matches-prototypes.md.
/// </summary>
[Trait("TC", "TC-03")]
public sealed partial class LayoutShellTests(PostGisDatabase database) : IAsyncLifetime
{
    private const string AdminName = "سارة العتيبي";
    private const string ViewerName = "خالد الشهري";
    private static readonly string Ui = Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui");

    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC03_Guest_header_matches_the_prototype_partial()
    {
        var html = await GetAsync(_app.Browser(), "/session-ended");
        var prototype = await File.ReadAllTextAsync(Path.Combine(Ui, "partials", "header-guest.html"), TestContext.Current.CancellationToken);

        AssertSameStructure(WithoutLanguageSwitch(prototype), Header(html));
        Assert.DoesNotContain("nds-sidemenu", html);
    }

    [Fact]
    public async Task TC03_Administrator_header_and_side_menu_match_the_prototype()
    {
        var html = await GetAsync(await _app.SignedInAsync(UserRole.Administrator, AdminName), "/");
        var screen = await File.ReadAllTextAsync(Path.Combine(Ui, "dashboard.html"), TestContext.Current.CancellationToken);

        AssertSameStructure(WithoutLanguageSwitch(WithSignOutButton(MarkupSkeleton.PrototypePartial(screen, "site-header-admin"))), Header(html));
        AssertSameStructure(MarkupSkeleton.PrototypePartial(screen, "side-menu-admin"), SideMenu(html));
        Assert.Contains($"<span class=\"nds-persona-role nds-truncate\">مدير النظام</span>", html);
    }

    [Fact]
    public async Task TC03_Viewer_header_and_side_menu_match_the_prototype()
    {
        var html = await GetAsync(await _app.SignedInAsync(UserRole.Viewer, ViewerName), "/");
        var screen = await File.ReadAllTextAsync(Path.Combine(Ui, "asset-details-viewer.html"), TestContext.Current.CancellationToken);

        AssertSameStructure(WithoutLanguageSwitch(WithSignOutButton(MarkupSkeleton.PrototypePartial(screen, "site-header-viewer"))), Header(html));
        AssertSameStructure(MarkupSkeleton.PrototypePartial(screen, "side-menu-viewer"), SideMenu(html));
        Assert.Contains($"<span class=\"nds-persona-role nds-truncate\">مشاهد</span>", html);
    }

    [Fact]
    public async Task TC03_Viewer_menu_has_no_register_categories_or_users_items()
    {
        var viewer = SideMenu(await GetAsync(await _app.SignedInAsync(UserRole.Viewer, ViewerName), "/"));
        var admin = SideMenu(await GetAsync(await _app.SignedInAsync(UserRole.Administrator, AdminName), "/"));

        string[] adminOnly = ["href=\"/assets/new\"", "href=\"/categories\"", "href=\"/users\""];
        Assert.All(adminOnly, link => Assert.Contains(link, admin));
        Assert.All(adminOnly, link => Assert.DoesNotContain(link, viewer));
        Assert.Contains("href=\"/\"", viewer); // the dashboard (interfaces.md)
        Assert.Contains("href=\"/assets\"", viewer);
    }

    [Fact]
    public async Task TC03_Arabic_is_the_default_and_right_to_left()
    {
        var html = await GetAsync(await _app.SignedInAsync(UserRole.Administrator, AdminName), "/");

        Assert.Matches("<html lang=\"ar\" dir=\"rtl\"[ >]", html);
        Assert.Contains("<title>لوحة المؤشرات — جيو أصول</title>", html);
        // The only Latin words in the Arabic shell are the switch's own language name.
        Assert.Equal(["English"], LatinWords(Shell(html)).Distinct());
    }

    [Fact]
    public async Task TC03_English_is_left_to_right_with_every_shell_text_in_English()
    {
        var html = await GetAsync(await _app.SignedInAsync(UserRole.Administrator, AdminName), "/", language: "en");

        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
        Assert.Contains("<title>Dashboard — GeoAssets</title>", html);
        // The only Arabic texts in the English shell: the switch's own language name and the user's name as entered.
        var arabic = ArabicPhrases(Shell(html).Replace(AdminName, "", StringComparison.Ordinal)).Distinct();
        Assert.Equal(["العربية"], arabic);
        foreach (var text in new[] { "Skip to main content", "GeoAssets", "Geographic asset management", "Emblem of Saudi Arabia", "Primary navigation", "Toggle navigation menu", "Administrator", "Sign out", "Side menu", "System sections", "Dashboard", "Assets", "Register asset", "Categories", "Users" })
        {
            Assert.Contains(text, html);
        }
    }

    [Fact]
    public async Task TC03_Language_switch_names_the_other_language_in_its_own_script()
    {
        var arabic = await GetAsync(_app.Browser(), "/session-ended");
        var english = await GetAsync(_app.Browser(), "/session-ended", language: "en");

        // T-03: a form post (D-014) instead of the T-02 ?culture= link; the markup of the button is in TC-07.
        Assert.Contains("<button type=\"submit\" form=\"language-form\" class=\"nds-nav-link nds-btn nds-subtle nds-indicator\" title=\"English\" lang=\"en\">", arabic);
        Assert.Contains("<span class=\"nds-label\" data-hidden=\"sm md sr\">English</span>", arabic);
        Assert.Contains("<button type=\"submit\" form=\"language-form\" class=\"nds-nav-link nds-btn nds-subtle nds-indicator\" title=\"العربية\" lang=\"ar\">", english);
        Assert.Contains("<span class=\"nds-label\" data-hidden=\"sm md sr\">العربية</span>", english);
    }

    [Fact]
    public async Task TC03_Every_page_has_one_skip_link_to_the_main_content()
    {
        var html = await GetAsync(await _app.SignedInAsync(UserRole.Administrator, AdminName), "/");

        Assert.StartsWith("<a class=\"nds-skip-link\" href=\"#main-content\">", Regex.Match(html, "<body>\\s*(<a[^>]*>)").Groups[1].Value);
        Assert.Single(Regex.Matches(html, "id=\"main-content\""));
        Assert.Contains("<div class=\"nds-content\" id=\"main-content\">", html);
        Assert.Single(Regex.Matches(html, "<h1[ >]"));
    }

    /// <summary>GET <paramref name="path"/>; <paramref name="language"/> sends the language cookie of D-014.</summary>
    private static async Task<string> GetAsync(HttpClient client, string path, string? language = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (language is not null)
        {
            request.Headers.Add("Cookie", "lang=" + language);
        }
        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// The rendered header, without the NDS menu button (ul.nds-nav-minimal). The prototypes left out that
    /// required part of the main navigation; T-02 adds it from design-system/ui-shell/main-nav.md so the
    /// language switch and the user menu can be reached on a phone (see the T-02 notes).
    /// </summary>
    private static string Header(string html)
    {
        var header = MarkupSkeleton.Element(html, "<header>", "header");
        var toggler = MarkupSkeleton.Element(header, "<ul class=\"nds-nav-minimal\" hidden>", "ul");
        return WithoutLanguageSwitch(header.Replace(toggler, "", StringComparison.Ordinal));
    }

    /// <summary>
    /// The header without the language item. The prototypes switch with a link (lang-toggle.js); since T-03 the
    /// app posts a form (D-014), so the item is a button plus a hidden form. TC-07 checks that item against
    /// the NDS canon (design-system/ui-shell/main-nav.md #mainnav-language) instead.
    /// </summary>
    private static string WithoutLanguageSwitch(string header) =>
        header.Replace(MarkupSkeleton.Element(header, "<li class=\"nds-nav-item nds-icon-only\" id=\"nav-language\">", "li"), "", StringComparison.Ordinal);

    /// <summary>The prototype signs out with a link; the app posts a form (T-07), so the same item is a button.</summary>
    private static string WithSignOutButton(string header)
    {
        var link = MarkupSkeleton.Element(header, "<a href=\"sign-in.html\"", "a");
        var button = link.Replace("<a href=\"sign-in.html\"", "<button type=\"submit\"", StringComparison.Ordinal).Replace("</a>", "</button>", StringComparison.Ordinal);
        return header.Replace(link, button, StringComparison.Ordinal);
    }

    private static string SideMenu(string html) => MarkupSkeleton.Element(html, "<aside class=\"nds-sidemenu\"", "aside");

    /// <summary>The shell's texts: the header and the side menu (not the page body), with tags and attributes kept.</summary>
    private static string Shell(string html) =>
        Regex.Match(html, "<a class=\"nds-skip-link\".*?</a>", RegexOptions.Singleline).Value
        + MarkupSkeleton.Element(html, "<header>", "header")
        + (html.Contains("<aside class=\"nds-sidemenu\"", StringComparison.Ordinal) ? SideMenu(html) : "");

    private static IEnumerable<string> LatinWords(string html) =>
        TextsAndLabels(html).SelectMany(t => Regex.Matches(t, "[A-Za-z]{2,}").Select(m => m.Value));

    private static IEnumerable<string> ArabicPhrases(string html) =>
        TextsAndLabels(html).SelectMany(t => Regex.Matches(t, @"[؀-ۿ]+(?:\s+[؀-ۿ]+)*").Select(m => m.Value));

    /// <summary>Visible texts and the attributes people read (title, aria-label, alt).</summary>
    private static IEnumerable<string> TextsAndLabels(string html)
    {
        foreach (Match m in Regex.Matches(html, "(?:title|aria-label|alt)=\"([^\"]*)\""))
        {
            yield return m.Groups[1].Value;
        }

        foreach (Match m in Regex.Matches(html, ">([^<]+)<"))
        {
            yield return m.Groups[1].Value;
        }
    }

    private static void AssertSameStructure(string prototype, string rendered) =>
        Assert.Equal(MarkupSkeleton.Of(prototype), MarkupSkeleton.Of(rendered));
}
