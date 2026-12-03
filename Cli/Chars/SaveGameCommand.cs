using Cli.Presenter;
using Core.Characters;
using Infra.Data;

namespace Cli.Commands.Chars;

/// <summary>save &lt;file&gt;: saves the game state through the store.</summary>
public sealed class SaveGameCommand : ICommand
{
    private readonly Game _game;
    private readonly IGameStore _store;
    private readonly ITerminal _terminal;

    public SaveGameCommand(Game game, IGameStore store, ITerminal terminal)
    {
        _game = game;
        _store = store;
        _terminal = terminal;
    }

    public string Name => "save";
    public string Usage => "save <file>";
    public string Description => "Saves the game state to a file";

    public void Execute(CommandLine line)
    {
        string path = line.Arg(0, "file");
        _store.Save(_game.CreateSnapshot(), path);
        _terminal.WriteLine($"Game saved to {path}.");
    }
}