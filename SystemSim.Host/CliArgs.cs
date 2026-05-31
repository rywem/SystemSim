namespace SystemSim.Host;

/// <summary>
/// Result of parsing the command line. <see cref="ShowHelp"/> means the host
/// should print usage and exit; <see cref="ErrorMessage"/> means the args
/// were malformed.
/// </summary>
internal sealed class CliArgs
{
    public string?        ModuleName    { get; init; }
    public (int Min, int Max)? Gap      { get; init; }
    public double?        Scale         { get; init; }
    public bool           ShowHelp      { get; init; }
    public string?        ErrorMessage  { get; init; }

    /// <summary>
    /// Parses arguments of the form:
    ///   --module client
    ///   --module=client
    ///   --gap 500,1800     (min,max in ms)
    ///   --scale 2.5
    ///   -h | --help
    /// Unknown flags produce an error.
    /// </summary>
    public static CliArgs Parse(string[] args)
    {
        string?            module = null;
        (int, int)?        gap    = null;
        double?            scale  = null;

        for (int i = 0; i < args.Length; i++)
        {
            var raw = args[i];

            if (raw is "-h" or "--help")
                return new CliArgs { ShowHelp = true };

            // Support both "--flag value" and "--flag=value"
            string key, value;
            var eq = raw.IndexOf('=');
            if (eq > 0)
            {
                key   = raw[..eq];
                value = raw[(eq + 1)..];
            }
            else
            {
                key = raw;
                if (i + 1 >= args.Length)
                    return new CliArgs { ErrorMessage = $"missing value for {key}" };
                value = args[++i];
            }

            switch (key)
            {
                case "--module":
                    module = value;
                    break;

                case "--gap":
                    var parts = value.Split(',', 2);
                    if (parts.Length != 2
                        || !int.TryParse(parts[0], out var min)
                        || !int.TryParse(parts[1], out var max)
                        || min < 0 || max <= min)
                    {
                        return new CliArgs { ErrorMessage = $"invalid --gap value '{value}'; expected min,max (ms)" };
                    }
                    gap = (min, max);
                    break;

                case "--scale":
                    if (!double.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out var s) || s <= 0)
                        return new CliArgs { ErrorMessage = $"invalid --scale value '{value}'; expected positive number" };
                    scale = s;
                    break;

                default:
                    return new CliArgs { ErrorMessage = $"unknown argument '{key}'" };
            }
        }

        return new CliArgs
        {
            ModuleName = module,
            Gap        = gap,
            Scale      = scale
        };
    }
}
