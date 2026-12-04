namespace Core.Characters;

/// <summary>
/// Base class for all game characters.
/// Observer: the character is a subject, it publishes events about everything that happens to it
/// and does not know who listens (the log, the statistics, anything else).
/// </summary>
public abstract class Character : GameEntity
{
    private readonly GameEventPublisher _events;
    private readonly Inventory _inventory = new();
    private readonly List<Ability> _abilities = new();
    private bool _isDefending;

    /// <summary>Class of the character (warrior, mage, healer).</summary>
    public abstract CharacterClass Class { get; }

    /// <summary>Current health points.</summary>
    public int Health { get; private set; }

    /// <summary>Maximum health points.</summary>
    public int MaxHealth { get; }

    /// <summary>Base armor value.</summary>
    public int Armor { get; }

    /// <summary>Base attack power.</summary>
    public int AttackPower { get; }

    /// <summary>Whether the character is still alive.</summary>
    public bool IsAlive => Health > 0;

    /// <summary>True while the character holds a defensive stance (the next hit is halved).</summary>
    public bool IsDefending => _isDefending;

    /// <summary>Sets the stance without an event (a turn starts, or a saved game is loaded).</summary>
    internal void SetDefending(bool value) => _isDefending = value;

    /// <summary>Attack power including item bonuses.</summary>
    public int TotalAttack => AttackPower + _inventory.AttackBonus;

    /// <summary>Armor including item bonuses.</summary>
    public int TotalArmor => Armor + _inventory.ArmorBonus;

    /// <summary>Abilities the character knows (read-only view).</summary>
    public IReadOnlyList<Ability> Abilities => _abilities;

    /// <summary>Items the character has equipped (read-only view).</summary>
    public IReadOnlyList<Item> Items => _inventory.Items;

    /// <summary>Extra information about the character (title, element, rarity), if known.</summary>
    public CharacterProfile? Profile { get; internal set; }

    /// <summary>Creates a character with the given stats that publishes its events to the given publisher.</summary>
    protected Character(string name, int health, int armor, int attackPower, GameEventPublisher events)
        : base(name)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(health);

        Health = MaxHealth = health;
        Armor = armor;
        AttackPower = attackPower;
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    /// <summary>Attacks another character.</summary>
    public void Attack(Character target)
    {
        if (!CanAct(target))
            return;

        Publish(new AttackPerformed(this, target));
        target.TakeDamage(TotalAttack);
    }

    /// <summary>Halves the damage of the next incoming attack.</summary>
    public void Defend()
    {
        if (!IsAlive)
            return;

        _isDefending = true;
        Publish(new DefenseTaken(this));
    }

    /// <summary>Equips an item, applying its bonuses.</summary>
    public void Equip(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (!item.Usage.Allows(Class))
            throw new InvalidOperationException($"{Name} ({Class}) cannot use {item.Name}.");

        _inventory.Add(item);
        Publish(new ItemEquipped(this, item));
    }

    /// <summary>Teaches the character an ability.</summary>
    public void Learn(Ability ability)
    {
        ArgumentNullException.ThrowIfNull(ability);

        if (!ability.Usage.Allows(Class))
            throw new InvalidOperationException($"{Name} ({Class}) cannot use {ability.Name}.");

        if (_abilities.Contains(ability))
            throw new InvalidOperationException($"{Name} already knows {ability.Name}.");

        _abilities.Add(ability);
    }

    /// <summary>Uses a known ability on the target (the first known one by default).</summary>
    public void UseAbility(Character target, Ability? ability = null)
    {
        if (!CanAct(target))
            return;

        ability ??= _abilities.FirstOrDefault()
            ?? throw new InvalidOperationException($"{Name} has no abilities.");

        if (!_abilities.Contains(ability))
            throw new InvalidOperationException($"{Name} does not know {ability.Name}.");

        ability.Apply(this, target);
    }

    /// <summary>Sends an event to the subscribers (used by the character and by its abilities).</summary>
    internal void Publish(GameEvent gameEvent) => _events.Publish(gameEvent);

    /// <summary>Applies damage (used only inside the game library).</summary>
    internal void TakeDamage(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage);

        int dealt = DamageCalculator.Calculate(damage, TotalArmor, _isDefending);
        _isDefending = false;
        Health = Math.Max(0, Health - dealt);
        Publish(new DamageTaken(this, dealt));
    }

    /// <summary>Restores health, not above the maximum (used only inside the game library).</summary>
    internal void Heal(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);

        int before = Health;
        Health = Math.Min(MaxHealth, Health + amount);
        Publish(new Healed(this, amount, Health - before));
    }

    /// <summary>Sets the health directly when a saved state is restored.</summary>
    internal void RestoreHealth(int health) => Health = Math.Clamp(health, 0, MaxHealth);

    private bool CanAct(Character target)
    {
        ArgumentNullException.ThrowIfNull(target);

        if (!IsAlive)
        {
            Publish(new ActorIsDead(this));
            return false;
        }

        if (!target.IsAlive)
        {
            Publish(new TargetIsDead(target));
            return false;
        }

        return true;
    }
}