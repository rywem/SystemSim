namespace SystemSim.Core;

/// <summary>
/// In-memory registry of <see cref="ISimulationModule"/> instances, keyed by
/// <see cref="ISimulationModule.Name"/> (case-insensitive). Populated at host
/// startup; queried by the CLI dispatcher.
/// </summary>
public static class ModuleRegistry
{
    private static readonly Dictionary<string, ISimulationModule> _modules =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Register a module. Replaces any prior module with the same name.</summary>
    public static void Register(ISimulationModule module)
    {
        if (module is null) throw new ArgumentNullException(nameof(module));
        if (string.IsNullOrWhiteSpace(module.Name))
            throw new ArgumentException("Module name must be non-empty.", nameof(module));
        _modules[module.Name] = module;
    }

    /// <summary>Look up a module by name. Returns null if not registered.</summary>
    public static ISimulationModule? Get(string name) =>
        _modules.TryGetValue(name, out var m) ? m : null;

    /// <summary>All registered modules, ordered by name.</summary>
    public static IReadOnlyList<ISimulationModule> All =>
        _modules.Values.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList();
}
