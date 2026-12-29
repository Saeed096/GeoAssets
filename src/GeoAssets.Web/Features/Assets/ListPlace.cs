using System.Globalization;
using GeoAssets.Web.Shared.Data;

namespace GeoAssets.Web.Features.Assets;

/// <summary>
/// Where the user is in the asset list: the filter and the page. The addresses of the details and of the map carry it,
/// so "back to the list" returns to the same result (T-11; F-08.AC-07).
/// </summary>
public sealed record ListPlace(AssetFilter Filter, int Page)
{
    public static ListPlace Read(IQueryCollection query)
    {
        _ = int.TryParse(query["page"], NumberStyles.None, CultureInfo.InvariantCulture, out var page);
        return new(AssetFilter.Read(query), Math.Max(1, page));
    }

    public string List => "/assets" + Query;

    /// <param name="number">An asset number, or the placeholder <c>{number}</c> for the map.</param>
    public string Details(object number) => $"/assets/{number}{Query}";

    public string Edit(long number) => $"/assets/{number}/edit{Query}";

    /// <summary>Where the delete dialog posts to; it returns to this place (T-15).</summary>
    public string Delete(long number) => $"/assets/{number}/delete{Query}";

    /// <summary>The list page with this asset in the middle of the map.</summary>
    public string OnMap(long number) => $"{List}{(Query.Length > 0 ? '&' : '?')}show={number}#asset-map";

    private string Query
    {
        get
        {
            var filter = Filter.ToQuery();
            return Page == 1 ? filter : $"{filter}{(filter.Length > 0 ? '&' : '?')}page={Page}";
        }
    }
}
