using Cli.Presenter;

namespace Cli.Commands;

/// <remarks>Command pattern: the invoker, it finds the command by its name and runs it.</remarks>
public sealed class Interpreter
{
    private readonly CommandRegistry _registry;
    private readonly ITerminal _terminal;
    private readonly CommandDispatcher _dispatcher;

    public Interpreter(CommandRegistry registry, ITerminal terminal)
    {
        _registry = registry;
        _terminal = terminal;
        _dispatcher = new CommandDispatcher(terminal);
    }

    public void Run()
    {
        _terminal.WriteLine("Type 'help' for commands, 'exit' to quit.");
        while (true)
        {
            string? input = _terminal.ReadLine("> ");
            if (input is null) break;
            input = input.Trim();
            if (input.Length == 0) continue;
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

            try
            {
                _dispatcher.Dispatch(_registry, input);
            }
            catch (InputEndedException)
            {
                break;
            }
        }
    }
}