using Core.Characters;

namespace Cli.Presenter;

/// <summary>Prints game objects (characters, items, abilities) to the terminal.</summary>
public sealed class CharactersView
{
    private readonly ITerminal _terminal;

    /// <summary>Creates a view that writes to the given terminal.</summary>
    public CharactersView(ITerminal terminal)
        => _terminal = terminal ?? throw new ArgumentNullException(nameof(terminal));

    /// <summary>Short list of characters.</summary>
    public void ListCharacters(IEnumerable<Character> characters)
    {
        var list = characters.ToList();
        if (list.Count == 0)
        {
            _terminal.WriteLine("(none)");
            return;
        }

        foreach (var c in list)
            _terminal.WriteLine($"[{c.Id}] {c.Name} ({c.Class}) HP {c.Health}/{c.MaxHealth}");
    }

    /// <summary>Short list of items.</summary>
    public void ListItems(IEnumerable<Item> items)
    {
        foreach (var i in items)
            _terminal.WriteLine($"[{i.Id}] {i.Name} (attack +{i.AttackBonus}, armor +{i.ArmorBonus}) can use: {i.Usage}");
    }

    /// <summary>Short list of abilities.</summary>
    public void ListAbilities(IEnumerable<Ability> abilities)
    {
        foreach (var a in abilities)
            _terminal.WriteLine($"[{a.Id}] {a.Name} ({a.Describe()}) can use: {a.Usage}");
    }

    /// <summary>Full description of one character.</summary>
    public void ShowCharacter(Character c)
    {
        _terminal.WriteLine($"[{c.Id}] {c.Name}");
        _terminal.WriteLine($"  Class:     {c.Class}");
        _terminal.WriteLine($"  Health:    {c.Health}/{c.MaxHealth}{(c.IsAlive ? "" : " (dead)")}");
        _terminal.WriteLine($"  Attack:    {c.TotalAttack} (base {c.AttackPower})");
        _terminal.WriteLine($"  Armor:     {c.TotalArmor} (base {c.Armor})");
        _terminal.WriteLine($"  Items:     {Names(c.Items)}");
        _terminal.WriteLine($"  Abilities: {Names(c.Abilities)}");
    }

    /// <summary>Full description of one item; <paramref name="all"/> are all characters (to show who equips it).</summary>
    public void ShowItem(Item item, IEnumerable<Character> all)
    {
        _terminal.WriteLine($"[{item.Id}] {item.Name}");
        _terminal.WriteLine($"  Attack bonus: +{item.AttackBonus}");
        _terminal.WriteLine($"  Armor bonus:  +{item.ArmorBonus}");
        _terminal.WriteLine($"  Can use:      {item.Usage}");
        _terminal.WriteLine($"  Equipped by:  {Names(all.Where(c => c.Items.Contains(item)))}");
    }

    /// <summary>Full description of one ability; <paramref name="all"/> are all characters (to show who knows it).</summary>
    public void ShowAbility(Ability ability, IEnumerable<Character> all)
    {
        _terminal.WriteLine($"[{ability.Id}] {ability.Name}");
        _terminal.WriteLine($"  Effect:   {ability.Describe()}");
        _terminal.WriteLine($"  Can use:  {ability.Usage}");
        _terminal.WriteLine($"  Known by: {Names(all.Where(c => c.Abilities.Contains(ability)))}");
    }

    private static string Names<T>(IEnumerable<T> entities) where T : GameEntity
    {
        var list = entities.ToList();
        return list.Count == 0 ? "(none)" : string.Join(", ", list.Select(e => $"{e.Name} [{e.Id}]"));
    }
}