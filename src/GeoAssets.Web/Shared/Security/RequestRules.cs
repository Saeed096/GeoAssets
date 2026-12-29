using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GeoAssets.Web.Shared.Security;

/// <summary>Two rules for every Razor page (T-19; F-13.AC-06), so that wrong input is refused and does not look like a fault of the system.</summary>
public sealed class RequestRules : IAsyncResourceFilter, IPageFilter
{
    /// <summary>
    /// PostgreSQL cannot store a null character, and no person types one (BUG-22).
    /// A form without a valid antiforgery token may not be read; it was refused already, or the sign-in page opens again (T-07).
    /// </summary>
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (context.HttpContext.Features.Get<IAntiforgeryValidationFeature>() is not { IsValid: false }
            && request.HasFormContentType && !IsErrorPage(context.HttpContext)
            && (await request.ReadFormAsync(context.HttpContext.RequestAborted)).Any(field => field.Value.Any(value => value?.Contains('\0') == true)))
        {
            context.Result = new BadRequestResult();
            return;
        }

        await next();
    }

    /// <summary>Without this, Razor Pages draws a page that has no action for the method, and skips what its action checks (BUG-23). A page may have no action for GET.</summary>
    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        var method = context.HttpContext.Request.Method;
        if (context.HandlerMethod is null && !HttpMethods.IsGet(method) && !HttpMethods.IsHead(method) && !IsErrorPage(context.HttpContext))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status405MethodNotAllowed);
        }
    }

    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
    }

    /// <summary>The error page answers a refused or failed request with the method and the form of that request.</summary>
    private static bool IsErrorPage(HttpContext context) =>
        context.Features.Get<IStatusCodeReExecuteFeature>() is not null || context.Features.Get<IExceptionHandlerFeature>() is not null;
}
