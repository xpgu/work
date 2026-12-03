namespace Core.Characters;

/// <summary>A character was healed; Requested is the power of the heal, Restored is what really fitted.</summary>
public sealed record Healed(Character Target, int Requested, int Restored) : GameEvent;