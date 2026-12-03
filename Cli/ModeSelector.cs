using Cli.Presenter;

namespace Cli.Commands;

public static class ModeSelector
{
    public static ICliMode Choose(string[] args, IReadOnlyList<ICliMode> modes, ITerminal terminal)
    {
        foreach (string arg in args)
        {
            var found = modes.FirstOrDefault(m => m.Option.Equals(arg, StringComparison.OrdinalIgnoreCase));
            if (found is not null) return found;
        }

        terminal.WriteLine("Choose mode:");
        for (int i = 0; i < modes.Count; i++)
            terminal.WriteLine($"  {i + 1}) {modes[i].Title} ({modes[i].Option})");

        while (true)
        {
            if (int.TryParse(terminal.Ask("Mode"), out int n) && n >= 1 && n <= modes.Count)
                return modes[n - 1];
            terminal.WriteLine("Unknown mode.");
        }
    }
}