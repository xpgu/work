using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// cp &lt;elem&gt; | cp --id &lt;id&gt;: duplicates an element of the current container with everything inside it.
/// Prototype pattern: the element clones itself.
/// </summary>
public sealed class CopyCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public CopyCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "cp";

    /// <inheritdoc />
    public string Usage => "cp <elem> | cp --id <id>";

    /// <inheritdoc />
    public string Description => "Duplicates an element (with its content) in the current container";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string key;
        if (line.HasOption("id"))
            key = line.Option("id") ?? throw new CommandException("Specify an id after --id.");
        else
            key = line.Arg(0, "elem");

        var original = _navigator.FindChild(key);
        var copy = original.Clone();
        _navigator.Current.Add(copy);

        _terminal.WriteLine($"Copied '{original.Name}' [{original.Id}] as [{copy.Id}].");
    }
}