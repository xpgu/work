namespace Core.Explorer;

/// <summary>One line of a page: its 1-based number and its text.</summary>
public sealed record NumberedLine(int Number, string Text);