using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Server;

/// <summary>
/// Server-flavored phases used by <see cref="ServerModule"/>.
/// </summary>
internal static class ServerScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold magenta]Boot sequence[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("magenta"))
            .StartAsync("Loading modules...", async ctx =>
            {
                foreach (var module in RandomData.Modules)
                {
                    ctx.Status($"[magenta]loading[/] [white]{module}[/]");
                    await RandomData.DelayJitter(60, 180);
                    LogWriter.Info("host", $"loaded {Palette.Cold(module)} [grey]({RandomData.RandomInt(8, 220)}ms)[/]");
                }
            });

        LogWriter.Info("kestrel", $"now listening on {Palette.Cold("http://0.0.0.0:5080")}");
        LogWriter.Info("kestrel", $"now listening on {Palette.Cold("https://0.0.0.0:5443")}");
        LogWriter.Info("host",    "application started — press Ctrl+C to shut down");
        AnsiConsole.WriteLine();
    }

    public static async Task RenderHealthSnapshotAsync()
    {
        AnsiConsole.Write(new Rule("[bold magenta]Service health[/]") { Justification = Justify.Left });

        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey);
        table.AddColumn("[bold]Service[/]");
        table.AddColumn("[bold]Host[/]");
        table.AddColumn("[bold]Latency[/]");
        table.AddColumn("[bold]Connections[/]");
        table.AddColumn("[bold]Status[/]");

        foreach (var svc in RandomData.Services.Take(10))
        {
            var host = RandomData.Hosts.Pick();
            var latency = RandomData.RandomInt(2, 180);
            var conns = RandomData.RandomInt(0, 240);
            var ok = RandomData.RandomDouble() > 0.1;
            var status = ok ? "[green]HEALTHY[/]" : "[yellow]DEGRADED[/]";
            var lc = latency < 50 ? "green" : latency < 120 ? "yellow" : "red";
            table.AddRow(svc, $"[grey]{host}[/]", $"[{lc}]{latency} ms[/]", conns.ToString(), status);
            await Task.Delay(40);
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveDiagnosticsAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold magenta]Diagnostics stream[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to stop the host.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.65))
            {
                foreach (var entry in ServerSequences.PickSequence())
                {
                    if (ct.IsCancellationRequested) return;
                    LogWriter.Write(entry.Level, entry.Source, entry.Message);
                    var scaled = SimulationSettings.ScaleDelay(entry.DelayMsAfter);
                    if (scaled > 0)
                        await Task.Delay(scaled, ct).ContinueWith(_ => { });
                }
            }
            else
            {
                var entry = ServerSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}
