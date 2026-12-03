namespace Core.Text;

/// <summary>
/// A hyperlink with a caption and a target address.
/// </summary>
public class Link : TextElement
{
    /// <summary>Visible text of the link.</summary>
    public string Caption { get; }

    /// <summary>Target address of the link.</summary>
    public string Url { get; }

    /// <summary>Creates a link with the given caption and address.</summary>
    public Link(string caption, string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caption);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        Caption = caption;
        Url = url;
    }

    /// <inheritdoc />
    public override string Name => Caption;

    /// <summary>Renders the link in the "caption (url)" form.</summary>
    public override string Render() => $"{Caption} ({Url})";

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

        return factory.CreateLink(Caption, Url);
    }
}