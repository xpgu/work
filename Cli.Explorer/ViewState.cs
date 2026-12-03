using Cli.Commands;
using Core.Text;

namespace Cli.Explorer;

/// <summary>
/// State: viewing a file page by page. Leaves to Edit (edit) or back to Directory (close, exit).
/// </summary>
public sealed class ViewState : ExplorerState
{
    public ViewState(ExplorerContext context) : base(context)
    {
        Register("next", "next", "Shows the next page", _ => Next());
        Register("prev", "prev", "Shows the previous page", _ => Previous());
        Register("top", "top", "Shows the first page", _ => { Viewer.Top(); ShowPage(); });
        Register("bottom", "bottom", "Shows the last page", _ => { Viewer.Bottom(); ShowPage(); });
        Register("goto", "goto <line>", "Shows the page that starts at the line", GoToLine);
        Register("find", "find <text>", "Finds the next line with the text", Find);
        Register("page", "page", "Shows the current page again", _ => ShowPage());
        Register("info", "info", "Shows lines, words and whether the file is changed", _ => Info());
        Register("edit", "edit", "Switches to the edit mode", _ => Context.TransitionTo(Context.EditMode));   // View -> Edit
        Register("close", "close", "Closes the file", _ => Context.CloseFile());                               // View -> Directory
        Register("exit", "exit", "Closes the file (same as close)", _ => Context.CloseFile());
    }

    public override string Prompt => $"view {Document.FileName}> ";

    public override void Enter() => ShowPage();

    private void ShowPage()
        => Context.View.ShowPage(Document.FileName, Viewer.CurrentPage, Viewer.Total, Viewer.FirstLine);

    private void Next()
    {
        if (Viewer.Next()) ShowPage();
        else Terminal.WriteLine("Already at the last page.");
    }

    private void Previous()
    {
        if (Viewer.Previous()) ShowPage();
        else Terminal.WriteLine("Already at the first page.");
    }

    private void GoToLine(CommandLine line)
    {
        int number = Number(line, 0, "line");
        if (!Viewer.GoTo(number))
            throw new CommandException($"Line {number} does not exist (the file has {Viewer.Total} lines).");

        ShowPage();
    }

    private void Find(CommandLine line)
    {
        string text = Rest(line, 0, "text");
        if (Viewer.Find(text)) ShowPage();
        else Terminal.WriteLine($"Not found: {text}.");
    }

    /// <summary>The words are counted by the visitor of Core.Text (reuse, no new counting code).</summary>
    private void Info()
    {
        var statistics = new TextStatisticsVisitor();
        Document.Root.Accept(statistics);

        Terminal.WriteLine($"Lines: {Document.LineCount}");
        Terminal.WriteLine($"Words: {statistics.Words}");
        Terminal.WriteLine($"Modified: {(Document.IsModified ? "yes" : "no")}");
    }
}