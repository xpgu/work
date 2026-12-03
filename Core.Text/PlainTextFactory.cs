namespace Core.Text;

/// <summary>
/// Abstract Factory for the plain text family.
/// Singleton: the factory has no state, so one instance is enough and it is safe to share.
/// </summary>
public sealed class PlainTextFactory : ITextFactory
{
    /// <summary>The only instance of the factory.</summary>
    public static PlainTextFactory Instance { get; } = new();

    private PlainTextFactory() { }

    /// <inheritdoc />
    public string Name => "plain";

    /// <inheritdoc />
    public Text CreateText() => new();

    /// <inheritdoc />
    public Heading CreateHeading(string title, int level = 1) => new(title, level);

    /// <inheritdoc />
    public Paragraph CreateParagraph(string content) => new(content);

    /// <inheritdoc />
    public Link CreateLink(string caption, string url) => new(caption, url);

    /// <inheritdoc />
    public Image CreateImage(string description, string path) => new(description, path);
}