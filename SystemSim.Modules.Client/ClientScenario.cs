using Spectre.Console;
using SystemSim.Core;

namespace SystemSim.Modules.Client;

/// <summary>
/// Client-flavored phases used by <see cref="ClientModule"/>.
/// </summary>
internal static class ClientScenario
{
    public static async Task RunStartupAsync()
    {
        AnsiConsole.Write(new Rule("[bold cyan]Initialization[/]") { Justification = Justify.Left });

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("cyan"))
            .StartAsync("Loading configuration...", async ctx =>
            {
                var steps = new (string status, string done)[]
                {
                    ("Reading appsettings.json",      "configuration loaded"),
                    ("Resolving service endpoints",    "endpoints resolved"),
                    ("Validating credentials",         "credentials validated"),
                    ("Opening session with server",    "session established"),
                    ("Subscribing to update channel",  "subscribed"),
                    ("Hydrating local cache",          "cache hydrated"),
                    ("Warming HTTP connection pool",   "pool warmed")
                };

                foreach (var (status, done) in steps)
                {
                    ctx.Status($"[cyan]{status}...[/]");
                    await RandomData.DelayJitter(250, 600);
                    LogWriter.Info("startup", $"[green]✓[/] {done}");
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunInitialSyncAsync()
    {
        AnsiConsole.Write(new Rule("[bold cyan]Initial sync[/]") { Justification = Justify.Left });

        await AnsiConsole.Progress()
            .Columns(new ProgressColumn[]
            {
                new TaskDescriptionColumn(),
                new ProgressBarColumn(),
                new PercentageColumn(),
                new RemainingTimeColumn(),
                new SpinnerColumn()
            })
            .StartAsync(async ctx =>
            {
                var fetch  = ctx.AddTask("[green]Fetching catalog[/]",     maxValue: 100);
                var verify = ctx.AddTask("[yellow]Verifying checksums[/]", maxValue: 100);
                var apply  = ctx.AddTask("[aqua]Applying updates[/]",      maxValue: 100);

                while (!ctx.IsFinished)
                {
                    fetch.Increment(RandomData.RandomDouble() * 3);
                    if (fetch.Value > 25) verify.Increment(RandomData.RandomDouble() * 2.4);
                    if (verify.Value > 30) apply.Increment(RandomData.RandomDouble() * 1.8);
                    await Task.Delay(90);
                }
            });

        AnsiConsole.WriteLine();
    }

    public static async Task RunLiveActivityAsync(CancellationToken ct)
    {
        AnsiConsole.Write(new Rule("[bold cyan]Live activity[/]") { Justification = Justify.Left });
        AnsiConsole.MarkupLine("[grey]Press Ctrl+C to disconnect.[/]");
        AnsiConsole.WriteLine();

        while (!ct.IsCancellationRequested)
        {
            if (RandomData.Chance(0.6))
            {
                foreach (var entry in ClientSequences.PickSequence())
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
                var entry = ClientSequences.RandomOneLiner();
                LogWriter.Write(entry.Level, entry.Source, entry.Message);
            }

            await SimulationSettings.GapDelay(ct);
        }
    }
}
