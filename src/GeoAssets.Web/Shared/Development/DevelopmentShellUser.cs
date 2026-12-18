using System.Security.Claims;
using System.Text.Encodings.Web;
using GeoAssets.Web.Shared.Layout;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace GeoAssets.Web.Shared.Development;

/// <summary>
/// Development only (T-02): lets a developer see the administrator or viewer shell before sign-in exists.
/// Set <c>DevelopmentShell:Role</c> to <c>admin</c> or <c>viewer</c> (environment variable
/// <c>DevelopmentShell__Role</c>, or appsettings.Local.json). Program.cs registers it only when the
/// environment is Development, and a test (TC-05) proves it is inactive otherwise.
/// T-07 removes this file when real sign-in arrives.
/// </summary>
public sealed class DevelopmentShellUser(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IConfiguration configuration)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "DevelopmentShell";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var role = configuration["DevelopmentShell:Role"]?.Trim().ToLowerInvariant();
        var (name, roleName) = role switch
        {
            "admin" => ("سارة العتيبي", ShellUser.AdminRole),
            "viewer" => ("خالد الشهري", ShellUser.ViewerRole),
            _ => ((string?)null, (string?)null),
        };
        if (name is null || roleName is null)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, name), new Claim(ClaimTypes.Role, roleName)], SchemeName);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }

    public static void Register(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            // No scheme: every request is anonymous, so the guest shell is shown.
            builder.Services.AddAuthentication();
            return;
        }

        builder.Services.AddAuthentication(SchemeName)
            .AddScheme<AuthenticationSchemeOptions, DevelopmentShellUser>(SchemeName, null);
    }
}
