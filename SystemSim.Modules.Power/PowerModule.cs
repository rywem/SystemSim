using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Power;

internal static class PowerScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold orange3]Reactor cold-start[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("orange3"))
            .StartAsync("Bringing reactor online...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Pre-flight checks",                "checks complete"),
                    ("Magnetic confinement energized",    "containment stable"),
                    ("Injecting initial fuel pellets",    "fuel injection ok"),
                    ("Igniting fusion reaction",          "reaction sustained"),
                    ("Bringing primary bus online",       "primary bus live"),
                    ("Connecting consumer systems",       "loads connected"),
                    ("Synchronizing aux generators",      "aux on standby")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[orange3]{status}...[/]");
                    await RandomData.DelayJitter(280, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold orange3]Reactor telemetry[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to safe the reactor.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.65))
            {
                foreach (var entry in PowerSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = PowerSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class PowerModule : ISimulationModule
{
    public string Name        => "power";
    public string Description => "Ship — reactor, power distribution, fuel management";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "power";

        Banner.Render(
            title:    "POWER",
            subtitle: "reactor console · build 2387.04.12",
            accent:   Color.Orange3);

        await PowerScenario.RunStartupAsync();
        await PowerScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]reactor safed — bye.[/]");
    }
}
