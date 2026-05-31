using Spectre.Console;

namespace SystemSim.Core;

/// <summary>
/// Renders the boot banner shown at startup. Each app passes its own title,
/// subtitle, and accent color.
/// </summary>
public static class Banner
{
    public static void Render(string title, string subtitle, Color accent)
    {
        AnsiConsole.Write(new FigletText(title).Color(accent));
        AnsiConsole.MarkupLine($"[grey]  {subtitle}[/]");
        AnsiConsole.MarkupLine(
            $"[grey]  runtime .NET 8.0  ·  pid {Environment.ProcessId}  ·  host {Environment.MachineName}[/]");
        AnsiConsole.WriteLine();
    }
}
