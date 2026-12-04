namespace Core.Characters;

/// <summary>Saved state of one character. Fields added later are optional, so old saves still load.</summary>
public sealed record CharacterState(
    CharacterClass Class,
    string Name,
    int Health,
    string[] Items,
    string[] Abilities,
    int? MaxHealth = null,
    int? Armor = null,
    int? Attack = null,
    string? Description = null,
    CharacterProfile? Profile = null,
    bool IsDefending = false);