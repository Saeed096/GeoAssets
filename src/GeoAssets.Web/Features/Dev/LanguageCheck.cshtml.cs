using System.ComponentModel.DataAnnotations;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GeoAssets.Web.Features.Dev;

/// <summary>
/// Development only (T-03): a sample form to check by hand that typed values survive a language switch
/// (F-11.AC-02, TC-09), that validation messages follow the language (BR-22) and that dates show as
/// DD/MM/YYYY (BR-13). Nothing is saved. Answers 404 outside Development (TC-05).
/// </summary>
[Authorize(Policy = Policies.SignedIn)]
public sealed class LanguageCheckModel(IWebHostEnvironment environment, TimeProvider time) : PageModel
{
    [BindProperty]
    [Display(Name = "DevLanguage.Name")]
    [Required(ErrorMessage = "Validation.Required")]
    [StringLength(100, ErrorMessage = "Validation.MaxLength")]
    public string? Name { get; set; }

    [BindProperty]
    [Display(Name = "DevLanguage.Notes")]
    [StringLength(500, ErrorMessage = "Validation.MaxLength")]
    public string? Notes { get; set; }

    [BindProperty]
    [Display(Name = "DevLanguage.Category")]
    [Required(ErrorMessage = "Validation.Required")]
    public string? Category { get; set; }

    [BindProperty]
    public string Status { get; set; } = "good";

    [BindProperty]
    public bool Confirmed { get; set; }

    public bool Valid { get; private set; }

    public DateTimeOffset Now => time.GetUtcNow();

    public IActionResult OnGet() => environment.IsDevelopment() ? Page() : NotFound();

    public IActionResult OnPost()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }
        Valid = ModelState.IsValid;
        return Page();
    }
}
