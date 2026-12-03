namespace Core.Text;

/// <summary>
/// Abstract Factory for the HTML family.
/// Singleton: the factory has no state, so one instance is enough and it is safe to share.
/// </summary>
public sealed class HtmlTextFactory : ITextFactory
{
    /// <summary>The only instance of the factory.</summary>
    public static HtmlTextFactory Instance { get; } = new();

    private HtmlTextFactory() { }

    /// <inheritdoc />
    public string Name => "html";

    /// <inheritdoc />
    public Text CreateText() => new HtmlText();

    /// <inheritdoc />
    public Heading CreateHeading(string title, int level = 1) => new HtmlHeading(title, level);

    /// <inheritdoc />
    public Paragraph CreateParagraph(string content) => new HtmlParagraph(content);

    /// <inheritdoc />
    public Link CreateLink(string caption, string url) => new HtmlLink(caption, url);

    /// <inheritdoc />
    public Image CreateImage(string description, string path) => new HtmlImage(description, path);
}