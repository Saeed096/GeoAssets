using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Account;

public enum SignInResult
{
    Succeeded,
    WrongUsernameOrPassword,
    Deactivated,
    TooManyAttempts,
}

/// <summary>The sign-in rules (F-01.AC-02 to AC-04, F-13.AC-03; BR-17, BR-18).</summary>
public sealed class SignInHandler(GeoAssetsDbContext db, SignInLimiter limiter, SecurityLog log)
{
    /// <summary>Checked when the username does not exist, so the answer takes the same time as for one that does.</summary>
    private static readonly string NobodysHash = UserPasswords.Hash(Guid.NewGuid().ToString());

    public async Task<(SignInResult Result, User? User)> CheckAsync(string username, string password, string address, CancellationToken cancellationToken)
    {
        await limiter.OneAtATime.WaitAsync(cancellationToken);
        try
        {
            var name = User.NormalizeUsername(username);
            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.UsernameNormalized == name, cancellationToken);
            // The stamp is part of the key: the recover command and a password reset change it, which clears the limit (D-017).
            var key = user is null ? name : $"{name}/{user.SecurityStamp}";
            if (!limiter.IsAllowed(key, address))
            {
                log.SignInLimited(user?.Username);
                return (SignInResult.TooManyAttempts, null);
            }

            var check = UserPasswords.Verify(user?.PasswordHash ?? NobodysHash, password);
            if (user is null || check == PasswordVerificationResult.Failed)
            {
                limiter.AddFailure(key, address);
                log.SignInFailed(user?.Username, user is null ? "UnknownUsername" : "WrongPassword");
                return (SignInResult.WrongUsernameOrPassword, null);
            }

            // Only someone who knows the password learns that the account is deactivated.
            if (!user.IsActive)
            {
                limiter.AddFailure(key, address);
                log.SignInFailed(user.Username, "Deactivated");
                return (SignInResult.Deactivated, null);
            }

            if (check == PasswordVerificationResult.SuccessRehashNeeded)
            {
                var stronger = UserPasswords.Hash(password);
                // The old hash in the condition: never write over a password that was reset in the meantime.
                await db.Users.Where(u => u.Id == user.Id && u.PasswordHash == user.PasswordHash)
                    .ExecuteUpdateAsync(set => set.SetProperty(u => u.PasswordHash, stronger), cancellationToken);
            }

            log.SignInSucceeded(user.Username);
            return (SignInResult.Succeeded, user);
        }
        finally
        {
            limiter.OneAtATime.Release();
        }
    }
}
