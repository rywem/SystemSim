using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Db;

internal static class DbScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold green]Database startup[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync("Opening database...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Opening data files",                  "data files opened"),
                    ("Validating page checksums",           "checksums verified"),
                    ("Replaying WAL since last checkpoint", "WAL replay complete"),
                    ("Recovering uncommitted transactions",  "recovery done"),
                    ("Starting background writers",          "bgwriter ready"),
                    ("Initializing buffer pool",             "buffer pool warmed"),
                    ("Listening on tcp/5432",                "accepting connections")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[green]{status}...[/]");
                    await RandomData.DelayJitter(200, 600);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold green]Engine activity[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to shut down the engine.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.7))
            {
                foreach (var entry in DbSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = DbSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class DbModule : ISimulationModule
{
    public string Name        => "db";
    public string Description => "Database engine — queries, transactions, replication, vacuum";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "db";

        Banner.Render(
            title:    "DATABASE",
            subtitle: "engine process · build 2026.05.24",
            accent:   Color.Green1);

        await DbScenario.RunStartupAsync();
        await DbScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]engine shut down — bye.[/]");
    }
}
