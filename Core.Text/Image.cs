namespace Core.Text;

/// <summary>
/// An image with a description and a file path.
/// </summary>
public class Image : TextElement
{
    /// <summary>Alternative text describing the image.</summary>
    public string Description { get; }

    /// <summary>Path to the image file.</summary>
    public string Path { get; }

    /// <summary>Creates an image with the given description and path.</summary>
    public Image(string description, string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        Description = description;
        Path = path;
    }

    /// <inheritdoc />
    public override string Name => Description;

    /// <summary>Renders the image as a text placeholder.</summary>
    public override string Render() => $"[Image: {Description}] {Path}";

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

        return factory.CreateImage(Description, Path);
    }
}