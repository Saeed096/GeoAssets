using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GeoAssets.Web.Features.Categories;

/// <summary>The action behind the delete dialog of the list (T-09; F-03.AC-05, AC-06).</summary>
public static class DeleteCategory
{
    public static void MapDeleteCategory(this IEndpointRouteBuilder app) =>
        app.MapPost("/categories/{id:int}/delete", HandleAsync).RequireAuthorization(Policies.Admin);

    private static async Task<IResult> HandleAsync(
        int id, HttpContext context, IAntiforgery antiforgery, GeoAssetsDbContext db, ITempDataDictionaryFactory store)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.BadRequest();
        }

        var messages = store.GetTempData(context);
        var category = await db.Categories.FindAsync([id], context.RequestAborted);
        if (category is null)
        {
            CategoryMessage.Gone(messages);
        }
        else if (await IsUsedAsync(db, id, context.RequestAborted))
        {
            CategoryMessage.InUse(messages, category.Name());
        }
        else
        {
            try
            {
                if (await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync(context.RequestAborted) == 0)
                {
                    CategoryMessage.Gone(messages);
                }
                else
                {
                    CategoryMessage.Done(messages, "Categories.NoticeDeleted", category.Name());
                }
            }
            // An asset was added to it between the check and the delete.
            catch (PostgresException ex) when (ex.ConstraintName == "fk_assets_category")
            {
                CategoryMessage.InUse(messages, category.Name());
            }
        }

        messages.Save();
        return Results.Redirect(CategoryListModel.Address);
    }

    /// <summary>BR-8: deleted assets count too, so the filter that hides them is off.</summary>
    private static Task<bool> IsUsedAsync(GeoAssetsDbContext db, int id, CancellationToken cancellationToken) =>
        db.Assets.IgnoreQueryFilters().AnyAsync(a => a.CategoryId == id, cancellationToken);
}
