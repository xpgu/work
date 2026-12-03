namespace Core.Characters;

/// <summary>
/// Observer: the subject side. Characters publish events here, subscribers receive them
/// and the characters know nothing about who listens.
/// </summary>
public sealed class GameEventPublisher
{
    private readonly List<IGameObserver> _observers = new();

    /// <summary>Starts sending events to the observer (the same observer is added only once).</summary>
    public void Subscribe(IGameObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    /// <summary>Stops sending events to the observer.</summary>
    public void Unsubscribe(IGameObserver observer) => _observers.Remove(observer);

    /// <summary>Sends the event to all subscribers.</summary>
    public void Publish(GameEvent gameEvent)
    {
        ArgumentNullException.ThrowIfNull(gameEvent);

        foreach (var observer in _observers.ToArray())
            observer.OnEvent(gameEvent);
    }
}