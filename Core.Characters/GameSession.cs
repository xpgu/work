namespace Core.Characters;

/// <summary>
/// A turn-based game. Characters act one after another (one action per turn)
/// until only one of them is alive. The session checks the rules; the damage math stays in the characters.
/// </summary>
public sealed class GameSession
{
    private readonly List<Character> _order;
    private readonly GameEventPublisher _events;
    private readonly GameHistory _history;
    private int _current;

    private GameSession(List<Character> order, int current, int turn, GameEventPublisher events, GameHistory history)
    {
        _order = order;
        _current = current;
        Turn = turn;
        _events = events;
        _history = history;
    }

    /// <summary>All players in the order of their turns.</summary>
    public IReadOnlyList<Character> Order => _order;

    /// <summary>The character who acts now.</summary>
    public Character Current => _order[_current];

    /// <summary>The number of the current turn, starting from 1.</summary>
    public int Turn { get; private set; }

    /// <summary>The last character alive, or null while the game goes on.</summary>
    public Character? Winner { get; private set; }

    public bool IsOver => Winner is not null;

    /// <summary>Starts a game: checks the players, then gives the first turn to the first one.</summary>
    public static GameSession Start(IEnumerable<Character> players, GameEventPublisher events, GameHistory history)
    {
        ArgumentNullException.ThrowIfNull(players);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(history);

        var order = players.ToList();
        CheckPlayers(order);

        var session = new GameSession(order, 0, 1, events, history);
        session.BeginTurn();
        return session;
    }

    /// <summary>Checks that the players can start a game together.</summary>
    internal static void CheckPlayers(IReadOnlyList<Character> players)
    {
        if (players.Count < 2)
            throw new InvalidOperationException("A game needs at least two characters.");

        if (players.Distinct().Count() != players.Count)
            throw new InvalidOperationException("A character cannot join the game twice.");

        var dead = players.FirstOrDefault(c => !c.IsAlive);

        if (dead is not null)
            throw new InvalidOperationException($"{dead.Name} is dead and cannot join the game.");
    }

    /// <summary>Rebuilds a session from a saved state. Nothing is published: the game just goes on.</summary>
    internal static GameSession Restore(SessionState state, Catalog<Character> characters,
        GameEventPublisher events, GameHistory history)
    {
        var order = state.Order.Select(characters.Get).ToList();
        int current = order.FindIndex(c => c.Name.Equals(state.Current, StringComparison.OrdinalIgnoreCase));

        if (order.Count < 2 || current < 0)
            throw new InvalidOperationException("The saved game session is damaged.");

        var session = new GameSession(order, current, state.Turn, events, history);

        if (state.Winner is not null)
            session.Winner = characters.Get(state.Winner);

        history.Turn = state.Turn;
        return session;
    }

    /// <summary>The current character attacks the target.</summary>
    public void Attack(Character target)
    {
        Validate(target, mustBeOpponent: true);
        Current.Attack(target);
        EndTurn();
    }

    /// <summary>
    /// The current character uses an ability on the target (the first known ability if none is given).
    /// Damage abilities need an opponent, healing may be used on oneself.
    /// </summary>
    public void UseAbility(Character target, Ability? ability = null)
    {
        ability ??= Current.Abilities.FirstOrDefault()
            ?? throw new InvalidOperationException($"{Current.Name} has no abilities.");

        Validate(target, mustBeOpponent: ability is DamageAbility);
        Current.UseAbility(target, ability);
        EndTurn();
    }

    /// <summary>The current character takes a defensive stance.</summary>
    public void Defend()
    {
        EnsureRunning();
        Current.Defend();
        EndTurn();
    }

    /// <summary>The memento of the session (used when the game is saved).</summary>
    internal SessionState ToState()
        => new(_order.Select(c => c.Name).ToArray(), Current.Name, Turn, Winner?.Name);

    private void EnsureRunning()
    {
        if (IsOver)
            throw new InvalidOperationException("The game is over. Use 'play end' or start a new game.");
    }

    // A wrong action throws before anything happens, so it does not cost the turn.
    private void Validate(Character target, bool mustBeOpponent)
    {
        ArgumentNullException.ThrowIfNull(target);
        EnsureRunning();

        if (!_order.Contains(target))
            throw new InvalidOperationException($"{target.Name} does not take part in this game.");

        if (!target.IsAlive)
            throw new InvalidOperationException($"{target.Name} is already dead.");

        if (mustBeOpponent && ReferenceEquals(target, Current))
            throw new InvalidOperationException($"{Current.Name} cannot attack themselves.");
    }

    private void EndTurn()
    {
        var alive = _order.Where(c => c.IsAlive).ToList();

        if (alive.Count == 1)
        {
            Winner = alive[0];
            _events.Publish(new GameOver(Winner));
            return;
        }

        _current = NextAliveIndex();
        Turn++;
        BeginTurn();
    }

    private int NextAliveIndex()
    {
        int index = _current;

        do
            index = (index + 1) % _order.Count;
        while (!_order[index].IsAlive);

        return index;
    }

    private void BeginTurn()
    {
        _history.Turn = Turn;
        Current.SetDefending(false);   // a stance does not last longer than until the next own turn
        _events.Publish(new TurnStarted(Current, Turn));
    }
}