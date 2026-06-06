namespace SystemSim.Core;

/// <summary>
/// A single log line produced by a sequence. Carries a small post-yield delay
/// so sequences can pace themselves naturally (e.g. fast initial lines, then
/// a longer pause before the completion line).
/// </summary>
public readonly record struct LogEntry(LogLevel Level, string Source, string Message, int DelayMsAfter)
{
    public static LogEntry Info(string source, string message, int delayAfter = 0)
        => new(LogLevel.Info, source, message, delayAfter);

    public static LogEntry Debug(string source, string message, int delayAfter = 0)
        => new(LogLevel.Debug, source, message, delayAfter);

    public static LogEntry Trace(string source, string message, int delayAfter = 0)
        => new(LogLevel.Trace, source, message, delayAfter);

    public static LogEntry Warn(string source, string message, int delayAfter = 0)
        => new(LogLevel.Warn, source, message, delayAfter);

    public static LogEntry Error(string source, string message, int delayAfter = 0)
        => new(LogLevel.Error, source, message, delayAfter);
}
