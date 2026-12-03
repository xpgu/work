using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>card &lt;char&gt;: prints a character card built from a structured text.</summary>
public sealed class CardCommand : ICommand
{
    private readonly Game _game;
    private readonly ITerminal _terminal;

    public CardCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _terminal = terminal;
    }

    public string Name => "card";
    public string Usage => "card <char>";
    public string Description => "Prints the card of a character";

    public void Execute(CommandLine line)
    {
        var character = _game.Characters.Get(line.Arg(0, "char"));
        new DocumentView(_terminal).ShowTree(CharacterDocument.Build(character), withIds: false);
    }
}