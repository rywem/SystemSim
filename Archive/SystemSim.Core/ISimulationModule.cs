namespace SystemSim.Core;

/// <summary>
/// A pluggable simulation module. Each module owns its own banner, startup,
/// and live output loop. The host selects one at runtime via the
/// <c>--module</c> command-line argument.
///
/// To add a new module:
///   1. Create a new class library project that references SystemSim.Core.
///   2. Implement <see cref="ISimulationModule"/>.
///   3. Add a project reference from SystemSim.Host and register the module
///      in <c>SystemSim.Host/Program.cs</c>.
/// </summary>
public interface ISimulationModule
{
    /// <summary>
    /// Short identifier used on the command line, e.g. "client" or "server".
    /// Case-insensitive. Must be unique within the registry.
    /// </summary>
    string Name { get; }

    /// <summary>One-line summary shown by --help.</summary>
    string Description { get; }

    /// <summary>
    /// Runs the module to completion (or until <paramref name="ct"/> is
    /// cancelled). Implementations are responsible for rendering their own
    /// banner, startup, and live loop.
    /// </summary>
    Task RunAsync(CancellationToken ct);
}
