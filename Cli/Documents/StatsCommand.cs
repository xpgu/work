using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// stats [--whole]: statistics of the current container (or of the whole document), collected by a visitor.
/// </summary>
public sealed class StatsCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public StatsCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "stats";

    /// <inheritdoc />
    public string Usage => "stats [--whole]";

    /// <inheritdoc />
    public string Description => "Prints statistics of the current element (--whole: whole document)";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        TextElement start = line.HasOption("whole") ? _navigator.Root : _navigator.Current;

        var visitor = new TextStatisticsVisitor();
        start.Accept(visitor);

        _terminal.WriteLine($"{"Headings:",-12}{visitor.Headings}");
        _terminal.WriteLine($"{"Paragraphs:",-12}{visitor.Paragraphs}");
        _terminal.WriteLine($"{"Links:",-12}{visitor.Links}");
        _terminal.WriteLine($"{"Images:",-12}{visitor.Images}");
        _terminal.WriteLine($"{"Words:",-12}{visitor.Words}");
        _terminal.WriteLine($"{"Max depth:",-12}{visitor.MaxDepth}");
    }
}