using Core.Text;
using TextTree = Core.Text.Text;   // "Text" alone would mean the namespace Core.Text inside Core.Explorer

namespace Core.Explorer;

/// <summary>
/// The content of a file as a Text tree: one Paragraph per line (reuse of Core.Text).
/// Undo and redo keep snapshots made with Clone().
/// </summary>
public sealed class FileDocument
{
    private readonly Stack<TextTree> _undo = new();
    private readonly Stack<TextTree> _redo = new();
    private List<string> _saved;

    public FileDocument(string filePath, IEnumerable<string> lines)
    {
        FilePath = filePath;
        var list = lines.ToList();
        Root = Build(list);
        _saved = list;
    }

    public string FilePath { get; }
    public string FileName => Path.GetFileName(FilePath);
    public TextTree Root { get; private set; }
    public int LineCount => Root.Children.Count;
    public IReadOnlyList<string> Lines => Root.Children.Cast<Paragraph>().Select(p => p.Content).ToList();
    public bool IsModified => !Lines.SequenceEqual(_saved);
    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public void Append(string text) => Insert(LineCount, text);

    /// <summary>Inserts a line so that it gets the given 0-based index (0..LineCount).</summary>
    public void Insert(int index, string text)
    {
        CheckRange(index, LineCount);
        Remember();
        var line = new Paragraph(text);
        Root.Add(line);
        Root.Move(line, index);
    }

    public void Replace(int index, string text)
    {
        CheckRange(index, LineCount - 1);
        Remember();
        var line = new Paragraph(text);
        var old = Root.Children[index];
        Root.Add(line);
        Root.Move(line, index);
        Root.Remove(old);
    }

    public void Remove(int index)
    {
        CheckRange(index, LineCount - 1);
        Remember();
        Root.Remove(Root.Children[index]);
    }

    /// <summary>Memento: goes back to the stored snapshot.</summary>
    public void Undo()
    {
        if (_undo.Count == 0) throw new InvalidOperationException("Nothing to undo.");
        _redo.Push((TextTree)Root.Clone());
        Root = _undo.Pop();
    }

    public void Redo()
    {
        if (_redo.Count == 0) throw new InvalidOperationException("Nothing to redo.");
        _undo.Push((TextTree)Root.Clone());
        Root = _redo.Pop();
    }

    /// <summary>Remembers the current content as the content of the file on the disk.</summary>
    public void MarkSaved() => _saved = Lines.ToList();

    /// <summary>Throws the changes away: goes back to the last saved content.</summary>
    public void Revert()
    {
        Root = Build(_saved);
        _undo.Clear();
        _redo.Clear();
    }

    /// <summary>Prototype: the snapshot is made with Clone().</summary>
    private void Remember()
    {
        _undo.Push((TextTree)Root.Clone());
        _redo.Clear();
    }

    private void CheckRange(int index, int max)
    {
        if (index < 0 || index > max)
            throw new InvalidOperationException($"Line {index + 1} does not exist (the file has {LineCount} lines).");
    }

    private static TextTree Build(IEnumerable<string> lines)
    {
        var text = new TextTree();
        foreach (string line in lines) text.Add(new Paragraph(line));
        return text;
    }
}