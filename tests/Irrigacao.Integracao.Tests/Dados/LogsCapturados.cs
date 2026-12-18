using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed record LogCapturado(string Categoria, LogLevel Nivel, string Texto);

public sealed class LogsCapturados : ILoggerProvider
{
    private readonly ConcurrentQueue<LogCapturado> logs = new();

    public IReadOnlyList<LogCapturado> Todos => [.. logs];

    public ILogger CreateLogger(string categoryName) => new Logger(categoryName, logs);

    public void Dispose() { }

    private sealed class Logger(string categoria, ConcurrentQueue<LogCapturado> logs) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        ) =>
            logs.Enqueue(
                new LogCapturado(
                    categoria,
                    logLevel,
                    $"{formatter(state, exception)}{Environment.NewLine}{exception}"
                )
            );
    }
}
