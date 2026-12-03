namespace Core.Characters;

/// <summary>
/// A strong melee fighter.
/// </summary>
public class Warrior : Character
{
    /// <summary>Creates a warrior with default stats, or with the given ones.</summary>
    public Warrior(string name, GameEventPublisher events, CharacterStats? stats = null)
        : base(name, stats?.Health ?? 120, stats?.Armor ?? 5, stats?.Attack ?? 15, events) { }

    /// <inheritdoc />
    public override CharacterClass Class => CharacterClass.Warrior;
}