namespace Core.Characters;

/// <summary>
/// Base of every ability.
/// Template Method: Apply fixes the order of the steps, subclasses only supply the effect.
/// </summary>
public abstract class Ability : GameEntity
{
    /// <summary>Creates an ability that only the classes of the rule may use.</summary>
    protected Ability(string name, UsageRule usage) : base(name) => Usage = usage;

    /// <summary>Which character classes may use the ability.</summary>
    public UsageRule Usage { get; }

    /// <summary>Short description of the effect.</summary>
    public abstract string Describe();

    /// <summary>The template: announce the use, then perform the effect.</summary>
    internal void Apply(Character actor, Character target)
    {
        Announce(actor, target);
        Perform(actor, target);
    }

    /// <summary>Common step (a hook): every ability announces itself, subclasses may change it.</summary>
    internal virtual void Announce(Character actor, Character target)
        => actor.Publish(new AbilityUsed(actor, this, target));

    /// <summary>The step that differs: what the ability does to the target.</summary>
    internal abstract void Perform(Character actor, Character target);
}