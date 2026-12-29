using System.ComponentModel.DataAnnotations;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace GeoAssets.Web.Features.Users;

/// <summary>A new, active account (T-08; F-02.AC-02, AC-03; BR-17).</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class CreateModel(GeoAssetsDbContext db, SecurityLog log, IStringLocalizer<SharedResource> t) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Users.UsernameRequired")]
    [StringLength(50, ErrorMessage = "Users.UsernameLength")]
    public string? Username { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Users.PasswordRequired")]
    [StringLength(UserPasswords.MaxLength, MinimumLength = UserPasswords.MinLength, ErrorMessage = "ChangePassword.Length")]
    public string? Password { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Users.RoleRequired")]
    public UserRole? Role { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new User { Username = Username!, PasswordHash = "", Role = Role!.Value };
        if (user.IsSynthetic)
        {
            return UsernameRefused("Users.UsernameReserved");
        }

        if (await db.Users.AnyAsync(u => u.UsernameNormalized == user.UsernameNormalized, cancellationToken))
        {
            return UsernameRefused("Users.UsernameTaken");
        }

        user.PasswordHash = UserPasswords.Hash(Password!);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (AccountChanges.IsUsernameTaken(ex))
        {
            return UsernameRefused("Users.UsernameTaken");
        }

        log.AccountCreated(User.Identity?.Name, user.Username, user.Role.ToString());
        UserMessages.Done(TempData, "Users.NoticeCreated", user.Username);
        return Redirect(await UserMessages.ListAddressAsync(db, user.Username, cancellationToken));
    }

    private PageResult UsernameRefused(string reason)
    {
        ModelState.AddModelError(nameof(Username), t[reason]);
        return Page();
    }
}
