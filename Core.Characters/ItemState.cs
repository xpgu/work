namespace Core.Characters;

public sealed record ItemState(string Name, int Attack, int Armor, CharacterClass[] Allowed);