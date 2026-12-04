namespace Core.Characters;

/// <summary>A new turn begins: this character acts now.</summary>
public sealed record TurnStarted(Character Actor, int Turn) : GameEvent;