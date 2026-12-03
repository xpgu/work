using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// add &lt;item|ability&gt; [--char_id id/name] [--id id/name]: gives an item or an ability to a character.
/// Missing values are asked in a dialog.
/// </summary>
public sealed class AddCommand : ICommand
{
    private readonly Game _game;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public AddCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "add";

    /// <inheritdoc />
    public string Usage => "add <item|ability> [--char_id <id/name>] [--id <id/name>]";

    /// <inheritdoc />
    public string Description => "Gives an item or an ability to a character";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string what = line.Arg(0, "item|ability").ToLowerInvariant();
        if (what is not ("item" or "ability"))
            throw new CommandException($"Unknown category '{what}'. Use item or ability.");

        var character = _game.Characters.Get(line.Option("char_id") ?? _terminal.Ask("Character (id/name)"));

        if (what == "item")
        {
            var item = _game.Items.Get(line.Option("id") ?? _terminal.Ask("Item (id/name)"));
            character.Equip(item);
        }
        else
        {
            var ability = _game.Abilities.Get(line.Option("id") ?? _terminal.Ask("Ability (id/name)"));
            character.Learn(ability);
            _terminal.WriteLine($"{character.Name} learned {ability.Name}.");
        }
    }
}