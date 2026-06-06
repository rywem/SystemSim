using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Nav;

internal static class NavScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold steelblue1]Astrogation initialization[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("steelblue1"))
            .StartAsync("Loading stellar catalog...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Loading primary stellar catalog",  "catalog loaded (1.2B entries)"),
                    ("Loading hazard registry",          "hazard registry loaded"),
                    ("Synchronizing chronometer",         "time sync ±0.4ns"),
                    ("Calibrating gyrocompass",          "gyro aligned"),
                    ("Acquiring initial star fix",       "fix acquired"),
                    ("Loading mission profile",          "mission loaded")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[steelblue1]{status}...[/]");
                    await RandomData.DelayJitter(300, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold steelblue1]Navigation traffic[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to end the watch.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in NavSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = NavSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class NavModule : ISimulationModule
{
    public string Name        => "nav";
    public string Description => "Ship — astrogation, jump plotting, course corrections";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "nav";

        Banner.Render(
            title:    "NAVIGATION",
            subtitle: "astrogation console · build 2387.04.12",
            accent:   Color.SteelBlue1);

        await NavScenario.RunStartupAsync();
        await NavScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]watch ended — bye.[/]");
    }
}
