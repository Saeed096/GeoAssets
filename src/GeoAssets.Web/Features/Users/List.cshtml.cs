using System.Globalization;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.Users;

public sealed record UserRow(int Id, string Username, UserRole Role, bool IsActive);

/// <summary>All accounts, 25 per page in the order of the name (T-08; F-02.AC-01, AC-10).</summary>
[Authorize(Policy = Policies.Admin)]
public sealed class ListModel(GeoAssetsDbContext db) : PageModel
{
    public IReadOnlyList<UserRow> Users { get; private set; } = [];

    public int Total { get; private set; }

    public int PageNumber { get; private set; }

    public int PageCount { get; private set; }

    public int? OwnId { get; private set; }

    public UserMessages Messages { get; private set; } = null!;

    // The query is read by hand: "page" is also the name of a Razor Pages route value.
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Messages = UserMessages.Read(TempData);
        OwnId = Session.UserId(User);
        Total = await db.Users.CountAsync(cancellationToken);
        PageCount = Math.Max(1, (Total + UserMessages.PageSize - 1) / UserMessages.PageSize);
        _ = int.TryParse(Request.Query["page"], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var page);
        PageNumber = Math.Clamp(page, 1, PageCount);
        Users = await db.Users.OrderBy(u => u.UsernameNormalized)
            .Skip((PageNumber - 1) * UserMessages.PageSize).Take(UserMessages.PageSize)
            .Select(u => new UserRow(u.Id, u.Username, u.Role, u.IsActive))
            .ToListAsync(cancellationToken);
    }
}
