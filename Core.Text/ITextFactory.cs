namespace Core.Text;

/// <summary>
/// Abstract Factory: creates a whole family of related elements (root, heading, paragraph, link, image)
/// in one representation. Replacing the representation means replacing one factory.
/// </summary>
public interface ITextFactory
{
    /// <summary>Name of the representation, like "plain" or "html".</summary>
    string Name { get; }

    /// <summary>Creates an empty document root.</summary>
    Text CreateText();

    /// <summary>Creates a heading (container).</summary>
    Heading CreateHeading(string title, int level = 1);

    /// <summary>Creates a paragraph.</summary>
    Paragraph CreateParagraph(string content);

    /// <summary>Creates a link.</summary>
    Link CreateLink(string caption, string url);

    /// <summary>Creates an image.</summary>
    Image CreateImage(string description, string path);
}