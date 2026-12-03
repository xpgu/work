using System.Text;
using Core.Characters;
using Infra.Display;
using Infra.WebApi;

namespace InfraTests;

/// <summary>Fake display: gives prepared input and remembers everything written.</summary>
public sealed class RecordingDisplay : IDisplay
{
    private readonly Queue<string> _input;

    public RecordingDisplay(params string[] input) => _input = new Queue<string>(input);

    public StringBuilder Output { get; } = new();

    public void Write(string text) => Output.Append(text);

    public void WriteLine(string text = "") => Output.AppendLine(text);

    public string? ReadLine() => _input.Count > 0 ? _input.Dequeue() : null;
}

/// <summary>A logger that ignores everything.</summary>
public sealed class SilentLogger : IGameLogger
{
    public void Log(string message) { }
}

/// <summary>A path of a temporary file that is deleted when the test ends.</summary>
public sealed class TempFile : IDisposable
{
    public string FullPath { get; } =
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid() + ".json");

    public void Dispose()
    {
        if (File.Exists(FullPath))
            File.Delete(FullPath);
    }
}

/// <summary>Stat generator that always returns the same stats and remembers the last rarity.</summary>
public sealed class FixedStats : IStatGenerator
{
    public int LastRarity { get; private set; }

    public CharacterStats Generate(int rarity)
    {
        LastRarity = rarity;
        return new CharacterStats(100, 5, 15);
    }
}