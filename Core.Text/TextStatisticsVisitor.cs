namespace Core.Text;

/// <summary>Visitor: collects statistics of a document or of any part of it.</summary>
public sealed class TextStatisticsVisitor : TextVisitor
{
    private int _depth;

    /// <summary>Number of headings.</summary>
    public int Headings { get; private set; }

    /// <summary>Number of paragraphs.</summary>
    public int Paragraphs { get; private set; }

    /// <summary>Number of links.</summary>
    public int Links { get; private set; }

    /// <summary>Number of images.</summary>
    public int Images { get; private set; }

    /// <summary>Number of words in the paragraphs.</summary>
    public int Words { get; private set; }

    /// <summary>How deep the headings are nested.</summary>
    public int MaxDepth { get; private set; }

    /// <inheritdoc />
    public override void Visit(Heading heading)
    {
        Headings++;
        _depth++;
        MaxDepth = Math.Max(MaxDepth, _depth);

        base.Visit(heading);

        _depth--;
    }

    /// <inheritdoc />
    public override void Visit(Paragraph paragraph)
    {
        Paragraphs++;
        Words += paragraph.Content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <inheritdoc />
    public override void Visit(Link link) => Links++;

    /// <inheritdoc />
    public override void Visit(Image image) => Images++;
}