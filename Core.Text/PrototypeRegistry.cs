namespace Core.Text;

/// <summary>
/// Prototype registry: keeps named ready-made elements and hands out fresh copies.
/// Elements of the same look need no factory of their own, a prototype is enough.
/// </summary>
public sealed class PrototypeRegistry
{
    private readonly Dictionary<string, TextElement> _prototypes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Names of all registered prototypes in alphabetical order.</summary>
    public IEnumerable<string> Names => _prototypes.Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase);

    /// <summary>Whether a prototype with the name exists.</summary>
    public bool Contains(string name) => _prototypes.ContainsKey(name);

    /// <summary>
    /// Registers a copy of the element under the name, so later changes of the original do not change the template.
    /// </summary>
    public void Register(string name, TextElement prototype)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(prototype);

        if (!_prototypes.TryAdd(name, prototype.Clone()))
            throw new InvalidOperationException($"Template '{name}' already exists.");
    }

    /// <summary>Returns a new copy of the prototype.</summary>
    public TextElement Create(string name)
    {
        if (!_prototypes.TryGetValue(name, out var prototype))
            throw new KeyNotFoundException($"Template '{name}' not found.");

        return prototype.Clone();
    }
}