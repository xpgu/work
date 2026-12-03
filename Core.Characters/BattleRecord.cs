namespace Core.Characters;

/// <summary>Battle statistics of one character.</summary>
public sealed record BattleRecord(string Name, int Attacks, int AbilitiesUsed, int DamageReceived, int HealthRestored);