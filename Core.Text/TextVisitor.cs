namespace Core.Text;

/// <summary>
/// Convenient base for visitors: by default it walks through the whole tree depth-first
/// and does nothing, so a visitor overrides only what it needs.
/// </summary>
public abstract class TextVisitor : ITextVisitor
{
    /// <inheritdoc />
    public virtual void Visit(Text text) => VisitChildren(text);

    /// <inheritdoc />
    public virtual void Visit(Heading heading) => VisitChildren(heading);

    /// <inheritdoc />
    public virtual void Visit(Paragraph paragraph) { }

    /// <inheritdoc />
    public virtual void Visit(Link link) { }

    /// <inheritdoc />
    public virtual void Visit(Image image) { }

    /// <summary>Sends the visitor to every child of a container.</summary>
    protected void VisitChildren(CompositeElement parent)
    {
        foreach (var child in parent.Children)
            child.Accept(this);
    }
}