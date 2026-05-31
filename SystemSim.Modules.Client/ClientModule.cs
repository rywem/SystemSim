using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Client;

/// <summary>
/// Client-app simulation. Renders a cyan banner, runs startup + initial sync,
/// then streams live client-style activity until cancelled.
/// </summary>
public sealed class ClientModule : ISimulationModule
{
    public string Name        => "client";
    public string Description => "Session client — config load, sync, live API activity";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "client";

        Banner.Render(
            title:    "CLIENT",
            subtitle: "session client · build 2026.05.24",
            accent:   Color.Cyan1);

        await ClientScenario.RunStartupAsync();
        await ClientScenario.RunInitialSyncAsync();
        await ClientScenario.RunLiveActivityAsync(ct);

        AnsiConsole.MarkupLine("[grey]disconnected — bye.[/]");
    }
}
