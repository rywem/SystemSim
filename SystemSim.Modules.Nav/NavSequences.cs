using SystemSim.Core;

namespace SystemSim.Modules.Nav;

/// <summary>
/// Astrogation / course-plotting console. Signature visual: galactic
/// coordinates, stellar references, ETAs, jump-point lattices.
/// </summary>
public static class NavSequences
{
    private static readonly string[] DestSystems =
    {
        "Sirius-B", "Procyon", "Wolf-359", "Ross-128", "Tau Ceti",
        "Epsilon Eridani", "Vega", "Altair", "Barnard's Star",
        "61 Cygni", "Gliese 581", "Kepler-442", "Trappist-1",
        "Cygnus X-1", "Lalande 21185", "Luyten's Star"
    };

    private static readonly string[] RefStars =
    {
        "Polaris", "Vega", "Sirius", "Canopus", "Rigel", "Betelgeuse",
        "Arcturus", "Spica", "Antares", "Deneb", "Altair"
    };

    private static readonly string[] Hazards =
    {
        "Type-II nebula", "gravitational eddy", "subspace shear",
        "ion storm", "uncharted mass concentration", "binary companion gravity well"
    };

    // NOTE: brackets are doubled ([[ and ]]) because Spectre.Console treats
    // a single [ as the start of a markup tag. [[ and ]] are escape sequences
    // for literal [ and ] in the rendered output.
    private static string GalCoord() =>
        $"[[{RandomData.RandomInt(0, 360):D3}°{RandomData.RandomInt(0, 60):D2}']][[{(RandomData.RandomDouble() * 80 - 40):F2}°]][[{RandomData.RandomInt(2, 980)}ly]]";

    private static string Eta()
    {
        var h = RandomData.RandomInt(0, 96);
        var m = RandomData.RandomInt(0, 60);
        return $"{h:D2}h{m:D2}m";
    }

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Calculate a multi-leg course to destination.</summary>
    public static IEnumerable<LogEntry> CourseCalculation()
    {
        var dest = DestSystems.Pick();
        var legs = RandomData.RandomInt(2, 6);
        var eta  = Eta();

        yield return LogEntry.Info("ASTRO",
            $"course request received — destination {Palette.Cold(dest)}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("ASTRO",
            $"querying stellar database for jump points within {Palette.Hot($"{RandomData.RandomInt(8, 24)} ly")}",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Debug("ASTRO",
            $"plotted {Palette.Hot($"{legs}")} jump legs · total path length {Palette.Hot($"{RandomData.RandomInt(8, 240)}.{RandomData.RandomInt(0, 99):D2} ly")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("NAV",
            $"checking course against hazard registry",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Info("NAV",
            $"course clear to {Palette.Cold(dest)} — ETA {Palette.Hot(eta)}",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Detailed plot of a single jump.</summary>
    public static IEnumerable<LogEntry> JumpPlot()
    {
        var origin = GalCoord();
        var dest   = GalCoord();
        var dist   = RandomData.RandomInt(2, 84) / 10.0;

        yield return LogEntry.Debug("PLOT",
            $"plotting jump from {Palette.Cold(origin)} to {Palette.Cold(dest)}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("PLOT",
            $"computing exit vector — bearing {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}°")} mark {Palette.Hot($"{RandomData.RandomInt(0, 90)}°")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("PLOT",
            $"jump distance {Palette.Hot($"{dist:F1} ly")} · estimated transit {Palette.Hot($"{RandomData.RandomInt(2, 8)}s")} subjective",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("PLOT",
            $"plot transmitted to drive console — awaiting execute order",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Hazard detected requiring course change.</summary>
    public static IEnumerable<LogEntry> HazardAvoidance()
    {
        var hazard = Hazards.Pick();
        var range = RandomData.RandomInt(2, 24);

        yield return LogEntry.Warn("NAV",
            $"hazard detected on current path: [yellow]{hazard}[/] at {Palette.Hot($"{range} ly")} ahead",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("ASTRO",
            $"recomputing — searching for safe diversion within {Palette.Hot($"{RandomData.RandomInt(2, 8)} ly")}",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Info("NAV",
            $"diversion plotted — added {Palette.Hot($"{RandomData.RandomInt(2, 18)}m")} to ETA",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Star fix to verify position.</summary>
    public static IEnumerable<LogEntry> StarFix()
    {
        var a = RefStars.Pick();
        var b = RefStars.Pick();
        var c = RefStars.Pick();

        yield return LogEntry.Debug("NAV",
            $"acquiring fix on reference stars",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("NAV",
            $"bearing to {Palette.Cold(a)}: {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}°{RandomData.RandomInt(0, 60):D2}'")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Trace("NAV",
            $"bearing to {Palette.Cold(b)}: {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}°{RandomData.RandomInt(0, 60):D2}'")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Trace("NAV",
            $"bearing to {Palette.Cold(c)}: {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}°{RandomData.RandomInt(0, 60):D2}'")}",
            delayAfter: RandomData.RandomInt(100, 300));

        yield return LogEntry.Info("NAV",
            $"position confirmed: {Palette.Cold(GalCoord())} · uncertainty {Palette.Hot($"{RandomData.RandomInt(2, 80)} km")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Waypoint reached, next leg.</summary>
    public static IEnumerable<LogEntry> WaypointReached()
    {
        var leg  = RandomData.RandomInt(1, 5);
        var next = DestSystems.Pick();

        yield return LogEntry.Info("NAV",
            $"waypoint {Palette.Hot($"{leg}")} reached — disengaging FTL",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("ASTRO",
            $"loading next leg — heading {Palette.Cold(next)} system",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Info("NAV",
            $"next leg armed — awaiting helm confirmation",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Drift correction.</summary>
    public static IEnumerable<LogEntry> DriftCorrection()
    {
        var drift = RandomData.RandomInt(20, 480);

        yield return LogEntry.Debug("NAV",
            $"course drift detected: {Palette.Hot($"{drift} m/s")} lateral",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("NAV",
            $"correction vector computed — applying via RCS",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("NAV",
            $"drift within tolerance — {Palette.Hot($"{RandomData.RandomInt(0, 12)} m/s")}",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (StarFix,            30),
        (DriftCorrection,    20),
        (JumpPlot,           18),
        (CourseCalculation,  14),
        (HazardAvoidance,     8),
        (WaypointReached,    10)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("NAV",
                $"current position {Palette.Cold(GalCoord())}"),
            () => LogEntry.Debug("NAV",
                $"velocity {Palette.Hot($"{RandomData.RandomInt(2, 88) / 100.0:F2}c")} bearing {Palette.Hot($"{RandomData.RandomInt(0, 360):D3}° mark {RandomData.RandomInt(0, 90):D2}°")}"),
            () => LogEntry.Trace("ASTRO",
                $"nearest charted star: {Palette.Cold(RefStars.Pick())} at {Palette.Hot($"{RandomData.RandomInt(2, 240) / 10.0:F1} ly")}"),
            () => LogEntry.Debug("NAV",
                $"ETA to next waypoint: {Palette.Hot(Eta())}"),
            () => LogEntry.Trace("ASTRO",
                $"gravitational gradient nominal · tidal {Palette.Hot($"{RandomData.RandomInt(2, 88) / 100.0:F2} mGal")}"),
            () => LogEntry.Debug("ASTRO",
                $"updated stellar catalog — {Palette.Hot(RandomData.RandomInt(40, 800).ToString())} new entries this watch")
        };
        return picks.Pick()();
    }
}
