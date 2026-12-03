using Cli.Commands;
using Cli.Presenter;

namespace Cli.Explorer;

/// <summary>Runs the application in one process: reads a line and gives it to the commands of the current state.</summary>
public sealed class ExplorerRunner
{
    private readonly ExplorerContext _context;
    private readonly ITerminal _terminal;
    private readonly CommandDispatcher _dispatcher;

    public ExplorerRunner(ExplorerContext context, ITerminal terminal)
    {
        _context = context;
        _terminal = terminal;
        _dispatcher = new CommandDispatcher(terminal);
    }

    public void Run()
    {
        _terminal.WriteLine("Type 'help' for the commands of the current mode.");
        _context.Start();

        while (!_context.IsFinished)
        {
            string? input = _terminal.ReadLine(_context.State.Prompt);
            if (input is null) break;

            input = input.Trim();
            if (input.Length == 0) continue;

            try
            {
                _dispatcher.Dispatch(_context.State.Commands, input);
            }
            catch (InputEndedException)
            {
                break;
            }
        }
    }
}