using GeoAssets.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Shared.Data;

/// <summary>TC-13 — The Kingdom boundary answers inside/outside correctly (T-04; BR-3, D-018). See docs/06-testing/TC-13-kingdom-boundary.md.</summary>
[Trait("TC", "TC-13")]
public sealed class KingdomBoundaryTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("Riyadh", 46.6753, 24.7136)]
    [InlineData("Jeddah corniche", 39.1040, 21.5990)]
    [InlineData("Makkah", 39.8262, 21.4225)]
    [InlineData("Madinah", 39.6112, 24.4686)]
    [InlineData("Dammam", 50.1033, 26.4344)]
    [InlineData("Jubail industrial port", 49.6700, 27.0400)]
    [InlineData("Tabuk", 36.5662, 28.3835)]
    [InlineData("Haql, Gulf of Aqaba", 34.9400, 29.2900)]
    [InlineData("Arar", 41.0231, 30.9753)]
    [InlineData("Abha", 42.5053, 18.2164)]
    [InlineData("Najran", 44.1277, 17.4917)]
    [InlineData("Jazan", 42.5611, 16.8892)]
    [InlineData("Farasan island", 42.1180, 16.7020)]
    [InlineData("Shaybah, Empty Quarter", 53.9500, 22.5100)]
    [InlineData("Territorial sea, about 10 km off Jeddah", 39.0000, 21.5500)]
    public async Task TC13_Point_inside_the_Kingdom_is_accepted(string place, double longitude, double latitude) =>
        Assert.True(await InsideAsync(longitude, latitude), place);

    [Theory]
    [InlineData("Kuwait City", 47.9783, 29.3697)]
    [InlineData("Manama, Bahrain", 50.5860, 26.2235)]
    [InlineData("Doha, Qatar", 51.5310, 25.2854)]
    [InlineData("Abu Dhabi, UAE", 54.3773, 24.4539)]
    [InlineData("Muscat, Oman", 58.4059, 23.5880)]
    [InlineData("Saada, Yemen", 43.7600, 16.9400)]
    [InlineData("Aqaba, Jordan", 35.0063, 29.5267)]
    [InlineData("Rutba, Iraq", 40.2850, 33.0380)]
    [InlineData("Sharm el-Sheikh, Egypt", 34.3300, 27.9158)]
    [InlineData("Middle of the Red Sea", 37.5000, 21.0000)]
    [InlineData("Middle of the Gulf", 51.5000, 27.5000)]
    public async Task TC13_Point_outside_the_Kingdom_is_refused(string place, double longitude, double latitude) =>
        Assert.False(await InsideAsync(longitude, latitude), place);

    [Fact]
    public async Task TC13_Source_snapshot_and_licence_are_stored_in_one_row()
    {
        var source = await data.QueryAsync(db => db.KingdomBoundaries.Select(b => b.Source).SingleAsync(Cancel));

        Assert.Contains("OpenStreetMap relation 307584", source);
        Assert.Matches(@"snapshot \d{4}-\d{2}-\d{2}", source);
        Assert.Contains("ODbL", source);
    }

    [Fact]
    public async Task TC13_Area_matches_the_size_of_the_Kingdom_with_its_sea()
    {
        // A rough check that no part is missing: the loaded area is about 2.05 million km2, and the published figure is about 2.15 million.
        var km2 = await data.QueryAsync(db => db.Database
            .SqlQuery<double>($"SELECT ST_Area(area) / 1000000 AS \"Value\" FROM kingdom_boundary").SingleAsync(Cancel));

        Assert.InRange(km2, 1_900_000, 2_300_000);
    }

    private Task<bool> InsideAsync(double longitude, double latitude) => data.QueryAsync(db => db.Database.SqlQuery<bool>(
        $"""
         SELECT EXISTS (SELECT 1 FROM kingdom_boundary
                        WHERE ST_Covers(area, ST_SetSRID(ST_MakePoint({longitude}, {latitude}), 4326)::geography)) AS "Value"
         """).SingleAsync(Cancel));
}
