using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GeoAssets.Web.Features.Dev;

/// <summary>
/// Development only (T-02): a page with an NDS modal and tabs, to check by hand that the NDS bundles
/// (D-024) work in the app. The shell itself carries the main navigation and the drawer.
/// Answers 404 outside Development (TC-05).
/// </summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class NdsCheckModel(IWebHostEnvironment environment) : PageModel
{
    public IActionResult OnGet() => environment.IsDevelopment() ? Page() : NotFound();
}
