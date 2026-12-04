namespace Core.Characters;

/// <summary>Memento of a turn-based game: who plays, who acts now, which turn it is, who won.</summary>
public sealed record SessionState(string[] Order, string Current, int Turn, string? Winner = null);