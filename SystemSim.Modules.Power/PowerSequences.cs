using SystemSim.Core;

namespace SystemSim.Modules.Power;

/// <summary>
/// Reactor and power-distribution console. Signature visual: GW outputs,
/// percentage allocations per consumer system, fuel pellet counts.
/// </summary>
public static class PowerSequences
{
    private static readonly string[] Consumers =
    {
        "drive", "shields", "weapons", "sensors", "lifesupport",
        "thermal", "computer", "transporters", "tractor", "comm",
        "deflector", "internal lighting"
    };

    private static readonly string[] PowerBuses =
    {
        "primary bus A", "primary bus B", "secondary bus C",
        "emergency bus E", "ordnance bus W"
    };

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Steady reactor cycle.</summary>
    public static IEnumerable<LogEntry> ReactorCycle()
    {
        var output = RandomData.RandomInt(420, 1_800) / 10.0;
        var temp   = RandomData.RandomInt(2_100, 2_400);

        yield return LogEntry.Debug("REACTOR",
            $"fuel injection — {Palette.Hot($"{RandomData.RandomInt(2, 12)}")} deuterium pellets",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Trace("REACTOR",
            $"fusion reaction stable · core temp {Palette.Hot($"{temp} K")} · containment {Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("REACTOR",
            $"output {Palette.Hot($"{output:F1} GW")} · efficiency {Palette.Hot($"{RandomData.RandomInt(92, 99)}.{RandomData.RandomInt(0, 99):D2}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("GRID",
            $"distributed: drive {Palette.Hot($"{RandomData.RandomInt(20, 60)}%")} · shields {Palette.Hot($"{RandomData.RandomInt(10, 35)}%")} · house {Palette.Hot($"{RandomData.RandomInt(15, 30)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Load balancing in response to demand shift.</summary>
    public static IEnumerable<LogEntry> LoadBalance()
    {
        var consumer = Consumers.Pick();
        var delta = RandomData.RandomInt(20, 240) / 10.0;

        yield return LogEntry.Debug("GRID",
            $"demand spike from {Palette.Cold(consumer)}: +{Palette.Hot($"{delta:F1} MW")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("GRID",
            $"re-balancing across buses · transient duration {Palette.Hot($"{RandomData.RandomInt(20, 240)}ms")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("GRID",
            $"new allocation stable · headroom {Palette.Hot($"{RandomData.RandomInt(8, 40)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Fuel refueling cycle.</summary>
    public static IEnumerable<LogEntry> Refueling()
    {
        var grams = RandomData.RandomInt(40, 480) / 10.0;

        yield return LogEntry.Info("FUEL",
            $"refueling cycle initiated · {Palette.Hot($"{grams:F1} g")} antimatter from secondary tank",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("FUEL",
            $"magnetic confinement at {Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")} during transfer",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Debug("FUEL",
            $"primary tank now at {Palette.Hot($"{RandomData.RandomInt(60, 95)}%")} capacity",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Reactor scram (emergency shutdown).</summary>
    public static IEnumerable<LogEntry> ReactorScram()
    {
        yield return LogEntry.Error("REACTOR",
            $"[red]SCRAM[/] — automatic shutdown triggered · containment {Palette.Hot($"{RandomData.RandomInt(82, 92)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Warn("GRID",
            $"main bus dropped · switching to {Palette.Cold("aux power")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("AUX",
            $"battery banks online · {Palette.Hot($"{RandomData.RandomInt(180, 480)} MW")} available for {Palette.Hot($"{RandomData.RandomInt(40, 240)} min")}",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Info("REACTOR",
            $"core cooling — temp {Palette.Hot($"{RandomData.RandomInt(1_800, 2_100)} K")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("REACTOR",
            $"restart sequence armed — awaiting engineering authorization",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Auxiliary power online.</summary>
    public static IEnumerable<LogEntry> AuxiliaryOnline()
    {
        yield return LogEntry.Debug("AUX",
            $"bringing auxiliary generator online for scheduled load test",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("AUX",
            $"output ramping · {Palette.Hot($"{RandomData.RandomInt(80, 200)} MW")} achieved",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Info("AUX",
            $"aux power generator at standby · ready for failover",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Routine grid scan for faults.</summary>
    public static IEnumerable<LogEntry> GridScan()
    {
        var nodes = RandomData.RandomInt(80, 480);

        yield return LogEntry.Trace("GRID",
            $"sweeping {Palette.Hot($"{nodes}")} distribution nodes for fault signatures",
            delayAfter: RandomData.RandomInt(400, 1000));

        if (RandomData.Chance(0.15))
        {
            yield return LogEntry.Warn("GRID",
                $"degraded node detected — {Palette.Cold(PowerBuses.Pick())} relay [yellow]R-{RandomData.ShortId(4).ToUpperInvariant()}[/] flagged for inspection",
                delayAfter: RandomData.RandomInt(100, 300));
        }
        else
        {
            yield return LogEntry.Debug("GRID",
                $"all nodes nominal · scan complete in {Palette.Hot($"{RandomData.RandomInt(80, 320)}ms")}",
                delayAfter: RandomData.RandomInt(100, 300));
        }
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (ReactorCycle,      36),
        (LoadBalance,       20),
        (GridScan,          18),
        (Refueling,         12),
        (AuxiliaryOnline,    8),
        (ReactorScram,       3)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("REACTOR",
                $"output={Palette.Hot($"{RandomData.RandomInt(420, 1800) / 10.0:F1} GW")} temp={Palette.Hot($"{RandomData.RandomInt(2100, 2400)} K")} containment={Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")}"),
            () => LogEntry.Debug("GRID",
                $"bus voltage {Palette.Hot($"{RandomData.RandomInt(11_800, 12_400)} V")} · frequency {Palette.Hot($"{RandomData.RandomInt(599, 601)}.{RandomData.RandomInt(0, 99):D2} Hz")}"),
            () => LogEntry.Trace("FUEL",
                $"antimatter reserve {Palette.Hot($"{RandomData.RandomInt(40, 99)}.{RandomData.RandomInt(0, 99):D2}%")} · deuterium {Palette.Hot($"{RandomData.RandomInt(60, 100)}%")}"),
            () => LogEntry.Debug("AUX",
                $"battery banks at {Palette.Hot($"{RandomData.RandomInt(88, 100)}%")} state of charge"),
            () => LogEntry.Trace("GRID",
                $"top consumer: {Palette.Cold(Consumers.Pick())} drawing {Palette.Hot($"{RandomData.RandomInt(40, 480)} MW")}"),
            () => LogEntry.Debug("REACTOR",
                $"reaction rate {Palette.Hot($"{RandomData.RandomInt(800, 2400) / 10.0:F1} × 10²⁰ events/s")}"),
            () => LogEntry.Trace("GRID",
                $"{Palette.Cold(PowerBuses.Pick())} loaded to {Palette.Hot($"{RandomData.RandomInt(40, 88)}%")} of capacity")
        };
        return picks.Pick()();
    }
}
