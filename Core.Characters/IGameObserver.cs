namespace Core.Characters;

/// <summary>Observer: anything that wants to react to game events implements this interface.</summary>
public interface IGameObserver
{
    /// <summary>Called for every published event.</summary>
    void OnEvent(GameEvent gameEvent);
}