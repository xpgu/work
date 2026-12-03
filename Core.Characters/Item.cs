namespace Core.Characters;

/// <summary>
/// An equippable item that modifies character stats.
/// </summary>
public class Item : GameEntity
{
    /// <summary>Bonus added to the attack power.</summary>
    public int AttackBonus { get; }

    /// <summary>Bonus added to the armor.</summary>
    public int ArmorBonus { get; }

    /// <summary>Which character classes may use the item.</summary>
    public UsageRule Usage { get; }

    /// <summary>Creates an item with the given name, bonuses and allowed classes (none = anyone).</summary>
    public Item(string name, int attackBonus = 0, int armorBonus = 0, params CharacterClass[] allowedClasses)
        : base(name)
    {
        AttackBonus = attackBonus;
        ArmorBonus = armorBonus;
        Usage = new UsageRule(allowedClasses);
    }
}