using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Shared.Data;

/// <summary>TC-12 — The database itself refuses bad data (T-04; BR-2, BR-5, BR-7, BR-8, BR-17). See docs/06-testing/TC-12-database-data-rules.md.</summary>
[Trait("TC", "TC-12")]
public sealed class SchemaRulesTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC12_Duplicate_username_in_another_letter_case_is_refused()
    {
        var name = "Ali" + Guid.NewGuid().ToString("N")[..8];
        await data.SaveAsync(NewUser(name));

        var error = await data.RefusedSaveAsync(NewUser(name.ToUpperInvariant()));

        Assert.Equal("ux_users_username_normalized", error.ConstraintName);
    }

    [Fact]
    public async Task TC12_Duplicate_category_name_in_the_same_language_is_refused()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);

        var arabic = await data.RefusedSaveAsync(new Category { NameAr = $" {category.NameAr} ", NameEn = MigratedDatabase.Unique("Other") });
        var english = await data.RefusedSaveAsync(new Category { NameAr = MigratedDatabase.Unique("آخر"), NameEn = category.NameEn.ToUpperInvariant() });

        Assert.Equal("ux_categories_name_ar_normalized", arabic.ConstraintName);
        Assert.Equal("ux_categories_name_en_normalized", english.ConstraintName);
    }

    [Fact]
    public async Task TC12_Category_used_only_by_a_deleted_asset_cannot_be_deleted()
    {
        var category = await SavedCategoryAsync();
        var asset = MigratedDatabase.NewAsset(category.Id);
        asset.MarkDeleted(DateTimeOffset.UtcNow);
        await data.SaveAsync(asset);

        var used = await data.RefusedSqlAsync($"DELETE FROM categories WHERE id = {category.Id}");
        var unused = await SavedCategoryAsync();
        var deleted = await data.QueryAsync(db => db.Categories.Where(c => c.Id == unused.Id).ExecuteDeleteAsync(Cancel));

        Assert.Equal("fk_assets_category", used.ConstraintName);
        Assert.Equal(1, deleted);
    }

    [Fact]
    public async Task TC12_Asset_number_comes_from_the_sequence_and_is_never_reused()
    {
        var category = await SavedCategoryAsync();
        var first = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(first);
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.Id == first.Id, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });
        var second = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(second);

        var reused = await data.RefusedSqlAsync($"UPDATE assets SET asset_number = {first.AssetNumber} WHERE id = {second.Id}");

        Assert.True(first.AssetNumber > 0);
        Assert.True(second.AssetNumber > first.AssetNumber);
        Assert.Equal("ux_assets_asset_number", reused.ConstraintName);
    }

    [Fact]
    public async Task TC12_Unknown_role_and_status_are_refused()
    {
        var category = await SavedCategoryAsync();
        var user = NewUser(MigratedDatabase.Unique("role"));
        user.Role = (UserRole)3;
        var asset = MigratedDatabase.NewAsset(category.Id);
        asset.Status = (AssetStatus)4;

        Assert.Equal("ck_users_role", (await data.RefusedSaveAsync(user)).ConstraintName);
        Assert.Equal("ck_assets_status", (await data.RefusedSaveAsync(asset)).ConstraintName);
    }

    [Fact]
    public async Task TC12_Deleted_assets_are_hidden_but_kept()
    {
        var category = await SavedCategoryAsync();
        var asset = MigratedDatabase.NewAsset(category.Id);
        asset.MarkDeleted(DateTimeOffset.UtcNow);
        await data.SaveAsync(asset);

        Assert.False(await data.QueryAsync(db => db.Assets.AnyAsync(a => a.Id == asset.Id, Cancel)));
        Assert.True(await data.QueryAsync(db => db.Assets.IgnoreQueryFilters().AnyAsync(a => a.Id == asset.Id, Cancel)));
    }

    [Fact]
    public async Task TC12_Name_is_stored_as_typed_with_its_search_copy()
    {
        var category = await SavedCategoryAsync();
        var asset = MigratedDatabase.NewAsset(category.Id, " مَدْرَسَة  أحمد Park");
        await data.SaveAsync(asset);
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.Id == asset.Id, Cancel)).Name = "مبنى الإدارة";
            return await db.SaveChangesAsync(Cancel);
        });

        var saved = await data.QueryAsync(db => db.Assets.AsNoTracking().SingleAsync(a => a.Id == asset.Id, Cancel));

        Assert.Equal("مدرسه احمد park", asset.NameSearch);
        Assert.Equal(" مَدْرَسَة  أحمد Park", asset.Name);
        Assert.Equal(("مبنى الإدارة", "مبني الاداره"), (saved.Name, saved.NameSearch));
    }

    [Fact]
    public async Task TC12_Second_save_of_the_same_asset_is_refused()
    {
        var category = await SavedCategoryAsync();
        var asset = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(asset);

        await data.QueryAsync(async slow =>
        {
            var stale = await slow.Assets.SingleAsync(a => a.Id == asset.Id, Cancel);
            await data.QueryAsync(async fast =>
            {
                (await fast.Assets.SingleAsync(a => a.Id == asset.Id, Cancel)).Status = AssetStatus.OutOfService;
                return await fast.SaveChangesAsync(Cancel);
            });
            stale.Notes = "late";
            return await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => slow.SaveChangesAsync(Cancel));
        });
    }

    [Fact]
    public async Task TC12_Inactive_user_and_registration_time_are_saved_correctly()
    {
        var category = await SavedCategoryAsync();
        var user = NewUser(MigratedDatabase.Unique("off"));
        user.IsActive = false;
        var asset = MigratedDatabase.NewAsset(category.Id);
        await data.SaveAsync(user, asset);

        Assert.False(await data.QueryAsync(db => db.Users.Where(u => u.Id == user.Id).Select(u => u.IsActive).SingleAsync(Cancel)));
        Assert.InRange(asset.RegisteredAt, DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddMinutes(5));
    }

    private static User NewUser(string name) => new() { Username = name, PasswordHash = "not-a-real-hash", Role = UserRole.Viewer };

    private async Task<Category> SavedCategoryAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        return category;
    }
}
