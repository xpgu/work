namespace Core.Characters;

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
    CharacterProfile? Profile = null);