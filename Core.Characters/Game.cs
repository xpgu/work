namespace Core.Characters;

/// <summary>
/// Controls the game: owns the catalogs, creates game objects and runs the fight.
/// Observer: the game owns the event publisher and connects the standard subscribers
/// (the log, the battle statistics and the history).
/// It also owns the turn-based session while a game is in progress.
/// </summary>
public class Game
{
    private static readonly Dictionary<CharacterClass, Func<string, GameEventPublisher, CharacterStats?, Character>> Factories = new()
    {
        [CharacterClass.Warrior] = (name, events, stats) => new Warrior(name, events, stats),
        [CharacterClass.Mage] = (name, events, stats) => new Mage(name, events, stats),
        [CharacterClass.Healer] = (name, events, stats) => new Healer(name, events, stats),
    };

    private readonly IGameLogger _logger;

    /// <summary>Creates a game that writes its events to the given logger.</summary>
    public Game(IGameLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        Events = new GameEventPublisher();
        Events.Subscribe(new LogObserver(logger));

        Statistics = new BattleStatistics();
        Events.Subscribe(Statistics);

        History = new GameHistory();
        Events.Subscribe(History);

        SeedDefaults();
    }

    /// <summary>The publisher of game events; anything can subscribe to it.</summary>
    public GameEventPublisher Events { get; }

    /// <summary>Battle statistics collected from the events.</summary>
    public BattleStatistics Statistics { get; }

    /// <summary>The lines of everything that happened; cleared when a new game starts.</summary>
    public GameHistory History { get; }

    /// <summary>All characters taking part in the game.</summary>
    public Catalog<Character> Characters { get; } = new();

    /// <summary>All items that exist in the game.</summary>
    public Catalog<Item> Items { get; } = new();

    /// <summary>All abilities that exist in the game.</summary>
    public Catalog<Ability> Abilities { get; } = new();

    /// <summary>The turn-based game, or null when no game was started.</summary>
    public GameSession? Session { get; private set; }

    /// <summary>
    /// Creates a character of the given class and registers it.
    /// Not allowed while a turn-based game is in progress.
    /// </summary>
    public Character CreateCharacter(CharacterClass kind, string name, CharacterStats? stats = null,
        string description = "", CharacterProfile? profile = null)
    {
        if (Session is { IsOver: false })
            throw new InvalidOperationException("Cannot add characters while a game is in progress.");

        var character = Factories[kind](name, Events, stats);
        character.Description = description;
        character.Profile = profile;
        return Characters.Add(character);
    }

    /// <summary>Creates an item and registers it.</summary>
    public Item CreateItem(string name, int attack, int armor, IEnumerable<CharacterClass> allowed,
        string description = "")
        => Items.Add(new Item(name, attack, armor, allowed.ToArray()) { Description = description });

    /// <summary>Creates a damage ability and registers it.</summary>
    public Ability CreateDamageAbility(string name, int multiplier, bool ignoresArmor,
        IEnumerable<CharacterClass> allowed, string description = "")
        => Abilities.Add(new DamageAbility(name, multiplier, ignoresArmor, new UsageRule(allowed))
        {
            Description = description
        });

    /// <summary>Creates a heal ability and registers it.</summary>
    public Ability CreateHealAbility(string name, int amount, IEnumerable<CharacterClass> allowed,
        string description = "")
        => Abilities.Add(new HealAbility(name, amount, new UsageRule(allowed)) { Description = description });

    /// <summary>
    /// Starts a turn-based game between the named characters; the first name acts first.
    /// The history and the battle statistics start from zero.
    /// </summary>
    public GameSession StartSession(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        if (Session is { IsOver: false })
            throw new InvalidOperationException("A game is already in progress. End it first.");

        var players = names.Select(Characters.Get).ToList();
        GameSession.CheckPlayers(players);   // checked first, so a failed start keeps the old history

        History.Clear();
        Statistics.Reset();
        Session = GameSession.Start(players, Events, History);
        return Session;
    }

    /// <summary>Ends the turn-based game (the history stays until the next game).</summary>
    public void EndSession() => Session = null;

