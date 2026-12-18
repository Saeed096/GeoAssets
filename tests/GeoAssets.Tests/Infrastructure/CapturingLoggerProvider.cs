using System.Collections.Concurrent;
using GeoAssets.Web.Shared.Logging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>Keeps every log line as the production JSON formatter writes it (D-022), so tests can read it.</summary>
public sealed class CapturingLoggerProvider(TimeProvider? timeProvider = null) : ILoggerProvider
{
    private readonly SaudiJsonConsoleFormatter _formatter = new(timeProvider ?? TimeProvider.System);
    private readonly ConcurrentQueue<string> _lines = new();

    public IReadOnlyList<string> Lines => _lines.ToArray();

    public ILogger CreateLogger(string categoryName) => new CapturingLogger(categoryName, this);

    public void Dispose()
    {
    }

    private sealed class CapturingLogger(string category, CapturingLoggerProvider owner) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            using var writer = new StringWriter();
            owner._formatter.Write(new LogEntry<TState>(logLevel, category, eventId, state, exception, formatter), null, writer);
            var line = writer.ToString().TrimEnd();
            if (line.Length > 0)
            {
                owner._lines.Enqueue(line);
            }
        }
    }
}
