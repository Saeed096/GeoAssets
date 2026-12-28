using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Features.SyntheticData;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GeoAssets.Tests.Features.SyntheticData;

/// <summary>A migrated database with the synthetic data loaded, and its own photo folder.</summary>
public sealed class LoadedDatabase(PostGisDatabase database) : IAsyncLifetime
{
    private readonly string _folder = Directory.CreateTempSubdirectory("geoassets-t06-").FullName;

    public const string Password = "Synthetic-Test-1";

    public MigratedDatabase Data { get; } = new(database);

    public string Photos => Path.Combine(_folder, "photos");

    public async ValueTask InitializeAsync()
    {
        await Data.InitializeAsync();
        await LoadAsync(Password);
    }

    public Task LoadAsync(string? password) => Data.QueryAsync(async db =>
    {
        var passwordFile = Path.Combine(_folder, "password");
        await File.WriteAllTextAsync(passwordFile, password + "\n");
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Photos:Folder"] = Photos,
            ["SyntheticData:PasswordFile"] = password is null ? null : passwordFile,
        }).Build();
        var services = Data.App.Services;
        var loader = new SyntheticDataLoader(
            db, configuration, services.GetRequiredService<IHostEnvironment>(), services.GetRequiredService<ILogger<SyntheticDataLoader>>());
        await loader.LoadAsync();
        return 0;
    });

    public async ValueTask DisposeAsync()
    {
        await Data.DisposeAsync();
        Directory.Delete(_folder, recursive: true);
    }
}

