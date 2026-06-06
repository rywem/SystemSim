using System.Globalization;
using Spectre.Console;

namespace SystemSim.Core;

public enum LogLevel
{
    Trace, Debug, Info, Warn, Error
}

/// <summary>
/// Writes formatted log lines using Spectre markup. The same format is used by
/// both the client and server so the two windows feel like they belong to one
/// product family.
/// </summary>
public static class LogWriter
{
    public static void Write(LogLevel level, string source, string markupMessage)
    {
        var ts = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var (label, color) = level switch
        {
            LogLevel.Trace => ("TRACE", "grey"),
            LogLevel.Debug => ("DEBUG", "silver"),
            LogLevel.Info  => ("INFO ", "green"),
            LogLevel.Warn  => ("WARN ", "yellow"),
            LogLevel.Error => ("ERROR", "red"),
            _              => ("INFO ", "white")
        };

        // Level color stays stable (green=INFO, red=ERROR, etc.) so it's
        // still scannable, but the source name rotates through readable colors
        // for visual variety.
        var sourceColor = Palette.RandomReadable();
        AnsiConsole.MarkupLine(
            $"[grey]{ts}[/]  [{color}]{label}[/]  [{sourceColor}]{source,-18}[/]  {markupMessage}");
    }

    public static void Info(string source, string msg) => Write(LogLevel.Info, source, msg);
    public static void Debug(string source, string msg) => Write(LogLevel.Debug, source, msg);
    public static void Warn(string source, string msg) => Write(LogLevel.Warn, source, msg);
    public static void Error(string source, string msg) => Write(LogLevel.Error, source, msg);
    public static void Trace(string source, string msg) => Write(LogLevel.Trace, source, msg);

    /// <summary>
    /// Picks a level weighted toward INFO so the stream looks normal, with
    /// occasional debug/warn/error sprinkled in.
    /// </summary>
    public static LogLevel PickWeightedLevel()
    {
        var roll = RandomData.RandomInt(0, 100);
        return roll switch
        {
            < 55 => LogLevel.Info,
            < 78 => LogLevel.Debug,
            < 90 => LogLevel.Trace,
            < 97 => LogLevel.Warn,
            _    => LogLevel.Error
        };
    }
}
