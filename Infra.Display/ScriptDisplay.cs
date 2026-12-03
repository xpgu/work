namespace Infra.Display;

/// <summary>Feeds input from a script and echoes it, so the output looks like a real session.</summary>
public sealed class ScriptDisplay : IDisplay
{
    private readonly Queue<string> _lines;
    private readonly IDisplay _output;

    public ScriptDisplay(IEnumerable<string> lines, IDisplay output)
    {
        _lines = new Queue<string>(lines.Where(l => !l.TrimStart().StartsWith('#')));
        _output = output;
    }

    public void Write(string text) => _output.Write(text);
    public void WriteLine(string text = "") => _output.WriteLine(text);

    public string? ReadLine()
    {
        if (_lines.Count == 0) return null;

        string line = _lines.Dequeue();
        _output.WriteLine(line);
        return line;
    }
}