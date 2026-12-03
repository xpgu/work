namespace Core.Characters;

/// <summary>
/// A support character who heals allies.
/// </summary>
public class Healer : Character
{
    /// <summary>Creates a healer with default stats, or with the given ones.</summary>
    public Healer(string name, GameEventPublisher events, CharacterStats? stats = null)
        : base(name, stats?.Health ?? 90, stats?.Armor ?? 3, stats?.Attack ?? 8, events) { }

    /// <inheritdoc />
    public override CharacterClass Class => CharacterClass.Healer;
}