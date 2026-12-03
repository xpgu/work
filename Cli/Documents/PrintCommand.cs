using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// print [--whole] [--id]: prints the current element with its content.
/// --whole prints the whole document, --id adds element ids.
/// </summary>
public sealed class PrintCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly DocumentView _view;

    /// <summary>Creates the command.</summary>
    public PrintCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _view = new DocumentView(terminal);
    }

    /// <inheritdoc />
    public string Name => "print";

    /// <inheritdoc />
    public string Usage => "print [--whole] [--id]";

    /// <inheritdoc />
    public string Description => "Prints the current element (--whole: whole document, --id: show ids)";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        TextElement start = line.HasOption("whole") ? _navigator.Root : _navigator.Current;
        _view.ShowTree(start, line.HasOption("id"));
    }
}