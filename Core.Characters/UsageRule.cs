namespace Core.Characters;

/// <summary>Which character classes may use an item or an ability (empty = anyone).</summary>
public sealed class UsageRule
{
    private readonly HashSet<CharacterClass> _allowed;

    public UsageRule(IEnumerable<CharacterClass> allowed) => _allowed = new(allowed);

    public bool Allows(CharacterClass kind) => _allowed.Count == 0 || _allowed.Contains(kind);

    public override string ToString() => _allowed.Count == 0 ? "anyone" : string.Join(", ", _allowed);

    public IReadOnlyCollection<CharacterClass> Classes => _allowed;
}