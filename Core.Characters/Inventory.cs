namespace Core.Characters;

/// <summary>
/// Stores items of a character and sums their bonuses.
/// </summary>
internal sealed class Inventory
{
    private readonly List<Item> _items = new();

    /// <summary>Total attack bonus of all items.</summary>
    public int AttackBonus => _items.Sum(i => i.AttackBonus);

    /// <summary>Total armor bonus of all items.</summary>
    public int ArmorBonus => _items.Sum(i => i.ArmorBonus);

    /// <summary>Items of the character (read-only view).</summary>
    public IReadOnlyList<Item> Items => _items;

    /// <summary>Adds an item.</summary>
    public void Add(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }
}