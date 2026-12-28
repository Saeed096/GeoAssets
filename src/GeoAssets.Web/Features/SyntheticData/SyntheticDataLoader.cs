using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using GeoAssets.Web.Shared.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Web.Features.SyntheticData;

/// <summary>
/// The command <c>dotnet GeoAssets.Web.dll load-synthetic-data</c> (T-06, F-14): 10,000 assets and 50 accounts.
/// Running it again puts the synthetic data back as it was, with the same asset numbers. Real assets and accounts are never touched.
/// </summary>
public sealed class SyntheticDataLoader(
    GeoAssetsDbContext db, IConfiguration configuration, IHostEnvironment environment, ILogger<SyntheticDataLoader> logger)
{
    public const string Command = "load-synthetic-data";
    public const string UserPrefix = "synthetic-";
    public const int AdministratorCount = 10;
    public const int ViewerCount = 40;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        var assets = SyntheticAssets.Generate();
        var password = ReadPassword();
        var photoFolder = Path.Combine(environment.ContentRootPath, configuration["Photos:Folder"] ?? "App_Data/photos");
        await WritePhotosAsync(photoFolder, assets, cancellationToken);

        string[] oldPhotos = [];
        // The connection retries on failure, so the whole transaction is one unit that can be repeated.
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            await SaveUsersAsync(password, cancellationToken);
            var categories = await SaveCategoriesAsync(cancellationToken);
            oldPhotos = await ReplaceAssetsAsync(assets, categories, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });

        // Photos added to synthetic assets by hand since the last run.
        foreach (var file in oldPhotos.Except(assets.Select(a => a.PhotoFile).OfType<string>()))
        {
            File.Delete(Path.Combine(photoFolder, Path.GetFileName(file)));
        }

        logger.LogInformation(
            new EventId(1010, "SyntheticDataLoaded"),
            "Synthetic data loaded: {AssetCount} assets, {UserCount} accounts, sign-in allowed: {SignInAllowed}",
            assets.Count, AdministratorCount + ViewerCount, password is not null);
    }

    /// <summary>
    /// The password of all synthetic accounts, from a file (never from git, the command line or the environment, D-023).
    /// Without it the accounts are created deactivated: no known password, and no administrator that nobody can use (BR-15).
    /// </summary>
    private string? ReadPassword()
    {
        var file = configuration["SyntheticData:PasswordFile"];
        if (string.IsNullOrWhiteSpace(file))
        {
            return null;
        }

        var password = File.ReadAllText(file).Trim();
        return password.Length > 0 ? password : throw new InvalidOperationException($"'{file}' is empty.");
    }

    private static async Task WritePhotosAsync(string folder, IReadOnlyList<SyntheticAsset> assets, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(folder);
        var photo = await File.ReadAllBytesAsync(
            Path.Combine(AppContext.BaseDirectory, "Features/SyntheticData/sample-asset-photo.png"), cancellationToken);
        foreach (var name in assets.Select(a => a.PhotoFile).OfType<string>())
        {
            await File.WriteAllBytesAsync(Path.Combine(folder, name), photo, cancellationToken);
        }
    }

    private async Task SaveUsersAsync(string? password, CancellationToken cancellationToken)
    {
        var hasher = new PasswordHasher<User>();
        var existing = await db.Users.Where(u => u.UsernameNormalized.StartsWith(UserPrefix))
            .ToDictionaryAsync(u => u.UsernameNormalized, cancellationToken);
        for (var i = 1; i <= AdministratorCount + ViewerCount; i++)
        {
            var isAdministrator = i <= AdministratorCount;
            var name = isAdministrator ? $"{UserPrefix}admin-{i:00}" : $"{UserPrefix}viewer-{i - AdministratorCount:00}";
            if (!existing.TryGetValue(name, out var user))
            {
                user = new User { Username = name, PasswordHash = "", Role = UserRole.Viewer };
                db.Users.Add(user);
            }

            user.Role = isAdministrator ? UserRole.Administrator : UserRole.Viewer;
            user.PasswordHash = hasher.HashPassword(user, password ?? Guid.NewGuid().ToString());
            user.IsActive = password is not null;
            user.MustChangePassword = false;
            user.SecurityStamp = Guid.NewGuid();
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Uses a category that already has either name, as it is; adds the missing ones.</summary>
    private async Task<int[]> SaveCategoriesAsync(CancellationToken cancellationToken)
    {
        var existing = await db.Categories.ToListAsync(cancellationToken);
        var categories = SyntheticAssets.Categories.Select(names =>
        {
            var category = existing.Find(c => c.NameArNormalized == Category.NormalizeArabic(names.Ar))
                ?? existing.Find(c => c.NameEnNormalized == Category.NormalizeEnglish(names.En));
            if (category is null)
            {
                category = new Category { NameAr = names.Ar, NameEn = names.En };
                db.Categories.Add(category);
            }

            return category;
        }).ToArray();
        await db.SaveChangesAsync(cancellationToken);
        return [.. categories.Select(c => c.Id)];
    }

    /// <summary>Replaces every synthetic asset, also deleted and edited ones, and returns their old photo files.</summary>
    private async Task<string[]> ReplaceAssetsAsync(IReadOnlyList<SyntheticAsset> assets, int[] categories, CancellationToken cancellationToken)
    {
        var old = await db.Assets.IgnoreQueryFilters().Where(a => a.IsSynthetic).OrderBy(a => a.AssetNumber)
            .Select(a => new { a.AssetNumber, a.PhotoFile }).ToListAsync(cancellationToken);
        await db.Assets.IgnoreQueryFilters().Where(a => a.IsSynthetic).ExecuteDeleteAsync(cancellationToken);

        // The nth synthetic asset always gets the nth number, so no number moves to another asset (BR-2).
        var numbers = assets.Select((_, i) => i < old.Count ? old[i].AssetNumber : (long?)null).ToArray();
        var names = assets.Select(a => a.Name).ToArray();
        var searchNames = assets.Select(a => SearchText.Normalize(a.Name)).ToArray();
        var categoryIds = assets.Select(a => categories[a.Category]).ToArray();
        var statuses = assets.Select(a => (int)a.Status).ToArray();
        var longitudes = assets.Select(a => a.Longitude).ToArray();
        var latitudes = assets.Select(a => a.Latitude).ToArray();
        var distances = assets.Select(a => a.PairDistance).ToArray();
        var notes = assets.Select(a => a.Notes).ToArray();
        var photos = assets.Select(a => a.PhotoFile).ToArray();
        var dates = assets.Select(a => a.RegisteredAt.ToUniversalTime()).ToArray();

        // Plain SQL: fast for 10,000 rows, and the only way to set the registration date, which the app cannot change (BR-13).
        await db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO assets (asset_number, name, name_search, category_id, status, location, notes, photo_file, registered_at, is_synthetic)
             SELECT COALESCE(number, nextval('asset_number_seq')), name, name_search, category_id, status,
                    CASE WHEN distance > 0 THEN ST_Project(point, distance, radians(90)) ELSE point END,
                    notes, photo_file, registered_at, true
             FROM (SELECT *, ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography AS point
                   FROM unnest({numbers}, {names}, {searchNames}, {categoryIds}, {statuses}, {longitudes}, {latitudes}, {distances}, {notes}, {photos}, {dates})
                        WITH ORDINALITY AS t (number, name, name_search, category_id, status, longitude, latitude, distance, notes, photo_file, registered_at, position)
                   ORDER BY position) AS input
             """, cancellationToken);

        // ST_DWithin 0 gives the same answer as ST_Covers here and is much faster for 10,000 points; TC-14 repeats it with ST_Covers.
        var outside = await db.Database.SqlQuery<int>(
            $"""
             SELECT count(*)::int AS "Value" FROM assets
             WHERE is_synthetic AND NOT EXISTS (SELECT 1 FROM kingdom_boundary WHERE ST_DWithin(area, location, 0))
             """).SingleAsync(cancellationToken);
        if (outside > 0)
        {
            throw new InvalidOperationException($"{outside} synthetic assets are outside the Kingdom (BR-3); nothing was saved.");
        }

        // Fresh statistics, so the first searches after the load are planned for 10,000 rows.
        await db.Database.ExecuteSqlAsync($"ANALYZE assets", cancellationToken);
        return [.. old.Select(o => o.PhotoFile).OfType<string>()];
    }
}
