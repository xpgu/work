using Cli.Presenter;
using Core.Characters;
using Infra.Data;
using Infra.WebApi;

namespace Cli.Commands.Chars;

/// <summary>
/// The interpreter mode for the characters system (--chars).
/// </summary>
public sealed class CharsMode : ICliMode
{
    private readonly IGameStore _store;
    private readonly IGenshinApi _api;
    private readonly IStatGenerator _stats;

    /// <summary>
    /// Creates the mode. The store decides how the game is saved, the api where remote data comes from,
    /// the generator how the stats of imported characters are made.
    /// </summary>
    public CharsMode(IGameStore store, IGenshinApi api, IStatGenerator stats)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _api = api ?? throw new ArgumentNullException(nameof(api));
        _stats = stats ?? throw new ArgumentNullException(nameof(stats));
    }

    /// <inheritdoc />
    public string Option => "--chars";

    /// <inheritdoc />
    public string Title => "Characters";

    /// <inheritdoc />
    public CommandRegistry CreateCommands(ITerminal terminal)
    {
        var game = new Game(new DisplayGameLogger(terminal));
        var importer = new GenshinImporter(game, _stats);

        var registry = new CommandRegistry();
        registry.Register(new CreateCommand(game, terminal));
        registry.Register(new AddCommand(game, terminal));
        registry.Register(new ActCommand(game));
        registry.Register(new LsCommand(game, terminal));
        registry.Register(new CardCommand(game, terminal));
        var batch = new CharacterBatchImporter(game, _api, importer);
        registry.Register(new RemoteCommand(_api, importer, batch, terminal));
        registry.Register(new SaveGameCommand(game, _store, terminal));
        registry.Register(new LoadGameCommand(game, _store, terminal));
        registry.Register(new BattleCommand(game, terminal));
        registry.Register(new PlayCommand(game, terminal));
        return registry;
    }
}