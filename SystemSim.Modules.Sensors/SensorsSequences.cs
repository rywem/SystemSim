using SystemSim.Core;

namespace SystemSim.Modules.Sensors;

/// <summary>
/// Sensor / scanner console — long-range and short-range scans, contact
/// tracking, anomaly investigation, biosig analysis. Signature visual:
/// contact bearings (bbb° mark mm°), scan ranges in AU / light-seconds,
/// signature classifications.
/// </summary>
public static class SensorsSequences
{
    private static readonly string[] ContactClasses =
    {
        "asteroid", "comet", "debris field", "freighter (civilian)",
        "patrol cutter", "unknown signature", "derelict",
        "energy signature (non-vessel)", "stellar mass concentration",
        "subspace echo"
    };

    private static readonly string[] AnomalyTypes =
    {
        "subspace distortion", "gravitational lensing event",
        "tachyon flux", "neutrino burst", "spatial fold",
        "exotic matter trace", "temporal eddy", "quantum signature"
    };

    private static readonly string[] BioClasses =
    {
        "Class-M humanoid", "Class-K silicate", "exotic plasma-based",
        "carbon-based vertebrate", "swarm intelligence", "microbial colony"
    };

    private static string Bearing() =>
        $"{RandomData.RandomInt(0, 360):D3}° mark {RandomData.RandomInt(0, 90):D2}°";

