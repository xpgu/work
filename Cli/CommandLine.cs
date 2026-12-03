using System.Text;

namespace Cli.Commands;

public sealed class CommandLine
{
    private readonly Dictionary<string, string?> _options;

    private CommandLine(string name, List<string> args, Dictionary<string, string?> options)
    {
        Name = name; Args = args; _options = options;
    }

    public string Name { get; }
    public IReadOnlyList<string> Args { get; }

    public bool HasOption(string name) => _options.ContainsKey(name);
    public string? Option(string name) => _options.GetValueOrDefault(name);

    public string Arg(int index, string what)
        => index < Args.Count ? Args[index] : throw new CommandException($"Missing argument: {what}.");

    public static CommandLine Parse(string input)
    {
        var tokens = Tokenize(input);
        if (tokens.Count == 0) throw new CommandException("Empty command.");

        var args = new List<string>();
        var options = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        for (int i = 1; i < tokens.Count; i++)
        {
            if (tokens[i].StartsWith("--"))
            {
                bool hasValue = i + 1 < tokens.Count && !tokens[i + 1].StartsWith("--");
                options[tokens[i][2..]] = hasValue ? tokens[++i] : null;
            }
            else args.Add(tokens[i]);
        }
        return new CommandLine(tokens[0], args, options);
    }

    private static List<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false, hasToken = false;
        foreach (char c in input)
        {
            if (c == '"') { inQuotes = !inQuotes; hasToken = true; }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (hasToken) { tokens.Add(current.ToString()); current.Clear(); hasToken = false; }
            }
            else { current.Append(c); hasToken = true; }
        }
        if (inQuotes) throw new CommandException("Unclosed quote.");
        if (hasToken) tokens.Add(current.ToString());
        return tokens;
    }
}