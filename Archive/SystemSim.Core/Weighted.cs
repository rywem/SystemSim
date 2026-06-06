namespace SystemSim.Core;

/// <summary>
/// Generic weighted random picker. Each module's sequences class builds a
/// weighted table and calls <see cref="Pick"/> to choose one entry per tick.
/// </summary>
public static class Weighted
{
    /// <summary>
    /// Picks one entry from <paramref name="items"/> using the supplied
    /// weights. Heavier weights are proportionally more likely.
    /// </summary>
    public static T Pick<T>((T item, int weight)[] items)
    {
        if (items is null || items.Length == 0)
            throw new ArgumentException("Items must not be empty.", nameof(items));

        var total = items.Sum(x => x.weight);
        if (total <= 0)
            throw new ArgumentException("At least one weight must be positive.", nameof(items));

        var roll = RandomData.RandomInt(0, total);
        var cum  = 0;
        foreach (var (item, weight) in items)
        {
            cum += weight;
            if (roll < cum) return item;
        }
        return items[0].item;
    }
}
