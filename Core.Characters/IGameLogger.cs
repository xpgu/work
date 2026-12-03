namespace Core.Characters;

/// <summary>
/// Abstraction for game output, so game classes do not depend on the console.
/// </summary>
public interface IGameLogger
{
    /// <summary>Writes one message.</summary>
    void Log(string message);
}