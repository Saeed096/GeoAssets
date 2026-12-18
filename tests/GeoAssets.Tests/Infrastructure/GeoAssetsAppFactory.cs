using GeoAssets.Web.Shared.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>
/// Runs the real app (Program.cs) in memory against its own database in the PostGIS container.
/// The password reaches the app through a password file, as in Docker (D-023).
/// </summary>
public sealed class GeoAssetsAppFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _passwordFile;

    private GeoAssetsAppFactory(PostGisDatabase database, string connectionString)
    {
        _connectionString = connectionString;
        _passwordFile = Path.Combine(Path.GetTempPath(), "geoassets-test-" + Guid.NewGuid().ToString("N"));
        File.WriteAllText(_passwordFile, database.Password);
    }

    /// <summary>Creates the app on a new, empty database of the shared PostGIS container.</summary>
    public static async Task<GeoAssetsAppFactory> CreateAsync(PostGisDatabase database) =>
        new(database, await database.CreateEmptyDatabaseAsync());

    /// <summary>Every log line the app wrote, formatted by the production formatter (D-022).</summary>
    public CapturingLoggerProvider Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Testing" is not Development, so the production pipeline (exception handler, HSTS) is used.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:" + DatabaseSetup.ConnectionStringName, _connectionString);
        builder.UseSetting("Database:PasswordFile", _passwordFile);
        builder.UseSetting("https_port", "443");
        builder.ConfigureServices(services => services.AddSingleton<ILoggerProvider>(Logs));
    }

    public async Task<T> WithDbContextAsync<T>(Func<GeoAssetsDbContext, Task<T>> action)
    {
        await using var scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<GeoAssetsDbContext>());
    }

    public Task<List<string>> AppliedMigrationsAsync() =>
        WithDbContextAsync(async db => (await db.Database.GetAppliedMigrationsAsync()).ToList());

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        File.Delete(_passwordFile);
    }
}
