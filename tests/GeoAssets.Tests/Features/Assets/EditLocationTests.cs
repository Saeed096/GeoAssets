using System.Net;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Features.Assets;

/// <summary>TC-64 — A new location is checked, and the nearby warning comes only when the location or the category changes (T-14; F-05.AC-06, AC-07; F-07.AC-02; BR-3, BR-4). See docs/06-testing/TC-64-edit-location-and-nearby.md.</summary>
[Trait("TC", "TC-64")]
public sealed class EditLocationTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>, IAsyncLifetime
{
    private const string Dialog = "<dialog id=\"nearby-modal\"";

    private HttpClient _admin = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => _admin = await data.App.SignedInAsync(UserRole.Administrator);

    public ValueTask DisposeAsync()
    {
        _admin.Dispose();
        return ValueTask.CompletedTask;
    }

    [Theory]
    [InlineData("29.3697", "47.9783")] // Kuwait City
    [InlineData("21.0000", "37.5000")] // the middle of the Red Sea
    public async Task TC64_BR3_A_new_location_outside_the_Kingdom_is_refused(string lat, string lng)
    {
        var asset = await EditForm.AddAsync(data);

        using var response = await ((await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Lat = lat, Lng = lng }).Anyway().PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("هذا الموقع خارج المملكة العربية السعودية",
            MarkupSkeleton.Element(await response.Content.ReadAsStringAsync(Cancel), "<span class=\"nds-feedback-message\" id=\"asset-location-error\"", "span"));
        await EditForm.AssertUnchangedAsync(data, asset);
    }

    /// <summary>The neighbour was accepted when the asset was registered. A new name or status is no reason to ask again.</summary>
    [Fact]
    public async Task TC64_A_change_of_anything_else_never_warns()
    {
        // More digits than the map writes: the point must come back exactly.
        var asset = await EditForm.AddAsync(data, a => a.Location = MigratedDatabase.PointAt(46.67531234567891, 24.71361234567891));
        await NearbyAsset.AddAsync(data, asset.CategoryId, asset.Location.Y, asset.Location.X, 1);

        await ((await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Name = "اسم جديد", Status = "2", Notes = "ملاحظة" }).SaveEditAsync(_admin);

        var row = await EditForm.RowAsync(data, asset.AssetNumber);
        Assert.Equal(("اسم جديد", asset.Location.X, asset.Location.Y), (row.Name, row.Location.X, row.Location.Y));
    }

    [Theory]
    [InlineData("location")]
    [InlineData("category")]
    public async Task TC64_BR4_A_new_location_or_category_near_another_asset_warns_without_the_asset_itself(string changed)
    {
        var asset = await EditForm.AddAsync(data);
        var category = changed == "category" ? (await RegisterForm.NewAsync(data)).CategoryId : asset.CategoryId;
        var near = await NearbyAsset.AddAsync(data, category, 24.7136, 46.6753, 6);
        var opened = await EditForm.OpenAsync(_admin, asset.AssetNumber);
        var form = changed == "category" ? opened with { Category = $"{category}" } : opened with { Lat = "24.713610" }; // about 1 m

        using var response = await form.PostAsync(_admin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(Cancel);
        var warning = MarkupSkeleton.Element(html, Dialog, "dialog");
        Assert.Contains("data-open-on-load", warning);
        Assert.Contains("form=\"asset-form\"", warning);
        Assert.Contains($"<td>{near}</td>", warning);
        Assert.DoesNotContain($"<td>{asset.AssetNumber}</td>", warning);
        Assert.DoesNotContain("لم تُحفظ التعديلات", html); // nothing is wrong with the form
        await EditForm.AssertUnchangedAsync(data, asset);

        await form.Anyway().SaveEditAsync(_admin);
        Assert.Equal(category, (await EditForm.RowAsync(data, asset.AssetNumber)).CategoryId);
    }

    [Fact]
    public async Task TC64_An_asset_moved_a_little_does_not_warn_about_itself()
    {
        var asset = await EditForm.AddAsync(data);

        await ((await EditForm.OpenAsync(_admin, asset.AssetNumber)) with { Lat = "24.713610" }).SaveEditAsync(_admin);

        Assert.Equal(24.71361, (await EditForm.RowAsync(data, asset.AssetNumber)).Location.Y);
    }

    /// <summary>What js/asset-form.js needs to leave the asset out, and to ask only when the location or the category changed.</summary>
    [Fact]
    public async Task TC64_The_form_tells_the_script_the_number_and_the_registration_form_does_not()
    {
        var asset = await EditForm.AddAsync(data);

        Assert.Contains($"data-number=\"{asset.AssetNumber}\"", FormTag(await _admin.GetPageAsync(EditForm.AddressOf(asset.AssetNumber))));
        Assert.Contains("data-number=\"\"", FormTag(await _admin.GetPageAsync(RegisterForm.Address)));
    }

    private static string FormTag(string html) => System.Text.RegularExpressions.Regex.Match(html, "<form class=\"nds-form\"[^>]*>").Value;
}
