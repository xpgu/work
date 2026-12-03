namespace Core.Characters;

/// <summary>A dead character tried to act.</summary>
public sealed record ActorIsDead(Character Actor) : GameEvent;