/// <summary>TC-14 — The synthetic data is complete, valid, marked and repeatable (T-06; F-14). See docs/06-testing/TC-14-synthetic-data.md.</summary>
[Trait("TC", "TC-14")]
public sealed class SyntheticDataTests(LoadedDatabase loaded) : IClassFixture<LoadedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private Task<T> QueryAsync<T>(Func<GeoAssetsDbContext, Task<T>> action) => loaded.Data.QueryAsync(action);

    private Task<int> CountAsync(FormattableString sql) => QueryAsync(db => db.Database.SqlQuery<int>(sql).SingleAsync(Cancel));

    [Fact]
    public async Task TC14_Loads_10000_active_assets_and_50_accounts_of_both_roles()
    {
        Assert.Equal(10_000, await QueryAsync(db => db.Assets.CountAsync(a => a.IsSynthetic, Cancel)));

        var users = await QueryAsync(db => db.Users.AsNoTracking().ToListAsync(Cancel));
        Assert.Equal(10, users.Count(u => u.Role == UserRole.Administrator));
        Assert.Equal(40, users.Count(u => u.Role == UserRole.Viewer));
        Assert.All(users, u => Assert.True(u.IsActive));
        Assert.Equal(PasswordVerificationResult.Success,
            new PasswordHasher<User>().VerifyHashedPassword(users[0], users[0].PasswordHash, LoadedDatabase.Password));
        Assert.DoesNotContain(loaded.Data.App.Logs.Lines, line => line.Contains(LoadedDatabase.Password));
    }

    [Fact]
    public async Task TC14_Every_asset_follows_the_field_and_location_rules()
    {
        var assets = await QueryAsync(db => db.Assets.AsNoTracking().ToListAsync(Cancel));

        Assert.All(assets, a =>
        {
            Assert.InRange(a.Name.Length, 1, 100);
            Assert.Equal(SearchText.Normalize(a.Name), a.NameSearch);
            Assert.True(a.Notes is null || a.Notes.Length <= 1000);
        });
        // The BR-3 query on every asset, in four parallel parts because it takes about 2.5 ms per point.
        var inside = await Task.WhenAll(Enumerable.Range(0, 4).Select(part => CountAsync(
            $"""SELECT count(*)::int AS "Value" FROM assets JOIN kingdom_boundary ON ST_Covers(area, location) WHERE asset_number % 4 = {part}""")));
        Assert.Equal(SyntheticAssets.Count, inside.Sum());
    }

    [Fact]
    public async Task TC14_Assets_cover_regions_categories_statuses_languages_photos_and_notes()
    {
        var assets = await QueryAsync(db => db.Assets.AsNoTracking().ToListAsync(Cancel));

        Assert.Equal(SyntheticAssets.Categories.Length, assets.Select(a => a.CategoryId).Distinct().Count());
        Assert.Equal(3, assets.Select(a => a.Status).Distinct().Count());
        Assert.InRange(assets.Count(a => a.Notes is not null), 2_000, 4_000);
        Assert.InRange(assets.Count(a => a.Name.EndsWith(SyntheticAssets.EnglishMark)), 4_000, 6_000);
        var photos = assets.Select(a => a.PhotoFile).OfType<string>().ToList();
        Assert.InRange(photos.Count, 300, 700);
        Assert.Equal(photos.Order(), Directory.GetFiles(loaded.Photos).Select(f => Path.GetFileName(f)!).Order());
        // North, south, east and west of the Kingdom.
        Assert.Contains(assets, a => a.Location.Y > 30);
        Assert.Contains(assets, a => a.Location.Y < 18);
        Assert.Contains(assets, a => a.Location.X > 49);
        Assert.Contains(assets, a => a.Location.X < 38);
        Assert.True(assets.Select(a => a.RegisteredAt.Date).Distinct().Count() > 600);
        Assert.All(assets, a => Assert.True(a.RegisteredAt < new DateTimeOffset(2026, 12, 28, 0, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public async Task TC14_Everything_is_marked_as_not_real()
    {
        Assert.Equal(0, await QueryAsync(db => db.Assets.CountAsync(a => !a.IsSynthetic, Cancel)));
        Assert.Equal(0, await QueryAsync(db => db.Assets.CountAsync(
            a => !a.Name.EndsWith(SyntheticAssets.ArabicMark) && !a.Name.EndsWith(SyntheticAssets.EnglishMark), Cancel)));
        Assert.Equal(0, await QueryAsync(db => db.Users.CountAsync(u => !u.Username.StartsWith(SyntheticDataLoader.UserPrefix), Cancel)));
    }

    [Theory]
    [InlineData("9.9", 9.9, true)]
    [InlineData("10.0", 10.0, true)]
    [InlineData("10.1", 10.1, false)]
    public async Task TC14_Prepared_pair_has_the_exact_distance(string label, double metres, bool nearby)
    {
        var pair = await QueryAsync(db => db.Assets.AsNoTracking()
            .Where(a => a.Name.Contains($"اختبار المسافة {label} م")).OrderBy(a => a.AssetNumber).ToListAsync(Cancel));
        Assert.Equal(2, pair.Count);

        var distance = await QueryAsync(db => db.Database.SqlQuery<double>(
            $"""SELECT ST_Distance(a.location, b.location) AS "Value" FROM assets a, assets b WHERE a.id = {pair[0].Id} AND b.id = {pair[1].Id}""")
            .SingleAsync(Cancel));
        Assert.Equal(metres, distance, 0.000_001);

        // From either side, the nearby rule (BR-4: same category, 10 m included) finds the partner only, or nothing.
        foreach (var asset in pair)
        {
            Assert.Equal(nearby ? 1 : 0, await CountAsync(
                $"""
                 SELECT count(*)::int AS "Value" FROM assets a JOIN assets b
                 ON a.id = {asset.Id} AND b.id <> a.id AND b.category_id = a.category_id AND ST_DWithin(a.location, b.location, 10)
                 """));
        }
    }
}

/// <summary>TC-14, running the command again: on its own database, because it changes the data.</summary>
[Trait("TC", "TC-14")]
public sealed class SyntheticDataAgainTests(LoadedDatabase loaded) : IClassFixture<LoadedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Fact]
    public async Task TC14_Running_again_restores_the_same_data_and_keeps_real_data()
    {
        var data = loaded.Data;
        var before = await SnapshotAsync();
        var category = await data.QueryAsync(db => db.Categories.Select(c => c.Id).FirstAsync(Cancel));
        var real = MigratedDatabase.NewAsset(category);
        await data.SaveAsync(real, new User { Username = "real-user", PasswordHash = "not-a-real-hash", Role = UserRole.Administrator });
        var addedPhoto = Path.Combine(loaded.Photos, "added-by-hand.png");
        await File.WriteAllTextAsync(addedPhoto, "x", Cancel);
        await data.QueryAsync(async db =>
        {
            var assets = await db.Assets.Where(a => a.IsSynthetic).OrderBy(a => a.AssetNumber).Take(2).ToListAsync(Cancel);
            assets[0].MarkDeleted(DateTimeOffset.UtcNow);
            assets[1].Name = "changed";
            assets[1].PhotoFile = "added-by-hand.png";
            return await db.SaveChangesAsync(Cancel);
        });
        Assert.NotEqual(before, await SnapshotAsync());

        await loaded.LoadAsync(password: null);

        Assert.Equal(before, await SnapshotAsync());
        Assert.False(File.Exists(addedPhoto));
        Assert.Equal(real.AssetNumber, await data.QueryAsync(db => db.Assets.Where(a => !a.IsSynthetic).Select(a => a.AssetNumber).SingleAsync(Cancel)));
        // Without a password file nobody can sign in with a synthetic account; the real account is not touched.
        Assert.Equal("real-user", await data.QueryAsync(db => db.Users.Where(u => u.IsActive).Select(u => u.Username).SingleAsync(Cancel)));
        Assert.Equal(51, await data.QueryAsync(db => db.Users.CountAsync(Cancel)));
        Assert.Equal(SyntheticAssets.Categories.Length, await data.QueryAsync(db => db.Categories.CountAsync(Cancel)));
    }

    /// <summary>One fingerprint of every synthetic asset, with its number.</summary>
    private Task<string> SnapshotAsync() => loaded.Data.QueryAsync(db => db.Database.SqlQuery<string>(
        $"""
         SELECT md5(string_agg(concat_ws('|', asset_number, name, name_search, category_id, status, ST_AsText(location), notes, photo_file,
                registered_at AT TIME ZONE 'UTC', is_deleted, deleted_at), E'\n' ORDER BY asset_number)) AS "Value"
         FROM assets WHERE is_synthetic
         """).SingleAsync(Cancel));
}
