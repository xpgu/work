namespace Cli.Presenter;

public static class TerminalExtensions
{
    public static string Ask(this ITerminal t, string question)
    {
        while (true)
        {
            string? answer = t.ReadLine(question + ": ");
            if (answer is null) throw new InputEndedException();
            answer = answer.Trim();
            if (answer.Length > 0) return answer;
            t.WriteLine("Value is required.");
        }
    }

    public static int AskInt(this ITerminal t, string question)
    {
        while (true)
        {
            if (int.TryParse(t.Ask(question), out int value)) return value;
            t.WriteLine("Enter a whole number.");
        }
    }

    public static bool Confirm(this ITerminal t, string question)
        => t.Ask(question + " (y/n)").StartsWith('y');
}