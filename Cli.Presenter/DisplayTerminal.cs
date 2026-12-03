using Infra.Display;

namespace Cli.Presenter;

/// <summary>Terminal built on top of any IDisplay.</summary>
public sealed class DisplayTerminal : ITerminal
{
    private readonly IDisplay _display;

    public DisplayTerminal(IDisplay display)
        => _display = display ?? throw new ArgumentNullException(nameof(display));

    public void WriteLine(string text = "") => _display.WriteLine(text);

    public string? ReadLine(string prompt)
    {
        _display.Write(prompt);
        return _display.ReadLine();
    }
}