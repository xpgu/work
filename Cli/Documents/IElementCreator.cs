using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// Knows how to ask the user for the data of one element type and build that element.
/// A new element type means a new creator, the add command stays unchanged.
/// </summary>
public interface IElementCreator
{
    /// <summary>"container" or "leaf".</summary>
    string Kind { get; }

    /// <summary>Element type: heading, paragraph, link, image.</summary>
    string Type { get; }

    /// <summary>Asks for the data in a dialog and creates the element.</summary>
    TextElement Create(ITerminal terminal, CompositeElement parent);
}