namespace Core.Characters;

public sealed record AbilityState(string Kind, string Name, int Power, bool IgnoresArmor, CharacterClass[] Allowed);