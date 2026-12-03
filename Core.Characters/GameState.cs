namespace Core.Characters;

public sealed record GameState(AbilityState[] Abilities, ItemState[] Items, CharacterState[] Characters);

/// <remarks>Memento pattern: a snapshot of the game that Game creates and restores, IGameStore only keeps it.</remarks>