using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Features.Dashboard;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Time;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-62 — An administrator edits an asset and updates its status (T-14; F-05.AC-01 to AC-04, AC-08, AC-09, AC-11, AC-13, AC-14; BR-2, BR-6, BR-12, BR-13). See docs/06-testing/TC-62-edit-asset.md.</summary>
[Trait("TC", "TC-62")]
public sealed class EditAssetTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task TC62_The_details_and_the_list_lead_to_the_edit_page_and_keep_the_place_in_the_list()
    {
        var asset = await EditForm.AddAsync(data);
        var place = $"?q={asset.AssetNumber}&amp;status=1";
        var address = $"href=\"/assets/{asset.AssetNumber}/edit{place}\"";

        var details = await _admin.GetPageAsync($"/assets/{asset.AssetNumber}?q={asset.AssetNumber}&status=1");
        var list = await _admin.GetPageAsync($"/assets?q={asset.AssetNumber}&status=1");

        Assert.Matches($"<a {Regex.Escape(address)} class=\"nds-btn nds-primary\">\\s*<i class=\"nds-icon nds-hgi-edit-02\"", details);
        Assert.True(details.IndexOf(address, StringComparison.Ordinal) < details.IndexOf($"data-modal-target=\"delete-{asset.AssetNumber}\"", StringComparison.Ordinal)); // F-08.AC-08
        var row = Regex.Match(list, $"<a {Regex.Escape(address)}[^>]*>").Value;
        Assert.Contains($"aria-label=\"تعديل الأصل {asset.AssetNumber}\"", row); // an icon only, so its name says which asset
    }

    [Fact]
    public async Task TC62_The_form_has_the_parts_of_the_prototype()
    {
        var asset = await EditForm.AddAsync(data);
        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "asset-edit.html"), Cancel);

        var html = await _admin.GetPageAsync(EditForm.AddressOf(asset.AssetNumber));

        foreach (var (opening, tag) in new[]
        {
            ("<section class=\"nds-hero-section", "section"),
            ("<div class=\"nds-flex nds-col-sm\"", "div"), // the number and the date
            ("<fieldset class=\"nds-form-group nds-radio-group\"", "fieldset"),
            ("<div class=\"nds-form-container nds-textarea\"", "div"),
            ("<div class=\"nds-form-actions\"", "div"),
        })
        {
            Assert.Equal(Parts(prototype, opening, tag), Parts(html, opening, tag));
        }

        Assert.Contains($"تعديل الأصل {asset.AssetNumber}</h1>", html);
        Assert.Contains("انقل الموقع إلى مركز الخريطة", html);
        Assert.Contains("حفظ التعديلات", html);
        Assert.Matches($"<a href=\"/assets/{asset.AssetNumber}\" class=\"nds-btn nds-secondary-outline\">\\s*<span class=\"nds-label\">إلغاء", html);
        var form = MarkupSkeleton.Element(html, "<form class=\"nds-form\"", "form");
        Assert.All(Regex.Matches(form, "<label for=\"([^\"]+)\""), label => Assert.Contains($"id=\"{label.Groups[1].Value}\"", form)); // AX-6
    }

    [Fact]
    public async Task TC62_The_form_holds_the_saved_values_and_the_number_and_date_are_read_only()
    {
        var asset = await EditForm.AddAsync(data, a =>
        {
            (a.Name, a.Status, a.Notes) = ("نافورة <1>", AssetStatus.NeedsMaintenance, "سطر\nLine <b>");
            a.Location = MigratedDatabase.PointAt(46.67531234567891, 24.71361234567891);
        });

        var form = await EditForm.OpenAsync(_admin, asset.AssetNumber);
        var html = await _admin.GetPageAsync(form.Page);

        Assert.Equal((asset.Name, "2", asset.Notes, asset.CategoryId), (form.Name, form.Status, form.Notes!.ReplaceLineEndings("\n"), form.CategoryId));
        // Every digit, or an edit of the name alone would move the asset a little.
        Assert.Equal((asset.Location.Y, asset.Location.X), (double.Parse(form.Lat!, CultureInfo.InvariantCulture), double.Parse(form.Lng!, CultureInfo.InvariantCulture)));
        Assert.Matches($"<input type=\"text\" id=\"asset-number\" class=\"nds-input\" value=\"{asset.AssetNumber}\" readonly>", html);
        Assert.Matches($"<input type=\"text\" id=\"asset-date\" class=\"nds-input\" value=\"{SaudiDate.Format(asset.RegisteredAt)}\" readonly>", html);
        Assert.Contains("(داخل المملكة).", html);
    }

    /// <summary>F-05.AC-02, AC-08, AC-09, on every page that shows an asset.</summary>
    [Fact]
    public async Task TC62_After_the_save_the_details_the_list_the_map_and_the_dashboard_show_the_new_values()
    {
        var asset = await EditForm.AddAsync(data);
        var other = MigratedDatabase.NewCategory();
        await data.SaveAsync(other);
        var name = MigratedDatabase.Unique("مقعد");
        var form = await EditForm.OpenAsync(_admin, asset.AssetNumber);

        await (form with { Name = name, Category = $"{other.Id}", Status = "2", Lat = "21.500000", Lng = "39.200000", Notes = "ملاحظة\r\nجديدة" }).SaveEditAsync(_admin);

        var details = await _admin.GetPageAsync($"/assets/{asset.AssetNumber}");
        Assert.Contains($"حُفظت تعديلات الأصل {asset.AssetNumber}.", MarkupSkeleton.Element(details, "<div class=\"nds-alert", "div"));
        Assert.All(new[] { $"<bdi>{name}</bdi>", other.NameAr, "يحتاج إلى صيانة", "<bdi>ملاحظة\nجديدة</bdi>", "data-longitude=\"39.2\" data-latitude=\"21.5\"" },
            text => Assert.Contains(text, WebUtility.HtmlDecode(details)));
        Assert.DoesNotContain("حُفظت تعديلات", await _admin.GetPageAsync($"/assets/{asset.AssetNumber}")); // once
        var filter = $"?q={Uri.EscapeDataString(name)}&category={other.Id}&status=2";
        Assert.Contains($">{name}</a>", await _admin.GetPageAsync("/assets" + filter));
        Assert.DoesNotContain($"/assets/{asset.AssetNumber}", await _admin.GetPageAsync("/assets?q=" + Uri.EscapeDataString(asset.Name)));
        Assert.Contains($"[39.2,21.5]}},\"properties\":{{\"n\":{asset.AssetNumber},\"s\":2}}", await _admin.GetPageAsync("/api/assets/points" + filter));
        Assert.Contains((other.NameAr, 1), DashboardView.Read(await _admin.GetPageAsync("/")).Categories);
    }

    /// <summary>The route holds the number. A field or a query value with the same name must not lead to another asset.</summary>
    [Fact]
    public async Task TC62_BR2_BR13_A_crafted_request_cannot_change_the_number_the_date_or_another_asset()
    {
        var victim = await EditForm.AddAsync(data);
        var asset = await EditForm.AddAsync(data);
        var form = await EditForm.OpenAsync(_admin, asset.AssetNumber);
        var number = victim.AssetNumber.ToString(CultureInfo.InvariantCulture);
        (string, string)[] crafted =
        [
            ("number", number), ("assetNumber", "7"), ("asset.assetNumber", "7"), ("id", $"{victim.Id}"), ("registeredAt", "2001-01-01"),
            ("asset.registeredAt", "2001-01-01"), ("asset-number", "7"), ("asset-date", "01/01/2001"), ("isDeleted", "true"), ("isSynthetic", "true"),
        ];

        using var response = await (form with { Page = form.Page + $"?number={number}", Name = "اسم جديد", More = [.. form.More, .. crafted] }).PostAsync(_admin);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var row = await data.QueryAsync(db => db.Assets.AsNoTracking().SingleAsync(a => a.Id == asset.Id, Cancel));
        Assert.Equal(("اسم جديد", asset.AssetNumber, asset.RegisteredAt, false, false), (row.Name, row.AssetNumber, row.RegisteredAt, row.IsDeleted, row.IsSynthetic));
        await EditForm.AssertUnchangedAsync(data, victim);
    }

    /// <summary>BR-6: "Out of service" is a status, not a delete.</summary>
    [Fact]
    public async Task TC62_BR6_Out_of_service_stays_active_listed_and_counted()
    {
        var asset = await EditForm.AddAsync(data);
        var before = DashboardView.Read(await _admin.GetPageAsync("/"));

        await ((await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Status = "3" }).SaveEditAsync(_admin);

        var after = DashboardView.Read(await _admin.GetPageAsync("/"));
        Assert.Equal((before.Total, before.TableTotal), (after.Total, after.TableTotal));
        Assert.Equal(before.Categories, after.Categories);
        Assert.Equal(before.Statuses.Select(s => s.Count).Zip([-1, 0, 1], (count, change) => count + change), after.Statuses.Select(s => s.Count));
        Assert.Contains("خارج الخدمة", MarkupSkeleton.Element(await _admin.GetPageAsync($"/assets?q={asset.AssetNumber}"), "<tbody", "tbody"));
        Assert.Contains($"\"n\":{asset.AssetNumber},\"s\":3", await _admin.GetPageAsync($"/api/assets/points?q={asset.AssetNumber}"));
    }

    [Theory]
    [InlineData("name", "  ", "asset-name", "أدخل اسم الأصل")]
    [InlineData("name", "101", "asset-name", "100")]
    [InlineData("category", "", "asset-category", "اختر تصنيف الأصل")]
    [InlineData("category", "999999", "asset-category", "لم يعد موجوداً")]
    [InlineData("status", null, "asset-status", "اختر حالة الأصل")]
    [InlineData("status", "9", "asset-status", "اختر حالة الأصل")]
    [InlineData("location", "", "asset-location", "حدد الموقع على الخريطة")]
    [InlineData("notes", "1001", "asset-notes", "1,000")]
    public async Task TC62_BR12_A_missing_or_wrong_value_is_explained_at_its_field_and_nothing_changes(string field, string? value, string id, string message)
    {
        value = value switch { "101" => new string('م', 101), "1001" => new string('ن', 1001), _ => value };
        var asset = await EditForm.AddAsync(data);
        // The filter of the list is in the address, with the same names as fields. It must never fill a missing one.
        var correct = await EditForm.OpenAsync(_admin, asset.AssetNumber, $"?category={asset.CategoryId}&status=1");
        var form = field switch
        {
            "name" => correct with { Name = value },
            "category" => correct with { Category = value },
            "status" => correct with { Status = value },
            "location" => correct with { Lat = value },
            _ => correct with { Notes = value },
        };

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains(message, MarkupSkeleton.Element(html, $"<span class=\"nds-feedback-message\" id=\"{id}-error\"", "span"));
        Assert.Contains("لم تُحفظ التعديلات. أكمل الحقول التالية:", html);
        Assert.Contains($"<a href=\"#{id}\">", html);
        Assert.Contains($"id=\"asset-number\" class=\"nds-input\" value=\"{asset.AssetNumber}\"", html);
        await EditForm.AssertUnchangedAsync(data, asset);
    }

    [Fact]
    public async Task TC62_Cancel_the_breadcrumb_and_the_save_keep_the_place_in_the_list()
    {
        var asset = await EditForm.AddAsync(data);
        var query = $"?q={asset.AssetNumber}&status=1";

        var form = await EditForm.OpenAsync(_admin, asset.AssetNumber, query);
        var html = await _admin.GetPageAsync(form.Page);

        Assert.Equal(2, html.Split($"<a href=\"/assets/{asset.AssetNumber}{query.Replace("&", "&amp;")}\"").Length - 1);
        Assert.Contains($"<a href=\"/assets{query.Replace("&", "&amp;")}\"", html);
        await form.SaveEditAsync(_admin); // goes to the details with the same query
    }

    [Fact]
    public async Task TC62_In_English_the_page_and_the_messages_are_English()
    {
        var asset = await EditForm.AddAsync(data, a => (a.Name, a.PhotoFile) = ("Pole", "a.png"));
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", "en"), ("returnUrl", "/"))).Dispose();

        var form = await EditForm.OpenAsync(_admin, asset.AssetNumber);
        var html = await _admin.GetPageAsync(form.Page);

        Assert.All(new[] { $"Edit asset {asset.AssetNumber}</h1>", "Save changes", "Move location to map centre", "Set by the system; cannot be changed.", "Replace photo", "Current photo" }, text => Assert.Contains(text, html));
        var content = MarkupSkeleton.Element(html, "<form class=\"nds-form\"", "form");
        Assert.DoesNotMatch("[\u0600-\u06FF]", content);
        Assert.DoesNotMatch(@">\s*(Register|Edit|Asset|Assets|Nearby)\.[A-Z]", html); // a missing text shows its key
        using var refused = await (form with { Name = "" }).PostAsync(_admin);
        Assert.Contains("The changes were not saved. Complete these fields:", await refused.Content.ReadAsStringAsync(Cancel));
        await form.SaveEditAsync(_admin);
        Assert.Contains($"The changes to asset {asset.AssetNumber} were saved.", await _admin.GetPageAsync($"/assets/{asset.AssetNumber}"));
    }

    /// <summary>The prototype names the statuses with words; the app uses the stored numbers.</summary>
    private static IEnumerable<string> Parts(string html, string opening, string tag) =>
        MarkupSkeleton.Of(MarkupSkeleton.Element(html, opening, tag)).Select(t => Regex.Replace(t, " id=\"(status-[^\"]*|asset-status)\"", ""));
}
