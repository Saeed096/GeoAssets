using System.Net;
using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-24 — The security log (T-07; F-13.AC-01, AC-08, AC-09; D-022). See docs/06-testing/TC-24-security-log.md.</summary>
[Trait("TC", "TC-24")]
public sealed class SecurityLogTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private List<JsonElement> Events(string name) =>
        [.. data.App.Logs.Lines.Select(l => JsonDocument.Parse(l).RootElement)
            .Where(e => e.TryGetProperty("event", out var value) && value.GetString() == name)];

    private static string? Field(JsonElement line, string name) => line.GetProperty("fields").GetProperty(name).ToString();

    [Fact]
    public async Task TC24_Sign_in_refusals_and_sign_out_are_logged_with_time_and_name_and_never_a_password()
    {
        const string wrong = "Wrong-Secret-9";
        const string typedInTheWrongBox = "My-Secret-In-The-Name-Box";
        await using var app = data.App.WithWebHostBuilder(builder => builder.UseEnvironment("Development")
            .ConfigureTestServices(services => services.Configure<RazorPagesOptions>(o => o.Conventions.AuthorizePage("/Dev/NdsCheck", Policies.Admin))));
        var user = await app.AddUserAsync(UserRole.Viewer);
        var deactivated = await app.AddUserAsync(UserRole.Viewer, active: false);
        var browser = app.Browser();

        (await browser.GetAsync("/", Cancel)).Dispose();
        (await browser.SignInAsync(user.Username, wrong)).Dispose();
        (await browser.SignInAsync(typedInTheWrongBox, wrong)).Dispose();
        (await browser.SignInAsync(deactivated.Username)).Dispose();
        (await browser.SignInAsync(user.Username)).Dispose();
        (await browser.GetAsync("/dev/nds-check?secret=1", Cancel)).Dispose();
        (await browser.PostFormAsync("/sign-out", await browser.GetPageAsync("/"))).Dispose();

        var failures = Events("SignInFailed");
        Assert.Contains(failures, e => Field(e, "Username") == user.Username && Field(e, "Reason") == "WrongPassword");
        Assert.Contains(failures, e => Field(e, "Username") == deactivated.Username && Field(e, "Reason") == "Deactivated");
        Assert.Contains(failures, e => Field(e, "Username") == "" && Field(e, "Reason") == "UnknownUsername");
        var success = Assert.Single(Events("SignInSucceeded"), e => Field(e, "Username") == user.Username);
        Assert.EndsWith("+03:00", success.GetProperty("time").GetString());
        var refused = Assert.Single(Events("AccessRefused"), e => Field(e, "Username") == user.Username);
        Assert.Equal(("GET", "/dev/nds-check"), (Field(refused, "Method"), Field(refused, "Path")));
        Assert.Contains(Events("AccessRefused"), e => Field(e, "Username") == "" && Field(e, "Path") == "/");
        Assert.Single(Events("SignedOut"), e => Field(e, "Username") == user.Username);

        Assert.All(data.App.Logs.Lines, line =>
        {
            Assert.DoesNotContain(TestUsers.Password, line);
            Assert.DoesNotContain(wrong, line);
            Assert.DoesNotContain(typedInTheWrongBox, line);
        });
    }

    [Fact]
    public async Task TC24_A_limited_sign_in_and_an_ended_session_are_logged()
    {
        await using var app = data.App.WithWebHostBuilder(_ => { });
        var user = await app.AddUserAsync(UserRole.Viewer);
        for (var i = 0; i <= SignInLimiter.FailuresPerUsername; i++)
        {
            (await app.Browser().SignInAsync(user.Username, "wrong-password")).Dispose();
        }

        Assert.Contains(Events("SignInLimited"), e => Field(e, "Username") == user.Username);

        var name = TestUsers.UniqueName();
        var browser = await app.SignedInAsync(UserRole.Viewer, name);
        await app.QueryAsync(async db =>
        {
            db.Users.Single(u => u.Username == name).IsActive = false;
            return await db.SaveChangesAsync(Cancel);
        });
        (await browser.GetAsync("/", Cancel)).Dispose();

        Assert.Single(Events("SessionRevoked"), e => Field(e, "Username") == name);
    }

    [Fact]
    public async Task TC24_An_unexpected_error_shows_no_detail_and_opens_for_a_guest()
    {
        using var response = await data.App.Browser().GetAsync("/Error", Cancel);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("حدث خطأ غير متوقع", await response.Content.ReadAsStringAsync(Cancel));
    }
}
