using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.LifeSupport;

internal static class LifeSupportScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold palegreen1]Environmental systems[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("palegreen1"))
            .StartAsync("Starting life support...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Pressurizing all decks",         "decks pressurized"),
                    ("Initializing atmospheric blend",  "atmo blend stable"),
                    ("Energizing gravity plating",      "gravity nominal"),
                    ("Bringing water recycling online", "water systems online"),
                    ("Activating medical bay",          "sickbay ready"),
                    ("Crew muster confirmation",        "complement verified")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[palegreen1]{status}...[/]");
                    await RandomData.DelayJitter(320, 800);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold palegreen1]Environmental telemetry[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stand down.[/]");
        AnsiConsole.WriteLine();

        // Calmer pacing — life support is steady-state
        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.55))
            {
                foreach (var entry in LifeSupportSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = LifeSupportSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class LifeSupportModule : ISimulationModule
{
    public string Name        => "lifesupport";
    public string Description => "Ship — atmosphere, gravity, water, environmental per deck";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "lifesupport";

        Banner.Render(
            title:    "LIFE SUPPORT",
            subtitle: "environmental console · build 2387.04.12",
            accent:   Color.PaleGreen1);

        await LifeSupportScenario.RunStartupAsync();
        await LifeSupportScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]environmental systems holding — bye.[/]");
    }
}
