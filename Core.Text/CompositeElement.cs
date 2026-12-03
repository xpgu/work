namespace Core.Text;

/// <summary>
/// An element that can contain other elements (a container in the document tree).
/// </summary>
public abstract class CompositeElement : TextElement
{
    private List<TextElement> _children = new();

    /// <summary>Read-only view of the direct children.</summary>
    public IReadOnlyList<TextElement> Children => _children;

    /// <summary>Adds a child to the end of this container.</summary>
    public void Add(TextElement child)
    {
        ArgumentNullException.ThrowIfNull(child);

        // A document has exactly one root, so a root can never become a child.
        if (child is Text)
            throw new InvalidOperationException("A document has exactly one root, so a Text cannot be nested.");

        if (child.Parent is not null)
            throw new InvalidOperationException("Element already has a parent.");

        child.Parent = this;
        _children.Add(child);
    }

    /// <summary>Removes a direct child.</summary>
    public bool Remove(TextElement child)
    {
        if (!_children.Remove(child))
            return false;

        child.Parent = null;
        return true;
    }

    /// <summary>Moves a direct child to a new position.</summary>
    public void Move(TextElement child, int newIndex)
    {
        if (!_children.Remove(child))
            return;

        _children.Insert(Math.Clamp(newIndex, 0, _children.Count), child);
    }

    /// <summary>All nested elements in document order.</summary>
    public IEnumerable<TextElement> Descendants()
    {
        foreach (var child in _children)
        {
            yield return child;

            if (child is CompositeElement composite)
            {
                foreach (var nested in composite.Descendants())
                    yield return nested;
            }
        }
    }

    /// <remarks>Iterator pattern: a lazy depth-first walk through the tree with yield return.</remarks>

    /// <summary>Prototype: a copy of a container gets copies of all its children.</summary>
    protected override void OnCloned(TextElement original)
    {
        _children = new List<TextElement>();

        foreach (var child in ((CompositeElement)original)._children)
            Add(child.Clone());
    }

    /// <summary>Abstract Factory: puts children converted by the factory into the converted container.</summary>
    protected void ConvertChildrenInto(CompositeElement target, ITextFactory factory)
    {
        foreach (var child in _children)
            target.Add(child.ConvertTo(factory));
    }
}