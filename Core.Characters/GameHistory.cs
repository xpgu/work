namespace Core.Characters;

/// <summary>Observer pattern: remembers every game event as a line, together with the turn number.</summary>
public sealed class GameHistory : IGameObserver
{
    private readonly List<HistoryEntry> _entries = new();

    /// <summary>The turn that new entries belong to (0 outside of a turn-based game).</summary>
    public int Turn { get; internal set; }

    public IReadOnlyList<HistoryEntry> Entries => _entries;

    public void OnEvent(GameEvent gameEvent)
    {
        string? text = EventDescriber.Describe(gameEvent);

        if (text is not null)
            _entries.Add(new HistoryEntry(Turn, text));
    }

    public void Clear()
    {
        _entries.Clear();
        Turn = 0;
    }

    /// <summary>Replaces the history with saved entries (used when a game is loaded).</summary>
    internal void Restore(IEnumerable<HistoryEntry> entries)
    {
        Clear();
        _entries.AddRange(entries);
    }
}