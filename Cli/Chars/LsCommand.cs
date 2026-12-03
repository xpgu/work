using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// ls &lt;char|item|ability&gt; [--id id/name]: a short list of the category,
/// or the full state of one object when --id is given.
/// </summary>
public sealed class LsCommand : ICommand
{
    private readonly Game _game;
    private readonly CharactersView _view;

    /// <summary>Creates the command.</summary>
    public LsCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _view = new CharactersView(terminal);
    }

    /// <inheritdoc />
    public string Name => "ls";

    /// <inheritdoc />
    public string Usage => "ls <char|item|ability> [--id <id/name>]";

    /// <inheritdoc />
    public string Description => "Lists objects, or shows one object in full";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string what = line.Arg(0, "char|item|ability").ToLowerInvariant();
        string? key = line.Option("id");

        if (line.HasOption("id") && key is null)
            throw new CommandException("Specify an id or a name after --id.");

        switch (what)
        {
            case "char":
                if (key is null) _view.ListCharacters(_game.Characters.All);
                else _view.ShowCharacter(_game.Characters.Get(key));
                break;
            case "item":
                if (key is null) _view.ListItems(_game.Items.All);
                else _view.ShowItem(_game.Items.Get(key), _game.Characters.All);
                break;
            case "ability":
                if (key is null) _view.ListAbilities(_game.Abilities.All);
                else _view.ShowAbility(_game.Abilities.Get(key), _game.Characters.All);
                break;
            default:
                throw new CommandException($"Unknown category '{what}'. Use char, item or ability.");
        }
    }
}