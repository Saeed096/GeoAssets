using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Shared.Localization;

/// <summary>
/// TC-67, TC-68 and TC-70 — What the walk through every screen in Arabic and English found, so that it does not come back
/// (T-17; F-11.AC-02, AC-05, AC-06; BUG-02, BUG-03, BUG-04, BUG-06, BUG-07). See the TC files in docs/06-testing/.
/// </summary>
public sealed class BilingualScreensTests(PostGisDatabase database) : IAsyncLifetime
{
    // First strong isolate and pop directional isolate: the name between them keeps its own order.
    private const string Open = "\u2068";
    private const string Close = "\u2069";

    private GeoAssetsAppFactory _app = null!;
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _admin = await _app.SignedInAsync(UserRole.Administrator, "the.admin");
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Theory]
    [InlineData("ar", "/no-such-page?q=1", "الصفحة غير موجودة")]
    [InlineData("en", "/no-such-page?q=1", "Page not found")]
    [InlineData("ar", "/assets/abc", "الصفحة غير موجودة")]
    [InlineData("en", "/users/999999/edit", "Page not found")]
    [Trait("TC", "TC-67")]
    public async Task TC67_BUG03_An_unknown_address_shows_a_page_of_the_system(string language, string address, string heading)
    {
        await SwitchAsync(language);

        using var response = await _admin.GetAsync(address, Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains($"<html lang=\"{language}\"", html);
        Assert.Contains($"<h1 class=\"nds-section-title\">{heading}</h1>", html);
        Assert.Contains("<a href=\"/\" class=\"nds-btn nds-primary\">", html);
        // The language switch comes back to the address that was asked, not to /Error.
        Assert.Contains($"name=\"returnUrl\" value=\"{address}\"", html);
    }

    [Theory]
    [InlineData("ar", "/users/new", "تعذّر إرسال النموذج", "/users/new")]
    [InlineData("en", "/users/new", "The form could not be sent", "/users/new")]
    [InlineData("en", "/categories/1/delete", "The form could not be sent", "/")] // an address that only takes posts
    [Trait("TC", "TC-67")]
    public async Task TC67_BUG03_An_expired_form_shows_a_page_of_the_system(string language, string address, string heading, string returnUrl)
    {
        await SwitchAsync(language);

        using var response = await _admin.PostAsync(address, new FormUrlEncodedContent([]), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains($"<h1 class=\"nds-section-title\">{heading}</h1>", html);
        Assert.Contains($"name=\"returnUrl\" value=\"{returnUrl}\"", html);
    }

    [Fact]
    [Trait("TC", "TC-67")]
    public async Task TC67_BUG03_A_guest_whose_language_form_expired_gets_the_page_too()
    {
        using var response = await _app.Browser().PostAsync("/language", new FormUrlEncodedContent([]), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("تعذّر إرسال النموذج", await response.Content.ReadAsStringAsync(Cancel));
    }

    [Fact]
    [Trait("TC", "TC-67")]
    public async Task TC67_BUG03_A_script_or_image_request_gets_no_page()
    {
        _admin.DefaultRequestHeaders.Remove("Accept");

        using var response = await _admin.GetAsync("/assets/999999/photo", Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(Cancel));
    }

    [Fact]
    [Trait("TC", "TC-67")]
    public async Task TC67_BUG07_The_map_credit_keeps_its_order_in_Arabic()
    {
        var script = await _admin.GetStringAsync("/js/map.js", Cancel);

        Assert.Contains("<a href=\"https://www.openstreetmap.org/copyright\" dir=\"ltr\">© OpenStreetMap</a>", script);
    }

    [Theory]
    [InlineData("ar", "en", "English")]
    [InlineData("en", "ar", "العربية")]
    [Trait("TC", "TC-68")]
    public async Task TC68_BUG02_The_category_form_has_a_language_switch_inside_the_dialog(string language, string other, string name)
    {
        await SwitchAsync(language);
        var id = await AddCategoryAsync("نوافير", "Fountains");

        foreach (var address in new[] { "/categories/new", $"/categories/{id}/edit" })
        {
            var dialog = MarkupSkeleton.Element(await _admin.GetPageAsync(address), "<dialog id=\"category-modal\"", "dialog");

            var button = MarkupSkeleton.Element(dialog, "<button type=\"submit\" form=\"language-form\"", "button");
            Assert.Contains($"lang=\"{other}\"", button);
            Assert.Contains($"<span class=\"nds-label\">{name}</span>", button);
        }
    }

    [Theory]
    [InlineData("ar", "تعديل المستخدم ", "إيقاف حساب ", "أُنشئ الحساب ")]
    [InlineData("en", "Edit user ", "Deactivate the account ", "The account ")]
    [Trait("TC", "TC-70")]
    public async Task TC70_BUG04_A_username_keeps_its_order_inside_a_sentence(string language, string title, string question, string notice)
    {
        await SwitchAsync(language);
        const string name = "0-t17-ar";
        (await _admin.PostFormAsync("/users/new", await _admin.GetPageAsync("/users/new"),
            ("username", name), ("password", TestUsers.Password), ("role", "Viewer"))).Dispose();
        var id = (await _app.FindUserAsync(name)).Id;

        var list = await _admin.GetPageAsync("/users");
        var edit = await _admin.GetPageAsync($"/users/{id}/edit");

        Assert.Contains($"{notice}{Open}{name}{Close}", list);
        Assert.Contains($"{question}{Open}{name}{Close}", list);
        Assert.Contains($"<title>{title}{Open}{name}{Close}", edit);
        Assert.Contains($"<h1 class=\"nds-section-title\">{title}{Open}{name}{Close}</h1>", edit);
        // The header shows the name alone: there "auto" is enough, as in the list.
        Assert.Contains("<span class=\"nds-persona-name\" dir=\"auto\">the.admin</span>", list);
    }

    [Fact]
    [Trait("TC", "TC-70")]
    public async Task TC70_BUG04_The_reserved_beginning_keeps_its_hyphen_in_place()
    {
        using var response = await _admin.PostFormAsync("/users/new", await _admin.GetPageAsync("/users/new"),
            ("username", "synthetic-x"), ("password", TestUsers.Password), ("role", "Viewer"));

        Assert.Contains($"{Open}synthetic-{Close}", await response.Content.ReadAsStringAsync(Cancel));
    }

    [Theory]
    [InlineData("ar")]
    [InlineData("en")]
    [Trait("TC", "TC-70")]
    public async Task TC70_BUG06_Category_names_have_the_direction_of_their_own_language(string language)
    {
        await SwitchAsync(language);
        await AddCategoryAsync("كاميرات CCTV en", "CCTV كاميرات");

        var html = await _admin.GetPageAsync("/categories");

        Assert.Contains("<td lang=\"ar\"><bdi dir=\"rtl\">كاميرات CCTV en</bdi></td>", html);
        Assert.Contains("<td lang=\"en\"><bdi dir=\"ltr\">CCTV كاميرات</bdi></td>", html);
    }

    private async Task SwitchAsync(string language) =>
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", language), ("returnUrl", "/"))).Dispose();

    private Task<int> AddCategoryAsync(string arabic, string english) => _app.QueryAsync(async db =>
    {
        var category = new Category { NameAr = arabic, NameEn = english };
        db.Categories.Add(category);
        await db.SaveChangesAsync(Cancel);
        return category.Id;
    });
}
