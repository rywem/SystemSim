using SystemSim.Core;

namespace SystemSim.Modules.Damage;

/// <summary>
/// Damage control / hull integrity console. Signature visual: hull integrity
/// percentages per section, repair team status, breach coordinates.
/// </summary>
public static class DamageSequences
{
    private static readonly string[] Sections =
    {
        "Deck 3 Section A", "Deck 3 Section B", "Deck 5 Section C",
        "Deck 7 Section A", "Deck 7 Section F", "Deck 9 Section B",
        "Deck 11 Section C", "Engineering hull aft", "Saucer rim port",
        "Saucer rim starboard", "Hangar bay outer", "Nacelle pylon port"
    };

    private static readonly string[] RepairTeams =
    {
        "Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot"
    };

    private static readonly string[] DamageCauses =
    {
        "micrometeoroid impact", "thermal stress", "metal fatigue",
        "subspace stress fracture", "EM-induced corrosion",
        "structural resonance", "previous repair degradation"
    };

    private static readonly string[] DamagedSystems =
    {
        "conduit J-14", "EPS relay 7-A", "plasma manifold C-3",
        "data trunk D-22", "coolant line K-9", "structural beam 4-T",
        "atmospheric duct A-18", "gravimetric strut G-2"
    };

    private static string TeamId() =>
        $"{RepairTeams.Pick()}-{RandomData.RandomInt(1, 5)}";

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Hull breach detected, sealed, repaired.</summary>
    public static IEnumerable<LogEntry> HullBreach()
    {
        var section = Sections.Pick();
        var size = RandomData.RandomInt(2, 80) / 10.0;
        var team = TeamId();

        yield return LogEntry.Error("HULL",
            $"[red]HULL BREACH[/] detected on {Palette.Cold(section)} · estimated size {Palette.Hot($"{size:F1} m²")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Warn("HULL",
            $"emergency forcefield deployed across breach · holding",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("REPAIR",
            $"dispatching team [white]{team}[/] to {Palette.Cold(section)}",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Trace("REPAIR",
            $"team [white]{team}[/] arrived · applying structural patch",
            delayAfter: RandomData.RandomInt(1200, 3000));

        yield return LogEntry.Info("HULL",
            $"{Palette.Cold(section)} integrity restored to {Palette.Hot($"{RandomData.RandomInt(94, 100)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("REPAIR",
            $"team [white]{team}[/] returning to ready station",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Micrometeoroid impact — minor damage.</summary>
    public static IEnumerable<LogEntry> MicrometeoroidImpact()
    {
        var section = Sections.Pick();

        yield return LogEntry.Warn("HULL",
            $"impact registered on {Palette.Cold(section)} · particle mass est. {Palette.Hot($"{RandomData.RandomInt(2, 80) / 10.0:F1} g")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("HULL",
            $"surface ablation only · armor integrity {Palette.Hot($"{RandomData.RandomInt(96, 100)}%")}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Trace("HULL",
            $"damage logged for next scheduled hull inspection",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Repair team deployed on a routine repair.</summary>
    public static IEnumerable<LogEntry> RepairDeployed()
    {
        var team = TeamId();
        var sys = DamagedSystems.Pick();
        var section = Sections.Pick();

        yield return LogEntry.Info("REPAIR",
            $"team [white]{team}[/] dispatched to {Palette.Cold(section)} · target: {Palette.Cold(sys)}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("REPAIR",
            $"team [white]{team}[/] on-site · diagnostic in progress",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Debug("REPAIR",
            $"replacing {Palette.Cold(sys)} — est. {Palette.Hot($"{RandomData.RandomInt(20, 90)}min")}",
            delayAfter: RandomData.RandomInt(1200, 3000));

        yield return LogEntry.Info("REPAIR",
            $"team [white]{team}[/] completed work on {Palette.Cold(sys)} · system restored",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Structural stress assessment.</summary>
    public static IEnumerable<LogEntry> StructuralStress()
    {
        var section = Sections.Pick();
        var stress = RandomData.RandomInt(40, 88);

        yield return LogEntry.Warn("STRUCT",
            $"elevated stress on {Palette.Cold(section)} · {Palette.Hot($"{stress}%")} of design limit",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("STRUCT",
            $"structural integrity field boosted by {Palette.Hot($"{RandomData.RandomInt(8, 40)}%")} to compensate",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("STRUCT",
            $"{Palette.Cold(section)} within nominal margin · monitoring",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>System damage and bypass.</summary>
    public static IEnumerable<LogEntry> SystemDamage()
    {
        var sys = DamagedSystems.Pick();
        var cause = DamageCauses.Pick();

        yield return LogEntry.Warn("DC",
            $"{Palette.Cold(sys)} reporting degraded performance · suspected cause: [yellow]{cause}[/]",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("DC",
            $"routing around {Palette.Cold(sys)} via backup pathways",
            delayAfter: RandomData.RandomInt(500, 1200));

        yield return LogEntry.Info("DC",
            $"affected systems operational on backup · queued for repair",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Routine hull inspection.</summary>
    public static IEnumerable<LogEntry> RoutineInspection()
    {
        var section = Sections.Pick();

        yield return LogEntry.Debug("HULL",
            $"scheduled inspection of {Palette.Cold(section)} commencing",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("HULL",
            $"ultrasonic scan complete · {Palette.Hot(RandomData.RandomInt(0, 4).ToString())} microfractures noted",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Info("HULL",
            $"{Palette.Cold(section)} cleared · integrity {Palette.Hot($"{RandomData.RandomInt(98, 100)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (RoutineInspection,     32),
        (RepairDeployed,        18),
        (MicrometeoroidImpact,  16),
        (StructuralStress,      14),
        (SystemDamage,          12),
        (HullBreach,             4)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("HULL",
                $"ship-wide integrity {Palette.Hot($"{RandomData.RandomInt(94, 100)}.{RandomData.RandomInt(0, 99):D2}%")} · all sections nominal"),
            () => LogEntry.Debug("STRUCT",
                $"integrity field draw {Palette.Hot($"{RandomData.RandomInt(8, 80)} MW")} · within budget"),
            () => LogEntry.Trace("REPAIR",
                $"teams available: {Palette.Hot($"{RandomData.RandomInt(2, 6)}")} of 6 · spare parts inventory {Palette.Hot($"{RandomData.RandomInt(60, 98)}%")}"),
            () => LogEntry.Debug("DC",
                $"open work orders: {Palette.Hot(RandomData.RandomInt(0, 24).ToString())} · priority high: {Palette.Hot(RandomData.RandomInt(0, 4).ToString())}"),
            () => LogEntry.Trace("HULL",
                $"{Palette.Cold(Sections.Pick())} integrity {Palette.Hot($"{RandomData.RandomInt(92, 100)}%")}"),
            () => LogEntry.Debug("HULL",
                $"last full inspection cycle completed {Palette.Hot($"{RandomData.RandomInt(2, 88)}h")} ago"),
            () => LogEntry.Trace("STRUCT",
                $"resonance scan: no harmful frequencies detected in last {Palette.Hot($"{RandomData.RandomInt(20, 480)}min")}")
        };
        return picks.Pick()();
    }
}
