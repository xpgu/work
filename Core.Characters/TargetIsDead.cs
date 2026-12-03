namespace Core.Characters;

/// <summary>A character tried to act on a target that is already dead.</summary>
public sealed record TargetIsDead(Character Target) : GameEvent;