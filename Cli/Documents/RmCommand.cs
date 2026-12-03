using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// rm [elem_name] [--id id]: removes an element of the current container,
/// or removes the current container and moves to its parent when nothing is specified.
/// </summary>
public sealed class RmCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public RmCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "rm";

    /// <inheritdoc />
    public string Usage => "rm [<elem_name>] [--id <id>]";

    /// <inheritdoc />
    public string Description => "Removes an element, or the current container if no name is given";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        if (line.HasOption("id") && line.Option("id") is null)
            throw new CommandException("Specify an id after --id.");

        string? key = line.Option("id") ?? (line.Args.Count > 0 ? line.Args[0] : null);

        if (key is null)
            RemoveCurrent();
        else
            RemoveChild(key);
    }

    private void RemoveCurrent()
    {
        if (_navigator.Current.Parent is null)
            throw new CommandException("The root cannot be removed.");

        string name = _navigator.Current.Name;
        if (!_terminal.Confirm($"Remove '{name}' with everything inside?"))
        {
            _terminal.WriteLine("Cancelled.");
            return;
        }

        _navigator.RemoveCurrent();
        _terminal.WriteLine($"Removed '{name}'. Now in {_navigator.Path}");
    }

    private void RemoveChild(string key)
    {
        var element = _navigator.FindChild(key);
        if (!_terminal.Confirm($"Remove '{element.Name}'?"))
        {
            _terminal.WriteLine("Cancelled.");
            return;
        }

        _navigator.Current.Remove(element);
        _terminal.WriteLine($"Removed '{element.Name}'.");
    }
}