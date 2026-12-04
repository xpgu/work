namespace Core.Characters;

/// <summary>
/// Memento: everything needed to restore the game. The session and the history are optional,
/// so saves made before the turn-based mode still load.
/// </summary>
public sealed record GameState(
    AbilityState[] Abilities,
    ItemState[] Items,
    CharacterState[] Characters,
    SessionState? Session = null,
    HistoryEntry[]? History = null);