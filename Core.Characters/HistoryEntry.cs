namespace Core.Characters;

/// <summary>One line of the game history. Turn 0 means "outside of a turn-based game".</summary>
public sealed record HistoryEntry(int Turn, string Text);