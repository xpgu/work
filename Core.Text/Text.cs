using System.Text;

namespace Core.Text;

/// <summary>
/// The root of the document tree. Works with any TextElement in the same way.
/// </summary>
public class Text : CompositeElement
{
    /// <summary>The root has the name "/".</summary>
    public override string Name => "/";

    /// <summary>Renders the whole document.</summary>
    public override string Render() => ToString();

    /// <summary>Returns the whole text, each element on its own line.</summary>
    public override string ToString()
        => string.Join(Environment.NewLine, Descendants().Select(e => e.Render()));

    /// <summary>Returns the table of contents: elements that ask to be listed.</summary>
    public string GetContents()
    {
        var builder = new StringBuilder();
        foreach (var element in Descendants().Where(e => e.IsContentsEntry))
            builder.AppendLine(element.Render());

        return builder.ToString();
    }

    /// <inheritdoc />
    public override void Accept(ITextVisitor visitor)
    {
        ArgumentNullException.ThrowIfNull(visitor);

        visitor.Visit(this);
    }

    /// <summary>Abstract Factory: returns the whole document rebuilt with another family of elements.</summary>
    public override Text ConvertTo(ITextFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        var copy = factory.CreateText();
        ConvertChildrenInto(copy, factory);
        return copy;
    }
}