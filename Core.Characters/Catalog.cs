namespace Core.Characters;

/// <summary>Stores entities of one type and gives them ids.</summary>
public sealed class Catalog<T> where T : GameEntity
{
    private readonly List<T> _items = new();
    private int _nextId = 1;

    /// <summary>All stored entities in the order of their ids.</summary>
    public IReadOnlyList<T> All => _items;

    /// <summary>Adds an entity and gives it the next id.</summary>
    public T Add(T entity)
    {
        if (_items.Any(i => i.Name.Equals(entity.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"'{entity.Name}' already exists.");

        entity.Id = _nextId++;
        _items.Add(entity);
        return entity;
    }

    /// <summary>Finds an entity by numeric id or by name.</summary>
    public T Get(string key)
        => _items.FirstOrDefault(i => i.Matches(key)) ?? throw new KeyNotFoundException($"Not found: {key}.");

    /// <summary>Removes everything and restarts the ids (used when a state is restored).</summary>
    internal void Clear()
    {
        _items.Clear();
        _nextId = 1;
    }
}