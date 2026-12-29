using System.Globalization;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>What a browser sends from /assets/new (T-12), or from the edit page (T-14, <see cref="EditForm"/>). A new instance is a correct form; a test changes one thing. Null leaves the field out.</summary>
public sealed record RegisterForm(int CategoryId)
{
    public const string Address = "/assets/new";

    /// <summary>The page that holds the form and takes it.</summary>
    public string Page { get; init; } = Address;

    public string? Name { get; init; } = "عمود إنارة";
    public string? Category { get; init; } = CategoryId.ToString(CultureInfo.InvariantCulture);
    public string? Status { get; init; } = "1";
    public string? Lat { get; init; } = "24.713600";
    public string? Lng { get; init; } = "46.675300";
    public string? Notes { get; init; }
    public byte[]? Photo { get; init; }
    public string PhotoName { get; init; } = "photo.jpg";
    public (string Name, string Value)[] More { get; init; } = [];

    /// <summary>"Save anyway" in the nearby warning (T-13), for a test that saves two assets of one category at one place.</summary>
    public RegisterForm Anyway() => this with { More = [.. More, ("saveAnyway", "true")] };

    /// <summary>Posts the form with the antiforgery token of <paramref name="page"/>, or of the form itself.</summary>
    public async Task<HttpResponseMessage> PostAsync(HttpClient browser, string? page = null)
    {
        using var content = new MultipartFormDataContent();
        (string, string?)[] fields =
        [
            ("name", Name), ("category", Category), ("status", Status), ("lat", Lat), ("lng", Lng), ("notes", Notes),
            ("__RequestVerificationToken", TestUsers.AntiforgeryToken(page ?? await browser.GetPageAsync(Page))),
        ];
        foreach (var (name, value) in fields.Concat(More.Select(m => (m.Name, (string?)m.Value))).Where(f => f.Item2 is not null))
        {
            content.Add(new StringContent(value!), name);
        }

        if (Photo is not null)
        {
            content.Add(new ByteArrayContent(Photo), "photo", PhotoName);
        }

        return await browser.PostAsync(Page, content, TestContext.Current.CancellationToken);
    }

    /// <summary>Posts a form that must be saved, and returns the number that the system gave.</summary>
    public async Task<long> SaveAsync(HttpClient browser)
    {
        using var response = await PostAsync(browser);
        return NumberOf(response);
    }

    /// <summary>After a save the browser goes to the details of the new asset.</summary>
    public static long NumberOf(HttpResponseMessage response)
    {
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        var path = response.PathOf();
        Assert.StartsWith("/assets/", path);
        return long.Parse(path["/assets/".Length..], CultureInfo.InvariantCulture);
    }

    /// <summary>A correct form in a new category of its own.</summary>
    public static async Task<RegisterForm> NewAsync(MigratedDatabase data)
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        return new RegisterForm(category.Id);
    }

    public static Task<Asset?> FindAsync(MigratedDatabase data, long number) => data.QueryAsync(db =>
        Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.SingleOrDefaultAsync(
            db.Assets, a => a.AssetNumber == number, TestContext.Current.CancellationToken));
}
