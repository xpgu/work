namespace Core.Characters;

/// <summary>An ability that restores health of the target.</summary>
public sealed class HealAbility : Ability
{
    private readonly int _amount;

    /// <summary>Creates a heal ability.</summary>
    public HealAbility(string name, int amount, UsageRule usage) : base(name, usage) => _amount = amount;

    /// <summary>How many health points are restored.</summary>
    public int Amount => _amount;

    /// <inheritdoc />
    public override string Describe() => $"heals {_amount} HP";

    /// <inheritdoc />
    internal override void Perform(Character actor, Character target) => target.Heal(_amount);
}