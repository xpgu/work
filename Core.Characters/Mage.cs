namespace Core.Characters;

/// <summary>
/// A fragile caster.
/// </summary>
public class Mage : Character
{
    /// <summary>Creates a mage with default stats, or with the given ones.</summary>
    public Mage(string name, GameEventPublisher events, CharacterStats? stats = null)
        : base(name, stats?.Health ?? 70, stats?.Armor ?? 1, stats?.Attack ?? 12, events) { }

    /// <inheritdoc />
    public override CharacterClass Class => CharacterClass.Mage;
}