namespace Core.Text;

/// <summary>
/// Remembers the current position in a document and moves around its tree.
/// </summary>
public sealed class TextNavigator
{
    /// <summary>Creates a navigator standing at the root of the given text.</summary>
    public TextNavigator(Text root)
    {
        ArgumentNullException.ThrowIfNull(root);

        Root = root;
        Current = root;
    }

    /// <summary>The whole document.</summary>
    public Text Root { get; private set; }

    /// <summary>The container the user is in now.</summary>
    public CompositeElement Current { get; private set; }

    /// <summary>Path to the current container, like /heading1/heading2.</summary>
    public string Path
    {
        get
        {
            var names = new List<string>();
            for (CompositeElement? e = Current; e is not null and not Text; e = e.Parent)
                names.Add(e.Name);

            names.Reverse();
            return "/" + string.Join("/", names);
        }
    }

    /// <summary>Replaces the whole document and goes to its root (used when a document is loaded).</summary>
    public void Replace(Text root)
    {
        ArgumentNullException.ThrowIfNull(root);

        Root = root;
        Current = root;
    }

    /// <summary>Moves to the parent container.</summary>
    public void Up()
        => Current = Current.Parent ?? throw new InvalidOperationException("Already at the root.");

    /// <summary>Moves by a path: absolute (/a/b) or relative (a/b, .., .).</summary>
    public void Go(string path)
    {
        CompositeElement target = path.StartsWith('/') ? Root : Current;

        foreach (string part in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".")
                continue;

            target = part == ".."
                ? target.Parent ?? throw new InvalidOperationException("Already at the root.")
                : FindContainer(target, part);
        }

        Current = target;
    }

    /// <summary>Moves to the container with the given id.</summary>
    public void GoToId(string id)
        => Current = Root.Descendants().OfType<CompositeElement>().FirstOrDefault(c => c.Id == id)
            ?? throw new InvalidOperationException($"No container with id '{id}'.");

    /// <summary>Finds a child of the current container by id or name.</summary>
    public TextElement FindChild(string key)
    {
        var matches = Current.Children
            .Where(c => c.Id == key || c.Name.Equals(key, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"'{key}' not found here."),
            _ => throw new InvalidOperationException($"'{key}' is ambiguous, use the id (print --id).")
        };
    }

    /// <summary>Removes the current container and moves to its parent.</summary>
    public void RemoveCurrent()
    {
        var parent = Current.Parent ?? throw new InvalidOperationException("The root cannot be removed.");
        parent.Remove(Current);
        Current = parent;
    }

    private static CompositeElement FindContainer(CompositeElement parent, string name)
    {
        var matches = parent.Children.OfType<CompositeElement>()
            .Where(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count switch
        {
            1 => matches[0],
            0 => throw new InvalidOperationException($"No container '{name}'."),
            _ => throw new InvalidOperationException($"'{name}' is ambiguous, use cd --id.")
        };
    }
}