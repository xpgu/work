namespace Core.Explorer;

/// <summary>
/// Shows a document page by page. Moving past a border returns false instead of throwing,
/// and the viewer follows the document when it becomes shorter after an edit.
/// </summary>
public sealed class FileViewer
{
    public const int DefaultPageSize = 15;

    private readonly FileDocument _document;
    private int _top;          // 0-based index of the first line of the page
    private int _searchFrom;   // 0-based index where the next Find starts

    public FileViewer(FileDocument document, int pageSize = DefaultPageSize)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        _document = document;
        PageSize = pageSize;
    }

    public int PageSize { get; }

    /// <summary>The number of lines of the document.</summary>
    public int Total => _document.LineCount;

    /// <summary>The 1-based number of the first line of the current page.</summary>
    public int FirstLine
    {
        get
        {
            Fit();
            return _top + 1;
        }
    }

    /// <summary>The lines of the current page with their numbers (empty for an empty document).</summary>
    public IReadOnlyList<NumberedLine> CurrentPage
    {
        get
        {
            Fit();
            return _document.Lines
                .Skip(_top)
                .Take(PageSize)
                .Select((text, i) => new NumberedLine(_top + i + 1, text))
                .ToList();
        }
    }

    /// <summary>Moves to the next page; false if this is the last one.</summary>
    public bool Next()
    {
        Fit();
        if (_top + PageSize >= Total) return false;

        MoveTo(_top + PageSize);
        return true;
    }

    /// <summary>Moves to the previous page; false if this is the first one.</summary>
    public bool Previous()
    {
        Fit();
        if (_top == 0) return false;

        MoveTo(Math.Max(0, _top - PageSize));
        return true;
    }

    /// <summary>Moves to the first page.</summary>
    public void Top() => MoveTo(0);

    /// <summary>Moves to the last page (the last PageSize lines).</summary>
    public void Bottom() => MoveTo(Math.Max(0, Total - PageSize));

    /// <summary>Starts the page at the given 1-based line; false if there is no such line.</summary>
    public bool GoTo(int line)
    {
        if (line < 1 || line > Total) return false;

        MoveTo(line - 1);
        return true;
    }

    /// <summary>
    /// Finds the next line with the text (ignoring the case) from the current position and starts the page there.
    /// A repeated call continues after the previous match. Returns false if nothing is found.
    /// </summary>
    public bool Find(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;

        Fit();
        var lines = _document.Lines;
        for (int i = _searchFrom; i < lines.Count; i++)
        {
            if (!lines[i].Contains(text, StringComparison.OrdinalIgnoreCase)) continue;

            _top = i;
            _searchFrom = i + 1;
            return true;
        }

        return false;
    }

    private void MoveTo(int top)
    {
        _top = top;
        _searchFrom = top;
    }

    /// <summary>Keeps the page inside the document after lines were removed.</summary>
    private void Fit()
    {
        if (_top >= Total)
            _top = Math.Max(0, Total - PageSize);
    }
}