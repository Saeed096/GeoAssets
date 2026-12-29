using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Categories;

/// <summary>TC-31 — The category rules hold on the server, also for simultaneous requests (T-09; F-03; BR-7, BR-8). See docs/06-testing/TC-31-category-rules.md.</summary>
[Trait("TC", "TC-31")]
public sealed class CategoryRulesTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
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
    [InlineData("new")]
    [InlineData("edit")]
    public async Task TC31_BR7_A_name_that_exists_in_the_same_language_is_refused_next_to_its_field(string form)
    {
        var existing = await SavedAsync();
        var other = await SavedAsync();
        var address = form == "new" ? "/categories/new" : $"/categories/{other.Id}/edit";

        using var arabic = await PostAsync(address, $" {existing.NameAr} ", MigratedDatabase.Unique("Free"));
        using var english = await PostAsync(address, MigratedDatabase.Unique("متاح"), $" {existing.NameEn.ToUpperInvariant()} ");
        using var both = await PostAsync(address, existing.NameAr, existing.NameEn.ToLowerInvariant());

        await AssertRefusedAsync(arabic, existing.NameAr, null);
        await AssertRefusedAsync(english, null, existing.NameEn.ToUpperInvariant());
        await AssertRefusedAsync(both, existing.NameAr, existing.NameEn.ToLowerInvariant());
        Assert.Equal((other.NameAr, other.NameEn), await NamesAsync(other.Id));
        Assert.Equal(1, await data.QueryAsync(db => db.Categories.CountAsync(c => c.NameArNormalized == existing.NameArNormalized, Cancel)));
    }

    [Fact]
    public async Task TC31_BR7_The_same_text_may_appear_once_in_each_language()
    {
        var first = await SavedAsync();
        var text = MigratedDatabase.Unique("ATM");

        using var arabic = await PostAsync("/categories/new", text, MigratedDatabase.Unique("Machine"));
        using var english = await PostAsync("/categories/new", MigratedDatabase.Unique("صراف"), text);
        using var sameInBoth = await PostAsync($"/categories/{first.Id}/edit", first.NameEn, first.NameEn);

        Assert.All([arabic, english, sameInBoth], r => Assert.Equal("/categories", r.PathOf()));
        Assert.Equal((first.NameEn, first.NameEn), await NamesAsync(first.Id));
    }

    [Fact]
    public async Task TC31_A_rename_keeps_the_assets_in_their_category()
    {
        var category = await SavedAsync();
        var asset = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(asset);
        var arabic = MigratedDatabase.Unique("جديد");

        // One name changes only in its letter case: that is not a clash with itself.
        using var response = await PostAsync($"/categories/{category.Id}/edit", arabic, category.NameEn.ToUpperInvariant());

        Assert.Equal("/categories", response.PathOf());
        Assert.Contains(arabic, AlertIn(await _admin.GetPageAsync("/categories")));
        Assert.Equal((arabic, category.NameEn.ToUpperInvariant()), await NamesAsync(category.Id));
        Assert.Equal(category.Id, await data.QueryAsync(db => db.Assets.Where(a => a.Id == asset.Id).Select(a => a.CategoryId).SingleAsync(Cancel)));
    }

    [Fact]
    public async Task TC31_A_category_that_no_asset_ever_used_is_deleted()
    {
        var category = await SavedAsync();

        using var response = await DeleteAsync(category.Id);

        Assert.Equal("/categories", response.PathOf());
        var alert = AlertIn(await _admin.GetPageAsync("/categories"));
        Assert.Contains("role=\"status\"", alert);
        Assert.Contains(category.NameAr, alert);
        Assert.False(await ExistsAsync(category.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TC31_BR8_A_category_used_by_an_active_or_a_deleted_asset_is_not_deleted(bool deletedAsset)
    {
        var category = await SavedAsync();
        var asset = MigratedDatabase.NewAsset(category.Id);
        if (deletedAsset)
        {
            asset.MarkDeleted(DateTimeOffset.UtcNow);
        }

        await data.SaveAsync(asset);

        using var response = await DeleteAsync(category.Id);

        await AssertInUseAsync(response, category);
    }

    /// <summary>The check sees no asset, because the other request is not finished. The foreign key then refuses, with the same message.</summary>
    [Fact]
    public async Task TC31_BR8_A_delete_while_an_asset_is_being_added_gives_the_same_message()
    {
        var category = await SavedAsync();

        using var response = await WhileAnotherSavesAsync(
            MigratedDatabase.NewAsset(category.Id),
            page => _admin.PostFormAsync($"/categories/{category.Id}/delete", page));

        await AssertInUseAsync(response, category);
    }

    /// <summary>As above, for the two unique indexes.</summary>
    [Theory]
    [InlineData("new", true)]
    [InlineData("new", false)]
    [InlineData("edit", true)]
    [InlineData("edit", false)]
    public async Task TC31_BR7_A_name_that_another_request_is_saving_gives_the_same_message(string form, bool arabic)
    {
        var mine = await SavedAsync();
        var theirs = MigratedDatabase.NewCategory();
        var nameAr = arabic ? theirs.NameAr : MigratedDatabase.Unique("متاح");
        var nameEn = arabic ? MigratedDatabase.Unique("Free") : theirs.NameEn.ToUpperInvariant();

        using var response = await WhileAnotherSavesAsync(theirs, page => _admin.PostFormAsync(
            form == "new" ? "/categories/new" : $"/categories/{mine.Id}/edit", page, ("nameAr", nameAr), ("nameEn", nameEn)));

        await AssertRefusedAsync(response, arabic ? nameAr : null, arabic ? null : nameEn);
        Assert.Equal((mine.NameAr, mine.NameEn), await NamesAsync(mine.Id));
    }

    [Theory]
    [InlineData("open the form")]
    [InlineData("rename")]
    [InlineData("delete")]
    public async Task TC31_A_category_that_another_administrator_deleted_gives_a_message_and_the_list(string action)
    {
        using var response = action switch
        {
            "open the form" => await _admin.GetAsync("/categories/999999/edit", Cancel),
            "rename" => await PostAsync("/categories/999999/edit", MigratedDatabase.Unique("اسم"), MigratedDatabase.Unique("Name")),
            _ => await DeleteAsync(999999),
        };

        Assert.Equal("/categories", response.PathOf());
        Assert.Contains("ربما حذفه مدير آخر", AlertIn(await _admin.GetPageAsync("/categories")));
    }

    [Fact]
    public async Task TC31_A_rename_while_another_request_deletes_the_category_gives_the_same_message()
    {
        var category = await SavedAsync();

        using var response = await WhileAnotherWorksAsync(
            db => db.Categories.Where(c => c.Id == category.Id).ExecuteDeleteAsync(Cancel),
            page => _admin.PostFormAsync($"/categories/{category.Id}/edit", page,
                ("nameAr", MigratedDatabase.Unique("اسم")), ("nameEn", MigratedDatabase.Unique("Name"))));

        Assert.Equal("/categories", response.PathOf());
        Assert.Contains("ربما حذفه مدير آخر", AlertIn(await _admin.GetPageAsync("/categories")));
    }

    private Task<HttpResponseMessage> WhileAnotherSavesAsync(object entity, Func<string, Task<HttpResponseMessage>> request) =>
        WhileAnotherWorksAsync(db =>
        {
            db.Add(entity);
            return db.SaveChangesAsync(Cancel);
        }, request);

    /// <summary>Sends the request while the other work is done but not committed; commits when the request waits for it in the database.</summary>
    private async Task<HttpResponseMessage> WhileAnotherWorksAsync(Func<GeoAssetsDbContext, Task> work, Func<string, Task<HttpResponseMessage>> request)
    {
        var page = await _admin.GetPageAsync("/categories");
        return await data.QueryAsync(db => db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(Cancel);
            await work(db);
            var pending = request(page);
            while (await data.QueryAsync(other => other.Database.SqlQuery<int>(
                $"SELECT count(*)::int AS \"Value\" FROM pg_stat_activity WHERE datname = current_database() AND wait_event_type = 'Lock'").SingleAsync(Cancel)) == 0)
            {
                Assert.False(pending.IsCompleted, "the request did not wait for the other one");
                await Task.Delay(20, Cancel);
            }

            await transaction.CommitAsync(Cancel);
            return await pending;
        }));
    }

    private async Task<Category> SavedAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        return category;
    }

    private async Task<HttpResponseMessage> PostAsync(string address, string arabic, string english) =>
        await _admin.PostFormAsync(address, await _admin.GetPageAsync("/categories"), ("nameAr", arabic), ("nameEn", english));

    private async Task<HttpResponseMessage> DeleteAsync(int id) =>
        await _admin.PostFormAsync($"/categories/{id}/delete", await _admin.GetPageAsync("/categories"));

    private Task<(string, string)> NamesAsync(int id) => data.QueryAsync(async db =>
    {
        var category = await db.Categories.AsNoTracking().SingleAsync(c => c.Id == id, Cancel);
        return (category.NameAr, category.NameEn);
    });

    private Task<bool> ExistsAsync(int id) => data.QueryAsync(db => db.Categories.AnyAsync(c => c.Id == id, Cancel));

    private async Task AssertInUseAsync(HttpResponseMessage response, Category category)
    {
        Assert.Equal("/categories", response.PathOf());
        var alert = AlertIn(await _admin.GetPageAsync("/categories"));
        Assert.Contains("role=\"alert\"", alert);
        Assert.Contains("لم يُحذف التصنيف", alert);
        Assert.Contains($"«{category.NameAr}» مستخدم في أصول (نشطة أو محذوفة)", alert);
        Assert.True(await ExistsAsync(category.Id));
    }

    /// <summary>The form comes back with the reason next to each refused name, and with no reason next to the other.</summary>
    private static async Task AssertRefusedAsync(HttpResponseMessage response, string? arabic, string? english)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        foreach (var (field, name) in new[] { ("cat-name-ar", arabic), ("cat-name-en", english) })
        {
            Assert.Equal(name is not null, html.Contains($"id=\"{field}-error\""));
            if (name is not null)
            {
                Assert.Contains($"الاسم «{name}» مستخدم في تصنيف آخر", MarkupSkeleton.Element(html, $"<span class=\"nds-feedback nds-outline\" data-status=\"error\" id=\"{field}-error\"", "span"));
            }
        }
    }

    private static string AlertIn(string html) => MarkupSkeleton.Element(html, "<div class=\"nds-alert", "div");
}
