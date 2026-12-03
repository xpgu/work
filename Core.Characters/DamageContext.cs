namespace Core.Characters;

/// <summary>Data the damage handlers need besides the damage itself.</summary>
internal readonly record struct DamageContext(int Armor, bool IsDefending);