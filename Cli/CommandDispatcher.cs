using Cli.Presenter;

namespace Cli.Commands;

/// <summary>
/// Parses a line, finds the command in the given registry, runs it and reports mistakes.
/// The registry is a parameter, so the same dispatcher serves a fixed mode and a state machine.
/// </summary>
public sealed class CommandDispatcher
{
    private readonly ITerminal _terminal;

    public CommandDispatcher(ITerminal terminal) => _terminal = terminal;

    /// <summary>Runs one line. InputEndedException is not caught: it must stop the caller's loop.</summary>
    public void Dispatch(CommandRegistry registry, string input)
    {
        try
        {
            var line = CommandLine.Parse(input);

            if (line.Name.Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                PrintHelp(registry);
                return;
            }

            if (!registry.TryGet(line.Name, out var command))
            {
                _terminal.WriteLine($"Unknown command: {line.Name}. Type 'help'.");
                return;
            }

            command!.Execute(line);
        }
        catch (Exception ex) when (ex is CommandException or InvalidOperationException
                                       or ArgumentException or KeyNotFoundException)
        {
            _terminal.WriteLine("Error: " + ex.Message);
        }
    }

    private void PrintHelp(CommandRegistry registry)
    {
        foreach (var c in registry.All)
            _terminal.WriteLine($"  {c.Usage,-55} {c.Description}");
    }
}