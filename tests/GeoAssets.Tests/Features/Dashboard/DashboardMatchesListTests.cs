using System.Globalization;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Features.Dashboard;

/// <summary>TC-59 — The counts equal the asset list, also after every kind of change (T-16; F-10.AC-04 to AC-06; F-04.AC-14; BR-5, BR-10). See docs/06-testing/TC-59-dashboard-matches-list.md.</summary>
[Trait("TC", "TC-59")]
public sealed partial class DashboardMatchesListTests(PostGisDatabase database) : IAsyncLifetime
{
    private static readonly string[] StatusNames = ["بحالة جيدة", "يحتاج إلى صيانة", "خارج الخدمة"];

    private GeoAssetsAppFactory _app = null!;
    private HttpClient _admin = null!;
    private Category _poles = null!;
    private Category _benches = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _admin = await _app.SignedInAsync(UserRole.Administrator);
        (_poles, _benches) = (new() { NameAr = "أعمدة", NameEn = "Poles" }, new() { NameAr = "مقاعد", NameEn = "Benches" });
        await _app.QueryAsync(async db =>
        {
            db.Categories.AddRange(_poles, _benches);
            await db.SaveChangesAsync(Cancel);
            AssetStatus[] statuses = [AssetStatus.Good, AssetStatus.Good, AssetStatus.NeedsMaintenance, AssetStatus.OutOfService];
            foreach (var status in statuses)
            {
                var asset = MigratedDatabase.NewAsset(_poles.Id);
                asset.Status = status;
                db.Assets.Add(asset);
            }

            return await db.SaveChangesAsync(Cancel);
        });
        await AssertCountsAsync(total: 4, statuses: [2, 1, 1], poles: 4, benches: 0);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    /// <summary>F-04.AC-14: registered in the form, as a user does.</summary>
    [Fact]
    public async Task TC59_A_registered_asset_is_counted()
    {
        await new RegisterForm(_benches.Id) { Status = "3" }.SaveAsync(_admin);

        await AssertCountsAsync(total: 5, statuses: [2, 1, 2], poles: 4, benches: 1);
    }

    [Fact]
    public async Task TC59_A_changed_status_moves_the_asset_to_the_other_count()
    {
        await ChangeOneAsync(AssetStatus.Good, asset => asset.Status = AssetStatus.OutOfService);

        await AssertCountsAsync(total: 4, statuses: [1, 1, 2], poles: 4, benches: 0);
    }

    [Fact]
    public async Task TC59_A_changed_category_moves_the_asset_to_the_other_count()
    {
        await ChangeOneAsync(AssetStatus.NeedsMaintenance, asset => asset.CategoryId = _benches.Id);

        await AssertCountsAsync(total: 4, statuses: [2, 1, 1], poles: 3, benches: 1);
    }

    [Fact]
    public async Task TC59_A_deleted_asset_is_not_counted()
    {
        await ChangeOneAsync(AssetStatus.OutOfService, asset => asset.MarkDeleted(DateTimeOffset.UtcNow));

        await AssertCountsAsync(total: 3, statuses: [2, 1, 0], poles: 3, benches: 0);
    }

    private Task<int> ChangeOneAsync(AssetStatus status, Action<Asset> change) => _app.QueryAsync(async db =>
    {
        change(await db.Assets.FirstAsync(a => a.Status == status, Cancel));
        return await db.SaveChangesAsync(Cancel);
    });

    /// <summary>The expected numbers, on the dashboard and as the totals of the list.</summary>
    private async Task AssertCountsAsync(int total, int[] statuses, int poles, int benches)
    {
        var seen = DashboardView.Read(await _admin.GetPageAsync("/"));

        Assert.Equal((total, total), (seen.Total, seen.TableTotal));
        Assert.Equal(StatusNames.Zip(statuses), seen.Statuses);
        Assert.Equal([("أعمدة", poles), ("مقاعد", benches)], seen.Categories);

        Assert.Equal(total, await ListTotalAsync(""));
        for (var i = 0; i < statuses.Length; i++)
        {
            Assert.Equal(statuses[i], await ListTotalAsync($"?status={i + 1}"));
        }

        Assert.Equal((poles, benches), (await ListTotalAsync($"?category={_poles.Id}"), await ListTotalAsync($"?category={_benches.Id}")));
    }

    private async Task<int> ListTotalAsync(string filter)
    {
        var match = ListTotalPattern().Match(await _admin.GetPageAsync("/assets" + filter));
        Assert.True(match.Success, "the list shows no count");
        return int.Parse(match.Groups[1].Value, NumberStyles.AllowThousands, CultureInfo.InvariantCulture);
    }

    [GeneratedRegex("عدد الأصول المطابقة: ([0-9,]+)")]
    private static partial Regex ListTotalPattern();
}
