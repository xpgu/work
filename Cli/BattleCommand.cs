using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// battle: prints the statistics that the BattleStatistics observer collected from the game events.
/// </summary>
public sealed class BattleCommand : ICommand
{
    private readonly Game _game;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public BattleCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "battle";

    /// <inheritdoc />
    public string Usage => "battle";

    /// <inheritdoc />
    public string Description => "Prints the battle statistics of the characters";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        var records = _game.Statistics.Records;
        if (records.Count == 0)
        {
            _terminal.WriteLine("(no battles yet)");
            return;
        }

        foreach (var r in records)
        {
            _terminal.WriteLine(
                $"{r.Name}: attacks {r.Attacks}, abilities {r.AbilitiesUsed}, damage taken {r.DamageReceived}, health restored {r.HealthRestored}");
        }
    }
}