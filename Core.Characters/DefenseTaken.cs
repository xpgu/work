namespace Core.Characters;

/// <summary>A character took a defensive stance.</summary>
public sealed record DefenseTaken(Character Defender) : GameEvent;