namespace SystemSim.Core;

/// <summary>
/// Curated set of Spectre.Console color names that read well on a dark
/// terminal background. Avoids near-black, dim grey, and low-contrast hues.
/// Use <see cref="RandomReadable"/> for variety while staying legible.
/// </summary>
public static class Palette
{
    /// <summary>
    /// Bright, high-contrast colors safe to use for primary text on a dark
    /// console. These are all Spectre.Console named colors.
    /// </summary>
    public static readonly string[] Readable =
    {
        "cyan1",
        "aqua",
        "deepskyblue1",
        "lightskyblue1",
        "springgreen1",
        "green",
        "greenyellow",
        "yellow",
        "gold1",
        "orange1",
        "lightsalmon1",
        "hotpink",
        "magenta1",
        "mediumorchid1",
        "plum2",
        "white",
        "lightcyan1"
    };

    /// <summary>
    /// Cooler subset — good for "normal" / informational lines so the eye has
    /// a baseline before warmer accent colors appear.
    /// </summary>
    public static readonly string[] Cool =
    {
        "cyan1", "aqua", "deepskyblue1", "lightskyblue1",
        "springgreen1", "green", "lightcyan1"
    };

    /// <summary>
    /// Warmer subset — used to highlight values, identifiers, counts, etc.
    /// </summary>
    public static readonly string[] Warm =
    {
        "yellow", "gold1", "orange1", "lightsalmon1",
        "hotpink", "magenta1", "mediumorchid1", "plum2", "greenyellow"
    };

    public static string RandomReadable() => Readable[RandomData.Rng.Next(Readable.Length)];
    public static string RandomCool()     => Cool[RandomData.Rng.Next(Cool.Length)];
    public static string RandomWarm()     => Warm[RandomData.Rng.Next(Warm.Length)];

    /// <summary>
    /// Wraps text in a randomly chosen readable color using Spectre markup.
    /// </summary>
    public static string Rainbow(string text) => $"[{RandomReadable()}]{text}[/]";

    /// <summary>
    /// Wraps text in a cool-tone color — use for labels/identifiers.
    /// </summary>
    public static string Cold(string text) => $"[{RandomCool()}]{text}[/]";

    /// <summary>
    /// Wraps text in a warm-tone color — use for highlighted values/counts.
    /// </summary>
    public static string Hot(string text) => $"[{RandomWarm()}]{text}[/]";
}
