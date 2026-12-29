using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GeoAssets.Web.Features.Categories;

/// <summary>What the list tells after an action: a resource key and the category's name. Kept for one page view in an encrypted cookie (TempData).</summary>
public sealed record CategoryMessage(string Key, string? Name, bool IsRefusal)
{
    public static void Done(ITempDataDictionary store, string key, string name) =>
        (store["Categories.Notice"], store["Categories.Name"]) = (key, name);

    /// <summary>BR-8.</summary>
    public static void InUse(ITempDataDictionary store, string name) =>
        (store["Categories.Refusal"], store["Categories.Name"]) = ("Categories.InUse", name);

    /// <summary>Another administrator deleted the category after this page was opened.</summary>
    public static void Gone(ITempDataDictionary store) => store["Categories.Refusal"] = "Categories.Gone";

    public static CategoryMessage? Read(ITempDataDictionary store)
    {
        var name = store["Categories.Name"] as string;
        return store["Categories.Refusal"] is string refusal ? new(refusal, name, true)
            : store["Categories.Notice"] is string notice ? new(notice, name, false)
            : null;
    }
}
