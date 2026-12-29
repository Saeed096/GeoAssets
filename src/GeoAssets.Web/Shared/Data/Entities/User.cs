namespace GeoAssets.Web.Shared.Data.Entities;

/// <summary>Stored in the database: never renumber.</summary>
public enum UserRole : short
{
    Administrator = 1,
    Viewer = 2,
}

/// <summary>A user account (F-01, F-02). Holds only the minimum user data (F-13): no name, email or phone.</summary>
public sealed class User
{
    /// <summary>Test accounts start with this (T-06, F-14).</summary>
    public const string SyntheticPrefix = "synthetic-";

    private string _username = string.Empty;

    public int Id { get; private set; }

    /// <summary>As typed, shown in the UI. Setting it also sets <see cref="UsernameNormalized"/>.</summary>
    public required string Username
    {
        get => _username;
        set
        {
            _username = value.Trim();
            UsernameNormalized = NormalizeUsername(value);
        }
    }

    /// <summary>Unique: usernames match regardless of letter case (BR-17).</summary>
    public string UsernameNormalized { get; private set; } = string.Empty;

    public required string PasswordHash { get; set; }

    public required UserRole Role { get; set; }

    /// <summary>Accounts are deactivated, never deleted (BR-14).</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Changes on role change, deactivation, password reset and sign-out, so old sessions stop working (BR-18, D-015, D-037).</summary>
    public Guid SecurityStamp { get; set; } = Guid.NewGuid();

    public bool MustChangePassword { get; set; }

    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>A test account, by its name (T-06). The last-administrator rule does not count it (BR-15, T-08).</summary>
    public bool IsSynthetic => UsernameNormalized.StartsWith(SyntheticPrefix, StringComparison.Ordinal);

    public static string NormalizeUsername(string username) => username.Trim().ToLowerInvariant();
}
