using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>Creates a link (leaf), using the given factory.</summary>
public sealed class LinkCreator : IElementCreator
{
    private readonly ITextFactory _factory;

    /// <summary>Creates the creator; the factory decides the representation of the new link.</summary>
    public LinkCreator(ITextFactory factory) => _factory = factory;

    /// <inheritdoc />
    public string Kind => "leaf";

    /// <inheritdoc />
    public string Type => "link";

    /// <inheritdoc />
    public TextElement Create(ITerminal terminal, CompositeElement parent)
        => _factory.CreateLink(terminal.Ask("Caption"), terminal.Ask("Url"));
}