using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Etl;

internal static class EtlScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold aqua]Pipeline orchestrator[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("aqua"))
            .StartAsync("Initializing...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Loading pipeline catalog",          "catalog loaded"),
                    ("Connecting to source databases",     "sources connected"),
                    ("Connecting to data warehouse",       "warehouse connected"),
                    ("Validating transformation rules",    "rules validated"),
                    ("Resolving lineage graph",            "lineage resolved"),
                    ("Starting scheduler",                 "scheduler running")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[aqua]{status}...[/]");
                    await RandomData.DelayJitter(280, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold aqua]Pipeline activity[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stop the orchestrator.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.7))
            {
                foreach (var entry in EtlSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = EtlSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class EtlModule : ISimulationModule
{
    public string Name        => "etl";
    public string Description => "Data pipeline orchestrator — extract, transform, load";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "etl";

        Banner.Render(
            title:    "ETL",
            subtitle: "pipeline orchestrator · build 2026.05.24",
            accent:   Color.Aqua);

        await EtlScenario.RunStartupAsync();
        await EtlScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]orchestrator stopped — bye.[/]");
    }
}
