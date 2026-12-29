using System.Security.Cryptography;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Account;

/// <summary>
/// The server command <c>recover --user &lt;name&gt;</c>, for when no administrator can sign in (D-017). It needs access to the
/// server and has no web address. The one-time password goes to the operator's terminal once, never to a log.
/// </summary>
public sealed class AccessRecovery(GeoAssetsDbContext db, SecurityLog log)
{
    public const string Command = "recover";

    // No characters that look alike (0 O, 1 l I).
    private const string PasswordCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";

    /// <summary>
    /// In a container: sends the log lines of this command to the container log ("docker compose exec" would show them on the
    /// terminal only), and refuses to run as the container's main process, whose terminal is that log and would keep the password.
    /// </summary>
    /// <returns>False when the command must not run.</returns>
    public static bool PrepareConsole(TextWriter terminal)
    {
        if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") != "true")
        {
            return true;
        }

        if (Environment.ProcessId == 1)
        {
            terminal.WriteLine($"Nothing was changed. Run '{Command}' inside the running container (docker compose exec), so the password does not reach the container log.");
            return false;
        }

        try
        {
            Console.SetOut(new StreamWriter(new FileStream("/proc/1/fd/1", FileMode.Open, FileAccess.Write)) { AutoFlush = true });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            terminal.WriteLine("The container log cannot be written, so the log lines appear here only. Record this recovery by hand.");
        }

        return true;
    }

    /// <returns>The exit code: 0 when access was given back.</returns>
    public async Task<int> RunAsync(string[] arguments, TextWriter output, CancellationToken cancellationToken = default)
    {
        var position = Array.IndexOf(arguments, "--user");
        var name = position >= 0 && position + 1 < arguments.Length ? arguments[position + 1].Trim() : "";
        if (name.Length is 0 or > 50)
        {
            await output.WriteLineAsync($"Usage: {Command} --user <name>   (1 to 50 characters)");
            return 1;
        }

        var normalized = User.NormalizeUsername(name);
        var user = await db.Users.SingleOrDefaultAsync(u => u.UsernameNormalized == normalized, cancellationToken);
        if (user is { Role: not UserRole.Administrator })
        {
            await output.WriteLineAsync($"'{user.Username}' is a viewer. Nothing was changed. Give an administrator's name, or a new name to create one.");
            return 1;
        }

        var password = RandomNumberGenerator.GetString(PasswordCharacters, 20);
        var isNew = user is null;
        if (user is null)
        {
            user = new User { Username = name, PasswordHash = "", Role = UserRole.Administrator };
            db.Users.Add(user);
        }

        user.PasswordHash = UserPasswords.Hash(password);
        user.MustChangePassword = true;
        user.IsActive = true;
        // Ends every open session of the account (BR-18), and its sign-in limit (SignInHandler).
        user.SecurityStamp = Guid.NewGuid();
        await db.SaveChangesAsync(cancellationToken);
        log.AccessRecovered(user.Username);

        await output.WriteLineAsync($"{(isNew ? "New administrator" : "Administrator")}: {user.Username}");
        await output.WriteLineAsync($"One-time password: {password}");
        await output.WriteLineAsync("It is not shown again. The system asks for a new password at the first sign-in.");
        return 0;
    }
}
