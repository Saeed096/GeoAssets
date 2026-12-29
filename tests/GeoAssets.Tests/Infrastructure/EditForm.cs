using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>The edit page of an asset (T-14), as a browser has it: every value comes from the fields of the page.</summary>
public static partial class EditForm
{
    public static string AddressOf(long number) => $"/assets/{number}/edit";

    /// <summary>Opens the page. A test changes one thing with <c>with</c> and posts the rest as it came.</summary>
    public static async Task<RegisterForm> OpenAsync(HttpClient browser, long number, string query = "")
    {
        var html = await browser.GetPageAsync(AddressOf(number) + query);
        return new RegisterForm(int.Parse(Hidden(html, "category")))
        {
            Page = AddressOf(number) + query,
            Name = WebUtility.HtmlDecode(Regex.Match(html, "id=\"asset-name\"[^>]* value=\"([^\"]*)\"").Groups[1].Value),
            Status = Regex.Match(html, "name=\"status\" value=\"(\\d)\"[^>]* checked").Groups[1].Value,
            Lat = Hidden(html, "lat"),
            Lng = Hidden(html, "lng"),
            // HTML drops the first new line of a text area.
            Notes = WebUtility.HtmlDecode(Regex.Match(html, "<textarea[^>]*>\\r?\\n?(.*?)</textarea>", RegexOptions.Singleline).Groups[1].Value),
            More = [("version", Hidden(html, "version")), ("removePhoto", Hidden(html, "removePhoto"))],
        };
    }

    public static string Hidden(string html, string name)
    {
        var field = Regex.Match(html, $"<input type=\"hidden\" name=\"{name}\"[^>]*>").Value;
        Assert.NotEqual("", field);
        return Regex.Match(field, " value=\"([^\"]*)\"").Groups[1].Value;
    }

    /// <summary>"Remove the photo", as js/asset-form.js sends it.</summary>
    public static RegisterForm WithoutPhoto(this RegisterForm form) => form with { More = [.. form.More.Where(m => m.Name != "removePhoto"), ("removePhoto", "true")] };

    /// <summary>Posts a form that must be saved.</summary>
    public static async Task SaveEditAsync(this RegisterForm form, HttpClient browser)
    {
        using var response = await form.PostAsync(browser);
        Assert.True(response.StatusCode == HttpStatusCode.Redirect, $"{(int)response.StatusCode}: not saved");
        Assert.Equal(form.Page.Replace("/edit", ""), response.PathOf());
    }

    /// <summary>An asset in a category of its own.</summary>
    public static async Task<Asset> AddAsync(MigratedDatabase data, Action<Asset>? change = null)
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        var asset = MigratedDatabase.NewAsset(category.Id, MigratedDatabase.Unique("عمود إنارة"));
        change?.Invoke(asset);
        await data.SaveAsync(asset);
        return asset;
    }

    /// <summary>The row, also when it is deleted.</summary>
    public static Task<Asset> RowAsync(MigratedDatabase data, long number) => data.QueryAsync(db =>
        db.Assets.IgnoreQueryFilters().AsNoTracking().SingleAsync(a => a.AssetNumber == number, TestContext.Current.CancellationToken));

    /// <summary>Nothing about the asset changed, not even its version.</summary>
    public static async Task AssertUnchangedAsync(MigratedDatabase data, Asset before) =>
        Assert.Equal(before.Version, (await RowAsync(data, before.AssetNumber)).Version);
}
