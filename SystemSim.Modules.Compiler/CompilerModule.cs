using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Compiler;

internal static class CompilerScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold gold1]Workspace scan[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("gold1"))
            .StartAsync("Initializing build environment...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Reading solution file",         "solution loaded"),
                    ("Resolving project graph",        "graph resolved"),
                    ("Scanning source tree",           "source tree indexed"),
                    ("Restoring NuGet packages",        "packages restored"),
                    ("Loading analyzers",              "analyzers ready"),
                    ("Initializing build cache",        "cache opened")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[gold1]{status}...[/]");
                    await RandomData.DelayJitter(200, 600);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold gold1]Build activity[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stop.[/]");
        AnsiConsole.WriteLine();

        // Compiler is more bursty — lean a little more toward sequences
        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.75))
            {
                foreach (var entry in CompilerSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = CompilerSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class CompilerModule : ISimulationModule
{
    public string Name        => "compiler";
    public string Description => "Build pipeline — restore, compile, optimize, test";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "compiler";

        Banner.Render(
            title:    "COMPILER",
            subtitle: "build pipeline · build 2026.05.24",
            accent:   Color.Gold1);

        await CompilerScenario.RunStartupAsync();
        await CompilerScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]build daemon stopped — bye.[/]");
    }
}
