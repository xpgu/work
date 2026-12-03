namespace Core.Text;

/// <summary>
/// A heading with a nesting level (1 is the top level). It is a container:
/// the content that belongs to the heading lies inside it.
/// </summary>
public class Heading : CompositeElement
{
    /// <summary>Nesting level of the heading, starting from 1.</summary>
    public int Level { get; }

    /// <summary>Heading text.</summary>
    public string Title { get; }

    /// <summary>Creates a heading with the given title and level.</summary>
    public Heading(string title, int level = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        Title = title;
        Level = Math.Max(1, level);
    }

    /// <inheritdoc />
    public override string Name => Title;

    /// <summary>Headings are listed in the table of contents.</summary>
    public override bool IsContentsEntry => true;

    /// <summary>Renders the heading with indentation based on its level.</summary>
    public override string Render()
        => new string(' ', (Level - 1) * 4) + Title;

    /// <inheritdoc />
    public override void Accept(ITextVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        visitor.Visit(this);
    }

    /// <inheritdoc />
    public override TextElement ConvertTo(ITextFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        var copy = factory.CreateHeading(Title, Level);
        ConvertChildrenInto(copy, factory);
        return copy;
    }
}