using System.ComponentModel.DataAnnotations;
using GeoAssets.Web.Shared.Localization;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GeoAssets.Web.Features.Account;

/// <summary>The sign-in page (F-01). The rules are in <see cref="SignInHandler"/>.</summary>
[AllowAnonymous]
[ReloadOnStaleForm]
public sealed class SignInModel(SignInHandler handler) : PageModel
{
    // No length rule: a name that is too long is simply a wrong name.
    [BindProperty]
    [Display(Name = "SignIn.Username")]
    [Required(ErrorMessage = "Validation.Required")]
    public string? Username { get; set; }

    [BindProperty]
    [Display(Name = "SignIn.Password")]
    [Required(ErrorMessage = "Validation.Required")]
    public string? Password { get; set; }

    [BindProperty(Name = AccessSetup.ReturnUrlParameter, SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public SignInResult Result { get; private set; }

    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? Redirect(Target) : Page();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var address = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
        (Result, var user) = await handler.CheckAsync(Username!, Password!, address, cancellationToken);
        if (user is null)
        {
            if (Result == SignInResult.TooManyAttempts)
            {
                Response.StatusCode = StatusCodes.Status429TooManyRequests;
            }

            return Page();
        }

        await Session.StartAsync(HttpContext, user);
        return Redirect(user.MustChangePassword ? AccessSetup.ChangePasswordPath : Target);
    }

    private string Target => LanguageEndpoint.SafeReturnUrl(ReturnUrl);

    /// <summary>The form of a tab that was open before a sign-in in another tab has an old token: open the page again instead of a blank error.</summary>
    private sealed class ReloadOnStaleFormAttribute : Attribute, IAlwaysRunResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is IAntiforgeryValidationFailedResult)
            {
                context.Result = new LocalRedirectResult(context.HttpContext.Request.Path + context.HttpContext.Request.QueryString);
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}
