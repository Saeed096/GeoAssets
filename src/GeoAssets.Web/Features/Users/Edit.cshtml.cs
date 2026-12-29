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

/// <summary>Name, role and state of an account (T-08; F-02.AC-04, AC-05, AC-07, AC-08). The password changes through the reset only (BR-19).</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class EditModel(GeoAssetsDbContext db, AccountChanges accounts, IStringLocalizer<SharedResource> t) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Users.UsernameRequired")]
    [StringLength(50, ErrorMessage = "Users.UsernameLength")]
    public string? Username { get; set; }

    /// <summary>Not sent for your own account, where the control is disabled: the role stays.</summary>
    [BindProperty]
    public UserRole? Role { get; set; }

    [BindProperty]
    public bool? IsActive { get; set; }

    /// <summary>The name before the change, for the title.</summary>
    public string CurrentName { get; private set; } = "";

    public bool IsOwn { get; private set; }

    /// <summary>A refusal about the whole account, not one field: a resource key.</summary>
    public string? Refusal { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        if (await LoadAsync(id, cancellationToken) is not { } user)
        {
            return NotFound();
        }

        (Username, Role, IsActive) = (user.Username, user.Role, user.IsActive);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (await LoadAsync(id, cancellationToken) is not { } current)
        {
            return NotFound();
        }

        if (Role is null && !IsOwn)
        {
            ModelState.AddModelError(nameof(Role), t["Users.RoleRequired"]);
        }

        if (ModelState.IsValid)
        {
            var (result, username) = await accounts.ApplyAsync(User, id, user =>
            {
                user.Username = Username!;
                user.Role = Role ?? user.Role;
                user.IsActive = IsActive ?? user.IsActive;
            }, cancellationToken);
            switch (result)
            {
                case AccountChange.Saved:
                    UserMessages.Done(TempData, "Users.NoticeSaved", username!);
                    return Redirect(await UserMessages.ListAddressAsync(db, username!, cancellationToken));
                case AccountChange.UsernameTaken or AccountChange.UsernameReserved:
                    ModelState.AddModelError(nameof(Username), t[$"Users.{result}"]);
                    break;
                case AccountChange.OwnAccount or AccountChange.LastAdministrator:
                    Refusal = $"Users.{result}";
                    break;
                default:
                    return NotFound();
            }
        }

        // The form shows what was typed; your own disabled controls show the real values.
        Role = IsOwn ? current.Role : Role;
        IsActive = IsOwn ? current.IsActive : IsActive ?? current.IsActive;
        return Page();
    }

    private async Task<User?> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
        CurrentName = user?.Username ?? "";
        IsOwn = id == Session.UserId(User);
        return user;
    }
}
