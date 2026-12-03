namespace Core.Characters;

/// <summary>A character attacked another one.</summary>
public sealed record AttackPerformed(Character Attacker, Character Target) : GameEvent;