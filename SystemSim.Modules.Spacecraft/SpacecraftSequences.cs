using SystemSim.Core;

namespace SystemSim.Modules.Spacecraft;

/// <summary>
/// Spacecraft telemetry — comm passes, maneuvers, observations, eclipse,
/// safe-mode recovery. Signature visual: subsystem prefixes (ADCS, EPS, TCS,
/// COMM, GNC, PAYLOAD) and scientific units (km, kg, °C, mNm, mAh).
/// </summary>
public static class SpacecraftSequences
{
    private static readonly string[] GroundStations =
    {
        "DSN-Goldstone", "DSN-Madrid", "DSN-Canberra",
        "ESTRACK-Kiruna", "ESTRACK-Cebreros", "KSAT-Svalbard"
    };

    private static readonly string[] Targets =
    {
        "M31 (Andromeda)", "Crab Nebula", "Sgr A*", "TRAPPIST-1",
        "Earth limb", "Lunar south pole", "L2 Lagrange point",
        "Jupiter occultation", "Mars opposition"
    };

    private static readonly string[] AnomalyCodes =
    {
        "SAFE-INIT-014", "ADCS-RATE-EXCD-022", "EPS-UV-LOAD-007",
        "TCS-OVERTEMP-031", "COMM-LOSS-101", "GNC-DRIFT-055"
    };

    private static string OrbitTime() =>
        $"T+{RandomData.RandomInt(0, 99):D2}h{RandomData.RandomInt(0, 60):D2}m{RandomData.RandomInt(0, 60):D2}s";

