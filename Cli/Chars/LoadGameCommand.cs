using Cli.Presenter;
using Core.Characters;
using Infra.Data;

namespace Cli.Commands.Chars;

/// <summary>load &lt;file&gt;: restores the game state through the store.</summary>
public sealed class LoadGameCommand : ICommand
{
    private readonly Game _game;
    private readonly IGameStore _store;
    private readonly ITerminal _terminal;

    public LoadGameCommand(Game game, IGameStore store, ITerminal terminal)
    {
        _game = game;
        _store = store;
        _terminal = terminal;
    }

    public string Name => "load";
    public string Usage => "load <file>";
    public string Description => "Restores the game state from a file";

    public void Execute(CommandLine line)
    {
        string path = line.Arg(0, "file");
        _game.Restore(_store.Load(path));
        _terminal.WriteLine($"Game loaded from {path}.");
    }
}