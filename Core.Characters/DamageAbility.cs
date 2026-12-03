namespace Core.Characters;

/// <summary>An ability that deals damage based on the actor's attack.</summary>
public sealed class DamageAbility : Ability
{
    private readonly int _multiplier;
    private readonly bool _ignoresArmor;

    /// <summary>Creates a damage ability.</summary>
    public DamageAbility(string name, int multiplier, bool ignoresArmor, UsageRule usage) : base(name, usage)
    {
        _multiplier = multiplier;
        _ignoresArmor = ignoresArmor;
    }

    /// <summary>How many times the attack power is multiplied.</summary>
    public int Multiplier => _multiplier;

    /// <summary>Whether the target's armor is ignored.</summary>
    public bool IgnoresArmor => _ignoresArmor;

    /// <inheritdoc />
    public override string Describe() => $"damage x{_multiplier} attack{(_ignoresArmor ? ", ignores armor" : "")}";

    /// <inheritdoc />
    internal override void Perform(Character actor, Character target)
        => target.TakeDamage(actor.TotalAttack * _multiplier + (_ignoresArmor ? target.TotalArmor : 0));
}