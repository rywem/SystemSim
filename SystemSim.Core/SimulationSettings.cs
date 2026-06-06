namespace SystemSim.Core;

/// <summary>
/// Mutable global settings for the simulation. Each app's Program.cs can
/// override these before calling into the scenarios.
///
/// Two things control pacing:
///   1. <see cref="MinGapMs"/> / <see cref="MaxGapMs"/> — the random pause
///      BETWEEN sequences (and between one-liners). Larger = slower stream.
///   2. <see cref="DelayScale"/> — multiplier applied to every per-entry
///      delay defined inside a sequence. 1.0 = original pacing, 2.0 = twice
///      as slow, 0.5 = twice as fast.
///
/// Use <see cref="SetGap"/> and <see cref="SetScale"/> for clarity, or assign
/// the properties directly.
/// </summary>
public static class SimulationSettings
{
    /// <summary>Lower bound of the random gap between sequences/one-liners.</summary>
    public static int MinGapMs { get; set; } = 400;

    /// <summary>Upper bound of the random gap between sequences/one-liners.</summary>
    public static int MaxGapMs { get; set; } = 1_400;

    /// <summary>Multiplier applied to per-entry delays inside a sequence.</summary>
    public static double DelayScale { get; set; } = 2.5;

    /// <summary>
    /// Set the random-gap range (milliseconds) between sequences/one-liners.
    /// </summary>
    public static void SetGap(int minMs, int maxMs)
    {
        if (minMs < 0) throw new ArgumentOutOfRangeException(nameof(minMs));
        if (maxMs <= minMs) throw new ArgumentOutOfRangeException(nameof(maxMs), "maxMs must be greater than minMs");
        MinGapMs = minMs;
        MaxGapMs = maxMs;
    }

    /// <summary>
    /// Set the multiplier applied to per-entry delays inside a sequence.
    /// 1.0 = original pacing, larger = slower.
    /// </summary>
    public static void SetScale(double scale)
    {
        if (scale <= 0) throw new ArgumentOutOfRangeException(nameof(scale));
        DelayScale = scale;
    }

    /// <summary>Returns a random gap delay using the configured range.</summary>
    public static Task GapDelay(CancellationToken ct = default) =>
        RandomData.DelayJitter(MinGapMs, MaxGapMs);

    /// <summary>
    /// Returns the scaled delay (ms) for a given raw per-entry delay,
    /// rounded to int.
    /// </summary>
    public static int ScaleDelay(int rawMs) =>
        Math.Max(0, (int)(rawMs * DelayScale));
}
