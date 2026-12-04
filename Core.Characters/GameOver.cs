namespace Core.Characters;

/// <summary>The game is over; the winner is the last character left alive.</summary>
public sealed record GameOver(Character? Winner) : GameEvent;