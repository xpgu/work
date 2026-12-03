using Cli.Presenter;
using Core.Text;
using Infra.Data;

namespace Cli.Commands.Documents;

/// <summary>
/// The interpreter mode for the text system (--text).
/// </summary>
public sealed class TextMode : ICliMode
{
    private readonly IDocumentStore _store;
    private readonly ITextFactory _factory;

    /// <summary>
    /// Creates the mode. The store decides how the document is saved,
    /// the factory decides the representation of the elements that are created.
    /// </summary>
    public TextMode(IDocumentStore store, ITextFactory? factory = null)
    {
        _store = store;
        _factory = factory ?? PlainTextFactory.Instance;
    }

    /// <inheritdoc />
    public string Option => "--text";

    /// <inheritdoc />
    public string Title => "Text";

    /// <inheritdoc />
    public CommandRegistry CreateCommands(ITerminal terminal)
    {
        var navigator = new TextNavigator(_factory.CreateText());

        IReadOnlyList<IElementCreator> creators = new IElementCreator[]
        {
            new HeadingCreator(_factory),
            new ParagraphCreator(_factory),
            new LinkCreator(_factory),
            new ImageCreator(_factory)
        };

        // Prototype: ready-made elements that are cloned on demand.
        var templates = new PrototypeRegistry();
        templates.Register("divider", _factory.CreateParagraph(new string('-', 30)));
        templates.Register("signature", _factory.CreateParagraph("-- written in the text system"));

        // Abstract Factory: the representations the export command knows.
        var formats = new Dictionary<string, ITextFactory>(StringComparer.OrdinalIgnoreCase)
        {
            [PlainTextFactory.Instance.Name] = PlainTextFactory.Instance,
            [HtmlTextFactory.Instance.Name] = HtmlTextFactory.Instance
        };

        var registry = new CommandRegistry();
        registry.Register(new PwdCommand(navigator, terminal));
        registry.Register(new PrintCommand(navigator, terminal));
        registry.Register(new AddElementCommand(navigator, terminal, creators));
        registry.Register(new RmCommand(navigator, terminal));
        registry.Register(new UpCommand(navigator, terminal));
        registry.Register(new CdCommand(navigator, terminal));
        registry.Register(new SaveDocumentCommand(navigator, _store, terminal));
        registry.Register(new LoadDocumentCommand(navigator, _store, terminal));
        registry.Register(new CopyCommand(navigator, terminal));
        registry.Register(new TemplateCommand(navigator, templates, terminal));
        registry.Register(new ExportCommand(navigator, formats, terminal));
        registry.Register(new StatsCommand(navigator, terminal));
        return registry;
    }
}