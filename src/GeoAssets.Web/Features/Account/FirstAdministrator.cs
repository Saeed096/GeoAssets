using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Account;

/// <summary>
/// Creates the first administrator at start, when there is none (BR-20, D-017). The name comes from <c>Setup:AdminUsername</c>,
/// the one-time password from the file <c>Setup:AdminPasswordFile</c>. Without a usable file the app still starts and the log says what is missing.
/// </summary>
public sealed class FirstAdministrator(GeoAssetsDbContext db, IConfiguration configuration, SecurityLog log)
{
    public async Task CreateIfNoneAsync(CancellationToken cancellationToken = default)
    {
        // Synthetic administrators (T-06) are test data, not the organization's administrator.
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Administrator && !u.UsernameNormalized.StartsWith(User.SyntheticPrefix), cancellationToken))
        {
            return;
        }

        var name = configuration["Setup:AdminUsername"]?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            name = "admin";
        }

        if (await db.Users.AnyAsync(u => u.UsernameNormalized == User.NormalizeUsername(name), cancellationToken))
        {
            log.NoAdministrator($"the setup name '{name}' belongs to another account; choose another name");
            return;
        }

        if (!TryReadPassword(configuration["Setup:AdminPasswordFile"], out var password, out var problem))
        {
            log.NoAdministrator(problem);
            return;
        }

        db.Users.Add(new User
        {
            Username = name,
            PasswordHash = UserPasswords.Hash(password),
            Role = UserRole.Administrator,
            MustChangePassword = true,
        });
        await db.SaveChangesAsync(cancellationToken);
        log.FirstAdministratorCreated(name);
    }

    private static bool TryReadPassword(string? file, out string password, out string problem)
    {
        password = problem = "";
        try
        {
            password = string.IsNullOrWhiteSpace(file) ? "" : File.ReadAllText(file).Trim();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            problem = $"the setup password file '{file}' is missing or cannot be read";
            return false;
        }

        if (password.Length is < UserPasswords.MinLength or > UserPasswords.MaxLength)
        {
            problem = $"the setup password file '{file}' must hold {UserPasswords.MinLength} to {UserPasswords.MaxLength} characters";
            return false;
        }

        return true;
    }
}
