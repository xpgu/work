using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// Dialog helpers for reading character classes from the terminal.
/// </summary>
public static class CharsInput
{
    private static readonly string Options = string.Join("/", Enum.GetNames<CharacterClass>());

    /// <summary>Asks for exactly one character class.</summary>
    public static CharacterClass AskClass(this ITerminal terminal)
    {
        while (true)
        {
            if (TryParseClass(terminal.Ask($"Class ({Options})"), out var kind))
                return kind;

            terminal.WriteLine("Unknown class.");
        }
    }

    /// <summary>Asks who can use something: a comma separated list, empty means anyone.</summary>
    public static List<CharacterClass> AskClasses(this ITerminal terminal)
    {
        while (true)
        {
            string? answer = terminal.ReadLine($"Who can use ({Options}, comma separated, empty = anyone): ");
            if (answer is null)
                throw new InputEndedException();

            var result = new List<CharacterClass>();
            bool valid = true;

            foreach (string part in answer.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (TryParseClass(part, out var kind))
                {
                    result.Add(kind);
                }
                else
                {
                    terminal.WriteLine($"Unknown class '{part}'.");
                    valid = false;
                    break;
                }
            }

            if (valid)
                return result;
        }
    }

    private static bool TryParseClass(string text, out CharacterClass kind)
        => Enum.TryParse(text, ignoreCase: true, out kind) && Enum.IsDefined(kind);
}