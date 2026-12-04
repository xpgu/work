using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// play &lt;start|attack|ability|defend|status|history|end&gt;: runs a turn-based game.
/// The actor is always the character whose turn it is.
/// </summary>
public sealed class PlayCommand : ICommand
{
    private readonly Game _game;
    private readonly ITerminal _terminal;

    public PlayCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _terminal = terminal;
    }

    public string Name => "play";

    public string Usage => "play <start|attack|ability|defend|status|history|end> [args]";

    public string Description => "Runs a turn-based game between characters";

    public void Execute(CommandLine line)
    {
        string action = line.Arg(0, "start|attack|ability|defend|status|history|end").ToLowerInvariant();

        switch (action)
        {
            case "start":
                Start(line);
                break;
            case "attack":
                RequireSession().Attack(Target(line));
                break;
            case "ability":
                {
                    var session = RequireSession();
                    session.UseAbility(Target(line), PickAbility(session.Current, line.Option("id")));
                    break;
                }
            case "defend":
                RequireSession().Defend();
                break;
            case "status":
                ShowStatus(RequireSession());
                break;
            case "history":
                ShowHistory(line);
                break;
            case "end":
                RequireSession();
                _game.EndSession();
                _terminal.WriteLine("Game ended.");
                break;
            default:
                throw new CommandException(
                    $"Unknown action '{action}'. Use start, attack, ability, defend, status, history or end.");
        }
    }

    private void Start(CommandLine line)
    {
        var names = line.Args.Skip(1).ToList();

        if (names.Count < 2)
            throw new CommandException("Usage: play start <character> <character> [...]");

        var session = _game.StartSession(names);
        _terminal.WriteLine($"Turn order: {string.Join(", ", session.Order.Select(c => c.Name))}.");
    }

    private GameSession RequireSession()
        => _game.Session
           ?? throw new CommandException("No game in progress. Use 'play start <character> <character> ...'.");

    private Character Target(CommandLine line) => _game.Characters.Get(line.Arg(1, "target"));

    private static Ability? PickAbility(Character actor, string? key)
    {
        if (key is null)
            return null;

        return actor.Abilities.FirstOrDefault(a => a.Matches(key))
               ?? throw new CommandException($"{actor.Name} does not know '{key}'.");
    }

    private void ShowStatus(GameSession session)
    {
        _terminal.WriteLine(session.IsOver
            ? $"Game over. Winner: {session.Winner!.Name}."
            : $"Turn {session.Turn}, current: {session.Current.Name}");

        foreach (var c in session.Order)
        {
            string marker = !session.IsOver && ReferenceEquals(c, session.Current) ? ">" : " ";
            string state = !c.IsAlive ? " dead" : c.IsDefending ? " defending" : "";
            _terminal.WriteLine($"{marker} {c.Name,-12} {c.Class,-8} {c.Health}/{c.MaxHealth} HP{state}");
        }
    }

    private void ShowHistory(CommandLine line)
    {
        IReadOnlyList<HistoryEntry> entries = _game.History.Entries;

        if (line.Option("last") is { } text)
        {
            if (!int.TryParse(text, out int count) || count <= 0)
                throw new CommandException("--last must be a positive number.");

            entries = entries.Skip(Math.Max(0, entries.Count - count)).ToList();
        }

        if (entries.Count == 0)
        {
            _terminal.WriteLine("(history is empty)");
            return;
        }

        foreach (var entry in entries)
            _terminal.WriteLine($"{entry.Turn,3} | {entry.Text}");
    }
}