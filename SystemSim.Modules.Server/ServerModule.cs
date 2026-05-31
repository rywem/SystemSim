using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Server;

/// <summary>
/// Server-host simulation. Renders a magenta banner, loads "modules",
/// shows a service-health table, then streams live diagnostics.
/// </summary>
public sealed class ServerModule : ISimulationModule
{
    public string Name        => "server";
    public string Description => "Host process — boot, health snapshot, live diagnostics";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "server";

        Banner.Render(
            title:    "SERVER",
            subtitle: "host process · build 2026.05.24",
            accent:   Color.Magenta1);

        await ServerScenario.RunStartupAsync();
        await ServerScenario.RenderHealthSnapshotAsync();
        await ServerScenario.RunLiveDiagnosticsAsync(ct);

        AnsiConsole.MarkupLine("[grey]host stopped — bye.[/]");
    }
}
