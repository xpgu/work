using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>up: moves to the parent container.</summary>
public sealed class UpCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public UpCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "up";

    /// <inheritdoc />
    public string Usage => "up";

    /// <inheritdoc />
    public string Description => "Moves to the parent container";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        _navigator.Up();
        _terminal.WriteLine(_navigator.Path);
    }
}