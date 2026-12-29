using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-51 — The nearby warning when an asset is registered (T-13; F-07.AC-01, AC-03 to AC-06, AC-08, AC-10, AC-11; F-04.AC-15). The live check is never called here: the save alone must warn. See docs/06-testing/TC-51-nearby-warning-on-save.md.</summary>
[Trait("TC", "TC-51")]
public sealed partial class NearbyWarningTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private readonly string _photos = Directory.CreateTempSubdirectory("geoassets-t13-").FullName;

    private const string Dialog = "<dialog id=\"nearby-modal\"";

    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.WithWebHostBuilder(builder => builder.UseSetting("Photos:Folder", _photos)).SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        Directory.Delete(_photos, recursive: true);
        return ValueTask.CompletedTask;
    }

    [Theory]
    [InlineData(9.9)]
    [InlineData(10)]
    public async Task TC51_BR4_An_asset_within_10_m_warns_and_nothing_is_saved(double metres)
    {
        var (form, near) = await FormNearAsync(metres);

        using var response = await form.PostAsync(_admin);

        var warning = await WarningAsync(response, form);
        Assert.Contains($"<td>{near}</td>", warning);
    }

    [Fact]
    public async Task TC51_BR4_An_asset_at_10_1_m_does_not_warn()
    {
        var (form, _) = await FormNearAsync(10.1);

        await form.SaveAsync(_admin);
    }

    [Fact]
    public async Task TC51_BR4_BR5_Another_category_and_a_deleted_asset_do_not_warn()
    {
        var (form, deleted) = await FormNearAsync(1);
        await NearbyAsset.AddAsync(data, (await RegisterForm.NewAsync(data)).CategoryId, 24.7136, 46.6753, 1);
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.AssetNumber == deleted, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });

        await form.SaveAsync(_admin);
    }

    [Fact]
    public async Task TC51_The_warning_has_the_parts_of_the_prototype_and_opens_with_the_page()
    {
        var (form, first) = await FormNearAsync(4);
        var second = await NearbyAsset.AddAsync(data, form.CategoryId, 24.7136, 46.6753, 9.44, name: "Pole <b>", status: AssetStatus.OutOfService);
        var prototype = MarkupSkeleton.Element(
            await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "nearby-warning.html"), Cancel), Dialog, "dialog");

        using var response = await form.PostAsync(_admin);

        var warning = await WarningAsync(response, form, others: 2);
        Assert.Equal(Parts(prototype), Parts(warning));
        Assert.Contains("data-open-on-load", warning);
        Assert.Contains("data-modal-static", warning);
        Assert.Contains("aria-labelledby=\"nearby-modal-title\" aria-describedby=\"nearby-modal-desc\"", warning);
        Assert.Contains("10 أمتار أو أقل: 2", warning);
        var category = await data.QueryAsync(db => db.Categories.SingleAsync(c => c.Id == form.CategoryId, Cancel));
        Assert.Contains($"«{category.NameAr}»", warning);
        var rows = RowPattern().Matches(MarkupSkeleton.Element(warning, "<tbody", "tbody")).Select(m => m.Value).ToArray();
        Assert.Equal(2, rows.Length);
        Assert.All(new[] { $"<td>{first}</td>", "<bdi>عمود إنارة</bdi>", "بحالة جيدة", ">4 م<" }, text => Assert.Contains(text, rows[0]));
        Assert.All(new[] { $"<td>{second}</td>", "<bdi>Pole &lt;b&gt;</bdi>", "خارج الخدمة", ">9.4 م<" }, text => Assert.Contains(text, rows[1]));
    }

    [Fact]
    public async Task TC51_The_form_behind_the_warning_keeps_what_was_entered()
    {
        var (form, _) = await FormNearAsync(4);

        using var response = await (form with { Name = "نافورة <1>", Status = "2", Notes = "ملاحظة" }).PostAsync(_admin);

        await WarningAsync(response, form);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains("value=\"نافورة &lt;1&gt;\"", html);
        Assert.Contains($"name=\"category\" class=\"nds-select-value\" value=\"{form.CategoryId}\"", html);
        Assert.Matches("id=\"status-2\"[^>]* checked", html);
        Assert.Matches("name=\"lat\"[^>]* value=\"24.713600\"", html);
        Assert.Contains("ملاحظة</textarea>", html);
        Assert.DoesNotContain("لم يُحفظ الأصل. أكمل الحقول التالية", html); // nothing is wrong with the form
        Assert.DoesNotContain("id=\"nearby-photo\"", html);
    }

    /// <summary>The page asks before it sends the form, so this happens only when that check could not answer. Then the photo is gone, and both places say so.</summary>
    [Fact]
    public async Task TC51_A_photo_that_the_browser_lost_is_never_lost_silently()
    {
        var (form, _) = await FormNearAsync(4);

        using var response = await (form with { Photo = Picture() }).PostAsync(_admin);

        var warning = await WarningAsync(response, form);
        Assert.Contains("سيُحفظ الأصل بدونها", MarkupSkeleton.Element(warning, "<p class=\"nds-card-description\" id=\"nearby-photo\"", "p"));
        Assert.Contains("id=\"asset-photo-error\"", await response.Content.ReadAsStringAsync(Cancel));
    }

    [Fact]
    public async Task TC51_Save_anyway_saves_with_the_photo_and_asks_for_no_reason()
    {
        var (form, near) = await FormNearAsync(0);

        var number = await (form with { Photo = Picture() }).Anyway().SaveAsync(_admin);

        Assert.NotEqual(near, number);
        Assert.Equal(Path.Combine(_photos, (await RegisterForm.FindAsync(data, number))!.PhotoFile!), Assert.Single(Directory.GetFiles(_photos)));
    }

    [Theory]
    [InlineData("name")]
    [InlineData("status")]
    [InlineData("category")]
    [InlineData("location")]
    [InlineData("photo")]
    public async Task TC51_Save_anyway_skips_no_other_check(string wrong)
    {
        var (form, _) = await FormNearAsync(0);
        form = form.Anyway();
        form = wrong switch
        {
            "name" => form with { Name = "" },
            "status" => form with { Status = "9" },
            "category" => form with { Category = "999999" },
            "location" => form with { Lat = "29.3697", Lng = "47.9783" }, // Kuwait
            _ => form with { Photo = [0xFF, 0xD8, 0xFF, 0] },
        };

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"id=\"asset-{wrong}-error\"", await response.Content.ReadAsStringAsync(Cancel));
        await AssertNothingSavedAsync(form);
    }

    /// <summary>What is wrong comes first; the warning comes when the rest can be saved.</summary>
    [Fact]
    public async Task TC51_A_form_with_a_mistake_shows_the_mistake_not_the_warning()
    {
        var (form, _) = await FormNearAsync(0);

        using var response = await (form with { Name = "" }).PostAsync(_admin);

        var html = await response.Content.ReadAsStringAsync(Cancel);
        Assert.Contains("id=\"asset-name-error\"", html);
        Assert.DoesNotContain("data-open-on-load", html);
    }

    [Fact]
    public async Task TC51_BR1_Save_anyway_gives_a_viewer_and_a_guest_nothing()
    {
        var (form, _) = await FormNearAsync(0);
        form = form.Anyway();
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        var guest = data.App.Browser();

        using var byViewer = await form.PostAsync(viewer, await viewer.GetPageAsync("/"));
        using var byGuest = await form.PostAsync(guest, await guest.GetPageAsync("/sign-in"));

        Assert.Equal("/access-denied", byViewer.PathOf());
        byGuest.AssertSentToSignIn();
        await AssertNothingSavedAsync(form);
    }

    /// <summary>The page fills and opens the same dialog itself, over the form, before anything is sent.</summary>
    [Fact]
    public async Task TC51_The_empty_form_has_the_closed_dialog_and_no_10_m_setting()
    {
        var html = await _admin.GetPageAsync(RegisterForm.Address);

        var dialog = MarkupSkeleton.Element(html, Dialog, "dialog");
        Assert.DoesNotContain("data-open-on-load", dialog);
        Assert.Matches("<button type=\"submit\" form=\"asset-form\" name=\"saveAnyway\" value=\"true\"", dialog);
        Assert.Matches("<div id=\"nearby-live\" hidden>", html);
        Assert.DoesNotMatch("<(input|select)[^>]*(distance|metre|radius)", html);
    }

    [Fact]
    public async Task TC51_In_English_the_warning_is_English()
    {
        var (form, _) = await FormNearAsync(4, "Pole");
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", "en"), ("returnUrl", "/"))).Dispose();

        using var response = await (form with { Name = "Pole", Photo = Picture() }).PostAsync(_admin);

        var warning = await WarningAsync(response, form);
        Assert.Contains("within 10 m: 1", warning);
        Assert.Contains(">4 m<", warning);
        Assert.Contains("Save anyway", warning);
        Assert.Contains("Go back and change", warning);
        Assert.DoesNotMatch("[\u0600-\u06FF]", warning);
        Assert.DoesNotMatch(@"(Nearby|Assets|AssetStatus)\.[A-Z]", warning); // a missing text shows its key
    }

    /// <summary>A correct form at a point, and an asset of the same category at this distance from it.</summary>
    private async Task<(RegisterForm Form, long Near)> FormNearAsync(double metres, string name = "عمود إنارة")
    {
        var form = await RegisterForm.NewAsync(data);
        return (form, await NearbyAsset.AddAsync(data, form.CategoryId, 24.7136, 46.6753, metres, name: name));
    }

    /// <summary>The open dialog. Nothing was saved.</summary>
    private async Task<string> WarningAsync(HttpResponseMessage response, RegisterForm form, int others = 1)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var warning = MarkupSkeleton.Element(await response.Content.ReadAsStringAsync(Cancel), Dialog, "dialog");
        Assert.Contains("data-open-on-load", warning);
        await AssertNothingSavedAsync(form, others);
        Assert.Empty(Directory.GetFiles(_photos));
        return warning;
    }

    /// <summary>The category still has only the assets that were there before.</summary>
    private async Task AssertNothingSavedAsync(RegisterForm form, int others = 1) =>
        Assert.Equal(others, await data.QueryAsync(db => db.Assets.CountAsync(a => a.CategoryId == form.CategoryId, Cancel)));

    private static byte[] Picture()
    {
        using var bitmap = new SKBitmap(20, 20);
        bitmap.Erase(SKColors.Red);
        using var file = bitmap.Encode(SKEncodedImageFormat.Jpeg, 90);
        return file.ToArray();
    }

    /// <summary>The prototype uses links to other screens for the two buttons, and has no template for new rows.</summary>
    private static IEnumerable<string> Parts(string dialog) =>
        MarkupSkeleton.Of(TemplatePattern().Replace(dialog, ""))
            .Where(tag => tag is not ("bdi" or "/bdi"))
            .Select(tag => Regex.Replace(tag, "^(/?)(a|button)\\b", "$1button").Replace(" type=\"submit\"", "").Replace(" type=\"button\"", ""));

    [GeneratedRegex("<template.*?</template>", RegexOptions.Singleline)]
    private static partial Regex TemplatePattern();

    [GeneratedRegex("<tr.*?</tr>", RegexOptions.Singleline)]
    private static partial Regex RowPattern();
}
