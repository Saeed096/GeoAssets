using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Categories;

/// <summary>TC-30 — The category list and the add and rename forms (T-09; F-03; BR-21 to BR-23). See docs/06-testing/TC-30-category-list-and-forms.md.</summary>
[Trait("TC", "TC-30")]
public sealed partial class CategoryPagesTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // A database per test: the list shows every category in it.
    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _admin = await _app.SignedInAsync(UserRole.Administrator, "the.admin");
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC30_The_list_shows_both_names_and_matches_the_prototype()
    {
        var category = await AddAsync("أعمدة إنارة", "Street-light poles");

        var html = await _admin.GetPageAsync("/categories");
        var prototype = await PrototypeAsync("categories.html");

        Assert.Equal(["أعمدة إنارة", "Street-light poles"], NamesIn(html).Single());
        Assert.Contains($"href=\"/categories/{category.Id}/edit\"", html);
        Assert.Contains($"action=\"/categories/{category.Id}/delete\"", html);
        Assert.Equal(MarkupSkeleton.Of(Row(prototype, "أعمدة إنارة")), MarkupSkeleton.Of(Row(html, "أعمدة إنارة")).Where(tag => tag is not ("bdi" or "/bdi"))); // typed text is a <bdi>
        Assert.Equal(MarkupSkeleton.Of(Hero(prototype)), MarkupSkeleton.Of(Hero(html)));
    }

    /// <summary>The language order (ICU): أ إ ا are one letter, آ comes before them as in dictionaries, and letter case does not matter. Character codes give another order.</summary>
    [Fact]
    public async Task TC30_BR23_The_list_is_alphabetical_in_the_interface_language()
    {
        await AddAsync("آلات بيع", "apple stands");
        await AddAsync("أعمدة إنارة", "Zebra crossings");
        await AddAsync("إشارات مرور", "trees");
        await AddAsync("نوافير", "Bridges");
        await AddAsync("ابار", "Wells");

        Assert.Equal(["آلات بيع", "ابار", "إشارات مرور", "أعمدة إنارة", "نوافير"], NamesIn(await _admin.GetPageAsync("/categories")).Select(n => n[0]));
        await SwitchToEnglishAsync();
        Assert.Equal(["apple stands", "Bridges", "trees", "Wells", "Zebra crossings"], NamesIn(await _admin.GetPageAsync("/categories")).Select(n => n[1]));
    }

    [Fact]
    public async Task TC30_An_empty_list_says_so()
    {
        var html = await _admin.GetPageAsync("/categories");

        Assert.Matches("<table class=\"nds-table nds-empty\"[^>]*data-empty-message=\"لا توجد تصنيفات بعد", html);
        Assert.Empty(NamesIn(html));
    }

    [Theory]
    [InlineData("new")]
    [InlineData("edit")]
    public async Task TC30_The_form_opens_as_a_dialog_like_the_prototype(string form)
    {
        var category = await AddAsync("نوافير", "Fountains");

        var html = await _admin.GetPageAsync(form == "new" ? "/categories/new" : $"/categories/{category.Id}/edit");

        var dialog = MarkupSkeleton.Element(html, "<dialog id=\"category-modal\"", "dialog");
        Assert.Contains("data-open-on-load", dialog);
        Assert.Contains("data-closed-address=\"/categories\"", dialog); // Escape too must lead to the real list, with its delete dialogs
        Assert.Contains("/js/open-dialog.js", html);
        Assert.Equal(form == "edit", dialog.Contains("value=\"نوافير\"") && dialog.Contains("value=\"Fountains\""));
        // The prototype shows the English name refused; the antiforgery token is the only addition.
        using var refused = await PostAsync(form == "new" ? "/categories/new" : $"/categories/{category.Id}/edit", "اسم آخر", "");
        var refusedDialog = MarkupSkeleton.Element(await refused.Content.ReadAsStringAsync(Cancel), "<dialog id=\"category-modal\"", "dialog");
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(await PrototypeAsync("category-form.html"), "<dialog id=\"category-modal\"", "dialog")),
            MarkupSkeleton.Of(refusedDialog).Where(t => t != "input type=\"hidden\""));
        // The list stays behind the dialog.
        Assert.Single(NamesIn(html));
    }

    [Fact]
    public async Task TC30_A_category_is_added_with_a_message_that_shows_once()
    {
        using var response = await PostAsync("/categories/new", "  مظلات حافلات ", " Bus shelters  ");

        Assert.Equal("/categories", response.PathOf());
        var html = await _admin.GetPageAsync("/categories");
        Assert.Contains("مظلات حافلات", Alert(html));
        Assert.Equal(["مظلات حافلات", "Bus shelters"], NamesIn(html).Single());
        Assert.DoesNotContain("role=\"status\"", MainOf(await _admin.GetPageAsync("/categories")));
    }

    [Theory]
    [InlineData("", "Bus shelters", "cat-name-ar", "أدخل الاسم بالعربية")]
    [InlineData("   ", "Bus shelters", "cat-name-ar", "أدخل الاسم بالعربية")]
    [InlineData("مظلات حافلات", "", "cat-name-en", "أدخل الاسم بالإنجليزية")]
    [InlineData("مظلات حافلات", " ", "cat-name-en", "أدخل الاسم بالإنجليزية")]
    [InlineData(null, "Bus shelters", "cat-name-ar", "100")] // 101 letters
    [InlineData("مظلات حافلات", null, "cat-name-en", "100")]
    public async Task TC30_BR7_A_missing_or_long_name_is_explained_next_to_its_field_and_nothing_is_saved(
        string? arabic, string? english, string field, string message)
    {
        var category = await AddAsync("نوافير", "Fountains");

        foreach (var address in new[] { "/categories/new", $"/categories/{category.Id}/edit" })
        {
            using var response = await PostAsync(address, arabic ?? new string('م', 101), english ?? new string('m', 101));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync(Cancel);
            Assert.Contains(message, FieldError(html, field));
            Assert.Single(ErrorPattern().Matches(html));
            // What was typed stays, and the focus goes to the field that needs a correction.
            Assert.Matches($"id=\"{field}\"[^>]* autofocus", html);
            Assert.Equal(["نوافير", "Fountains"], NamesIn(await _admin.GetPageAsync("/categories")).Single());
        }
    }

    [Fact]
    public async Task TC30_A_name_of_100_letters_is_accepted()
    {
        using var response = await PostAsync("/categories/new", new string('م', 100), new string('m', 100));

        Assert.Equal("/categories", response.PathOf());
    }

    [Fact]
    public async Task TC30_The_pages_are_fully_in_English_after_the_switch()
    {
        var category = await AddAsync("نوافير", "Fountains");
        await _app.QueryAsync(db =>
        {
            db.Assets.Add(MigratedDatabase.NewAsset(category.Id));
            return db.SaveChangesAsync(Cancel);
        });
        await SwitchToEnglishAsync();

        var pages = new List<string>();
        foreach (var address in new[] { "/categories", "/categories/new", $"/categories/{category.Id}/edit" })
        {
            pages.Add(await _admin.GetPageAsync(address));
        }

        foreach (var (arabic, english) in new[] { ("", ""), (new string('m', 101), "FOUNTAINS"), ("نوافير", "x") })
        {
            using var refused = await PostAsync("/categories/new", arabic, english);
            pages.Add(await refused.Content.ReadAsStringAsync(Cancel));
        }

        (await PostAsync($"/categories/{category.Id}/delete", "", "")).Dispose(); // in use
        pages.Add(await _admin.GetPageAsync("/categories"));
        (await PostAsync("/categories/999999/delete", "", "")).Dispose(); // gone
        pages.Add(await _admin.GetPageAsync("/categories"));
        (await PostAsync("/categories/new", "مقاعد", "Benches")).Dispose();
        pages.Add(await _admin.GetPageAsync("/categories"));

        foreach (var html in pages)
        {
            Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
            // Arabic names are data: the Arabic column, the Arabic field, and a refused Arabic name in quotes.
            var main = ArabicNamePattern().Replace(MainOf(html), "");
            Assert.DoesNotMatch("[\u0600-\u06FF]", main);
            Assert.DoesNotMatch(@"Categories\.[A-Z]", main); // a missing text shows its key
        }

        Assert.Contains("aria-label=\"Delete category Fountains\"", pages[0]);
    }

    private Task<Category> AddAsync(string arabic, string english) => _app.QueryAsync(async db =>
    {
        var category = new Category { NameAr = arabic, NameEn = english };
        db.Categories.Add(category);
        await db.SaveChangesAsync(Cancel);
        return category;
    });

    private async Task<HttpResponseMessage> PostAsync(string address, string arabic, string english) =>
        await _admin.PostFormAsync(address, await _admin.GetPageAsync("/categories"), ("nameAr", arabic), ("nameEn", english));

    private async Task SwitchToEnglishAsync() =>
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/categories"), ("language", "en"), ("returnUrl", "/categories"))).Dispose();

    private static Task<string> PrototypeAsync(string screen) =>
        File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", screen), Cancel);

    private static string MainOf(string html) => html[html.IndexOf("id=\"main-content\"", StringComparison.Ordinal)..];

    private static string Hero(string html) => MarkupSkeleton.Element(html, "<section class=\"nds-hero-section", "section");

    private static string Alert(string html) => MarkupSkeleton.Element(MainOf(html), "<div class=\"nds-alert", "div");

    private static string Row(string html, string arabicName) =>
        Assert.Single(RowPattern().Matches(html), m => m.Value.Contains($">{arabicName}<")).Value;

    /// <summary>The Arabic and the English name of each row, in the order of the page.</summary>
    private static List<string[]> NamesIn(string html) =>
        [.. NamesPattern().Matches(html).Select(m => new[] { m.Groups[1].Value, m.Groups[2].Value })];

    private static string FieldError(string html, string field)
    {
        Assert.Matches($"id=\"{field}\"[^>]*aria-invalid=\"true\"[^>]*aria-describedby=\"{field}-error\"", html);
        return MarkupSkeleton.Element(html, $"<span class=\"nds-feedback nds-outline\" data-status=\"error\" id=\"{field}-error\"", "span");
    }

    [GeneratedRegex("<tr>.*?</tr>", RegexOptions.Singleline)]
    private static partial Regex RowPattern();

    [GeneratedRegex("<td lang=\"ar\"><bdi dir=\"rtl\">([^<]*)</bdi></td>\\s*<td lang=\"en\"><bdi dir=\"ltr\">([^<]*)</bdi></td>")]
    private static partial Regex NamesPattern();

    [GeneratedRegex("id=\"cat-name-..-error\"")]
    private static partial Regex ErrorPattern();

    [GeneratedRegex("<td lang=\"ar\"><bdi dir=\"rtl\">[^<]*</bdi></td>|<input [^>]*id=\"cat-name-ar\"[^>]*>|“[^”]*”|<span class=\"nds-label\">العربية</span>")]
    private static partial Regex ArabicNamePattern();
}
