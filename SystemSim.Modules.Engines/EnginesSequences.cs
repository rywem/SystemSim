using SystemSim.Core;

namespace SystemSim.Modules.Engines;

/// <summary>
/// FTL drive + sublight engine telemetry. Signature visual: coil charge %,
/// field harmonics, plasma flow rates, jump bubble status.
/// </summary>
public static class EnginesSequences
{
    private static readonly string[] DestSystems =
    {
        "Sirius-B", "Procyon", "Wolf-359", "Ross-128", "Tau Ceti",
        "Epsilon Eridani", "Vega", "Altair", "Barnard's Star",
        "61 Cygni", "Gliese 581", "Kepler-442", "Trappist-1"
    };

    private static readonly string[] CoilNames = { "α-coil", "β-coil", "γ-coil", "δ-coil" };

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Complete FTL jump sequence.</summary>
    public static IEnumerable<LogEntry> JumpSequence()
    {
        var dest    = DestSystems.Pick();
        var ly      = RandomData.RandomInt(2, 84) / 10.0;
        var jumpMs  = RandomData.RandomInt(2_000, 6_000);
        var coilT   = RandomData.RandomInt(820, 940);

        yield return LogEntry.Info("DRIVE",
            $"jump request received — destination {Palette.Cold(dest)} ({Palette.Hot($"{ly:F1} ly")})",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("COIL",
            $"charging drive coils — target {Palette.Hot("100%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("COIL",
            $"{Palette.Cold(CoilNames.Pick())} at {Palette.Hot("47%")} · {Palette.Cold(CoilNames.Pick())} at {Palette.Hot("52%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("COIL",
            $"all coils nominal — temperature {Palette.Hot($"{coilT} K")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("COIL",
            $"coils at {Palette.Hot("100%")} — ready for translation",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("FIELD",
            $"jump bubble forming — field harmonics {Palette.Hot($"{RandomData.RandomInt(96, 100)}.{RandomData.RandomInt(10, 99)}%")}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Info("DRIVE",
            $"[white]TRANSLATION[/] — entering hyperspace",
            delayAfter: jumpMs);

        yield return LogEntry.Info("DRIVE",
            $"[white]ARRIVAL[/] at {Palette.Cold(dest)} — bubble collapse nominal",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("COIL",
            $"coil temperature spiked to {Palette.Hot($"{coilT + RandomData.RandomInt(80, 160)} K")} — initiating cooldown",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Sublight throttle adjustment.</summary>
    public static IEnumerable<LogEntry> SublightAdjust()
    {
        var newVel = RandomData.RandomInt(2, 88) / 100.0;
        var bearing = RandomData.RandomInt(0, 360);

        yield return LogEntry.Debug("DRIVE",
            $"sublight throttle command received: {Palette.Hot($"{newVel:F2}c")} bearing {Palette.Hot($"{bearing:D3}°")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("NACELLES",
            $"plasma flow ramping — port {Palette.Hot($"{RandomData.RandomInt(40, 98)}%")} · starboard {Palette.Hot($"{RandomData.RandomInt(40, 98)}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("DRIVE",
            $"sublight at {Palette.Hot($"{newVel:F2}c")} — drift {Palette.Hot($"{RandomData.RandomInt(0, 12)} m/s")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Coolant cycle.</summary>
    public static IEnumerable<LogEntry> CoolantCycle()
    {
        var coil = CoilNames.Pick();
        var preT = RandomData.RandomInt(880, 960);
        var postT = RandomData.RandomInt(620, 720);

        yield return LogEntry.Debug("THERMAL",
            $"{Palette.Cold(coil)} temperature {Palette.Hot($"{preT} K")} — initiating coolant cycle",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Trace("THERMAL",
            $"coolant flow {Palette.Hot($"{RandomData.RandomInt(8, 24)} L/s")} through {Palette.Cold(coil)} loop",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Debug("THERMAL",
            $"{Palette.Cold(coil)} stabilized at {Palette.Hot($"{postT} K")} — cycle complete",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Field harmonic recalibration.</summary>
    public static IEnumerable<LogEntry> FieldRecalibration()
    {
        var drift = RandomData.RandomInt(20, 80) / 100.0;

        yield return LogEntry.Warn("FIELD",
            $"harmonic drift detected: {Palette.Hot($"{drift:F2}%")} — initiating recalibration",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("FIELD",
            $"sweeping resonance frequencies — {Palette.Hot($"{RandomData.RandomInt(120, 480)} Hz")} band",
            delayAfter: RandomData.RandomInt(800, 1800));

        yield return LogEntry.Debug("FIELD",
            $"locked to new harmonic — coherence {Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("FIELD",
            $"field stable — drift now {Palette.Hot("<0.01%")}",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Emergency drive shutdown.</summary>
    public static IEnumerable<LogEntry> EmergencyShutdown()
    {
        yield return LogEntry.Error("DRIVE",
            $"[red]CRITICAL[/] — coil {Palette.Cold(CoilNames.Pick())} overheat at {Palette.Hot($"{RandomData.RandomInt(1100, 1400)} K")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Warn("DRIVE",
            $"initiating emergency plasma dump",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("THERMAL",
            $"all loops at maximum flow — {Palette.Hot($"{RandomData.RandomInt(48, 96)} L/s")}",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Info("DRIVE",
            $"coil temperatures dropping — peak {Palette.Hot($"{RandomData.RandomInt(700, 900)} K")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("DRIVE",
            $"drive safed — diagnostic required before next jump",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Antimatter fuel injection.</summary>
    public static IEnumerable<LogEntry> FuelInjection()
    {
        var grams = RandomData.RandomInt(2, 80) / 10.0;

        yield return LogEntry.Debug("FUEL",
            $"antimatter injection request: {Palette.Hot($"{grams:F1} g")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("FUEL",
            $"magnetic confinement at {Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("FUEL",
            $"injection complete — reaction chamber yield {Palette.Hot($"{RandomData.RandomInt(2_000, 8_000)} TJ")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (SublightAdjust,      30),
        (CoolantCycle,        22),
        (FieldRecalibration,  18),
        (FuelInjection,       12),
        (JumpSequence,        14),
        (EmergencyShutdown,    4)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("COIL",
                $"{Palette.Cold(CoilNames.Pick())} temp={Palette.Hot($"{RandomData.RandomInt(620, 880)} K")} charge={Palette.Hot($"{RandomData.RandomInt(0, 100)}%")}"),
            () => LogEntry.Debug("FIELD",
                $"harmonics stable · coherence={Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")} drift=[grey]<0.01%[/]"),
            () => LogEntry.Trace("NACELLES",
                $"plasma flow port={Palette.Hot($"{RandomData.RandomInt(40, 100)}%")} starboard={Palette.Hot($"{RandomData.RandomInt(40, 100)}%")}"),
            () => LogEntry.Debug("FUEL",
                $"antimatter reserve {Palette.Hot($"{RandomData.RandomInt(40, 99)}.{RandomData.RandomInt(0, 99):D2}%")} · deuterium {Palette.Hot($"{RandomData.RandomInt(60, 100)}%")}"),
            () => LogEntry.Debug("DRIVE",
                $"current velocity {Palette.Hot($"{RandomData.RandomInt(2, 88) / 100.0:F2}c")} bearing {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}°")}"),
            () => LogEntry.Trace("THERMAL",
                $"coolant inlet {Palette.Hot($"{RandomData.RandomInt(280, 320)} K")} outlet {Palette.Hot($"{RandomData.RandomInt(420, 580)} K")}"),
            () => LogEntry.Debug("DRIVE",
                $"jump efficiency last transit: {Palette.Hot($"{RandomData.RandomInt(92, 99)}.{RandomData.RandomInt(0, 99):D2}%")}")
        };
        return picks.Pick()();
    }
}
