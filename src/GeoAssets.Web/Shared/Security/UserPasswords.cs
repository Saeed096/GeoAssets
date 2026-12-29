using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GeoAssets.Web.Shared.Security;

/// <summary>
/// The one place that hashes and checks passwords (D-015): the framework's PasswordHasher, PBKDF2 with HMAC-SHA512,
/// a random 128-bit salt, and 220,000 rounds (OWASP, checked 2026-12-28; the framework's default is 100,000).
/// </summary>
public static class UserPasswords
{
    /// <summary>The rule shown in the approved user form (docs/03-design/ui/user-form.html).</summary>
    public const int MinLength = 8;
    public const int MaxLength = 128;

    private static readonly PasswordHasher<User> Hasher = new(Options.Create(new PasswordHasherOptions { IterationCount = 220_000 }));

    // The framework's hasher does not use the user argument.
    public static string Hash(string password) => Hasher.HashPassword(null!, password);

    public static PasswordVerificationResult Verify(string hash, string password) => Hasher.VerifyHashedPassword(null!, hash, password);
}