    private static string Range()
    {
        var roll = RandomData.RandomInt(0, 3);
        return roll switch
        {
            0 => $"{RandomData.RandomInt(2, 980)} km",
            1 => $"{RandomData.RandomInt(2, 1800)} ls",
            _ => $"{RandomData.RandomInt(1, 240) / 10.0:F1} AU"
        };
    }

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Contact appears, gets classified, gets tracked.</summary>
    public static IEnumerable<LogEntry> ContactDetected()
    {
        var contactId = RandomData.ShortId(4).ToUpperInvariant();
        var bearing = Bearing();
        var range = Range();
        var cls = ContactClasses.Pick();

        yield return LogEntry.Info("SCAN",
            $"new contact [white]TGT-{contactId}[/] bearing {Palette.Hot(bearing)} range {Palette.Hot(range)}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("CLASSIFY",
            $"analyzing returns for [white]TGT-{contactId}[/]",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("CLASSIFY",
            $"signature match: {Palette.Cold(cls)} · confidence {Palette.Hot($"{RandomData.RandomInt(72, 99)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("TRACK",
            $"[white]TGT-{contactId}[/] added to track list — velocity vector estimated",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Deep multi-spectrum scan of a target.</summary>
    public static IEnumerable<LogEntry> DeepScan()
    {
        var contactId = RandomData.ShortId(4).ToUpperInvariant();
        var resolution = RandomData.RandomInt(8, 480);

        yield return LogEntry.Debug("SCAN",
            $"deep scan initiated on [white]TGT-{contactId}[/] · resolution {Palette.Hot($"{resolution} m")}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Trace("EM-ARRAY",
            $"EM band sweep: {Palette.Hot("3 MHz — 12 THz")} · {Palette.Hot(RandomData.RandomInt(20, 240).ToString())} sources detected",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("GRAVIMETRIC",
            $"gravimetric profile: mass est. {Palette.Hot($"{RandomData.RandomInt(20, 88_000)} tonnes")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("BIO-SCAN",
            $"biological signatures: {Palette.Hot(RandomData.Chance(0.4) ? RandomData.RandomInt(1, 480).ToString() : "0")} entities detected",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("SCAN",
            $"deep scan complete for [white]TGT-{contactId}[/]",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Anomaly investigation.</summary>
    public static IEnumerable<LogEntry> AnomalyInvestigation()
    {
        var anom = AnomalyTypes.Pick();
        var bearing = Bearing();

        yield return LogEntry.Warn("SCAN",
            $"anomalous reading detected: [yellow]{anom}[/] bearing {Palette.Hot(bearing)}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("GRAVIMETRIC",
            $"gravimetric flux {Palette.Hot($"{RandomData.RandomInt(80, 4_800)} μGal/m")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("EM-ARRAY",
            $"correlated EM disturbance · spectrum centered {Palette.Hot($"{RandomData.RandomInt(40, 800)} THz")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Info("SCAN",
            $"anomaly catalogued as [white]ANOM-{RandomData.ShortId(6).ToUpperInvariant()}[/] — flagged for science review",
            delayAfter: RandomData.RandomInt(100, 300));
    }

    /// <summary>Lifeform analysis.</summary>
    public static IEnumerable<LogEntry> LifeformScan()
    {
        var n = RandomData.RandomInt(1, 12);
        var cls = BioClasses.Pick();

        yield return LogEntry.Info("BIO-SCAN",
            $"life signs detected — {Palette.Hot($"{n}")} signatures",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("BIO-SCAN",
            $"analyzing protein structures and metabolic profile",
            delayAfter: RandomData.RandomInt(600, 1600));

        yield return LogEntry.Debug("BIO-SCAN",
            $"classification: {Palette.Cold(cls)} · ambient temp {Palette.Hot($"{RandomData.RandomInt(-40, 38)} °C")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Routine sensor sweep.</summary>
    public static IEnumerable<LogEntry> SensorSweep()
    {
        var range = RandomData.RandomInt(2, 24);
        var ctcts = RandomData.RandomInt(8, 240);

        yield return LogEntry.Debug("SCAN",
            $"scheduled wide-band sweep · range {Palette.Hot($"{range} AU")}",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Trace("SCAN",
            $"sweep complete · {Palette.Hot($"{ctcts}")} known contacts confirmed",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Contact lost from tracking.</summary>
    public static IEnumerable<LogEntry> ContactLost()
    {
        var contactId = RandomData.ShortId(4).ToUpperInvariant();

        yield return LogEntry.Warn("TRACK",
            $"track lost on [white]TGT-{contactId}[/] — re-acquiring",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("SCAN",
            $"narrow-band search at last known bearing",
            delayAfter: RandomData.RandomInt(600, 1600));

        if (RandomData.Chance(0.7))
        {
            yield return LogEntry.Info("TRACK",
                $"[white]TGT-{contactId}[/] reacquired at {Palette.Hot(Bearing())}",
                delayAfter: RandomData.RandomInt(100, 300));
        }
        else
        {
            yield return LogEntry.Info("TRACK",
                $"[white]TGT-{contactId}[/] beyond sensor range — track dropped",
                delayAfter: RandomData.RandomInt(100, 300));
        }
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (SensorSweep,            28),
        (ContactDetected,        22),
        (DeepScan,               16),
        (AnomalyInvestigation,    8),
        (LifeformScan,           14),
        (ContactLost,            12)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("SCAN",
                $"effective range {Palette.Hot($"{RandomData.RandomInt(8, 24)} AU")} · {Palette.Hot(RandomData.RandomInt(20, 480).ToString())} contacts tracked"),
            () => LogEntry.Debug("EM-ARRAY",
                $"background radiation {Palette.Hot($"{RandomData.RandomInt(2, 88) / 100.0:F2} μSv/h")} · stable"),
            () => LogEntry.Trace("GRAVIMETRIC",
                $"local gradient {Palette.Hot($"{RandomData.RandomInt(2, 88) / 100.0:F2} mGal")} · ambient mass distribution nominal"),
            () => LogEntry.Trace("SCAN",
                $"contact [white]TGT-{RandomData.ShortId(4).ToUpperInvariant()}[/] updated · range {Palette.Hot(Range())}"),
            () => LogEntry.Debug("BIO-SCAN",
                $"no anomalous biosigs within {Palette.Hot($"{RandomData.RandomInt(20, 480)} ls")}"),
            () => LogEntry.Trace("EM-ARRAY",
                $"detected subspace transmission · band {Palette.Hot($"{RandomData.RandomInt(20, 800)} kHz")} · decrypting..."),
            () => LogEntry.Debug("SCAN",
                $"sensor array calibration {Palette.Hot($"{RandomData.RandomInt(98, 100)}.{RandomData.RandomInt(0, 99):D2}%")}")
        };
        return picks.Pick()();
    }
}
