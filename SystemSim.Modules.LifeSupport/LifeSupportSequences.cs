using SystemSim.Core;

namespace SystemSim.Modules.LifeSupport;

/// <summary>
/// Life-support console — atmospheric, gravity, water, and per-deck
/// environmental telemetry. Calmer pacing. Signature visual: gas mixtures
/// in percentages, deck/section references, ppm readings.
/// </summary>
public static class LifeSupportSequences
{
    private static readonly string[] Decks =
    {
        "Deck 1 (Bridge)", "Deck 2 (Officers)", "Deck 3 (Crew quarters A)",
        "Deck 4 (Crew quarters B)", "Deck 5 (Mess)", "Deck 6 (Sickbay)",
        "Deck 7 (Recreation)", "Deck 8 (Engineering)", "Deck 9 (Cargo A)",
        "Deck 10 (Cargo B)", "Deck 11 (Reactor)", "Deck 12 (Drive)"
    };

    private static readonly string[] Sections =
    {
        "fore", "aft", "port", "starboard", "central"
    };

    private static readonly string[] Filters =
    {
        "CO2 scrubber A", "CO2 scrubber B", "particulate filter F-12",
        "humidity exchanger", "trace contaminant trap", "ozone generator"
    };

    private static string DeckSection() =>
        $"{Decks.Pick()} {Sections.Pick()}";

    // ─── Chained sequences ──────────────────────────────────────────────

