using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>pwd: prints the current path in the document.</summary>
public sealed class PwdCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public PwdCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "pwd";

    /// <inheritdoc />
    public string Usage => "pwd";

    /// <inheritdoc />
    public string Description => "Prints the current path in the document";

    /// <inheritdoc />
    public void Execute(CommandLine line) => _terminal.WriteLine(_navigator.Path);
}