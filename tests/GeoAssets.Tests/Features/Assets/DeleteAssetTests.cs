using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-54 — An administrator deletes an asset from its details or the list, after a dialog that names it (T-15; F-06.AC-01, AC-09, AC-11; F-08.AC-08). See docs/06-testing/TC-54-delete-action-and-dialog.md.</summary>
[Trait("TC", "TC-54")]
public sealed partial class DeleteAssetTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    [Theory]
    [InlineData("details")]
    [InlineData("list")]
    public async Task TC54_The_button_opens_a_dialog_that_names_the_asset_and_says_what_will_happen(string page)
    {
        var name = MigratedDatabase.Unique("عمود <b>إنارة</b>");
        var number = await AddAsync(name);
        var encoded = name.Replace("<", "&lt;").Replace(">", "&gt;");

        var html = await _admin.GetPageAsync(AddressOf(page, number, name));

        var button = Regex.Match(html, $"<button [^>]*data-modal-target=\"delete-{number}\"[^>]*>").Value;
        Assert.Contains("type=\"button\"", button);
        Assert.Contains("nds-destructive", button);
        if (page == "list") // an icon only, so its name says which asset (AX-6)
        {
            Assert.Contains($"aria-label=\"حذف الأصل {number}\"", button);
        }

        var dialog = Dialog(html, number);
        Assert.Contains("class=\"nds-modal nds-card nds-stroke nds-sm\"", dialog);
        Assert.Contains($"aria-labelledby=\"delete-{number}-title\" aria-describedby=\"delete-{number}-description\"", dialog);
        Assert.Contains($"id=\"delete-{number}-title\">حذف الأصل {number}؟<", dialog);
        Assert.Contains(
            $"سيُحذف الأصل «<bdi>{encoded}</bdi>» (رقم {number}) من القائمة والخريطة والبحث ولوحة المؤشرات. لا يمكن استرجاعه من النظام، ولن يُعاد استخدام رقمه.",
            dialog);
        Assert.Matches($"<button type=\"submit\" form=\"delete-{number}-form\"[^>]*nds-destructive[^>]*><span class=\"nds-label\">حذف الأصل<", dialog);
        Assert.Matches("<button type=\"button\"[^>]* data-modal-close><span class=\"nds-label\">إلغاء<", dialog);
        Assert.Matches("nds-modal-close[^>]*aria-label=\"إغلاق\"", dialog);
    }

    [Theory]
    [InlineData("details")]
    [InlineData("list")]
    public async Task TC54_In_English_the_button_the_dialog_and_the_message_are_English(string page)
    {
        var name = MigratedDatabase.Unique("Light pole");
        var number = await AddAsync(name);
        (await _admin.PostFormAsync("/language", await _admin.GetPageAsync("/"), ("language", "en"), ("returnUrl", "/"))).Dispose();

        var html = await _admin.GetPageAsync(AddressOf(page, number, name));

        var dialog = Dialog(html, number);
        Assert.Contains($">Delete asset {number}?<", dialog);
        Assert.Contains(
            $"The asset “<bdi>{name}</bdi>” (number {number}) will be removed from the list, the map, search and the dashboard. It cannot be restored from the system, and its number is never reused.",
            dialog);
        Assert.DoesNotMatch("[\u0600-\u06FF]", dialog);
        using var deleted = await DeleteFromAsync(html, number);
        Assert.Contains($"Asset {number} was deleted.", AlertIn(await _admin.GetPageAsync(deleted.PathOf())));
        using var again = await DeleteFromAsync(html, number);
        var refusal = AlertIn(await _admin.GetPageAsync(again.PathOf()));
        Assert.Contains($"There is no asset with number {number}. It may already have been deleted. The list shown is up to date.", refusal);
    }

    [Theory]
    [InlineData("details")]
    [InlineData("list")]
    public async Task TC54_The_delete_keeps_the_record_and_returns_to_the_list_with_a_message_once(string page)
    {
        var name = MigratedDatabase.Unique("نافورة");
        var number = await AddAsync(name);
        var before = DateTimeOffset.UtcNow.AddMinutes(-1);

        using var response = await DeleteFromAsync(await _admin.GetPageAsync(AddressOf(page, number, name)), number);

        var list = response.PathOf();
        Assert.StartsWith("/assets?q=", list);
        var alert = AlertIn(await _admin.GetPageAsync(list));
        Assert.Contains("role=\"status\"", alert);
        Assert.Contains($"حُذف الأصل {number}.", alert);
        Assert.DoesNotContain($"حُذف الأصل {number}.", await _admin.GetPageAsync(list));
        var row = await FindAsync(number);
        Assert.True(row.IsDeleted);
        Assert.InRange(row.DeletedAt!.Value, before, DateTimeOffset.UtcNow.AddMinutes(1));
        Assert.Equal((name, "a.png"), (row.Name, row.PhotoFile));
    }

    [Fact]
    public async Task TC54_The_same_filter_and_page_come_back_also_after_the_last_asset_of_the_last_page()
    {
        var name = MigratedDatabase.Unique("مقعد & ظل");
        var numbers = new List<long>();
        for (var i = 0; i < 27; i++)
        {
            numbers.Add(await AddAsync(name));
        }

        var list = $"/assets?q={Uri.EscapeDataString(name)}&status=1&page=2";

        // Two assets are on page 2. After the first, the user is still there.
        using var first = await DeleteFromAsync(await _admin.GetPageAsync(list), numbers[0]);
        Assert.Equal(new Uri(_admin.BaseAddress!, list), new Uri(_admin.BaseAddress!, first.PathOf()));
        var html = await _admin.GetPageAsync(first.PathOf());
        Assert.Contains($"delete-{numbers[1]}", html);

        // After the second, page 2 does not exist, so page 1 is shown with the message.
        using var second = await DeleteFromAsync(html, numbers[1]);
        html = await _admin.GetPageAsync(second.PathOf());
        Assert.Contains($"حُذف الأصل {numbers[1]}.", AlertIn(html));
        Assert.Contains($"delete-{numbers[26]}", html);
    }

    [Theory]
    [InlineData("deleted")]
    [InlineData("unknown")]
    public async Task TC54_An_asset_that_is_already_gone_gives_a_message_and_the_list(string which)
    {
        var number = await AddAsync("عمود إنارة");
        var page = await _admin.GetPageAsync($"/assets/{number}");
        DateTimeOffset? deletedAt = null;
        if (which == "deleted")
        {
            (await DeleteFromAsync(page, number)).Dispose();
            _ = await _admin.GetPageAsync("/assets"); // shows the first message
            deletedAt = (await FindAsync(number)).DeletedAt;
        }

        using var response = await _admin.PostFormAsync(which == "deleted" ? $"/assets/{number}/delete?status=1" : "/assets/999999999/delete?status=1", page);

        Assert.Equal("/assets?status=1", response.PathOf());
        AssertGone(await _admin.GetPageAsync("/assets?status=1"), which == "deleted" ? number : 999999999);
        Assert.Equal(deletedAt, (await FindAsync(number)).DeletedAt); // the first time stays
    }

    /// <summary>The second press finds the asset gone, but it was this user's own delete that worked.</summary>
    [Fact]
    public async Task TC54_Pressing_the_button_twice_says_only_that_the_asset_was_deleted()
    {
        var number = await AddAsync("عمود إنارة");
        var page = await _admin.GetPageAsync($"/assets/{number}");

        (await DeleteFromAsync(page, number)).Dispose();
        (await DeleteFromAsync(page, number)).Dispose();

        var html = await _admin.GetPageAsync("/assets");
        Assert.Contains($"حُذف الأصل {number}.", AlertIn(html));
        Assert.DoesNotContain($"لا يوجد أصل برقم {number}", html);
    }

    [Fact]
    public async Task TC54_Two_administrators_delete_at_the_same_time_and_the_second_gets_the_same_message()
    {
        var number = await AddAsync("عمود إنارة");

        using var response = await WhileAnotherChangesAsync(number, asset => asset.MarkDeleted(DateTimeOffset.UtcNow));

        Assert.Equal("/assets", response.PathOf());
        AssertGone(await _admin.GetPageAsync("/assets"), number);
    }

    /// <summary>A change that is saved at the same moment does not stop the delete: the administrator already confirmed it.</summary>
    [Fact]
    public async Task TC54_A_delete_while_the_asset_is_being_changed_still_deletes_it()
    {
        var number = await AddAsync("عمود إنارة");

        using var response = await WhileAnotherChangesAsync(number, asset => asset.Name = "اسم جديد");

        Assert.Contains($"حُذف الأصل {number}.", AlertIn(await _admin.GetPageAsync(response.PathOf())));
        var row = await FindAsync(number);
        Assert.Equal((true, "اسم جديد"), (row.IsDeleted, row.Name));
    }

    /// <summary>Sends the delete while the other change is done but not committed; commits when the delete waits for it in the database.</summary>
    private Task<HttpResponseMessage> WhileAnotherChangesAsync(long number, Action<Asset> change) =>
        data.QueryAsync(db => db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            var page = await _admin.GetPageAsync("/assets/new");
            await using var transaction = await db.Database.BeginTransactionAsync(Cancel);
            change(await db.Assets.SingleAsync(a => a.AssetNumber == number, Cancel));
            await db.SaveChangesAsync(Cancel);
            var pending = _admin.PostFormAsync($"/assets/{number}/delete", page);
            while (await data.QueryAsync(other => other.Database.SqlQuery<int>(
                $"SELECT count(*)::int AS \"Value\" FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'").SingleAsync(Cancel)) == 0)
            {
                Assert.False(pending.IsCompleted, "the delete did not wait for the other change");
                await Task.Delay(20, Cancel);
            }

            await transaction.CommitAsync(Cancel);
            return await pending;
        }));

    private static string AddressOf(string page, long number, string name) =>
        page == "list" ? $"/assets?q={Uri.EscapeDataString(name)}" : $"/assets/{number}?q={Uri.EscapeDataString(name)}";

    /// <summary>Presses the button of the dialog: posts to the address of its own form.</summary>
    private Task<HttpResponseMessage> DeleteFromAsync(string html, long number)
    {
        var form = FormPattern().Match(Dialog(html, number));
        Assert.Equal($"delete-{number}-form", form.Groups[1].Value);
        return _admin.PostFormAsync(WebUtility.HtmlDecode(form.Groups[2].Value), html);
    }

    private async Task<long> AddAsync(string name)
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id, name);
        asset.PhotoFile = "a.png";
        await data.SaveAsync(asset);
        return asset.AssetNumber;
    }

    private Task<Asset> FindAsync(long number) =>
        data.QueryAsync(db => db.Assets.IgnoreQueryFilters().AsNoTracking().SingleAsync(a => a.AssetNumber == number, Cancel));

    private static void AssertGone(string html, long number)
    {
        var alert = AlertIn(html);
        Assert.Contains("role=\"alert\"", alert);
        Assert.Contains($"لا يوجد أصل برقم {number}. ربما حُذف من قبل. القائمة المعروضة محدّثة.", alert);
    }

    private static string Dialog(string html, long number) => MarkupSkeleton.Element(html, $"<dialog id=\"delete-{number}\"", "dialog");

    private static string AlertIn(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-alert", "div");

    [GeneratedRegex("<form id=\"([^\"]+)\" method=\"post\" action=\"([^\"]+)\"")]
    private static partial Regex FormPattern();
}
