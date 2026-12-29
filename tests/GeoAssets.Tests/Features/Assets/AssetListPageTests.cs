using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-35 — The asset list page and its filter form (T-10; F-09; F-03.AC-07, AC-08; BR-11, BR-13, BR-21 to BR-24). See docs/06-testing/TC-35-asset-list-page.md.</summary>
[Trait("TC", "TC-35")]
public sealed partial class AssetListPageTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;
    private HttpClient _viewer = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // A database per test: the list shows every asset in it.
    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _viewer = await _app.SignedInAsync(UserRole.Viewer);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC35_Viewers_and_administrators_see_the_list_and_guests_do_not()
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), "نافورة");
        var admin = await _app.SignedInAsync(UserRole.Administrator);

        Assert.Equal(["نافورة"], NamesIn(await _viewer.GetPageAsync("/assets")));
        Assert.Equal(["نافورة"], NamesIn(await admin.GetPageAsync("/assets")));
        using var guest = await _app.Browser().GetAsync("/assets?q=x", Cancel);
        guest.AssertSentToSignIn();
    }

    [Fact]
    public async Task TC35_A_row_shows_the_five_columns_like_the_prototype()
    {
        var category = await CategoryAsync("أعمدة إنارة", "Street-light poles");
        var asset = await AddAsync(category, "عمود <b>إنارة</b> – طريق الملك فهد 14", "2026-11-11T21:30:00Z");
        var prototype = await PrototypeAsync("assets.html");

        var row = Rows(await _viewer.GetPageAsync("/assets")).Single();

        Assert.Equal(
            [$"{asset.AssetNumber}", "عمود &lt;b&gt;إنارة&lt;/b&gt; – طريق الملك فهد 14", "أعمدة إنارة", "بحالة جيدة", "12/11/2026"], // the Saudi day
            Cells(row)[..5]); // then the actions (TC-39)
        // The status is a text with an icon, not only a colour (AX-3).
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(prototype[prototype.IndexOf("<tbody>", StringComparison.Ordinal)..], "<span class=\"nds-tag nds-green", "span")),
            MarkupSkeleton.Of(MarkupSkeleton.Element(row, "<span class=\"nds-tag nds-green", "span")));
    }

    [Theory]
    [InlineData(AssetStatus.Good, "nds-green", "بحالة جيدة", "Good")]
    [InlineData(AssetStatus.NeedsMaintenance, "nds-yellow", "يحتاج إلى صيانة", "Needs maintenance")]
    [InlineData(AssetStatus.OutOfService, "nds-red", "خارج الخدمة", "Out of service")]
    public async Task TC35_Every_status_has_its_text_in_both_languages(AssetStatus status, string colour, string arabic, string english)
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), "نافورة", status: status);

        var row = Rows(await _viewer.GetPageAsync("/assets")).Single();
        Assert.Contains(colour, row);
        Assert.Equal(arabic, Cells(row)[3]);
        await SwitchToEnglishAsync();
        Assert.Equal(["Fountains", english], Cells(Rows(await _viewer.GetPageAsync("/assets")).Single())[2..4]);
    }

    [Fact]
    public async Task TC35_The_search_bar_is_like_the_prototype_and_every_field_has_a_label()
    {
        await CategoryAsync("نوافير", "Fountains");
        var prototype = await PrototypeAsync("assets.html");

        var html = await _viewer.GetPageAsync("/assets");

        var form = Form(html);
        Assert.Equal(MarkupSkeleton.Of(SearchBox(prototype)), MarkupSkeleton.Of(SearchBox(form)));
        Assert.Matches("<form [^>]*role=\"search\"[^>]*action=\"/assets\"[^>]*method=\"get\"", form);
        foreach (Match field in FieldPattern().Matches(form))
        {
            var id = IdPattern().Match(field.Value).Groups[1].Value;
            Assert.True(field.Value.Contains("aria-label=") || form.Contains($"<label for=\"{id}\">"), field.Value);
        }

        Assert.DoesNotContain("__RequestVerificationToken", form); // a GET form: nothing secret in the address
    }

    [Fact]
    public async Task TC35_BR23_rule_10_The_filter_lists_the_categories_in_the_order_of_the_language()
    {
        await CategoryAsync("نوافير", "Bridges");
        await CategoryAsync("أعمدة", "Zebra crossings");
        await CategoryAsync("إشارات", "apple stands");

        Assert.Equal(["إشارات", "أعمدة", "نوافير"], OptionsIn(await _viewer.GetPageAsync("/assets"), "category"));
        await SwitchToEnglishAsync();
        Assert.Equal(["apple stands", "Bridges", "Zebra crossings"], OptionsIn(await _viewer.GetPageAsync("/assets"), "category"));
    }

    [Fact]
    public async Task TC35_The_form_keeps_what_was_asked_and_each_filter_can_be_removed_alone()
    {
        var (fountains, benches) = (await CategoryAsync("نوافير", "Fountains"), await CategoryAsync("مقاعد", "Benches"));
        await AddAsync(fountains, "نافورة الحي", "2026-03-10T10:00:00Z", AssetStatus.OutOfService);
        await AddAsync(benches, "نافورة أخرى", "2026-03-10T10:00:00Z");

        var html = await _viewer.GetPageAsync($"/assets?q=نافوره&category={fountains}&status=3&from=10/03/2026&to=11/03/2026");

        Assert.Equal(["نافورة الحي"], NamesIn(html));
        Assert.Contains("عدد الأصول المطابقة: 1", Status(html));
        var form = Form(html);
        Assert.Matches("id=\"asset-search\"[^>]*value=\"نافوره\"", form);
        Assert.Matches($"name=\"category\"[^>]*value=\"{fountains}\"[^>]* checked", form);
        Assert.DoesNotMatch($"name=\"category\"[^>]*value=\"{benches}\"[^>]* checked", form);
        Assert.Matches("name=\"status\"[^>]*value=\"3\"[^>]* checked", form);
        Assert.Matches("name=\"from\"[^>]*value=\"10/03/2026\"", form);
        Assert.Matches("name=\"to\"[^>]*value=\"11/03/2026\"", form);

        var chips = ChipPattern().Matches(html).ToDictionary(m => Regex.Replace(m.Groups["text"].Value, "<[^>]*>", ""), m => WebUtility.HtmlDecode(m.Groups["href"].Value));
        Assert.Equal(["التصنيف: نوافير", "الحالة: خارج الخدمة", "التسجيل: 10/03/2026 – 11/03/2026"], chips.Keys);
        // NDS cuts a long chip label, but never one that holds a <time>: the end date must stay readable.
        Assert.Contains("<time datetime=\"2026-03-10\" dir=\"ltr\">10/03/2026</time> – <time datetime=\"2026-03-11\" dir=\"ltr\">11/03/2026</time>", html);
        Assert.DoesNotContain("category", chips["التصنيف: نوافير"]);
        Assert.Contains("status=3", chips["التصنيف: نوافير"]);
        Assert.DoesNotContain("status", chips["الحالة: خارج الخدمة"]);
        Assert.DoesNotContain("from", chips["التسجيل: 10/03/2026 – 11/03/2026"]);
        // Without the category filter, the other filters still apply.
        Assert.Equal(["نافورة الحي"], NamesIn(await _viewer.GetPageAsync(chips["التصنيف: نوافير"])));

        // Clear all is one link to every asset.
        Assert.Matches("<a href=\"/assets\" class=\"nds-btn[^>]*>\\s*<i [^>]*></i>\\s*<span class=\"nds-label\">مسح كل عوامل التصفية", html);
        Assert.DoesNotContain("مسح كل عوامل التصفية", await _viewer.GetPageAsync("/assets"));
    }

    [Fact]
    public async Task TC35_No_result_is_one_whole_sentence_like_the_prototype()
    {
        var html = await _viewer.GetPageAsync("/assets?q=لا يوجد");
        var prototype = await PrototypeAsync("assets-empty.html");

        const string opening = "<tbody data-nds-empty-placeholder";
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, opening, "tbody")),
            MarkupSkeleton.Of(MarkupSkeleton.Element(html, opening, "tbody")));
        Assert.Contains("لا توجد أصول مطابقة. تأكد من رقم الأصل أو الاسم، أو أزل أحد عوامل التصفية.", html);
        Assert.Contains("عدد الأصول المطابقة: 0", Status(html));
        await SwitchToEnglishAsync();
        Assert.Contains("No assets found. Check the asset number or name, or remove a filter.", await _viewer.GetPageAsync("/assets?q=nothing"));
        // Before the first asset is registered there is no filter to remove.
        Assert.Contains("No assets have been registered yet.", await _viewer.GetPageAsync("/assets"));
    }

    [Fact]
    public async Task TC35_The_list_has_pages_of_25_that_keep_the_filter()
    {
        var category = await CategoryAsync("نوافير", "Fountains");
        await _app.QueryAsync(async db =>
        {
            for (var i = 1; i <= 60; i++)
            {
                db.Assets.Add(MigratedDatabase.NewAsset(category, $"نافورة & {i:00}"));
                await db.SaveChangesAsync(Cancel);
            }

            return 0;
        });

        var first = await _viewer.GetPageAsync("/assets?q=نافورة+%26");
        var second = await _viewer.GetPageAsync("/assets?q=نافورة+%26&page=2");
        var last = await _viewer.GetPageAsync("/assets?q=نافورة+%26&page=999");

        Assert.Equal(25, NamesIn(first).Count);
        Assert.Equal("نافورة &amp; 60", NamesIn(first)[0]);
        Assert.Equal("نافورة &amp; 35", NamesIn(second)[0]);
        Assert.Equal(10, NamesIn(last).Count);
        Assert.Contains("عرض 26–50 من 60", second);
        // The NDS script builds one link per page from this address.
        var nav = WebUtility.HtmlDecode(MarkupSkeleton.Element(second, "<nav class=\"nds-pagination\"", "nav"));
        Assert.Contains("data-total-pages=\"3\"", nav);
        Assert.Contains("data-active-page=\"2\"", nav);
        var address = PageAddressPattern().Match(nav).Groups[1].Value;
        Assert.Equal("نافورة &amp; 10", NamesIn(await _viewer.GetPageAsync(address.Replace("{page}", "3")))[0]);
        // Without the script, the previous and next links are there.
        var links = NavLinkPattern().Matches(nav[nav.IndexOf("<noscript>", StringComparison.Ordinal)..]).Select(m => m.Groups[1].Value).ToList();
        Assert.Equal([address.Replace("{page}", "1"), address.Replace("{page}", "3")], links);
        Assert.DoesNotContain("nds-pagination", await _viewer.GetPageAsync("/assets?q=60"));
    }

    [Theory]
    [InlineData("from=31/02/2026", "31/02/2026", "asset-from")]
    [InlineData("to=soon", "soon", "asset-to")]
    public async Task TC35_A_text_that_is_not_a_date_is_explained_and_kept(string query, string typed, string field)
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), "نافورة");

        var html = await _viewer.GetPageAsync("/assets?" + query);

        Assert.Contains($"«{typed}»", MarkupSkeleton.Element(MainOf(html), "<div class=\"nds-alert", "div"));
        Assert.Matches($"id=\"{field}\"[^>]*value=\"{typed}\"[^>]*aria-invalid=\"true\"[^>]*aria-describedby=\"{field}-error\"", html);
        Assert.Contains($"id=\"{field}-error\"", html);
        Assert.Single(NamesIn(html));
    }

    [Fact]
    public async Task TC35_A_range_that_ends_before_it_starts_is_explained()
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), "نافورة");

        var html = await _viewer.GetPageAsync("/assets?from=02/01/2030&to=01/01/2025");

        Assert.Contains("تاريخ البداية بعد تاريخ النهاية", MarkupSkeleton.Element(MainOf(html), "<div class=\"nds-alert", "div"));
        Assert.Empty(NamesIn(html));
    }

    [Fact]
    public async Task TC35_The_page_is_fully_in_English_after_the_switch()
    {
        var category = await CategoryAsync("نوافير", "Fountains");
        await AddAsync(category, "Fountain 1");
        await SwitchToEnglishAsync();

        foreach (var address in new[]
        {
            "/assets", "/assets?q=none", $"/assets?q=fountain&category={category}&status=1&status=2&status=3&from=01/01/2025",
            "/assets?to=01/01/2025", "/assets?from=01/01/2025&to=01/01/2030", "/assets?from=x&to=y", "/assets?from=02/01/2030&to=01/01/2025",
        })
        {
            var html = await _viewer.GetPageAsync(address);
            Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
            Assert.DoesNotMatch("[\u0600-\u06FF]", MainOf(html));
            Assert.DoesNotMatch(@"(Assets|AssetStatus)\.[A-Z]", MainOf(html)); // a missing text shows its key
        }
    }

    /// <summary>The switch returns to the same address, so the filter stays (F-11.AC-02).</summary>
    [Fact]
    public async Task TC35_The_language_switch_keeps_the_filter()
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), "نافورة");
        var html = await _viewer.GetPageAsync("/assets?q=نافورة&status=1");
        var returnUrl = WebUtility.HtmlDecode(ReturnUrlPattern().Match(html).Groups[1].Value);

        using var response = await _viewer.PostFormAsync("/language", html, ("language", "en"), ("returnUrl", returnUrl));

        var english = await _viewer.GetPageAsync(response.PathOf());
        Assert.Contains("Status: Good", english);
        Assert.Equal(["نافورة"], NamesIn(english));
    }

    private async Task<int> CategoryAsync(string arabic, string english) => await _app.QueryAsync(async db =>
    {
        var category = new Category { NameAr = arabic, NameEn = english };
        db.Categories.Add(category);
        await db.SaveChangesAsync(Cancel);
        return category.Id;
    });

    private Task<Asset> AddAsync(int category, string name, string? registeredAt = null, AssetStatus status = AssetStatus.Good) => _app.QueryAsync(async db =>
    {
        var asset = MigratedDatabase.NewAsset(category, name);
        asset.Status = status;
        db.Assets.Add(asset);
        await db.SaveChangesAsync(Cancel);
        if (registeredAt is not null)
        {
            var instant = DateTimeOffset.Parse(registeredAt, System.Globalization.CultureInfo.InvariantCulture);
            await db.Database.ExecuteSqlAsync($"UPDATE assets SET registered_at = {instant} WHERE id = {asset.Id}", Cancel);
        }

        return asset;
    });

    private async Task SwitchToEnglishAsync() =>
        (await _viewer.PostFormAsync("/language", await _viewer.GetPageAsync("/assets"), ("language", "en"), ("returnUrl", "/assets"))).Dispose();

    private static Task<string> PrototypeAsync(string screen) =>
        File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", screen), Cancel);

    private static string MainOf(string html) => html[html.IndexOf("id=\"main-content\"", StringComparison.Ordinal)..];

    private static string Form(string html) => MarkupSkeleton.Element(html, "<form class=\"nds-form\" role=\"search\"", "form");

    private static string SearchBox(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-form-container nds-search-box\"", "div");

    private static string Status(string html) => MarkupSkeleton.Element(html, "<span class=\"nds-toolbar-text\" role=\"status\"", "span");

    private static List<string> Rows(string html) => [.. RowPattern().Matches(MainOf(html)).Select(m => m.Value)];

    /// <summary>The visible text of each cell.</summary>
    private static List<string> Cells(string row) =>
        [.. CellPattern().Matches(row).Select(m => TagPattern().Replace(m.Groups[1].Value, "").Trim())];

    private static List<string> NamesIn(string html) => [.. Rows(html).Select(r => Cells(r)[1])];

    private static List<string> OptionsIn(string html, string name) =>
        [.. OptionPattern().Matches(html).Where(m => m.Groups["name"].Value == name).Select(m => m.Groups["label"].Value)];

    [GeneratedRegex("<tr>\\s*<td>.*?</tr>", RegexOptions.Singleline)]
    private static partial Regex RowPattern();

    [GeneratedRegex("<td[^>]*>(.*?)</td>", RegexOptions.Singleline)]
    private static partial Regex CellPattern();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagPattern();

    [GeneratedRegex("<input [^>]*>")]
    private static partial Regex FieldPattern();

    [GeneratedRegex(" id=\"([^\"]+)\"")]
    private static partial Regex IdPattern();

    [GeneratedRegex("<span class=\"nds-label\">(?<label>[^<]*)</span></label></div>\\s*<div class=\"nds-form-control\"><input type=\"checkbox\"[^>]* name=\"(?<name>\\w+)\"")]
    private static partial Regex OptionPattern();

    [GeneratedRegex("<a href=\"(?<href>[^\"]*)\" class=\"nds-chip[^>]*><span class=\"nds-label\">(?<text>.*?)</span>")]
    private static partial Regex ChipPattern();

    [GeneratedRegex("data-page-url=\"([^\"]+)\"")]
    private static partial Regex PageAddressPattern();

    [GeneratedRegex("<a href=\"([^\"]+)\"")]
    private static partial Regex NavLinkPattern();

    [GeneratedRegex("name=\"returnUrl\" value=\"([^\"]*)\"")]
    private static partial Regex ReturnUrlPattern();
}
