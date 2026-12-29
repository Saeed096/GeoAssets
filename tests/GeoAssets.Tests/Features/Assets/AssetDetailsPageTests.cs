using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-39 — The details of an asset, and the ways to it and back (T-11; F-08.AC-06, AC-07, AC-09, AC-10; F-09.AC-05; F-03.AC-07; BR-1, BR-5, BR-13). See docs/06-testing/TC-39-asset-details-page.md.</summary>
[Trait("TC", "TC-39")]
public sealed partial class AssetDetailsPageTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private const string Name = "عمود <b>إنارة</b> – طريق الملك فهد 14";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC39_The_page_shows_every_field_like_the_prototype()
    {
        var asset = await AddAsync(notes: "استُبدل المصباح.\nعمود <i>بذراع</i> واحدة.", photo: "a.png");
        var viewer = await ViewerAsync();
        var prototype = await PrototypeAsync("asset-details-viewer.html");

        var html = await viewer.GetPageAsync($"/assets/{asset.AssetNumber}");

        const string list = "<dl class=\"nds-definition-list";
        var details = MarkupSkeleton.Element(html, list, "dl");
        Assert.Equal(
            MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, list, "dl")),
            // The date is a <time> on the real page; typed text is a <bdi>.
            MarkupSkeleton.Of(details).Where(tag => tag is not ("time" or "/time" or "bdi" or "/bdi")));
        Assert.Equal(
            ["رقم الأصل", "الاسم", "التصنيف", "الحالة", "تاريخ التسجيل", "الموقع", "الملاحظات"],
            TermPattern().Matches(details).Select(m => m.Groups[1].Value));
        Assert.Equal(
            [
                $"{asset.AssetNumber}", "عمود &lt;b&gt;إنارة&lt;/b&gt; – طريق الملك فهد 14", CategoryOf(asset).NameAr, "بحالة جيدة",
                "12/11/2026", // the Saudi day
                "إظهار على الخريطة", "استُبدل المصباح.\nعمود &lt;i&gt;بذراع&lt;/i&gt; واحدة.",
            ],
            Values(details));
        Assert.Matches($"<h1 [^>]*><bdi>عمود &lt;b&gt;", html);
        Assert.Contains($"<img src=\"/photos/{asset.AssetNumber}\" alt=\"صورة الأصل {asset.AssetNumber}\"", html);
        Assert.Contains($"<title>الأصل {asset.AssetNumber}", html);
    }

    /// <summary>Its letters run left to right, but the line stays on the reading side of the page (F-11).</summary>
    [Fact]
    public async Task TC39_An_English_name_and_note_do_not_turn_the_line_of_the_Arabic_page()
    {
        var asset = await AddAsync("Fountain 7", notes: "Checked on site.");

        var html = await (await ViewerAsync()).GetPageAsync($"/assets/{asset.AssetNumber}");

        Assert.Matches("<h1 class=\"nds-section-title\"><bdi>Fountain 7</bdi></h1>", html);
        Assert.Contains("<dd><bdi>Fountain 7</bdi></dd>", html);
        Assert.Contains("<dd data-notes><bdi>Checked on site.</bdi></dd>", html);
    }

    [Fact]
    public async Task TC39_Notes_and_photo_are_left_out_when_there_are_none()
    {
        var asset = await AddAsync();

        var html = await (await ViewerAsync()).GetPageAsync($"/assets/{asset.AssetNumber}");

        Assert.DoesNotContain("الملاحظات", html);
        Assert.DoesNotContain("/photos/", html);
        Assert.Equal(6, Values(MarkupSkeleton.Element(html, "<dl class=\"nds-definition-list", "dl")).Count);
    }

    [Theory]
    [InlineData(AssetStatus.Good, "nds-hgi-checkmark-circle-02", "Good")]
    [InlineData(AssetStatus.NeedsMaintenance, "nds-hgi-alert-circle", "Needs maintenance")]
    [InlineData(AssetStatus.OutOfService, "nds-hgi-cancel-circle", "Out of service")]
    public async Task TC39_In_English_every_label_is_English_and_the_status_has_a_text_and_an_icon(AssetStatus status, string icon, string text)
    {
        var asset = await AddAsync(name: "Bus shelter sign", notes: "New lamp", photo: "a.png", status: status);
        var viewer = await ViewerAsync();
        (await viewer.PostFormAsync("/language", await viewer.GetPageAsync("/"), ("language", "en"), ("returnUrl", "/"))).Dispose();

        var html = await viewer.GetPageAsync($"/assets/{asset.AssetNumber}");

        var main = html[html.IndexOf("id=\"main-content\"", StringComparison.Ordinal)..];
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
        Assert.DoesNotMatch("[\u0600-\u06FF]", main);
        Assert.DoesNotMatch(@"(Asset|Assets|AssetStatus|Map)\.[A-Z]", main); // a missing text shows its key
        Assert.Contains($">{CategoryOf(asset).NameEn}<", main);
        Assert.Matches($"{icon}\" aria-hidden=\"true\"></i><span class=\"nds-label\">{text}<", MarkupSkeleton.Element(main, "<dl", "dl"));
    }

    [Fact]
    public async Task TC39_The_name_in_the_list_opens_the_details_and_back_returns_to_the_same_place()
    {
        var name = MigratedDatabase.Unique("نافورة");
        var asset = await AddAsync(name: name);
        var viewer = await ViewerAsync();
        var list = "/assets?q=" + Uri.EscapeDataString(name) + "&status=1";

        var row = RowPattern().Matches(await viewer.GetPageAsync(list)).Single().Value;

        var open = WebUtility.HtmlDecode(LinkPattern().Match(row).Groups[1].Value);
        Assert.StartsWith($"/assets/{asset.AssetNumber}?", open);
        Assert.Contains($">{name}</a>", row);
        // "Show on the map" in the row names its asset, because it is an icon only (AX-6).
        Assert.Matches($"<a href=\"/assets\\?[^\"]*show={asset.AssetNumber}#asset-map\"[^>]*aria-label=\"إظهار الأصل {asset.AssetNumber} على الخريطة\"", row);

        var details = WebUtility.HtmlDecode(await viewer.GetPageAsync(open));
        var back = BackPattern().Match(details).Groups[1].Value;
        Assert.Contains(name, await viewer.GetPageAsync(back));
        Assert.Equal(new Uri(viewer.BaseAddress!, list), new Uri(viewer.BaseAddress!, back));
        // The way to the map keeps the same result too.
        Assert.Contains($"href=\"{back}&show={asset.AssetNumber}#asset-map\"", details);
    }

    [Theory]
    [InlineData("?q=x&page=3", "/assets?q=x&page=3")]
    [InlineData("?page=1", "/assets")]
    [InlineData("?page=-5&show=9&evil=//example.org", "/assets")] // only what the list knows
    [InlineData("", "/assets")]
    public async Task TC39_Back_keeps_the_filter_and_the_page_only(string query, string back)
    {
        var asset = await AddAsync();

        var html = WebUtility.HtmlDecode(await (await ViewerAsync()).GetPageAsync($"/assets/{asset.AssetNumber}{query}"));

        Assert.Equal(back, BackPattern().Match(html).Groups[1].Value);
    }

    [Fact]
    public async Task TC39_The_place_of_the_asset_is_on_its_own_map()
    {
        var asset = await AddAsync(status: AssetStatus.OutOfService);

        var html = await (await ViewerAsync()).GetPageAsync($"/assets/{asset.AssetNumber}");

        Assert.Contains("data-longitude=\"46.6753\" data-latitude=\"24.7136\" data-status=\"3\"", html);
        Assert.Contains($"role=\"region\" aria-label=\"موقع الأصل {asset.AssetNumber} على الخريطة\"", html);
    }

    [Theory]
    [InlineData("deleted")]
    [InlineData("unknown")]
    [InlineData("not a number")]
    public async Task TC39_A_deleted_or_unknown_asset_is_not_found_and_the_page_says_what_to_do(string which)
    {
        var asset = await AddAsync(name: "أصل محذوف", photo: "a.png");
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.Id == asset.Id, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });
        var address = which switch { "deleted" => $"/assets/{asset.AssetNumber}", "unknown" => "/assets/999999999", _ => "/assets/abc" };

        using var response = await (await ViewerAsync()).GetAsync(address, Cancel);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.DoesNotContain("أصل محذوف", html);
        if (which != "not a number") // not an address of this page
        {
            Assert.Contains("لم يُعثر على هذا الأصل", html);
            Assert.Contains("<a href=\"/assets\"", html);
        }
    }

    [Fact]
    public async Task TC39_Guests_are_sent_to_sign_in_and_administrators_see_the_same_details()
    {
        var asset = await AddAsync();
        using var guest = await data.App.Browser().GetAsync($"/assets/{asset.AssetNumber}", Cancel);
        guest.AssertSentToSignIn();

        var administrator = await data.App.SignedInAsync(UserRole.Administrator);

        Assert.Contains("طريق الملك فهد 14", await administrator.GetPageAsync($"/assets/{asset.AssetNumber}"));
    }

    /// <summary>BR-1. The administrator's own actions come with their pages: edit in T-14, delete in T-15.</summary>
    [Fact]
    public async Task TC39_BR1_A_viewer_sees_no_edit_or_delete()
    {
        var asset = await AddAsync();

        var html = await (await ViewerAsync()).GetPageAsync($"/assets/{asset.AssetNumber}");

        Assert.DoesNotContain($"/assets/{asset.AssetNumber}/edit", html);
        Assert.DoesNotContain($"/assets/{asset.AssetNumber}/delete", html);
        Assert.DoesNotContain("nds-hgi-edit-02", html);
        Assert.DoesNotContain("nds-hgi-delete-02", html);
    }

    private Task<HttpClient> ViewerAsync() => data.App.SignedInAsync(UserRole.Viewer);

    private readonly Dictionary<long, Category> _categories = [];

    private Category CategoryOf(Asset asset) => _categories[asset.Id];

    private async Task<Asset> AddAsync(string name = Name, string? notes = null, string? photo = null, AssetStatus status = AssetStatus.Good)
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id, name);
        (asset.Notes, asset.PhotoFile, asset.Status) = (notes, photo, status);
        await data.SaveAsync(asset);
        await data.QueryAsync(db => db.Database.ExecuteSqlAsync($"UPDATE assets SET registered_at = '2026-11-11T21:30:00Z' WHERE id = {asset.Id}", Cancel));
        _categories[asset.Id] = category;
        return asset;
    }

    private static Task<string> PrototypeAsync(string screen) =>
        File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", screen), Cancel);

    /// <summary>The visible text of each value.</summary>
    private static List<string> Values(string list) =>
        [.. ValuePattern().Matches(list).Select(m => Regex.Replace(m.Groups[1].Value, "<[^>]+>", "").Replace("&#xA;", "\n").Trim())];

    [GeneratedRegex("<dt><span class=\"nds-label\">([^<]*)</span></dt>")]
    private static partial Regex TermPattern();

    [GeneratedRegex("<dd[^>]*>(.*?)</dd>", RegexOptions.Singleline)]
    private static partial Regex ValuePattern();

    [GeneratedRegex("<tr>\\s*<td>.*?</tr>", RegexOptions.Singleline)]
    private static partial Regex RowPattern();

    [GeneratedRegex("<td><a href=\"([^\"]+)\"")]
    private static partial Regex LinkPattern();

    [GeneratedRegex("<a href=\"([^\"]*)\" class=\"nds-btn nds-secondary-outline nds-prev\"")]
    private static partial Regex BackPattern();
}
