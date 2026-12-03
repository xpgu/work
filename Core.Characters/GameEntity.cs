namespace Core.Characters;

/// <summary>Base for everything that has an id and a name.</summary>
public abstract class GameEntity
{
    protected GameEntity(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public int Id { get; internal set; }

    public string Name { get; }

    /// <summary>Free text description (empty if unknown).</summary>
    public string Description { get; internal set; } = "";

    /// <summary>Matches by numeric id or by name.</summary>
    public bool Matches(string key)
        => int.TryParse(key, out int id) ? Id == id : Name.Equals(key, StringComparison.OrdinalIgnoreCase);
}