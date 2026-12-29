using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Time;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-47 — The database gives the number and the date (T-12; F-04.AC-12, AC-13; BR-2, BR-13). See docs/06-testing/TC-47-register-number-and-date.md.</summary>
[Trait("TC", "TC-47")]
public sealed class RegisterNumberTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC47_BR2_Assets_saved_at_the_same_time_get_different_numbers()
    {
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        var form = (await RegisterForm.NewAsync(data)).Anyway();

        var numbers = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => form.SaveAsync(admin)));

        Assert.Equal(10, numbers.Distinct().Count());
        Assert.Equal(10, await data.QueryAsync(db => db.Assets.CountAsync(a => numbers.Contains(a.AssetNumber), Cancel)));
    }

    [Fact]
    public async Task TC47_BR2_The_number_of_a_deleted_asset_is_not_given_again()
    {
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        var form = await RegisterForm.NewAsync(data);
        var deleted = await form.SaveAsync(admin);
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.AssetNumber == deleted, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });

        Assert.True(await form.SaveAsync(admin) > deleted);
    }

    [Fact]
    public async Task TC47_BR13_A_number_or_a_date_that_is_sent_with_the_form_is_ignored()
    {
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        var form = (await RegisterForm.NewAsync(data)) with
        {
            More = [("assetNumber", "777777"), ("AssetNumber", "777777"), ("registeredAt", "2001-02-03"), ("RegisteredAt", "2001-02-03"), ("isSynthetic", "true")],
        };
        var before = DateTimeOffset.UtcNow.AddMinutes(-1);

        var number = await form.SaveAsync(admin);

        Assert.NotEqual(777777, number);
        var asset = await RegisterForm.FindAsync(data, number);
        Assert.InRange(asset!.RegisteredAt, before, DateTimeOffset.UtcNow.AddMinutes(1));
        Assert.False(asset.IsSynthetic);
        Assert.Contains($">{SaudiDate.Format(asset.RegisteredAt)}</time>", await admin.GetPageAsync($"/assets/{number}"));
    }
}
