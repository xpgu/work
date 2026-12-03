using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>Creates an image (leaf), using the given factory.</summary>
public sealed class ImageCreator : IElementCreator
{
    private readonly ITextFactory _factory;

    /// <summary>Creates the creator; the factory decides the representation of the new image.</summary>
    public ImageCreator(ITextFactory factory) => _factory = factory;

    /// <inheritdoc />
    public string Kind => "leaf";

    /// <inheritdoc />
    public string Type => "image";

    /// <inheritdoc />
    public TextElement Create(ITerminal terminal, CompositeElement parent)
        => _factory.CreateImage(terminal.Ask("Description"), terminal.Ask("Path"));
}