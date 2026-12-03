namespace Core.Characters;

/// <summary>A character equipped an item.</summary>
public sealed record ItemEquipped(Character Owner, Item Item) : GameEvent;