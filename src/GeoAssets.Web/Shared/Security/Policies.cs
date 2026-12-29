using Microsoft.AspNetCore.Authorization;

namespace GeoAssets.Web.Shared.Security;

/// <summary>
/// Who may open a page or endpoint (BR-1, architecture §2). Every one names its policy; one that forgets gets
/// <see cref="SignedIn"/>, so a mistake locks the page instead of opening it.
/// </summary>
public static class Policies
{
    /// <summary>Any active user.</summary>
    public const string SignedIn = "SignedIn";

    /// <summary>Active administrators only.</summary>
    public const string Admin = "Admin";

    /// <summary>Any active user, also one who still has to set a new password (D-017). Only for that page and leaving it.</summary>
    public const string PasswordChange = "PasswordChange";

    public static void Configure(AuthorizationOptions options)
    {
        var signedIn = new AuthorizationPolicyBuilder().RequireAuthenticatedUser()
            .RequireAssertion(context => !Session.MustChangePassword(context.User)).Build();
        options.AddPolicy(SignedIn, signedIn);
        options.AddPolicy(Admin, policy => policy.Combine(signedIn).RequireRole(Session.AdminRole));
        options.AddPolicy(PasswordChange, policy => policy.RequireAuthenticatedUser());
        options.DefaultPolicy = signedIn;
        options.FallbackPolicy = signedIn;
    }
}
