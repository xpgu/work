namespace Core.Text;

/// <summary>
/// Base class for any element that can be part of a text.
/// Patterns: Prototype (Clone), Abstract Factory (ConvertTo) and Visitor (Accept).
/// </summary>
public abstract class TextElement
{
    /// <summary>Short unique identifier of the element.</summary>
    public string Id { get; private set; } = NewId();

    /// <summary>The container this element belongs to (null for the root and detached elements).</summary>
    public CompositeElement? Parent { get; internal set; }

    /// <summary>Name used to find the element in commands (cd, rm, cp).</summary>
    public abstract string Name { get; }

    /// <summary>Returns the element as text in its own representation.</summary>
    public abstract string Render();

    /// <summary>Whether the element appears in the table of contents. Headings override this.</summary>
    public virtual bool IsContentsEntry => false;

    /// <summary>
    /// Visitor: lets a visitor perform its operation on this element. The element only tells the visitor
    /// what it is, so new operations never require changes in the element classes.
    /// </summary>
    public abstract void Accept(ITextVisitor visitor);

    /// <summary>
    /// Abstract Factory: rebuilds this element (and everything inside it) with the elements of another family.
    /// Each class knows how to do it, so a converter does not need a switch over types.
    /// </summary>
    public abstract TextElement ConvertTo(ITextFactory factory);

    /// <summary>
    /// Prototype: makes a deep copy of the same concrete type, with new ids and without a parent.
    /// A copy is cheaper and simpler than creating a similar element by hand.
    /// </summary>
    public TextElement Clone()
    {
        var copy = (TextElement)MemberwiseClone();
        copy.Id = NewId();
        copy.Parent = null;
        copy.OnCloned(this);
        return copy;
    }

    /// <summary>Lets containers copy their children after the shallow copy is made.</summary>
    protected virtual void OnCloned(TextElement original) { }

    private static string NewId() => Guid.NewGuid().ToString("N")[..8];
}