    /// <summary>
    /// Captures the whole game state (the Memento pattern: this class is the originator).
    /// The state includes the running session and the history.
    /// </summary>
    public GameState CreateSnapshot() => new(
        Abilities.All.Select(ToState).ToArray(),
        Items.All.Select(i => new ItemState(i.Name, i.AttackBonus, i.ArmorBonus, i.Usage.Classes.ToArray())).ToArray(),
        Characters.All.Select(c => new CharacterState(
            c.Class,
            c.Name,
            c.Health,
            c.Items.Select(i => i.Name).ToArray(),
            c.Abilities.Select(a => a.Name).ToArray(),
            c.MaxHealth,
            c.Armor,
            c.AttackPower,
            c.Description,
            c.Profile,
            c.IsDefending)).ToArray(),
        Session?.ToState(),
        History.Entries.ToArray());

    /// <summary>Replaces the current game state with the given one (the Memento pattern).</summary>
    public void Restore(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        Session = null;
        Abilities.Clear();
        Items.Clear();
        Characters.Clear();

        foreach (var a in state.Abilities)
        {
            if (a.Kind == "damage")
                CreateDamageAbility(a.Name, a.Power, a.IgnoresArmor, a.Allowed);
            else if (a.Kind == "heal")
                CreateHealAbility(a.Name, a.Power, a.Allowed);
            else
                throw new InvalidOperationException($"Unknown ability kind '{a.Kind}'.");
        }

        foreach (var i in state.Items)
            CreateItem(i.Name, i.Attack, i.Armor, i.Allowed);

        foreach (var c in state.Characters)
        {
            // Old saves have no stats: then the class defaults are used.
            var stats = c.MaxHealth is int health && c.Armor is int armor && c.Attack is int attack
                ? new CharacterStats(health, armor, attack)
                : null;
            var character = CreateCharacter(c.Class, c.Name, stats, c.Description ?? "", c.Profile);

            foreach (string name in c.Abilities)
                character.Learn(Abilities.Get(name));

            foreach (string name in c.Items)
                character.Equip(Items.Get(name));

            character.RestoreHealth(c.Health);
            character.SetDefending(c.IsDefending);
        }

        // Equipping above wrote lines into the history: replace them with the saved ones.
        History.Restore(state.History ?? Array.Empty<HistoryEntry>());

        // Old saves have no session: then no game is in progress.
        Session = state.Session is null
            ? null
            : GameSession.Restore(state.Session, Characters, Events, History);
    }

    /// <summary>Runs the whole game: setup and fight.</summary>
    public void Run()
    {
        _logger.Log("=== Game ===");
        SetupCharacters(out var warrior, out var mage, out var healer);
        _logger.Log("");
        PlayFight(warrior, mage, healer);
    }

    private static AbilityState ToState(Ability ability) => ability switch
    {
        DamageAbility d => new AbilityState("damage", d.Name, d.Multiplier, d.IgnoresArmor, d.Usage.Classes.ToArray()),
        HealAbility h => new AbilityState("heal", h.Name, h.Amount, false, h.Usage.Classes.ToArray()),
        _ => throw new InvalidOperationException($"Unknown ability type {ability.GetType().Name}.")
    };

    private void SeedDefaults()
    {
        CreateDamageAbility("Power Strike", 2, false, new[] { CharacterClass.Warrior });
        CreateDamageAbility("Fireball", 2, true, new[] { CharacterClass.Mage });
        CreateHealAbility("Holy Light", 30, new[] { CharacterClass.Healer });
        CreateItem("Iron Sword", 5, 0, new[] { CharacterClass.Warrior });
        CreateItem("Magic Robe", 0, 3, new[] { CharacterClass.Mage });
    }

    private void SetupCharacters(out Character warrior, out Character mage, out Character healer)
    {
        warrior = CreateCharacter(CharacterClass.Warrior, "Conan");
        mage = CreateCharacter(CharacterClass.Mage, "Merlin");
        healer = CreateCharacter(CharacterClass.Healer, "Mercy");

        warrior.Learn(Abilities.Get("Power Strike"));
        mage.Learn(Abilities.Get("Fireball"));
        healer.Learn(Abilities.Get("Holy Light"));

        warrior.Equip(Items.Get("Iron Sword"));
        mage.Equip(Items.Get("Magic Robe"));
    }

    private static void PlayFight(Character warrior, Character mage, Character healer)
    {
        warrior.UseAbility(mage);
        mage.UseAbility(warrior);
        warrior.Attack(mage);
        mage.Defend();
        warrior.Attack(mage);
        healer.UseAbility(mage);
        healer.Attack(warrior);
    }
}