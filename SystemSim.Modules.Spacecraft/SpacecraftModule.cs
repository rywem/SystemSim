using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Spacecraft;

internal static class SpacecraftScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold deepskyblue1]Bus initialization[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("deepskyblue1"))
            .StartAsync("Powering subsystems...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Booting flight software",          "FSW operational"),
                    ("Powering ADCS",                     "ADCS online"),
                    ("Powering EPS",                      "EPS online"),
                    ("Powering TCS",                      "TCS online"),
                    ("Powering COMM",                     "COMM online"),
                    ("Powering GNC",                      "GNC online"),
                    ("Calibrating IMU",                   "IMU calibrated"),
                    ("Acquiring first star fix",          "attitude known"),
                    ("Establishing ground link",          "uplink established")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[deepskyblue1]{status}...[/]");
                    await RandomData.DelayJitter(400, 900);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold deepskyblue1]Telemetry stream[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to terminate downlink.[/]");
        AnsiConsole.WriteLine();

        // Spacecraft: slowest pacing — lots of long sequences, contemplative
        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in SpacecraftSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = SpacecraftSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class SpacecraftModule : ISimulationModule
{
    public string Name        => "spacecraft";
    public string Description => "Spacecraft telemetry — ADCS, EPS, TCS, COMM, science ops";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "spacecraft";

        Banner.Render(
            title:    "SPACECRAFT",
            subtitle: "flight software · build 2026.05.24",
            accent:   Color.DeepSkyBlue1);

        await SpacecraftScenario.RunStartupAsync();
        await SpacecraftScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]downlink terminated — bye.[/]");
    }
}
