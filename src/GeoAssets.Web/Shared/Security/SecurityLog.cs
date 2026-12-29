namespace GeoAssets.Web.Shared.Security;

/// <summary>
/// The security events of F-13.AC-08, in Saudi time through the JSON formatter (D-022). They hold the username of an existing
/// account and nothing else about the person. A name that matches no account is not written: it may be a password typed in the wrong box.
/// </summary>
public sealed class SecurityLog(ILoggerFactory loggers)
{
    private readonly ILogger _logger = loggers.CreateLogger("GeoAssets.Security");

    public void SignInSucceeded(string username) =>
        _logger.LogInformation(new EventId(1101, nameof(SignInSucceeded)), "Sign-in succeeded: {Username}", username);

    public void SignInFailed(string? username, string reason) =>
        _logger.LogWarning(new EventId(1102, nameof(SignInFailed)), "Sign-in failed: {Username}, reason: {Reason}", username, reason);

    public void SignInLimited(string? username) =>
        _logger.LogWarning(new EventId(1103, nameof(SignInLimited)), "Sign-in refused, too many failed attempts: {Username}", username);

    public void SignedOut(string? username) =>
        _logger.LogInformation(new EventId(1104, nameof(SignedOut)), "Signed out: {Username}", username);

    /// <summary>The path only: a query can hold what the user searched for.</summary>
    public void AccessRefused(string? username, HttpRequest request) =>
        _logger.LogWarning(new EventId(1105, nameof(AccessRefused)), "Access refused: {Username}, {Method} {Path}",
            username, request.Method, request.Path.Value);

    public void SessionRevoked(string? username) =>
        _logger.LogWarning(new EventId(1106, nameof(SessionRevoked)), "Session ended, the account was changed: {Username}", username);

    public void PasswordChanged(string? username) =>
        _logger.LogInformation(new EventId(1107, nameof(PasswordChanged)), "One-time password replaced: {Username}", username);

    public void FirstAdministratorCreated(string username) =>
        _logger.LogWarning(new EventId(1108, nameof(FirstAdministratorCreated)),
            "First administrator created: {Username}. Delete the setup password file now", username);

    public void NoAdministrator(string reason) =>
        _logger.LogWarning(new EventId(1109, nameof(NoAdministrator)), "There is no administrator, and none was created: {Reason}", reason);

    public void AccessRecovered(string username) =>
        _logger.LogWarning(new EventId(1110, nameof(AccessRecovered)), "Access recovered from the server: {Username}", username);

    // Account changes (T-08): who changed which account. The username, role and state only; never a password.
    public void AccountCreated(string? by, string username, string role) =>
        _logger.LogInformation(new EventId(1111, nameof(AccountCreated)), "Account created: {Username}, {Role}, by {By}", username, role, by);

    public void AccountChanged(string? by, string username, string change) =>
        _logger.LogInformation(new EventId(1112, nameof(AccountChanged)), "Account changed: {Username}, {Change}, by {By}", username, change, by);

    public void AccountChangeRefused(string? by, string username, string reason) =>
        _logger.LogWarning(new EventId(1113, nameof(AccountChangeRefused)), "Account change refused: {Username}, reason: {Reason}, by {By}",
            username, reason, by);
}
