namespace Cli.Presenter;

/// <summary>Terminal used by commands: write a line, read a line after a prompt.</summary>
public interface ITerminal
{
    void WriteLine(string text = "");
    string? ReadLine(string prompt);
}