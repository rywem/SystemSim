using Spectre.Console;
using SystemSim.Core;
using SystemSim.Host;
using SystemSim.Modules.Client;
using SystemSim.Modules.Server;
using SystemSim.Modules.Etl;
using SystemSim.Modules.Db;
using SystemSim.Modules.Compiler;
using SystemSim.Modules.Monitor;
using SystemSim.Modules.Spacecraft;
using SystemSim.Modules.Engines;
using SystemSim.Modules.Nav;
using SystemSim.Modules.Sensors;
using SystemSim.Modules.LifeSupport;
using SystemSim.Modules.Power;
using SystemSim.Modules.Damage;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ─── Default pacing (overridable from CLI) ─────────────────────────────────
SimulationSettings.SetGap(minMs: 400, maxMs: 1_500);
SimulationSettings.SetScale(2.5);

// ─── Register modules ──────────────────────────────────────────────────────
// To add another module: reference its project in SystemSim.Host.csproj and
// add a Register(...) line below.
ModuleRegistry.Register(new ClientModule());
ModuleRegistry.Register(new ServerModule());
ModuleRegistry.Register(new EtlModule());
ModuleRegistry.Register(new DbModule());
ModuleRegistry.Register(new CompilerModule());
ModuleRegistry.Register(new MonitorModule());
ModuleRegistry.Register(new SpacecraftModule());
// Ship subsystems
ModuleRegistry.Register(new EnginesModule());
ModuleRegistry.Register(new NavModule());
ModuleRegistry.Register(new SensorsModule());
ModuleRegistry.Register(new LifeSupportModule());
ModuleRegistry.Register(new PowerModule());
ModuleRegistry.Register(new DamageModule());

// ─── Parse args ────────────────────────────────────────────────────────────
var cli = CliArgs.Parse(args);

if (cli.ErrorMessage is not null)
{
    AnsiConsole.MarkupLine($"[red]error:[/] {cli.ErrorMessage}");
    AnsiConsole.WriteLine();
    PrintUsage();
    return 1;
}

if (cli.ShowHelp)
{
    PrintUsage();
    return 0;
}

if (string.IsNullOrWhiteSpace(cli.ModuleName))
{
    AnsiConsole.MarkupLine("[red]error:[/] --module is required");
    AnsiConsole.WriteLine();
    PrintUsage();
    return 1;
}

var module = ModuleRegistry.Get(cli.ModuleName);
if (module is null)
{
    AnsiConsole.MarkupLine($"[red]error:[/] unknown module '{cli.ModuleName}'");
    AnsiConsole.WriteLine();
    PrintUsage();
    return 1;
}

// ─── Apply CLI overrides ───────────────────────────────────────────────────
if (cli.Gap   is { } gap)   SimulationSettings.SetGap(gap.Min, gap.Max);
if (cli.Scale is { } scale) SimulationSettings.SetScale(scale);

// ─── Run ───────────────────────────────────────────────────────────────────
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    await module.RunAsync(cts.Token);
}
catch (OperationCanceledException)
{
    // graceful shutdown via Ctrl+C
}

return 0;

// ─── Helpers ───────────────────────────────────────────────────────────────
static void PrintUsage()
{
    AnsiConsole.MarkupLine("[bold]SystemSim[/] — pluggable console-output simulator");
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[bold]Usage:[/]");
    AnsiConsole.MarkupLine("  SystemSim --module <name> [[--gap min,max]] [[--scale n]]");
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[bold]Options:[/]");
    AnsiConsole.MarkupLine("  [cyan]--module <name>[/]   which simulation to run (required)");
    AnsiConsole.MarkupLine("  [cyan]--gap min,max[/]     inter-line random delay range in ms (default 400,1500)");
    AnsiConsole.MarkupLine("  [cyan]--scale n[/]         multiplier on per-entry delays (default 2.5)");
    AnsiConsole.MarkupLine("  [cyan]-h, --help[/]        show this help and exit");
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[bold]Available modules:[/]");
    foreach (var m in ModuleRegistry.All)
    {
        AnsiConsole.MarkupLine($"  [green]{m.Name,-10}[/]  {m.Description}");
    }
    AnsiConsole.WriteLine();
    AnsiConsole.MarkupLine("[bold]Examples:[/]");
    AnsiConsole.MarkupLine("  [grey]SystemSim --module client[/]");
    AnsiConsole.MarkupLine("  [grey]SystemSim --module server --gap 800,2500 --scale 3.0[/]");
}
