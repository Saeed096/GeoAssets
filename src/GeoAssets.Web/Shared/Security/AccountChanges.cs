using System.Security.Claims;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GeoAssets.Web.Shared.Security;

public enum AccountChange
{
    Saved,
    NotFound,

    /// <summary>BR-16, and BR-19 for the password: nobody changes their own role, state or password here.</summary>
    OwnAccount,

    /// <summary>BR-15.</summary>
    LastAdministrator,

    /// <summary>BR-17.</summary>
    UsernameTaken,

    /// <summary>The name starts like the test accounts, which the test data command overwrites (T-06).</summary>
    UsernameReserved,
}

/// <summary>
/// The one way to change an existing account (T-08). Every slice of user management goes through it, so none can forget a rule:
/// BR-15, BR-16, BR-17, and a new security stamp that ends the user's sessions (BR-18).
/// </summary>
public sealed class AccountChanges(GeoAssetsDbContext db, SecurityLog log)
{
    public async Task<(AccountChange Result, string? Username)> ApplyAsync(
        ClaimsPrincipal administrator, int id, Action<User> change, CancellationToken cancellationToken)
    {
        var by = administrator.Identity?.Name;
        string? username = null;
        List<string> changes = [];
        AccountChange result;
        try
        {
            // The context retries lost connections, so the whole transaction must be repeatable.
            result = await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                db.ChangeTracker.Clear();
                changes.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
                // Every administrator and the account itself, always in the same order: a second request waits here and then sees
                // the result of the first, so two administrators cannot remove each other (BR-15).
                var locked = await db.Users
                    .FromSql($"SELECT * FROM users WHERE role = {(short)UserRole.Administrator} OR id = {id} ORDER BY id FOR UPDATE")
                    .ToListAsync(cancellationToken);
                var user = locked.SingleOrDefault(u => u.Id == id);
                if (user is null)
                {
                    return AccountChange.NotFound;
                }

                username = user.Username;
                var before = (user.Username, user.UsernameNormalized, user.Role, user.IsActive, user.PasswordHash, user.IsSynthetic);
                var hadAdministrator = HasActiveAdministrator(locked);
                change(user);

                if (user.PasswordHash != before.PasswordHash)
                {
                    changes.Add("Password");
                }

                if (user.Role != before.Role)
                {
                    changes.Add($"Role: {user.Role}");
                }

                if (user.IsActive != before.IsActive)
                {
                    changes.Add(user.IsActive ? "Reactivated" : "Deactivated");
                }

                if (changes.Count > 0)
                {
                    if (id == Session.UserId(administrator))
                    {
                        return AccountChange.OwnAccount;
                    }

                    if (hadAdministrator && !HasActiveAdministrator(locked))
                    {
                        return AccountChange.LastAdministrator;
                    }

                    user.SecurityStamp = Guid.NewGuid();
                }

                if (user.Username != before.Username)
                {
                    if (user.IsSynthetic && !before.IsSynthetic)
                    {
                        return AccountChange.UsernameReserved;
                    }

                    if (user.UsernameNormalized != before.UsernameNormalized
                        && await db.Users.AnyAsync(u => u.UsernameNormalized == user.UsernameNormalized, cancellationToken))
                    {
                        return AccountChange.UsernameTaken;
                    }

                    changes.Add($"Username, was {before.Username}");
                    username = user.Username;
                }

                await db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return AccountChange.Saved;
            });
        }
        catch (DbUpdateException ex) when (IsUsernameTaken(ex))
        {
            result = AccountChange.UsernameTaken;
        }

        if (result == AccountChange.Saved)
        {
            foreach (var what in changes)
            {
                log.AccountChanged(by, username!, what);
            }
        }
        else if (result is AccountChange.OwnAccount or AccountChange.LastAdministrator)
        {
            log.AccountChangeRefused(by, username!, result.ToString());
        }

        return (result, username);
    }

    /// <summary>The unique index refused the name: another request took it between the check and the save.</summary>
    public static bool IsUsernameTaken(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ux_users_username_normalized" };

    /// <summary>
    /// Test administrators do not count for BR-15: loading the test data again without a password deactivates them,
    /// and the register would be left with nobody.
    /// </summary>
    private static bool HasActiveAdministrator(List<User> users) =>
        users.Any(u => u is { Role: UserRole.Administrator, IsActive: true, IsSynthetic: false });
}
