#:package NetTopologySuite@2.6.0
#:property PublishAot=false
// Builds src/GeoAssets.Web/Shared/Data/Boundary/kingdom-boundary.geojson from OpenStreetMap (T-04, D-018).
// Run from the repository root:  dotnet run tools/kingdom-boundary.cs -- 2026-12-27
// The date is the OSM snapshot (00:00 UTC). Use the date of the basemap extract (T-05), so the map and the check show the same line.
// A second argument reads a saved Overpass answer instead of the network.
using System.Globalization;
using System.Text;
using System.Text.Json;
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Polygonize;

const long RelationId = 307584; // Saudi Arabia, admin_level=2
const double MaxSegmentMetres = 2000;
const string Output = "src/GeoAssets.Web/Shared/Data/Boundary/kingdom-boundary.geojson";

if (args.Length == 0 || !DateOnly.TryParseExact(args[0], "yyyy-MM-dd", out var date))
{
    Console.Error.WriteLine("Usage: dotnet run tools/kingdom-boundary.cs -- YYYY-MM-DD [saved-overpass-answer.json]");
    return 1;
}

var json = args.Length > 1 ? await File.ReadAllTextAsync(args[1]) : await DownloadAsync(date);
using var document = JsonDocument.Parse(json);
var relation = document.RootElement.GetProperty("elements").EnumerateArray().Single(e => e.GetProperty("id").GetInt64() == RelationId);

var factory = new GeometryFactory(new PrecisionModel(), 4326);
var polygonizer = new Polygonizer();
foreach (var way in relation.GetProperty("members").EnumerateArray().Where(m => m.GetProperty("type").GetString() == "way"))
{
    if (way.GetProperty("role").GetString() != "outer")
    {
        throw new InvalidOperationException("The relation has an inner way. Extend the tool to cut holes before using this snapshot.");
    }

    polygonizer.Add(factory.CreateLineString(way.GetProperty("geometry").EnumerateArray()
        .Select(p => new Coordinate(p.GetProperty("lon").GetDouble(), p.GetProperty("lat").GetDouble())).ToArray()));
}

if (polygonizer.GetDangles().Count + polygonizer.GetCutEdges().Count + polygonizer.GetInvalidRingLines().Count > 0)
{
    throw new InvalidOperationException("The boundary ways do not close. Try another snapshot date.");
}

// PostGIS geography joins two points with a great circle; the map joins them with a straight line on the Mercator screen.
// On the longest desert segments the two differ by tens of metres, so points are added along the map's line.
var polygons = polygonizer.GetPolygons().Cast<Polygon>()
    .Select(p => factory.CreatePolygon(factory.CreateLinearRing(Densify(p.Shell.Coordinates)), p.Holes.Select(h => factory.CreateLinearRing(Densify(h.Coordinates))).ToArray()))
    .Select(p => (Polygon)p.Normalized())
    .OrderByDescending(p => p.Area).ToArray();
var area = factory.CreateMultiPolygon(polygons);
if (polygons.Length == 0 || !area.IsValid)
{
    throw new InvalidOperationException("The boundary is empty or not valid.");
}

var source = $"OpenStreetMap relation {RelationId} (Saudi Arabia, admin_level=2), snapshot {date:yyyy-MM-dd}T00:00:00Z, " +
             "including the territorial sea. (c) OpenStreetMap contributors, ODbL 1.0. Not an official delimitation (D-018).";
var text = new StringBuilder();
text.Append("{\"type\":\"Feature\",\n\"properties\":{\"source\":").Append(JsonSerializer.Serialize(source))
    .Append("},\n\"geometry\":{\"type\":\"MultiPolygon\",\"coordinates\":[");
text.AppendJoin(",", polygons.Select(p => "[" + string.Join(",", p.Holes.Prepend(p.Shell).Select(Ring)) + "]"));
text.Append("]}}\n");
Directory.CreateDirectory(Path.GetDirectoryName(Output)!);
await File.WriteAllTextAsync(Output, text.ToString());
Console.WriteLine($"{Output}: {polygons.Length} polygon(s), {area.NumPoints} points, bounds {area.EnvelopeInternal}");
return 0;

static string Ring(LineString ring) =>
    "[\n" + string.Join(",\n", ring.Coordinates.Select(c => string.Create(CultureInfo.InvariantCulture, $"[{c.X:0.#######},{c.Y:0.#######}]"))) + "]";

static Coordinate[] Densify(Coordinate[] ring)
{
    const double radius = 6378137;
    static double Y(double lat) => Math.Log(Math.Tan(Math.PI / 4 + lat * Math.PI / 360));
    static double Lat(double y) => (2 * Math.Atan(Math.Exp(y)) - Math.PI / 2) * 180 / Math.PI;
    var result = new List<Coordinate> { ring[0] };
    for (var i = 1; i < ring.Length; i++)
    {
        var (a, b) = (ring[i - 1], ring[i]);
        var (dx, dy) = ((b.X - a.X) * Math.PI / 180, Y(b.Y) - Y(a.Y));
        // Mercator length is never shorter than the ground length, so the limit holds on the ground.
        var parts = (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) * radius / MaxSegmentMetres);
        for (var k = 1; k < parts; k++)
        {
            result.Add(new Coordinate(a.X + (b.X - a.X) * k / parts, Lat(Y(a.Y) + dy * k / parts)));
        }

        result.Add(b);
    }

    return [.. result];
}

static async Task<string> DownloadAsync(DateOnly date)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("kingdom-boundary-tool/1.0");
    var query = $"[out:json][timeout:120][date:\"{date:yyyy-MM-dd}T00:00:00Z\"];rel({RelationId});out geom;";
    using var response = await http.PostAsync("https://overpass-api.de/api/interpreter",
        new FormUrlEncodedContent(new Dictionary<string, string> { ["data"] = query }));
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}
