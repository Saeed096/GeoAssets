using System.Text.Json;
using GeoAssets.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;

namespace GeoAssets.Tests.Shared;

/// <summary>
/// TC-02 — Logs are JSON lines in Saudi time and contain no password (T-01; F-13.AC-08 partial, F-13.AC-01 partial).
/// See docs/06-testing/TC-02-json-logs-saudi-time-no-secrets.md.
/// </summary>
[Trait("TC", "TC-02")]
public sealed class StructuredLoggingTests(PostGisDatabase database)
{
    [Fact]
    public void TC02_Log_line_is_json_with_saudi_time()
    {
        // 09:00 UTC is 12:00 in Riyadh (UTC+3, no daylight saving).
        var provider = new CapturingLoggerProvider(new FixedTimeProvider(new DateTimeOffset(2026, 12, 18, 9, 0, 0, TimeSpan.Zero)));
        var logger = provider.CreateLogger("GeoAssets.Test");

        logger.LogWarning(new EventId(42, "SampleEvent"), "تم رفض الإجراء للمستخدم {UserName}", "admin1");

        var line = Assert.Single(provider.Lines);
        using var json = JsonDocument.Parse(line);
        var root = json.RootElement;
        Assert.Equal("2026-12-18T12:00:00.000+03:00", root.GetProperty("time").GetString());
        Assert.Equal("Warning", root.GetProperty("level").GetString());
        Assert.Equal("GeoAssets.Test", root.GetProperty("category").GetString());
        Assert.Equal(42, root.GetProperty("eventId").GetInt32());
        Assert.Equal("SampleEvent", root.GetProperty("event").GetString());
        Assert.Equal("تم رفض الإجراء للمستخدم admin1", root.GetProperty("message").GetString());
        Assert.Equal("admin1", root.GetProperty("fields").GetProperty("UserName").GetString());
    }

    [Fact]
    public async Task TC02_App_logs_are_json_in_saudi_time_and_never_contain_the_database_password()
    {
        await using var app = await GeoAssetsAppFactory.CreateAsync(database);
        var client = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        // Start-up (migrations), a normal page, a missing page and the health check all write logs.
        await client.GetAsync("/sign-in", TestContext.Current.CancellationToken);
        await client.GetAsync("/does-not-exist", TestContext.Current.CancellationToken);
        await client.GetAsync("/health", TestContext.Current.CancellationToken);

        var lines = app.Logs.Lines;
        Assert.Contains(lines, l => l.Contains("\"event\":\"DatabaseMigrated\"", StringComparison.Ordinal));
        // A clean start on an empty database writes no error.
        Assert.DoesNotContain(lines, l => l.Contains("\"level\":\"Error\"", StringComparison.Ordinal));
        Assert.All(lines, line =>
        {
            using var json = JsonDocument.Parse(line);
            Assert.EndsWith("+03:00", json.RootElement.GetProperty("time").GetString());
            Assert.DoesNotContain(database.Password, line, StringComparison.Ordinal);
        });
    }
}
