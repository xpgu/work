namespace Core.Characters;

/// <summary>
/// Optional information about a character that comes from outside (title, element, rarity)
/// and the address of the character's picture. Every new field has a default value,
/// so the old code and the old save files keep working.
/// </summary>
public sealed record CharacterProfile(string Title, string Element, int Rarity, string? ImageUrl = null);