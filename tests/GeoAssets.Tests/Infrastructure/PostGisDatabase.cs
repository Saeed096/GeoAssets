using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(GeoAssets.Tests.Infrastructure.PostGisDatabase))]

namespace GeoAssets.Tests.Infrastructure;

/// <summary>
/// One throw-away PostGIS container per test run (D-021), the same image as the db service in deploy/docker-compose.yml.
/// Each app instance gets its own empty database inside it; the app's own migrations build the schema.
/// </summary>
public sealed class PostGisDatabase : IAsyncLifetime
{
    /// <summary>Keep equal to the db image in deploy/docker-compose.yml (checked by TC-01).</summary>
    public const string Image = "postgis/postgis:18-3.7";

    /// <summary>A distinctive password, so tests can prove it never reaches the logs (TC-02).</summary>
    public string Password { get; } = "TC02-db-secret-" + Guid.NewGuid().ToString("N");

    private PostgreSqlContainer? _container;

    public async ValueTask InitializeAsync()
    {
        _container = new PostgreSqlBuilder(Image)
            .WithPassword(Password)
            .Build();
        await _container.StartAsync();
    }

    /// <summary>
    /// Creates a new, empty database, as docker compose does for the real one (POSTGRES_DB),
    /// and returns its connection string without the password.
    /// </summary>
    public async Task<string> CreateEmptyDatabaseAsync()
    {
        var name = "geoassets_test_" + Guid.NewGuid().ToString("N")[..12];
        await using (var connection = new NpgsqlConnection(Container.GetConnectionString()))
        {
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand($"CREATE DATABASE \"{name}\"", connection);
            await command.ExecuteNonQueryAsync();
        }

        return new NpgsqlConnectionStringBuilder(Container.GetConnectionString())
        {
            Database = name,
            Password = null,
            // An app leaves its idle connections open for 5 minutes after it stops. With one database per test they add up
            // to more than the 100 that the container allows ("too many clients already", T-09).
            ConnectionIdleLifetime = 2,
            ConnectionPruningInterval = 1,
        }.ConnectionString;
    }

    private PostgreSqlContainer Container =>
        _container ?? throw new InvalidOperationException("The PostGIS container has not started.");

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }
}
