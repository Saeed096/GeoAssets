using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace GeoAssets.Web.Shared.Data;

public static class DatabaseSetup
{
    public const string ConnectionStringName = "GeoAssets";

    /// <summary>
    /// Registers the DbContext with Npgsql + NetTopologySuite (D-008, D-010).
    /// The password is read from the file named by <c>Database:PasswordFile</c> (D-023), never from an environment variable.
    /// </summary>
    public static IServiceCollection AddGeoAssetsDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = BuildConnectionString(configuration);
        services.AddDbContext<GeoAssetsDbContext>(options => options.UseNpgsql(connectionString, npgsql =>
        {
            npgsql.UseNetTopologySuite();
            npgsql.EnableRetryOnFailure(maxRetryCount: 5);
        }));
        return services;
    }

    public static string BuildConnectionString(IConfiguration configuration)
    {
        var raw = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        var builder = new NpgsqlConnectionStringBuilder(raw)
        {
            // No Kerberos in this POC; avoids loading the GSSAPI library, which the runtime image does not ship.
            GssEncryptionMode = GssEncryptionMode.Disable,
        };
        var passwordFile = configuration["Database:PasswordFile"];
        if (!string.IsNullOrWhiteSpace(passwordFile))
        {
            if (!File.Exists(passwordFile))
            {
                // The path is not secret; the content is.
                throw new InvalidOperationException($"Database password file '{passwordFile}' was not found.");
            }

            builder.Password = File.ReadAllText(passwordFile).Trim();
        }

        return builder.ConnectionString;
    }

    /// <summary>Applies pending EF Core migrations on start (T-01) and loads the Kingdom boundary once (T-04), retrying while the database starts.</summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        if (!app.Configuration.GetValue("Database:MigrateOnStart", true))
        {
            return;
        }

        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("GeoAssets.Database");
        const int attempts = 10;
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = app.Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<GeoAssetsDbContext>();
                // Create the history table first: otherwise EF reads it before it exists and logs an error on a first start.
                await db.GetService<IHistoryRepository>().CreateIfNotExistsAsync(cancellationToken);
                var before = (await db.Database.GetAppliedMigrationsAsync(cancellationToken)).Count();
                await db.Database.MigrateAsync(cancellationToken);
                var after = (await db.Database.GetAppliedMigrationsAsync(cancellationToken)).Count();
                logger.LogInformation(
                    new EventId(1001, "DatabaseMigrated"),
                    "Database migrations applied: {MigrationCount}", after - before);
                await KingdomBoundaryLoader.LoadIfEmptyAsync(db, app.Configuration, logger, cancellationToken);
                return;
            }
            catch (Exception ex) when (attempt < attempts && ex is NpgsqlException or InvalidOperationException { InnerException: NpgsqlException })
            {
                logger.LogWarning(
                    new EventId(1002, "DatabaseNotReady"),
                    "Database not ready (attempt {Attempt} of {Attempts}); retrying in 3 s", attempt, attempts);
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }
    }
}

/// <summary>Lets <c>dotnet ef migrations add</c> build the model without a running database.</summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GeoAssetsDbContext>
{
    public GeoAssetsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GeoAssetsDbContext>()
            .UseNpgsql("Host=localhost;Database=geoassets", npgsql => npgsql.UseNetTopologySuite())
            .Options;
        return new GeoAssetsDbContext(options);
    }
}
