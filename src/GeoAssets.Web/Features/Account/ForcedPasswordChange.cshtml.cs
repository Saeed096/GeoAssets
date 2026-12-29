using System.ComponentModel.DataAnnotations;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Account;

/// <summary>
/// Replaces a one-time password after the first setup or a recovery (D-017). Only for accounts with that flag:
/// changing your own password at any time is out of scope (FP-21).
/// </summary>
[Authorize(Policy = Policies.PasswordChange)]
public sealed class ForcedPasswordChangeModel(GeoAssetsDbContext db, SecurityLog log) : PageModel
{
    [BindProperty]
    [Display(Name = "ChangePassword.New")]
    [Required(ErrorMessage = "Validation.Required")]
    [StringLength(UserPasswords.MaxLength, MinimumLength = UserPasswords.MinLength, ErrorMessage = "ChangePassword.Length")]
    public string? NewPassword { get; set; }

    [BindProperty]
    [Display(Name = "ChangePassword.Repeat")]
    [Compare(nameof(NewPassword), ErrorMessage = "ChangePassword.Mismatch")]
    public string? RepeatPassword { get; set; }

    public bool SameAsOld { get; private set; }

    public IActionResult OnGet() => Session.MustChangePassword(User) ? Page() : Redirect("/");

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!Session.MustChangePassword(User))
        {
            return Redirect("/");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var id = Session.UserId(User);
        var user = await db.Users.AsNoTracking().SingleAsync(u => u.Id == id, cancellationToken);
        if (UserPasswords.Verify(user.PasswordHash, NewPassword!) != PasswordVerificationResult.Failed)
        {
            SameAsOld = true;
            return Page();
        }

        var oldStamp = user.SecurityStamp;
        user.PasswordHash = UserPasswords.Hash(NewPassword!);
        user.MustChangePassword = false;
        user.SecurityStamp = Guid.NewGuid();
        // The old stamp in the condition: a reset or another session may have changed the account in the meantime.
        var changed = await db.Users.Where(u => u.Id == id && u.SecurityStamp == oldStamp).ExecuteUpdateAsync(
            set => set.SetProperty(u => u.PasswordHash, user.PasswordHash)
                .SetProperty(u => u.MustChangePassword, false)
                .SetProperty(u => u.SecurityStamp, user.SecurityStamp), cancellationToken);
        if (changed == 1)
        {
            log.PasswordChanged(user.Username);
            await Session.StartAsync(HttpContext, user);
        }

        // If nothing changed, the per-request check ends this session on the way.
        return Redirect("/");
    }
}
