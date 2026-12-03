namespace Core.Text;

/// <summary>
/// Builder: manages creation of a structured text step by step through one unified API.
/// A new heading is placed inside the nearest heading of a lower level;
/// other elements go inside the last opened heading.
/// The elements are made by an Abstract Factory, so the same code builds a document in any representation.
/// </summary>
public class TextBuilder
{
    private readonly ITextFactory _factory;
    private Text _text;
    private CompositeElement _current;

    /// <summary>Creates a builder; without a factory the plain text family is used.</summary>
    public TextBuilder(ITextFactory? factory = null)
    {
        _factory = factory ?? PlainTextFactory.Instance;
        _text = _factory.CreateText();
        _current = _text;
    }

    /// <summary>Adds a heading.</summary>
    public TextBuilder AddHeading(string title, int level = 1) => Add(_factory.CreateHeading(title, level));

    /// <summary>Adds a paragraph.</summary>
    public TextBuilder AddParagraph(string content) => Add(_factory.CreateParagraph(content));

    /// <summary>Adds a link.</summary>
    public TextBuilder AddLink(string caption, string url) => Add(_factory.CreateLink(caption, url));

    /// <summary>Adds an image.</summary>
    public TextBuilder AddImage(string description, string path) => Add(_factory.CreateImage(description, path));

    /// <summary>Adds any element, including future types.</summary>
    public TextBuilder Add(TextElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element is Heading heading)
        {
            while (_current is Heading open && open.Level >= heading.Level)
                _current = open.Parent!;

            _current.Add(heading);
            _current = heading;
        }
        else
        {
            _current.Add(element);
        }

        return this;
    }

    /// <summary>Returns the finished text and starts a new empty one.</summary>
    public Text Build()
    {
        var result = _text;
        _text = _factory.CreateText();
        _current = _text;
        return result;
    }
}