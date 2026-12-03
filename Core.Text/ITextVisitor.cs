namespace Core.Text;

/// <summary>
/// Visitor: an operation over the document tree. A new operation is a new visitor,
/// the classes of the elements do not change.
/// </summary>
public interface ITextVisitor
{
    /// <summary>Visits the document root.</summary>
    void Visit(Text text);

    /// <summary>Visits a heading.</summary>
    void Visit(Heading heading);

    /// <summary>Visits a paragraph.</summary>
    void Visit(Paragraph paragraph);

    /// <summary>Visits a link.</summary>
    void Visit(Link link);

    /// <summary>Visits an image.</summary>
    void Visit(Image image);
}