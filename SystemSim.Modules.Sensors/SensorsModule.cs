using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Sensors;

internal static class SensorsScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold springgreen2]Sensor array warmup[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("springgreen2"))
            .StartAsync("Initializing arrays...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Powering EM array",                 "EM array online"),
                    ("Powering gravimetric array",         "gravimetric online"),
                    ("Powering bio-scan suite",            "bio-scan online"),
                    ("Cooling neutrino detector",          "neutrino detector ready"),
                    ("Loading contact database",           "contacts loaded"),
                    ("Calibrating against star field",     "calibration locked")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[springgreen2]{status}...[/]");
                    await RandomData.DelayJitter(280, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold springgreen2]Sensor returns[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stand down.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in SensorsSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = SensorsSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class SensorsModule : ISimulationModule
{
    public string Name        => "sensors";
    public string Description => "Ship — sensor arrays, contact tracking, anomaly investigation";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "sensors";

        Banner.Render(
            title:    "SENSORS",
            subtitle: "sensor console · build 2387.04.12",
            accent:   Color.SpringGreen2);

        await SensorsScenario.RunStartupAsync();
        await SensorsScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]arrays powered down — bye.[/]");
    }
}
