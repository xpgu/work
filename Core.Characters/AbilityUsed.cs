namespace Core.Characters;

/// <summary>A character used an ability on a target (published before the effect).</summary>
public sealed record AbilityUsed(Character Actor, Ability Ability, Character Target) : GameEvent;