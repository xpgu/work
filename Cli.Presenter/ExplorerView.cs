using Core.Explorer;

namespace Cli.Presenter;

/// <summary>The only place that knows how the explorer looks on the screen; it only formats.</summary>
public sealed class ExplorerView
{
    private readonly ITerminal _terminal;

    public ExplorerView(ITerminal terminal) => _terminal = terminal;

    /// <summary>The path and its content: folders as "[dir]  name/", files with their size.</summary>
    public void ShowDirectory(string path, IReadOnlyList<FileEntry> entries)
    {
        _terminal.WriteLine(path);
        if (entries.Count == 0)
        {
            _terminal.WriteLine("(empty directory)");
            return;
        }

        foreach (var entry in entries)
        {
            _terminal.WriteLine(entry.IsDirectory
                ? $"[dir]  {entry.Name}/"
                : $"       {entry.Name}  ({entry.Size} bytes)");
        }
    }

    /// <summary>One page of a file: a header and the numbered lines. "from" is the 1-based number of the first line.</summary>
    public void ShowPage(string fileName, IReadOnlyList<NumberedLine> page, int total, int from)
    {
        if (page.Count == 0)
        {
            _terminal.WriteLine("(empty file)");
            return;
        }

        _terminal.WriteLine($"{fileName}: lines {from}-{from + page.Count - 1} of {total}");
        foreach (var line in page)
            _terminal.WriteLine($"{line.Number,4} | {line.Text}");
    }

    /// <summary>All lines with numbers (used by the edit mode).</summary>
    public void ShowLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0)
        {
            _terminal.WriteLine("(empty file)");
            return;
        }

        for (int i = 0; i < lines.Count; i++)
            _terminal.WriteLine($"{i + 1,4} | {lines[i]}");
    }
}