using System.IO;
using Microsoft.Extensions.Logging;

namespace TooltipApp.Services;

/// <summary>
/// Simple file-based logger implementation
/// </summary>
public class FileLogger : ILogger
{
    private readonly string _logFilePath;
    private readonly LogLevel _minLevel;
    private readonly object _lock = new();

    public FileLogger(string logFilePath = "debug.log", LogLevel minLevel = LogLevel.Debug)
    {
        _logFilePath = logFilePath;
        _minLevel = minLevel;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= _minLevel;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var message = formatter(state, exception);
        var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{logLevel}] {message}";

        if (exception != null)
        {
            logEntry += $"\n{exception}";
        }

        lock (_lock)
        {
            try
            {
                File.AppendAllText(_logFilePath, logEntry + "\n");
            }
            catch
            {
                // Ignore logging errors
            }
        }
    }
}
