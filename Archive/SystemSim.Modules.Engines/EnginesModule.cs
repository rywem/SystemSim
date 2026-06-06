using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Engines;

internal static class EnginesScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold mediumpurple1]Drive initialization[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("mediumpurple1"))
            .StartAsync("Powering drive systems...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Spinning up containment field",  "containment stable"),
                    ("Energizing α-coil",              "α-coil online"),
                    ("Energizing β-coil",              "β-coil online"),
                    ("Energizing γ-coil",              "γ-coil online"),
                    ("Energizing δ-coil",              "δ-coil online"),
                    ("Calibrating field harmonics",     "harmonics locked"),
                    ("Pressurizing coolant loops",      "coolant flowing"),
                    ("Engaging nacelle plasma flow",    "nacelles online"),
                    ("Self-test complete",              "drive ready")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[mediumpurple1]{status}...[/]");
                    await RandomData.DelayJitter(300, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold mediumpurple1]Drive telemetry[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to safe the drive.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in EnginesSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = EnginesSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class EnginesModule : ISimulationModule
{
    public string Name        => "engines";
    public string Description => "Ship — FTL drive, sublight engines, jump sequences";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "engines";

        Banner.Render(
            title:    "ENGINES",
            subtitle: "propulsion console · build 2387.04.12",
            accent:   Color.MediumPurple1);

        await EnginesScenario.RunStartupAsync();
        await EnginesScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]drive safed — bye.[/]");
    }
}
