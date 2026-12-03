namespace Core.Characters;

/// <summary>A character took damage; Amount is what was really dealt after armor and defense.</summary>
public sealed record DamageTaken(Character Target, int Amount) : GameEvent;