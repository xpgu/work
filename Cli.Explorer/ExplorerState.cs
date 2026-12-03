using Cli.Commands;
using Core.Explorer;
using Cli.Presenter;

namespace Cli.Explorer;

/// <summary>
/// State pattern: one mode of the application. A state owns its commands and its prompt,
/// and decides to which state the application moves next.
/// </summary>
public abstract class ExplorerState
{
    protected ExplorerState(ExplorerContext context) => Context = context;

    protected ExplorerContext Context { get; }

    /// <summary>Commands that exist in this mode (Command pattern).</summary>
    public CommandRegistry Commands { get; } = new();

    /// <summary>The text shown before the user input; it tells the mode and the place.</summary>
    public abstract string Prompt { get; }

    /// <summary>Called when the application moves into this state: shows the content of the mode.</summary>
    public abstract void Enter();

    protected ITerminal Terminal => Context.Terminal;

    /// <summary>The open file (only the view and edit modes use it).</summary>
    protected FileDocument Document
        => Context.Document ?? throw new InvalidOperationException("No file is open.");

    /// <summary>The viewer of the open file.</summary>
    protected FileViewer Viewer
        => Context.Viewer ?? throw new InvalidOperationException("No file is open.");

    protected void Register(string name, string usage, string description, Action<CommandLine> action)
        => Commands.Register(new DelegateCommand(name, usage, description, action));

    /// <summary>Reads an integer argument.</summary>
    protected static int Number(CommandLine line, int index, string what)
    {
        string text = line.Arg(index, what);
        return int.TryParse(text, out int value)
            ? value
            : throw new CommandException($"Number expected for {what}, got: {text}.");
    }

    /// <summary>
    /// Joins all arguments starting from the given index into one text,
    /// so the user does not have to put quotes around several words.
    /// </summary>
    protected static string Rest(CommandLine line, int from, string what)
    {
        if (line.Args.Count <= from)
            throw new CommandException($"Missing argument: {what}.");

        return string.Join(" ", line.Args.Skip(from));
    }
}