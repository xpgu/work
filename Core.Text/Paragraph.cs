namespace Core.Text;

/// <summary>
/// A paragraph of plain text.
/// </summary>
public class Paragraph : TextElement
{
    /// <summary>Paragraph content.</summary>
    public string Content { get; }

    /// <summary>Creates a paragraph with the given content.</summary>
    public Paragraph(string content)
    {
        ArgumentNullException.ThrowIfNull(content);

        Content = content;
    }

    /// <inheritdoc />
    public override string Name => "paragraph";

    /// <summary>Renders the paragraph as is.</summary>
    public override string Render() => Content;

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

        return factory.CreateParagraph(Content);
    }
}