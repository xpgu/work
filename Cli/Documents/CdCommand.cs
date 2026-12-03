using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>cd &lt;path&gt; | cd --id &lt;container_id&gt;: moves to another container.</summary>
public sealed class CdCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public CdCommand(TextNavigator navigator, ITerminal terminal)
    {
        _navigator = navigator;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "cd";

    /// <inheritdoc />
    public string Usage => "cd <path> | cd --id <container_id>";

    /// <inheritdoc />
    public string Description => "Moves to the given path or container id";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        if (line.HasOption("id"))
        {
            string id = line.Option("id") ?? throw new CommandException("Specify a container id after --id.");
            _navigator.GoToId(id);
        }
        else
        {
            _navigator.Go(line.Arg(0, "path"));
        }

        _terminal.WriteLine(_navigator.Path);
    }
}