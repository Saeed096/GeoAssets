using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-65 — Two administrators at once, a deleted asset, and only administrators edit (T-14; F-05.AC-10; F-01, F-13; BR-1, BR-5; data-model answer 4). See docs/06-testing/TC-65-edit-conflict-and-access.md.</summary>
[Trait("TC", "TC-65")]
public sealed class EditConflictTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private const string Conflict = "غيّر مستخدم آخر هذا الأصل بعد أن فتحت الصفحة، فلم تُحفظ تعديلاتك.";

    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task TC65_The_second_of_two_saves_is_refused_and_overwrites_nothing()
    {
        var asset = await EditForm.AddAsync(data);
        var second = await data.App.SignedInAsync(UserRole.Administrator);
        var first = await EditForm.OpenAsync(_admin, asset.AssetNumber);
        var late = (await EditForm.OpenAsync(second, asset.AssetNumber)) with { Name = "الثاني", Notes = "ما كتبته" };
        await (first with { Name = "الأول", Status = "2" }).SaveEditAsync(_admin);

        using var response = await late.PostAsync(second);

        var html = await AssertConflictAsync(response);
        // What was typed can still be read and copied, and the link opens the current data.
        Assert.Contains("value=\"الثاني\"", html);
        Assert.Contains("ما كتبته</textarea>", html);
        Assert.Contains($"<a href=\"/assets/{asset.AssetNumber}/edit\">", html);
        // Pressing save again is refused again: the form still has the old version.
        using var again = await (late with { More = [("version", EditForm.Hidden(html, "version"))] }).Anyway().PostAsync(second);
        await AssertConflictAsync(again);
        var row = await EditForm.RowAsync(data, asset.AssetNumber);
        Assert.Equal(("الأول", AssetStatus.NeedsMaintenance, asset.Notes), (row.Name, row.Status, row.Notes));
        // After opening the page again it works.
        await ((await EditForm.OpenAsync(second, asset.AssetNumber)) with { Name = "الثاني" }).SaveEditAsync(second);
    }

    /// <summary>The first save is not committed yet when the second one looks, so only the database can refuse it.</summary>
    [Fact]
    public async Task TC65_Two_saves_at_the_same_moment_the_database_refuses_the_second()
    {
        var asset = await EditForm.AddAsync(data);

        using var response = await WhileAnotherChangesAsync(asset.AssetNumber, a => a.Name = "الأول");

        await AssertConflictAsync(response);
        Assert.Equal("الأول", (await EditForm.RowAsync(data, asset.AssetNumber)).Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1")]
    public async Task TC65_A_request_without_the_right_version_is_refused(string? version)
    {
        var asset = await EditForm.AddAsync(data);
        var form = (await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Name = "اسم جديد" };

        using var response = await (form with { More = version is null ? [] : [("version", version)] }).PostAsync(_admin);

        await AssertConflictAsync(response);
        await EditForm.AssertUnchangedAsync(data, asset);
    }

    /// <summary>The language switch opens the page again and puts the typed values back. It must put the version back too, or it would hide a change of a colleague.</summary>
    [Fact]
    public async Task TC65_The_language_switch_keeps_the_version()
    {
        var asset = await EditForm.AddAsync(data);

        var html = await _admin.GetPageAsync(EditForm.AddressOf(asset.AssetNumber));

        Assert.Matches("<input type=\"hidden\" name=\"version\"[^>]* data-keep-on-switch=\"on\">", html);
        Assert.Matches("<input type=\"hidden\" name=\"removePhoto\"[^>]* data-keep-on-switch=\"on\">", html);
    }

    [Theory]
    [InlineData("before the save")]
    [InlineData("at the same moment")]
    public async Task TC65_BR5_An_asset_that_was_deleted_meanwhile_gives_the_list_and_a_message(string when)
    {
        var asset = await EditForm.AddAsync(data);
        HttpResponseMessage response;
        if (when == "at the same moment")
        {
            response = await WhileAnotherChangesAsync(asset.AssetNumber, a => a.MarkDeleted(DateTimeOffset.UtcNow));
        }
        else
        {
            var form = await EditForm.OpenAsync(_admin, asset.AssetNumber, "?status=1");
            (await _admin.PostFormAsync($"/assets/{asset.AssetNumber}/delete", await _admin.GetPageAsync("/"))).Dispose();
            _ = await _admin.GetPageAsync("/assets"); // shows the message of the delete
            response = await (form with { Name = "اسم جديد" }).PostAsync(_admin, await _admin.GetPageAsync("/"));
        }

        using (response)
        {
            Assert.Equal(when == "at the same moment" ? "/assets" : "/assets?status=1", response.PathOf());
        }

        await AssertGoneAsync(asset.AssetNumber);
        var row = await EditForm.RowAsync(data, asset.AssetNumber);
        Assert.Equal((asset.Name, true), (row.Name, row.IsDeleted));
    }

    [Fact]
    public async Task TC65_Opening_the_page_of_an_asset_that_is_not_there_gives_the_same_message()
    {
        using var response = await _admin.GetAsync(EditForm.AddressOf(999999999) + "?status=1", Cancel);

        Assert.Equal("/assets?status=1", response.PathOf());
        await AssertGoneAsync(999999999);
    }

    [Fact]
    public async Task TC65_BR1_A_viewer_and_a_guest_are_refused_and_nothing_changes()
    {
        var asset = await EditForm.AddAsync(data);
        var form = (await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Name = "اسم جديد" };
        var viewer = await data.App.SignedInAsync(UserRole.Viewer);
        var guest = data.App.Browser();

        using var viewerOpens = await viewer.GetAsync(form.Page, Cancel);
        using var viewerSaves = await form.PostAsync(viewer, await viewer.GetPageAsync("/"));
        using var guestOpens = await guest.GetAsync(form.Page, Cancel);
        using var guestSaves = await form.PostAsync(guest, await guest.GetPageAsync("/sign-in"));

        Assert.All([viewerOpens, viewerSaves], r => Assert.Equal("/access-denied", r.PathOf()));
        Assert.All([guestOpens, guestSaves], r => r.AssertSentToSignIn());
        Assert.All(
            new[] { await viewer.GetPageAsync($"/assets?q={asset.AssetNumber}"), await viewer.GetPageAsync($"/assets/{asset.AssetNumber}") },
            html => Assert.DoesNotContain($"/assets/{asset.AssetNumber}/edit", html));
        await EditForm.AssertUnchangedAsync(data, asset);
    }

    [Fact]
    public async Task TC65_A_save_without_the_antiforgery_token_is_refused()
    {
        var asset = await EditForm.AddAsync(data);

        using var response = await _admin.PostAsync(EditForm.AddressOf(asset.AssetNumber), new FormUrlEncodedContent([new("name", "اسم جديد"), new("version", $"{asset.Version}")]), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await EditForm.AssertUnchangedAsync(data, asset);
    }

    private static async Task<string> AssertConflictAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        var alert = MarkupSkeleton.Element(html, "<div class=\"nds-alert", "div");
        Assert.Contains("role=\"alert\"", alert);
        Assert.Contains(Conflict, alert);
        Assert.DoesNotContain("لم تُحفظ التعديلات. أكمل", html); // the fields are not the problem
        return html;
    }

    private async Task AssertGoneAsync(long number) => Assert.Contains(
        $"لا يوجد أصل برقم {number}. ربما حُذف من قبل. القائمة المعروضة محدّثة.",
        MarkupSkeleton.Element(await _admin.GetPageAsync("/assets?status=1"), "<div class=\"nds-alert", "div"));

    /// <summary>Sends an edit while the other change is done but not committed; commits when the edit waits for it in the database.</summary>
    private Task<HttpResponseMessage> WhileAnotherChangesAsync(long number, Action<Asset> change) =>
        data.QueryAsync(db => db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            var form = (await EditForm.OpenAsync(_admin, number)) with { Name = "الثاني" };
            var page = await _admin.GetPageAsync(form.Page);
            await using var transaction = await db.Database.BeginTransactionAsync(Cancel);
            change(await db.Assets.SingleAsync(a => a.AssetNumber == number, Cancel));
            await db.SaveChangesAsync(Cancel);
            var pending = form.PostAsync(_admin, page);
            while (await data.QueryAsync(other => other.Database.SqlQuery<int>(
                $"SELECT count(*)::int AS \"Value\" FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'").SingleAsync(Cancel)) == 0)
            {
                Assert.False(pending.IsCompleted, "the edit did not wait for the other change");
                await Task.Delay(20, Cancel);
            }

            await transaction.CommitAsync(Cancel);
            return await pending;
        }));
}
