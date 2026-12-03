using Core.Characters;

namespace Cli.Presenter;

/// <summary>Writes game events through the terminal.</summary>
public sealed class DisplayGameLogger : IGameLogger
{
    private readonly ITerminal _terminal;

    public DisplayGameLogger(ITerminal terminal) => _terminal = terminal;

    public void Log(string message) => _terminal.WriteLine(message);
}