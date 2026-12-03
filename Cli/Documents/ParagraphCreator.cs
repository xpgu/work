using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>Creates a paragraph (leaf), using the given factory.</summary>
public sealed class ParagraphCreator : IElementCreator
{
    private readonly ITextFactory _factory;

    /// <summary>Creates the creator; the factory decides the representation of the new paragraph.</summary>
    public ParagraphCreator(ITextFactory factory) => _factory = factory;

    /// <inheritdoc />
    public string Kind => "leaf";

    /// <inheritdoc />
    public string Type => "paragraph";

    /// <inheritdoc />
    public TextElement Create(ITerminal terminal, CompositeElement parent)
        => _factory.CreateParagraph(terminal.Ask("Content"));
}