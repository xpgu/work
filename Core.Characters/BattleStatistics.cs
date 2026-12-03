namespace Core.Characters;

/// <summary>
/// Observer: counts what happens to each character using only the published events.
/// It is added without any change in Character, which is the point of the pattern.
/// </summary>
public sealed class BattleStatistics : IGameObserver
{
    private sealed class Counters
    {
        public int AttacksMade;
        public int AbilitiesUsed;
        public int DamageReceived;
        public int HealthRestored;
    }

    private readonly Dictionary<string, Counters> _byName = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>One record per character that took part in at least one event, sorted by name.</summary>
    public IReadOnlyList<BattleRecord> Records => _byName
        .OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
        .Select(pair => new BattleRecord(pair.Key, pair.Value.AttacksMade, pair.Value.AbilitiesUsed,
            pair.Value.DamageReceived, pair.Value.HealthRestored))
        .ToList();

    /// <inheritdoc />
    public void OnEvent(GameEvent gameEvent)
    {
        switch (gameEvent)
        {
            case AttackPerformed e: For(e.Attacker).AttacksMade++; break;
            case AbilityUsed e: For(e.Actor).AbilitiesUsed++; break;
            case DamageTaken e: For(e.Target).DamageReceived += e.Amount; break;
            case Healed e: For(e.Target).HealthRestored += e.Restored; break;
        }
    }

    /// <summary>Forgets everything counted so far.</summary>
    public void Reset() => _byName.Clear();

    private Counters For(Character character)
    {
        if (!_byName.TryGetValue(character.Name, out var counters))
        {
            counters = new Counters();
            _byName[character.Name] = counters;
        }

        return counters;
    }
}