    // NOTE: brackets are doubled ([[ and ]]) because Spectre.Console treats
    // a single [ as the start of a markup tag.
    private static string Quaternion() =>
        $"[[{(RandomData.RandomDouble() - 0.5):F4}, {(RandomData.RandomDouble() - 0.5):F4}, {(RandomData.RandomDouble() - 0.5):F4}, {RandomData.RandomDouble():F4}]]";

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Communication pass with ground station.</summary>
    public static IEnumerable<LogEntry> CommWindow()
    {
        var gs       = GroundStations.Pick();
        var elev     = RandomData.RandomInt(8, 88);
        var durMin   = RandomData.RandomInt(4, 16);
        var packets  = RandomData.RandomInt(800, 24_000);
        var bytes    = packets * RandomData.RandomInt(180, 1_400);

        yield return LogEntry.Info("COMM",
            $"acquisition of signal with {Palette.Cold(gs)}  elev={Palette.Hot($"{elev}°")}",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Debug("COMM",
            $"link established at {Palette.Hot("8.4 GHz X-band")}, BER={Palette.Hot($"1e-{RandomData.RandomInt(6, 12)}")}",
            delayAfter: RandomData.RandomInt(160, 400));

        yield return LogEntry.Trace("COMM",
            $"downlinking telemetry buffer — {Palette.Hot($"{packets:N0}")} packets queued",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Trace("COMM",
            $"received command load from {Palette.Cold(gs)}: {Palette.Hot($"{RandomData.RandomInt(8, 240)}")} commands",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Info("COMM",
            $"loss of signal — pass duration {Palette.Hot($"{durMin}m{RandomData.RandomInt(0,60):D2}s")}, total {Palette.Hot($"{bytes / 1_048_576:N1} MB")} downlinked",
            delayAfter: RandomData.RandomInt(120, 320));
    }

    /// <summary>Orbital maneuver burn.</summary>
    public static IEnumerable<LogEntry> OrbitManeuver()
    {
        var dv      = RandomData.RandomInt(20, 480) / 10.0;
        var burnS   = RandomData.RandomInt(8, 220);
        var fuelKg  = RandomData.RandomInt(1, 40) / 10.0;
        var burnId  = RandomData.ShortId(6);

        yield return LogEntry.Info("GNC",
            $"maneuver {Palette.Cold(burnId)} armed: Δv={Palette.Hot($"{dv:F1} m/s")} duration={Palette.Hot($"{burnS}s")}",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Debug("ADCS",
            $"slewing to burn attitude — quat target {Palette.Cold(Quaternion())}",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Info("PROP",
            $"thruster [white]MR-103[/] firing — chamber pressure={Palette.Hot($"{RandomData.RandomInt(180, 240)} psi")}",
            delayAfter: burnS * 8);  // scaled by SimulationSettings, but feels long

        yield return LogEntry.Info("PROP",
            $"burn complete — consumed {Palette.Hot($"{fuelKg:F1} kg")} hydrazine, residual={Palette.Hot($"{RandomData.RandomInt(180, 240)} kg")}",
            delayAfter: RandomData.RandomInt(200, 600));

        yield return LogEntry.Info("GNC",
            $"orbit re-determined  a={Palette.Hot($"{RandomData.RandomInt(6_700, 42_200)} km")} e={Palette.Hot($"0.{RandomData.RandomInt(1, 99):D4}")}",
            delayAfter: RandomData.RandomInt(160, 400));
    }

    /// <summary>Science observation campaign.</summary>
    public static IEnumerable<LogEntry> ScienceObservation()
    {
        var target = Targets.Pick();
        var intS   = RandomData.RandomInt(60, 1_800);
        var frames = RandomData.RandomInt(40, 480);
        var instr  = new[] { "WFC3", "NIRCam", "MIRI", "STIS" }.Pick();

        yield return LogEntry.Info("PAYLOAD",
            $"observation campaign start — target {Palette.Cold(target)} instrument {Palette.Cold(instr)}",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Debug("ADCS",
            $"fine-pointing locked  pointing error={Palette.Hot($"{RandomData.RandomInt(2, 18)} arcsec")}",
            delayAfter: RandomData.RandomInt(600, 1600));

        yield return LogEntry.Trace("PAYLOAD",
            $"integrating — exposure time={Palette.Hot($"{intS}s")}",
            delayAfter: intS * 5);

        yield return LogEntry.Info("PAYLOAD",
            $"captured {Palette.Hot($"{frames}")} frames, total {Palette.Hot($"{frames * 12:N0} MB")} written to mass memory",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("ADCS",
            $"returning to nominal attitude  quat {Palette.Cold(Quaternion())}",
            delayAfter: RandomData.RandomInt(400, 1200));
    }

    /// <summary>Eclipse entry/exit and battery handover.</summary>
    public static IEnumerable<LogEntry> EclipsePass()
    {
        var durMin = RandomData.RandomInt(18, 38);
        var socIn  = RandomData.RandomInt(82, 99);
        var socOut = socIn - RandomData.RandomInt(8, 22);

        yield return LogEntry.Info("EPS",
            $"entering eclipse — solar input dropping  SoC={Palette.Hot($"{socIn}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("EPS",
            $"battery providing full bus load  current={Palette.Hot($"{RandomData.RandomInt(8, 24)} A")}",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Trace("TCS",
            $"survival heaters armed — instrument bay={Palette.Hot($"{RandomData.RandomInt(-12, 8)} °C")}",
            delayAfter: RandomData.RandomInt(600, 1600));

        yield return LogEntry.Info("EPS",
            $"sun acquisition — solar arrays generating {Palette.Hot($"{RandomData.RandomInt(800, 2_400)} W")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("EPS",
            $"eclipse duration {Palette.Hot($"{durMin}min")}, SoC {Palette.Hot($"{socIn}% → {socOut}%")}, recharge underway",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Anomaly → safe mode → recovery.</summary>
    public static IEnumerable<LogEntry> SafeModeRecovery()
    {
        var code = AnomalyCodes.Pick();

        yield return LogEntry.Warn("FDIR",
            $"anomaly detected: {Palette.Cold(code)} — initiating safe-mode entry",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Debug("FDIR",
            $"halting non-critical loads, payload safed",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Info("ADCS",
            $"acquiring sun-pointed safe attitude",
            delayAfter: RandomData.RandomInt(800, 2000));

        yield return LogEntry.Trace("COMM",
            $"omni-antenna engaged, low-rate beacon active",
            delayAfter: RandomData.RandomInt(2000, 5000));

        yield return LogEntry.Info("COMM",
            $"ground command received — clearing safe mode",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Info("FDIR",
            $"nominal operations resumed",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Star tracker fix.</summary>
    public static IEnumerable<LogEntry> StarTrackerFix()
    {
        var n = RandomData.RandomInt(6, 24);

        yield return LogEntry.Trace("ADCS",
            $"star tracker [white]ST-A[/] identifying field",
            delayAfter: RandomData.RandomInt(400, 1200));

        yield return LogEntry.Debug("ADCS",
            $"matched {Palette.Hot($"{n}")} stars against Hipparcos catalog",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("ADCS",
            $"attitude updated  quat={Palette.Cold(Quaternion())}  σ={Palette.Hot($"{RandomData.RandomInt(2, 14)} arcsec")}",
            delayAfter: RandomData.RandomInt(160, 400));
    }

    // ─── Weighted picker ────────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (StarTrackerFix,       28),
        (CommWindow,           22),
        (ScienceObservation,   18),
        (EclipsePass,          12),
        (OrbitManeuver,         8),
        (SafeModeRecovery,      4)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    // ─── One-liners ─────────────────────────────────────────────────────

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("ADCS",
                $"{OrbitTime()}  body rates ω=[[{Palette.Hot($"{RandomData.RandomInt(-200,200)/1000.0:F3}")}, {Palette.Hot($"{RandomData.RandomInt(-200,200)/1000.0:F3}")}, {Palette.Hot($"{RandomData.RandomInt(-200,200)/1000.0:F3}")}]] °/s"),
            () => LogEntry.Debug("EPS",
                $"bus voltage={Palette.Hot($"{RandomData.RandomInt(280, 320) / 10.0:F1} V")}  load={Palette.Hot($"{RandomData.RandomInt(380, 920)} W")}  SoC={Palette.Hot($"{RandomData.RandomInt(74, 99)}%")}"),
            () => LogEntry.Debug("TCS",
                $"primary bay={Palette.Hot($"{RandomData.RandomInt(14, 24)} °C")}  battery={Palette.Hot($"{RandomData.RandomInt(8, 18)} °C")}  radiator={Palette.Hot($"{RandomData.RandomInt(-80, -40)} °C")}"),
            () => LogEntry.Trace("GNC",
                $"GNSS lock acquired — {Palette.Hot($"{RandomData.RandomInt(6, 14)}")} satellites visible"),
            () => LogEntry.Trace("CDH",
                $"mass memory {Palette.Hot($"{RandomData.RandomInt(28, 88)}%")} used  next dump scheduled at {Palette.Hot(OrbitTime())}"),
            () => LogEntry.Debug("PROP",
                $"tank pressure={Palette.Hot($"{RandomData.RandomInt(180, 240)} psi")}  temperature={Palette.Hot($"{RandomData.RandomInt(12, 22)} °C")}"),
            () => LogEntry.Trace("ADCS",
                $"reaction wheel speeds RW1={Palette.Hot($"{RandomData.RandomInt(-2000, 2000)} rpm")} RW2={Palette.Hot($"{RandomData.RandomInt(-2000, 2000)} rpm")} RW3={Palette.Hot($"{RandomData.RandomInt(-2000, 2000)} rpm")}"),
            () => LogEntry.Debug("MISSION",
                $"next pass with {Palette.Cold(GroundStations.Pick())} in {Palette.Hot($"{RandomData.RandomInt(12, 320)}min")}")
        };
        return picks.Pick()();
    }
}
