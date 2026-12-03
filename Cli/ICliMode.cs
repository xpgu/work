using Cli.Presenter;

namespace Cli.Commands;

/// <summary>One interpreter mode: its option (--text) and its set of commands.</summary>
public interface ICliMode
{
    string Option { get; }
    string Title { get; }
    CommandRegistry CreateCommands(ITerminal terminal);
}