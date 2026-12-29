using System.Threading.RateLimiting;

namespace GeoAssets.Web.Shared.Security;

/// <summary>
/// Limits failed sign-ins per username and per address with the built-in rate limiter (D-015, F-13.AC-03).
/// Only failures count, so many people can sign in from one office. The counts are in memory: with several containers
/// they move to a shared store (architecture §6).
/// </summary>
public sealed class SignInLimiter(int perUsername, int perAddress, TimeSpan window) : IDisposable
{
    public const int FailuresPerUsername = 5;
    public const int FailuresPerAddress = 30;

    private readonly PartitionedRateLimiter<string> _usernames = Create(perUsername, window);
    private readonly PartitionedRateLimiter<string> _addresses = Create(perAddress, window);

    public SignInLimiter() : this(FailuresPerUsername, FailuresPerAddress, TimeSpan.FromMinutes(5))
    {
    }

    /// <summary>Hold this from <see cref="IsAllowed"/> to <see cref="AddFailure"/>, so that simultaneous guesses are counted one by one.</summary>
    public SemaphoreSlim OneAtATime { get; } = new(1);

    // Asking for 0 permits only tells whether any are left.
    public bool IsAllowed(string username, string address) => Take(_usernames, username, 0) && Take(_addresses, address, 0);

    public void AddFailure(string username, string address)
    {
        Take(_usernames, username, 1);
        Take(_addresses, address, 1);
    }

    private static bool Take(PartitionedRateLimiter<string> limiter, string key, int permits)
    {
        using var lease = limiter.AttemptAcquire(key, permits);
        return lease.IsAcquired;
    }

    private static PartitionedRateLimiter<string> Create(int failures, TimeSpan window) =>
        PartitionedRateLimiter.Create<string, string>(key => RateLimitPartition.GetFixedWindowLimiter(
            key, _ => new FixedWindowRateLimiterOptions { PermitLimit = failures, Window = window }));

    public void Dispose()
    {
        _usernames.Dispose();
        _addresses.Dispose();
        OneAtATime.Dispose();
    }
}
