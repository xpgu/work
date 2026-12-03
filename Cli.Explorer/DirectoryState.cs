using Cli.Commands;

namespace Cli.Explorer;

/// <summary>State: browsing a directory. Leaves to View (open) or to the end of the application (exit).</summary>
public sealed class DirectoryState : ExplorerState
{
    public DirectoryState(ExplorerContext context) : base(context)
    {
        Register("ls", "ls", "Shows the content of the current directory", _ => Enter());
        Register("cd", "cd <path>", "Changes the current directory", ChangeDirectory);
        Register("open", "open <file>", "Opens a file for viewing", OpenFile);
        Register("exit", "exit", "Leaves the application", _ => Context.Finish());
    }

    public override string Prompt => Context.Browser.CurrentPath + "> ";

    public override void Enter()
        => Context.View.ShowDirectory(Context.Browser.CurrentPath, Context.Browser.Entries);

    private void ChangeDirectory(CommandLine line)
    {
        Context.Browser.ChangeTo(line.Arg(0, "path"));
        Enter();   // the path changed, so the new content is shown
    }

    private void OpenFile(CommandLine line)
        => Context.OpenFile(Context.Browser.ResolveFile(line.Arg(0, "file")));   // Directory -> View
}