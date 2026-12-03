using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>Creates a heading (container) one level deeper than its parent, using the given factory.</summary>
public sealed class HeadingCreator : IElementCreator
{
    private readonly ITextFactory _factory;

    /// <summary>Creates the creator; the factory decides the representation of the new heading.</summary>
    public HeadingCreator(ITextFactory factory) => _factory = factory;

    /// <inheritdoc />
    public string Kind => "container";

    /// <inheritdoc />
    public string Type => "heading";

    /// <inheritdoc />
    public TextElement Create(ITerminal terminal, CompositeElement parent)
    {
        string title = terminal.Ask("Title");
        int level = parent is Heading h ? h.Level + 1 : 1;
        return _factory.CreateHeading(title, level);
    }
}