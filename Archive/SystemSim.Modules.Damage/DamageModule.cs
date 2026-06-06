using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Damage;

internal static class DamageScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold red3]Damage control station[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("red3"))
            .StartAsync("Mustering damage control...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Loading hull schematics",          "schematics loaded"),
                    ("Activating structural sensors",     "sensors live"),
                    ("Mustering repair teams",            "6 teams ready"),
                    ("Inventory check on spare parts",    "inventory verified"),
                    ("Calibrating integrity field",       "field calibrated"),
                    ("Sync with engineering console",     "engineering linked")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[red3]{status}...[/]");
                    await RandomData.DelayJitter(280, 700);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold red3]Damage control log[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to secure the station.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in DamageSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0) await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = DamageSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}

public sealed class DamageModule : ISimulationModule
{
    public string Name        => "damage";
    public string Description => "Ship — hull integrity, repair teams, damage control";

    public async Task RunAsync(CancellationToken ct)
    {
        Console.Title = "damage";

        Banner.Render(
            title:    "DAMAGE CTRL",
            subtitle: "hull / repair console · build 2387.04.12",
            accent:   Color.Red3);

        await DamageScenario.RunStartupAsync();
        await DamageScenario.RunLiveAsync(ct);

        AnsiConsole.MarkupLine("[grey]station secured — bye.[/]");
    }
}
