using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// export &lt;plain|html&gt;: prints the whole document in another representation without changing it.
/// Abstract Factory pattern: the document is rebuilt with the elements of the chosen family.
/// </summary>
public sealed class ExportCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly IReadOnlyDictionary<string, ITextFactory> _formats;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command with the representations it knows.</summary>
    public ExportCommand(TextNavigator navigator, IReadOnlyDictionary<string, ITextFactory> formats, ITerminal terminal)
    {
        _navigator = navigator;
        _formats = formats;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "export";

    /// <inheritdoc />
    public string Usage => "export <plain|html>";

    /// <inheritdoc />
    public string Description => "Prints the whole document in the chosen representation";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string format = line.Arg(0, "format");

        if (!_formats.TryGetValue(format, out var factory))
        {
            string available = string.Join(", ", _formats.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase));
            throw new CommandException($"Unknown format '{format}'. Available: {available}.");
        }

        string rendered = _navigator.Root.ConvertTo(factory).Render();
        if (rendered.Length == 0)
        {
            _terminal.WriteLine("(empty)");
            return;
        }

        foreach (string row in rendered.Split(Environment.NewLine))
            _terminal.WriteLine(row);
    }
}