    /// <summary>Routine atmospheric cycle.</summary>
    public static IEnumerable<LogEntry> AtmosphereCycle()
    {
        var deck = Decks.Pick();
        var co2  = RandomData.RandomInt(380, 920);

        yield return LogEntry.Debug("ATMO",
            $"running atmospheric cycle on {Palette.Cold(deck)}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("ATMO",
            $"sampled: O₂={Palette.Hot("20.94%")} N₂={Palette.Hot("78.09%")} CO₂={Palette.Hot($"{co2} ppm")}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Trace("FILTER",
            $"{Palette.Cold(Filters.Pick())} efficiency {Palette.Hot($"{RandomData.RandomInt(94, 100)}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("ATMO",
            $"cycle complete · CO₂ reduced to {Palette.Hot($"{Math.Max(380, co2 - RandomData.RandomInt(80, 240))} ppm")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Gravity plating fluctuation and correction.</summary>
    public static IEnumerable<LogEntry> GravityFluctuation()
    {
        var section = DeckSection();
        var drift = RandomData.RandomInt(2, 80) / 100.0;

        yield return LogEntry.Warn("GRAV",
            $"gravity plating drift on {Palette.Cold(section)}: {Palette.Hot($"{1.0 + drift:F2} G")}",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("GRAV",
            $"recalibrating gravitational compensators",
            delayAfter: RandomData.RandomInt(600, 1600));

        yield return LogEntry.Info("GRAV",
            $"{Palette.Cold(section)} restored to {Palette.Hot("1.00 G")} ±0.01",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Water recycling cycle.</summary>
    public static IEnumerable<LogEntry> WaterRecycling()
    {
        var liters = RandomData.RandomInt(80, 2400);

        yield return LogEntry.Debug("WATER",
            $"running recycling cycle · input {Palette.Hot($"{liters} L")}",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Trace("WATER",
            $"reverse osmosis stage complete · particulate {Palette.Hot($"{RandomData.RandomInt(2, 28) / 10.0:F1} ppm")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("WATER",
            $"UV sterilization stage · pathogens [green]nil[/]",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Info("WATER",
            $"recovered {Palette.Hot($"{(int)(liters * 0.96)} L")} potable — yield {Palette.Hot("96.4%")}",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Medical bay incident.</summary>
    public static IEnumerable<LogEntry> MedBayAlert()
    {
        var crewId = RandomData.RandomInt(1000, 9999);

        yield return LogEntry.Warn("MED-BAY",
            $"incoming patient — crew member [white]{crewId}[/]",
            delayAfter: RandomData.RandomInt(300, 800));

        yield return LogEntry.Debug("MED-BAY",
            $"vitals: HR {Palette.Hot($"{RandomData.RandomInt(60, 140)} bpm")} BP {Palette.Hot($"{RandomData.RandomInt(80, 180)}/{RandomData.RandomInt(50, 110)}")} SpO₂ {Palette.Hot($"{RandomData.RandomInt(88, 100)}%")}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("MED-BAY",
            $"applying treatment protocol — patient stable",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Info("MED-BAY",
            $"crew member [white]{crewId}[/] released to quarters",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Deck environmental survey.</summary>
    public static IEnumerable<LogEntry> DeckSurvey()
    {
        var deck = Decks.Pick();

        yield return LogEntry.Debug("ENV",
            $"environmental survey of {Palette.Cold(deck)}",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Trace("ENV",
            $"  temperature {Palette.Hot($"{RandomData.RandomInt(190, 230) / 10.0:F1} °C")} · humidity {Palette.Hot($"{RandomData.RandomInt(38, 62)}%")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Trace("ENV",
            $"  pressure {Palette.Hot($"{RandomData.RandomInt(990, 1020) / 10.0:F1} kPa")} · noise {Palette.Hot($"{RandomData.RandomInt(28, 58)} dB")}",
            delayAfter: RandomData.RandomInt(200, 500));

        yield return LogEntry.Info("ENV",
            $"  {Palette.Cold(deck)} nominal across all parameters",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    /// <summary>Emergency deck seal drill.</summary>
    public static IEnumerable<LogEntry> DeckLockdown()
    {
        var deck = Decks.Pick();

        yield return LogEntry.Warn("ATMO",
            $"emergency seal drill on {Palette.Cold(deck)} — bulkheads closing",
            delayAfter: RandomData.RandomInt(400, 1000));

        yield return LogEntry.Debug("ATMO",
            $"crew evacuated · pressure {Palette.Hot($"{RandomData.RandomInt(990, 1020) / 10.0:F1} kPa")}",
            delayAfter: RandomData.RandomInt(600, 1400));

        yield return LogEntry.Info("ATMO",
            $"drill complete · bulkheads reopened",
            delayAfter: RandomData.RandomInt(200, 500));
    }

    // ─── Picker + one-liners ────────────────────────────────────────────

    private static readonly (Func<IEnumerable<LogEntry>> seq, int weight)[] _sequences =
    {
        (DeckSurvey,           32),
        (AtmosphereCycle,      24),
        (WaterRecycling,       18),
        (GravityFluctuation,    8),
        (MedBayAlert,          10),
        (DeckLockdown,          5)
    };

    public static IEnumerable<LogEntry> PickSequence() => Weighted.Pick(_sequences)();

    public static LogEntry RandomOneLiner()
    {
        var picks = new Func<LogEntry>[]
        {
            () => LogEntry.Trace("ATMO",
                $"ship-wide: O₂={Palette.Hot("20.94%")} CO₂={Palette.Hot($"{RandomData.RandomInt(380, 880)} ppm")} pressure={Palette.Hot($"{RandomData.RandomInt(990, 1020) / 10.0:F1} kPa")}"),
            () => LogEntry.Debug("GRAV",
                $"all sections within {Palette.Hot("1.00 G ±0.01")}"),
            () => LogEntry.Trace("WATER",
                $"reserve: potable={Palette.Hot($"{RandomData.RandomInt(28, 84)} m³")} grey={Palette.Hot($"{RandomData.RandomInt(2, 24)} m³")}"),
            () => LogEntry.Debug("ENV",
                $"crew complement {Palette.Hot(RandomData.RandomInt(140, 460).ToString())} of {Palette.Hot("500")} stations occupied"),
            () => LogEntry.Trace("FILTER",
                $"{Palette.Cold(Filters.Pick())} cycled · particulate {Palette.Hot($"{RandomData.RandomInt(2, 28) / 100.0:F2} mg/m³")}"),
            () => LogEntry.Debug("MED-BAY",
                $"sickbay occupancy {Palette.Hot(RandomData.RandomInt(0, 12).ToString())} of 24 beds · routine"),
            () => LogEntry.Trace("ENV",
                $"{Palette.Cold(Decks.Pick())} temp={Palette.Hot($"{RandomData.RandomInt(190, 230) / 10.0:F1} °C")}")
        };
        return picks.Pick()();
    }
}
