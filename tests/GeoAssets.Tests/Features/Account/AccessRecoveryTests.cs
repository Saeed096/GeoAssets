using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.Account;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GeoAssets.Tests.Features.Account;

/// <summary>TC-23 — The server command that gives access back (T-07; D-017). See docs/06-testing/TC-23-access-recovery.md.</summary>
[Trait("TC", "TC-23")]
public sealed partial class AccessRecoveryTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private GeoAssetsAppFactory App => data.App;

    private async Task<(int ExitCode, string Output)> RunAsync(params string[] arguments)
    {
        await using var scope = App.Services.CreateAsyncScope();
        using var output = new StringWriter();
        var exitCode = await scope.ServiceProvider.GetRequiredService<AccessRecovery>().RunAsync([AccessRecovery.Command, .. arguments], output, Cancel);
        return (exitCode, output.ToString());
    }

    [Fact]
    public async Task TC23_A_locked_out_administrator_gets_a_one_time_password()
    {
        var user = await App.AddUserAsync(UserRole.Administrator);
        var openSession = App.Browser();
        (await openSession.SignInAsync(user.Username)).Dispose();
        await openSession.GetPageAsync("/");
        for (var i = 0; i < SignInLimiter.FailuresPerUsername; i++)
        {
            (await App.Browser().SignInAsync(user.Username, "wrong-password")).Dispose();
        }

        await App.QueryAsync(db => db.Users.Where(u => u.Id == user.Id).ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false), Cancel));

        var (exitCode, output) = await RunAsync("--user", user.Username.ToUpperInvariant());

        Assert.Equal(0, exitCode);
        var password = PasswordIn(output);
        Assert.True(password.Length >= 16);
        using var closed = await openSession.GetAsync("/", Cancel);
        closed.AssertSentToSignIn();
        // Active again, no longer limited, and a new password is asked for at once.
        using var signIn = await App.Browser().SignInAsync(user.Username, password);
        Assert.Equal("/change-password", signIn.PathOf());

        Assert.Contains(App.Logs.Lines, l => l.Contains("\"event\":\"AccessRecovered\"") && l.Contains(user.Username));
        Assert.DoesNotContain(App.Logs.Lines, l => l.Contains(password));
        Assert.Single(Regex.Matches(output, Regex.Escape(password)));
    }

    [Fact]
    public async Task TC23_An_unknown_name_becomes_a_new_administrator()
    {
        var name = TestUsers.UniqueName("Rescue");

        var (exitCode, output) = await RunAsync("--user", name);

        Assert.Equal(0, exitCode);
        var user = await App.FindUserAsync(name);
        Assert.Equal(UserRole.Administrator, user.Role);
        Assert.True(user.MustChangePassword);
        using var signIn = await App.Browser().SignInAsync(name, PasswordIn(output));
        Assert.Equal("/change-password", signIn.PathOf());
    }

    [Fact]
    public async Task TC23_A_viewer_is_not_turned_into_an_administrator()
    {
        var viewer = await App.AddUserAsync(UserRole.Viewer);

        var (exitCode, output) = await RunAsync("--user", viewer.Username);

        Assert.Equal(1, exitCode);
        Assert.Contains("viewer", output);
        var after = await App.FindUserAsync(viewer.Username);
        Assert.Equal((viewer.Role, viewer.PasswordHash, viewer.SecurityStamp), (after.Role, after.PasswordHash, after.SecurityStamp));
    }

    [Theory]
    [InlineData]
    [InlineData("--user")]
    [InlineData("--user", " ")]
    [InlineData("--user", "a-name-that-is-longer-than-the-fifty-characters-allowed")]
    public async Task TC23_A_missing_or_wrong_name_changes_nothing(params string[] arguments)
    {
        var before = await App.QueryAsync(db => db.Users.CountAsync(Cancel));

        var (exitCode, output) = await RunAsync(arguments);

        Assert.Equal(1, exitCode);
        Assert.Contains("--user <name>", output);
        Assert.Equal(before, await App.QueryAsync(db => db.Users.CountAsync(Cancel)));
    }

    private static string PasswordIn(string output)
    {
        var match = PasswordPattern().Match(output);
        Assert.True(match.Success, "no one-time password in the output");
        return match.Groups[1].Value;
    }

    [GeneratedRegex(@"One-time password: (\S+)")]
    private static partial Regex PasswordPattern();
}
