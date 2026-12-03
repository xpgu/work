using Core.Characters;

namespace CoreTests;

/// <summary>Fake logger: remembers every message instead of printing it.</summary>
public sealed class ListLogger : IGameLogger
{
    public List<string> Messages { get; } = new();

    public void Log(string message) => Messages.Add(message);
}