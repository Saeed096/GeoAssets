using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Time;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-44 — The registration form and its checks (T-12; F-04.AC-01 to AC-05, AC-07, AC-14, AC-18, AC-21, AC-22; BR-12). See docs/06-testing/TC-44-register-form.md.</summary>
[Trait("TC", "TC-44")]
public sealed partial class RegisterAssetTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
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
    public async Task TC44_The_form_has_the_parts_of_the_prototype()
    {
        await RegisterForm.NewAsync(data);
        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "asset-register.html"), Cancel);

        var html = await _admin.GetPageAsync(RegisterForm.Address);

        foreach (var (opening, tag) in new[]
        {
            ("<section class=\"nds-hero-section", "section"),
            ("<fieldset class=\"nds-form-group nds-radio-group\"", "fieldset"),
            ("<div class=\"nds-form-container nds-textarea\"", "div"),
            ("<div class=\"nds-form-actions\"", "div"),
        })
        {
            Assert.Equal(MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, opening, tag)).Select(WithoutStatusId), MarkupSkeleton.Of(MarkupSkeleton.Element(html, opening, tag)).Select(WithoutStatusId));
        }

        Assert.Contains("role=\"region\" aria-label=\"خريطة اختيار الموقع\"", html);
        Assert.Contains("ضع الموقع في مركز الخريطة", html);
        Assert.Contains("لم يُحدَّد الموقع بعد.", html);
        Assert.Contains("enctype=\"multipart/form-data\"", html);
        // AX-6: each label belongs to a field, and the four mandatory fields say so.
        Assert.All(LabelPattern().Matches(html), label => Assert.Contains($"id=\"{label.Groups[1].Value}\"", html));
        Assert.Equal(4, MarkupSkeleton.Element(html, "<form class=\"nds-form\"", "form").Split("data-required").Length - 1);
    }

    /// <summary>BUG-10 (F-12.AC-07): NDS lays the invisible file field over the button, so only the button takes the keyboard, and the mistake leads to it.</summary>
    [Fact, Trait("TC", "TC-73")]
    public async Task TC73_The_photo_has_one_keyboard_stop_and_its_mistake_leads_there()
    {
        using var response = await ((await RegisterForm.NewAsync(data)) with { Photo = [1, 2, 3] }).PostAsync(_admin);
        var html = await response.Content.ReadAsStringAsync(Cancel);

        var field = InputPattern().Matches(html).Single(m => m.Value.Contains("id=\"asset-photo\"")).Value;
        Assert.Contains("tabindex=\"-1\"", field);
        Assert.Contains("aria-hidden=\"true\"", field);
        var button = MarkupSkeleton.Element(html, "<button type=\"button\" class=\"nds-btn nds-neutral nds-md nds-upload-browse\"", "button");
        Assert.Contains("id=\"photo-choose\"", button);
        Assert.Contains("aria-describedby=\"photo-hint asset-photo-error\"", button);
        Assert.Contains("id=\"photo-hint\"", html);
        Assert.Contains("href=\"#photo-choose\"", html);
    }

    /// <summary>BUG-15, BUG-17 (F-12.AC-08): NDS calls a filter panel without a role a menu, and a scrolling table is a region named by its caption.</summary>
    [Fact, Trait("TC", "TC-74")]
    public async Task TC74_The_filter_is_a_named_group_and_the_users_table_shares_no_name()
    {
        Assert.Contains("id=\"asset-filter-menu\" role=\"group\" aria-label=\"تصفية\"", await _admin.GetPageAsync("/assets"));
        Assert.DoesNotContain("aria-labelledby=\"users-title\"", await _admin.GetPageAsync("/users"));
    }

    /// <summary>F-04.AC-11, AC-12, AC-13: nobody types a coordinate, a number or a date.</summary>
    [Fact]
    public async Task TC44_There_is_no_field_for_coordinates_number_or_date()
    {
        var form = MarkupSkeleton.Element(await _admin.GetPageAsync(RegisterForm.Address), "<form class=\"nds-form\"", "form");

        var names = InputPattern().Matches(form).Select(m => m.Value).Where(i => !i.Contains("type=\"hidden\"")).Select(i => NamePattern().Match(i).Groups[1].Value).Where(n => n != "").Distinct();

        Assert.Equal(["name", "status", "photo", "notes"], names);
    }

    /// <summary>A new system has no category, so the form says what to do first.</summary>
    [Fact]
    public async Task TC44_Without_categories_the_form_leads_to_them()
    {
        await data.QueryAsync(async db =>
        {
            await db.Assets.IgnoreQueryFilters().ExecuteDeleteAsync(Cancel);
            return await db.Categories.ExecuteDeleteAsync(Cancel);
        });

        Assert.Contains("<a href=\"/categories\">أضف أول تصنيف</a>", await _admin.GetPageAsync(RegisterForm.Address));
    }

    [Fact]
    public async Task TC44_The_categories_are_in_the_order_of_the_language()
    {
        foreach (var (arabic, english) in new[] { ("نوافير", "Bridges"), ("أعمدة", "Zebra crossings"), ("إشارات", "apple stands") })
        {
            await data.SaveAsync(new Category { NameAr = arabic, NameEn = english });
        }

        string[] arabicNames = ["إشارات", "أعمدة", "نوافير"], englishNames = ["apple stands", "Bridges", "Zebra crossings"];
        Assert.Equal(arabicNames, OptionsIn(await _admin.GetPageAsync(RegisterForm.Address)).Where(arabicNames.Contains));
        await SwitchToEnglishAsync();
        Assert.Equal(englishNames, OptionsIn(await _admin.GetPageAsync(RegisterForm.Address)).Where(englishNames.Contains));
    }

    [Fact]
    public async Task TC44_A_correct_form_is_saved_and_the_details_show_the_number_and_the_date()
    {
        var form = (await RegisterForm.NewAsync(data)) with { Status = "3", Notes = "سطر أول\r\nLine 2" };

        var number = await form.SaveAsync(_admin);

        var asset = await RegisterForm.FindAsync(data, number);
        Assert.NotNull(asset);
        Assert.Equal(("عمود إنارة", form.CategoryId, AssetStatus.OutOfService, "سطر أول\nLine 2"), (asset.Name, asset.CategoryId, asset.Status, asset.Notes));
        Assert.Equal((46.6753, 24.7136), (asset.Location.X, asset.Location.Y));
        Assert.Null(asset.PhotoFile);
        Assert.False(asset.IsSynthetic);
        var alert = AlertIn(await _admin.GetPageAsync($"/assets/{number}"));
        Assert.Contains("role=\"status\"", alert);
        Assert.Contains($"حُفظ الأصل. رقم الأصل {number}، وتاريخ تسجيله {SaudiDate.Format(asset.RegisteredAt)}.", alert);
        Assert.DoesNotContain("حُفظ الأصل", await _admin.GetPageAsync($"/assets/{number}")); // once
    }

    /// <summary>F-04.AC-14 without the dashboard, which comes with T-16.</summary>
    [Fact]
    public async Task TC44_The_new_asset_is_in_the_list_and_on_the_map()
    {
        var name = MigratedDatabase.Unique("نافورة");
        var number = await ((await RegisterForm.NewAsync(data)) with { Name = name }).SaveAsync(_admin);
        var filter = "?q=" + Uri.EscapeDataString(name);

        Assert.Contains($">{name}</a>", await _admin.GetPageAsync("/assets" + filter));
        Assert.Contains($"\"n\":{number}", await _admin.GetPageAsync("/api/assets/points" + filter));
    }

    [Theory]
    [InlineData("name", null, "asset-name", "أدخل اسم الأصل")]
    [InlineData("name", "", "asset-name", "أدخل اسم الأصل")]
    [InlineData("name", "   ", "asset-name", "أدخل اسم الأصل")]
    [InlineData("name", "101", "asset-name", "100")]
    [InlineData("category", null, "asset-category", "اختر تصنيف الأصل")]
    [InlineData("category", "", "asset-category", "اختر تصنيف الأصل")]
    [InlineData("category", "abc", "asset-category", "اختر تصنيف الأصل")]
    [InlineData("category", "999999", "asset-category", "لم يعد موجوداً")]
    [InlineData("status", null, "asset-status", "اختر حالة الأصل")]
    [InlineData("status", "9", "asset-status", "اختر حالة الأصل")]
    [InlineData("lat", null, "asset-location", "حدد الموقع على الخريطة")]
    [InlineData("lng", "", "asset-location", "حدد الموقع على الخريطة")]
    [InlineData("notes", "1001", "asset-notes", "1,000")]
    public async Task TC44_BR12_A_missing_or_wrong_value_is_explained_at_its_field_and_nothing_is_saved(string field, string? value, string id, string message)
    {
        value = value switch { "101" => new string('م', 101), "1001" => new string('ن', 1001), _ => value };
        var correct = await RegisterForm.NewAsync(data);
        var form = field switch
        {
            "name" => correct with { Name = value },
            "category" => correct with { Category = value },
            "status" => correct with { Status = value },
            "lat" => correct with { Lat = value },
            "lng" => correct with { Lng = value },
            _ => correct with { Notes = value },
        };

        using var response = await form.PostAsync(_admin);

        var html = await RefusedAsync(response, correct);
        Assert.Contains(message, ErrorOf(html, id));
        Assert.Single(ErrorPattern().Matches(html));
        // The summary leads to the field.
        Assert.Contains($"href=\"#{id}\"", AlertIn(html));
    }

    [Fact]
    public async Task TC44_BR12_An_empty_form_names_each_mandatory_field()
    {
        var correct = await RegisterForm.NewAsync(data);

        using var response = await (correct with { Name = "", Category = "", Status = null, Lat = "", Lng = "" }).PostAsync(_admin);

        var html = await RefusedAsync(response, correct);
        Assert.Equal(["اسم الأصل", "التصنيف", "الحالة", "الموقع: حدده على الخريطة"], SummaryPattern().Matches(AlertIn(html)).Select(m => m.Groups[1].Value));
        Assert.Equal(4, ErrorPattern().Count(html));
    }

    [Fact]
    public async Task TC44_A_refused_form_keeps_what_was_entered_and_asks_for_the_photo_again()
    {
        var correct = await RegisterForm.NewAsync(data);

        using var response = await (correct with { Name = "", Status = "2", Notes = "ملاحظة <b>", Photo = [0xFF, 0xD8, 0xFF] }).PostAsync(_admin);

        var html = await RefusedAsync(response, correct);
        Assert.Contains($"name=\"category\" class=\"nds-select-value\" value=\"{correct.CategoryId}\"", html);
        Assert.Matches("id=\"status-2\"[^>]* checked", html);
        Assert.Matches("name=\"lat\"[^>]* value=\"24.713600\"", html);
        Assert.Matches("name=\"lng\"[^>]* value=\"46.675300\"", html);
        Assert.Contains("ملاحظة &lt;b&gt;</textarea>", html);
        Assert.Contains("اختر الصورة مرة أخرى", ErrorOf(html, "asset-photo"));
    }

    /// <summary>A browser counts a new line as one letter but sends two, so a note that fits in the field must fit here.</summary>
    [Fact]
    public async Task TC44_The_longest_allowed_texts_are_saved()
    {
        var notes = string.Concat(Enumerable.Repeat("سطر\n", 250));
        var form = (await RegisterForm.NewAsync(data)) with { Name = new string('م', 100), Notes = notes.Replace("\n", "\r\n") };

        var asset = await RegisterForm.FindAsync(data, await form.SaveAsync(_admin));

        Assert.Equal((100, notes), (asset!.Name.Length, asset.Notes));
    }

    /// <summary>F-04.AC-02 and AC-07.</summary>
    [Fact]
    public async Task TC44_A_text_is_kept_exactly_as_entered_and_a_name_may_repeat()
    {
        const string name = " عمـود  Pole <1> & \"أ\" ";
        var form = (await RegisterForm.NewAsync(data)) with { Name = name, Notes = "  <script>x</script> إ " };

        var first = await form.SaveAsync(_admin);
        var second = await form.Anyway().SaveAsync(_admin);

        Assert.NotEqual(first, second);
        var asset = await RegisterForm.FindAsync(data, second);
        Assert.Equal((name, "  <script>x</script> إ "), (asset!.Name, asset.Notes));
        Assert.Contains("&lt;script&gt;x&lt;/script&gt; إ ", await _admin.GetPageAsync($"/assets/{second}"));
    }

    /// <summary>T-09: another administrator deletes the category between the check and the save.</summary>
    [Fact]
    public async Task TC44_A_category_deleted_during_the_save_gives_the_same_message()
    {
        var form = await RegisterForm.NewAsync(data);
        var page = await _admin.GetPageAsync(RegisterForm.Address);

        using var response = await data.QueryAsync(db => db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(Cancel);
            await db.Categories.Where(c => c.Id == form.CategoryId).ExecuteDeleteAsync(Cancel);
            var pending = form.PostAsync(_admin, page);
            while (await data.QueryAsync(other => other.Database.SqlQuery<int>(
                $"SELECT count(*)::int AS \"Value\" FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'").SingleAsync(Cancel)) == 0)
            {
                Assert.False(pending.IsCompleted, "the save did not wait for the delete");
                await Task.Delay(20, Cancel);
            }

            await transaction.CommitAsync(Cancel);
            return await pending;
        }));

        Assert.Contains("لم يعد موجوداً", ErrorOf(await RefusedAsync(response, form), "asset-category"));
    }

    [Fact]
    public async Task TC44_In_English_the_form_its_errors_and_the_message_are_English()
    {
        var form = await RegisterForm.NewAsync(data);
        await SwitchToEnglishAsync();
        var pages = new List<string> { await _admin.GetPageAsync(RegisterForm.Address) };
        foreach (var wrong in new[]
        {
            new RegisterForm(0) { Name = "", Category = "", Status = null, Lat = "", Photo = [1, 2, 3] },
            form with { Name = new string('m', 101), Notes = new string('n', 1001), Category = "999999", Lat = "0", Lng = "0" },
            form with { Name = "Pole", Photo = [0xFF, 0xD8, 0xFF, 0] },
            form with { Name = "", Photo = [0xFF, 0xD8, 0xFF, 0] },
        })
        {
            using var refused = await wrong.PostAsync(_admin);
            pages.Add(await refused.Content.ReadAsStringAsync(Cancel));
        }

        var number = await (form with { Name = "Pole" }).SaveAsync(_admin);
        pages.Add(await _admin.GetPageAsync($"/assets/{number}"));

        Assert.Contains($"Asset saved. Asset number {number}, registered on ", pages[^1]);
        foreach (var html in pages)
        {
            var main = html[html.IndexOf("id=\"main-content\"", StringComparison.Ordinal)..];
            Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", html);
            Assert.DoesNotMatch("[\u0600-\u06FF]", main);
            Assert.DoesNotMatch(@"(Register|Asset|Assets|AssetStatus|Map|Validation)\.[A-Z]", main); // a missing text shows its key
        }
    }

    private async Task SwitchToEnglishAsync() =>
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", "en"), ("returnUrl", "/"))).Dispose();

    /// <summary>The form came back, and no asset is in the category of the test.</summary>
    private async Task<string> RefusedAsync(HttpResponseMessage response, RegisterForm form)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.CategoryId == form.CategoryId, Cancel)));
        return await response.Content.ReadAsStringAsync(Cancel);
    }

    private static string ErrorOf(string html, string id) => MarkupSkeleton.Element(html, $"<span class=\"nds-feedback-message\" id=\"{id}-error\"", "span");

    private static string AlertIn(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-alert", "div");

    private static IEnumerable<string> OptionsIn(string html) => OptionPattern().Matches(html).Select(m => m.Groups[1].Value);

    /// <summary>The prototype names the radios by meaning, the page by value; the group has an id for the links of the summary.</summary>
    private static string WithoutStatusId(string tag) => Regex.Replace(tag, " id=\"(status-[^\"]*|asset-status)\"", "");

    [GeneratedRegex("<label for=\"([^\"]+)\"")]
    private static partial Regex LabelPattern();

    [GeneratedRegex("<(input|textarea|select)[^>]*>")]
    private static partial Regex InputPattern();

    [GeneratedRegex(" name=\"([^\"]*)\"")]
    private static partial Regex NamePattern();

    [GeneratedRegex("nds-select-option\"[^>]*>\\s*<span class=\"nds-option-text\"><span class=\"nds-label\">([^<]*)<")]
    private static partial Regex OptionPattern();

    [GeneratedRegex("nds-feedback-message\" id=\"[^\"]*-error\"")]
    private static partial Regex ErrorPattern();

    [GeneratedRegex("<li><a href=\"#[^\"]*\">([^<]*)</a></li>")]
    private static partial Regex SummaryPattern();
}
