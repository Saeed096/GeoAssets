using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>
/// Signs every request in as a fixed user with one role, so the layout shell can be tested for each role
/// before real sign-in exists (T-07). Test code only.
/// </summary>
public sealed class TestShellUser(IOptionsMonitor<TestShellUser.ShellUserOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<TestShellUser.ShellUserOptions>(options, logger, encoder)
{
    public const string SchemeName = "TestShellUser";

    public sealed class ShellUserOptions : AuthenticationSchemeOptions
    {
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, Options.Name), new Claim(ClaimTypes.Role, Options.Role)], SchemeName);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }

    /// <summary>An HTTPS client whose requests are signed in as <paramref name="name"/> with <paramref name="role"/>.</summary>
    public static HttpClient CreateClient(WebApplicationFactory<Program> app, string name, string role) =>
        app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddAuthentication(SchemeName).AddScheme<ShellUserOptions, TestShellUser>(SchemeName, o =>
                {
                    o.Name = name;
                    o.Role = role;
                })))
            .CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
}
