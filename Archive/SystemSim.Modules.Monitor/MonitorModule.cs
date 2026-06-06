using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Monitor;

internal static class MonitorScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold orange1]Observability stack[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("orange1"))
            .StartAsync("Starting collectors...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Connecting to metric backend",     "metric store ready"),
                    ("Loading alert rules",              "rules loaded"),
                    ("Subscribing to log streams",        "log streams connected"),
                    ("Discovering scrape targets",       "targets discovered"),
                    ("Loading dashboards",                "dashboards loaded"),
                    ("Starting notifier",                 "notifier ready")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[orange1]{status}...[/]");
                    await RandomData.DelayJitter(220, 600);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold orange1]Observability stream[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stop.[/]");
        AnsiConsole.WriteLine();

        // Monitor: more one-liners than sequences (steady noise + occasional incidents)
        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.5))
            {
                foreach (var entry in MonitorSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = MonitorSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class MonitorModule : ISimulationModule
{
    public string Name        => "monitor";
    public string Description => "Observability stack — metrics, alerts, synthetics";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "monitor";

        Banner.Render(
            title:    "MONITOR",
            subtitle: "observability stack · build 2026.05.24",
            accent:   Color.Orange1);

        await MonitorScenario.RunStartupAsync();
        await MonitorScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]monitor stopped — bye.[/]");
    }
}
