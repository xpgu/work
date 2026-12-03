using Cli.Commands;
using Cli.Presenter;

namespace Cli.Explorer;

/// <summary>
/// State: editing a file with commands. Line numbers are typed from 1.
/// Leaves back to View (done, exit); unsaved changes are saved or thrown away after a question.
/// </summary>
public sealed class EditState : ExplorerState
{
    public EditState(ExplorerContext context) : base(context)
    {
        Register("show", "show", "Shows all lines with numbers", _ => ShowLines());
        Register("append", "append [text]", "Adds a line at the end (without text: asks for lines one by one)", Append);
        Register("insert", "insert <line> <text>", "Inserts a line before the given line", Insert);
        Register("set", "set <line> <text>", "Replaces the text of a line", Set);
        Register("del", "del <line>", "Deletes a line", Delete);
        Register("undo", "undo", "Cancels the last change", _ => Undo());
        Register("redo", "redo", "Repeats the cancelled change", _ => Redo());
        Register("save", "save", "Writes the file", _ => Save());
        Register("done", "done", "Returns to the view mode", _ => Leave());   // Edit -> View
        Register("exit", "exit", "Returns to the view mode (same as done)", _ => Leave());
    }

    /// <summary>The star after the file name shows unsaved changes.</summary>
    public override string Prompt => $"edit {Document.FileName}{(Document.IsModified ? "*" : "")}> ";

    public override void Enter()
    {
        Terminal.WriteLine("Edit mode: type 'help' for commands.");
        ShowLines();
    }

    private void ShowLines() => Context.View.ShowLines(Document.Lines);

    private void Append(CommandLine line)
    {
        if (line.Args.Count > 0)
        {
            Document.Append(Rest(line, 0, "text"));
            Terminal.WriteLine("Appended 1 line(s).");
            return;
        }

        AskForLines();
    }

    /// <summary>
    /// The text input dialog of the diagram: lines are typed one by one,
    /// an empty line finishes the input, the end of the input stops the application.
    /// </summary>
    private void AskForLines()
    {
        Terminal.WriteLine("Type the lines, an empty line finishes the input.");

        int count = 0;
        while (true)
        {
            string? text = Terminal.ReadLine("+ ");
            if (text is null) throw new InputEndedException();
            if (string.IsNullOrWhiteSpace(text)) break;

            Document.Append(text);
            count++;
        }

        Terminal.WriteLine($"Appended {count} line(s).");
    }

    private void Insert(CommandLine line)
    {
        int number = Number(line, 0, "line");
        Document.Insert(number - 1, Rest(line, 1, "text"));   // typed from 1, stored from 0
        Terminal.WriteLine($"Inserted at line {number}.");
    }

    private void Set(CommandLine line)
    {
        int number = Number(line, 0, "line");
        Document.Replace(number - 1, Rest(line, 1, "text"));
        Terminal.WriteLine($"Line {number} replaced.");
    }

    private void Delete(CommandLine line)
    {
        int number = Number(line, 0, "line");
        Document.Remove(number - 1);
        Terminal.WriteLine($"Line {number} deleted.");
    }

    private void Undo()
    {
        Document.Undo();
        Terminal.WriteLine("Undone.");
    }

    private void Redo()
    {
        Document.Redo();
        Terminal.WriteLine("Redone.");
    }

    private void Save()
    {
        Context.Files.Save(Document);
        Terminal.WriteLine($"Saved {Document.FileName}.");
    }

    private void Leave()
    {
        if (Document.IsModified)
        {
            string answer = Terminal.Ask("Save changes? (y/n)");
            if (answer.StartsWith("y", StringComparison.OrdinalIgnoreCase))
            {
                Save();
            }
            else
            {
                Document.Revert();
                Terminal.WriteLine("Changes discarded.");
            }
        }

        Context.TransitionTo(Context.ViewMode);
    }
}