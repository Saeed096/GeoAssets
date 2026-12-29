using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>Accounts and real sign-in for the tests (T-07): what a browser does, over HTTPS, without following redirects.</summary>
public static partial class TestUsers
{
    public const string Password = "Test-Password-1";

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public static string UniqueName(string prefix = "user") => prefix + "-" + Guid.NewGuid().ToString("N")[..12];

    public static async Task<T> QueryAsync<T>(this WebApplicationFactory<Program> app, Func<GeoAssetsDbContext, Task<T>> action)
    {
        await using var scope = app.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<GeoAssetsDbContext>());
    }

    public static Task<User> AddUserAsync(
        this WebApplicationFactory<Program> app, UserRole role, string? username = null, bool active = true, bool mustChangePassword = false) =>
        app.QueryAsync(async db =>
        {
            var user = new User
            {
                Username = username ?? UniqueName(),
                PasswordHash = new PasswordHasher<User>().HashPassword(null!, Password),
                Role = role,
                IsActive = active,
                MustChangePassword = mustChangePassword,
            };
            db.Users.Add(user);
            await db.SaveChangesAsync(Cancel);
            return user;
        });

    public static Task<User> FindUserAsync(this WebApplicationFactory<Program> app, string username) =>
        app.QueryAsync(db => db.Users.AsNoTracking().SingleAsync(u => u.Username == username, Cancel));

    /// <summary>A browser with its own cookies. It does not follow redirects, so tests can see them.</summary>
    public static HttpClient Browser(this WebApplicationFactory<Program> app)
    {
        var client = app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
        client.DefaultRequestHeaders.Add("Accept", "text/html,*/*;q=0.8");
        return client;
    }

    /// <summary>Opens the sign-in page and posts its form.</summary>
    public static async Task<HttpResponseMessage> SignInAsync(this HttpClient browser, string username, string password = Password, string page = "/sign-in") =>
        await browser.PostFormAsync(page, await browser.GetPageAsync(page), ("username", username), ("password", password));

    /// <summary>A browser signed in as a new user with this role.</summary>
    public static async Task<HttpClient> SignedInAsync(this WebApplicationFactory<Program> app, UserRole role, string? username = null)
    {
        var user = await app.AddUserAsync(role, username);
        var browser = app.Browser();
        using var response = await browser.SignInAsync(user.Username);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return browser;
    }

    /// <summary>GET a page that must open (200), as HTML with readable Arabic.</summary>
    public static async Task<string> GetPageAsync(this HttpClient browser, string path)
    {
        using var response = await browser.GetAsync(path, Cancel);
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{path}: {(int)response.StatusCode} {response.Headers.Location}");
        return await response.Content.ReadAsStringAsync(Cancel);
    }

    /// <summary>Posts form values with the antiforgery token of <paramref name="html"/>.</summary>
    public static Task<HttpResponseMessage> PostFormAsync(this HttpClient browser, string path, string html, params (string Name, string Value)[] values)
    {
        var form = values.ToDictionary(v => v.Name, v => v.Value);
        form["__RequestVerificationToken"] = AntiforgeryToken(html);
        return browser.PostAsync(path, new FormUrlEncodedContent(form), Cancel);
    }

    public static string AntiforgeryToken(string html)
    {
        var token = TokenPattern().Match(html).Groups[1].Value;
        Assert.False(string.IsNullOrEmpty(token), "antiforgery token not found in the page");
        return token;
    }

    /// <summary>The request was sent to the sign-in page.</summary>
    public static void AssertSentToSignIn(this HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/sign-in", PathOf(response));
    }

    /// <summary>The path and query of the redirect, also when the server wrote a full address.</summary>
    public static string PathOf(this HttpResponseMessage response)
    {
        var location = response.Headers.Location;
        Assert.NotNull(location);
        return location.IsAbsoluteUri ? location.PathAndQuery : location.OriginalString;
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}
