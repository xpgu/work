using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>add &lt;container|leaf&gt; &lt;type&gt;: creates a new element in the current container.</summary>
public sealed class AddElementCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;
    private readonly IReadOnlyList<IElementCreator> _creators;

    /// <summary>Creates the command with the element types it can create.</summary>
    public AddElementCommand(TextNavigator navigator, ITerminal terminal, IReadOnlyList<IElementCreator> creators)
    {
        _navigator = navigator;
        _terminal = terminal;
        _creators = creators;
    }

    /// <inheritdoc />
    public string Name => "add";

    /// <inheritdoc />
    public string Usage => "add <container|leaf> <type>";

    /// <inheritdoc />
    public string Description => "Creates a new element in the current container";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string kind = line.Arg(0, "container|leaf");
        string type = line.Arg(1, "type");

        var creator = _creators.FirstOrDefault(c =>
                c.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase) &&
                c.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
            ?? throw new CommandException($"Unknown {kind} type '{type}'. Available: "
                + string.Join(", ", _creators.Select(c => $"{c.Kind} {c.Type}")));

        var element = creator.Create(_terminal, _navigator.Current);
        _navigator.Current.Add(element);
        _terminal.WriteLine($"Added {creator.Type} '{element.Name}' [{element.Id}].");
    }
}