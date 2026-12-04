namespace Core.Characters;

/// <summary>Observer pattern: prints every game event as a line through the logger.</summary>
internal sealed class LogObserver : IGameObserver
{
    private readonly IGameLogger _logger;

    public LogObserver(IGameLogger logger) => _logger = logger;

    public void OnEvent(GameEvent gameEvent)
    {
        string? message = EventDescriber.Describe(gameEvent);

        if (message is not null)
            _logger.Log(message);
    }
}