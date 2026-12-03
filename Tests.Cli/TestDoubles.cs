using System.Text;
using Cli.Commands;
using Cli.Presenter;
using Core.Characters;
using Infra.Data;
using Infra.Display;
using Infra.WebApi;

namespace CliTests;

/// <summary>Fake terminal: gives prepared answers and remembers everything printed.</summary>
public sealed class FakeTerminal : ITerminal
{
    private readonly Queue<string> _input;

    public FakeTerminal(params string[] input) => _input = new Queue<string>(input);

    public List<string> Output { get; } = new();
    public List<string> Prompts { get; } = new();

    public void WriteLine(string text = "") => Output.Add(text);

    public string? ReadLine(string prompt)
    {
        Prompts.Add(prompt);
        return _input.Count > 0 ? _input.Dequeue() : null;
    }
}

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

/// <summary>Fake game store: keeps the state in memory instead of a file.</summary>
public sealed class FakeGameStore : IGameStore
{
    public GameState? Saved { get; private set; }
    public string? LastPath { get; private set; }

    public void Save(GameState state, string path)
    {
        Saved = state;
        LastPath = path;
    }

    public GameState Load(string path)
    {
        LastPath = path;
        return Saved ?? throw new InvalidOperationException($"Cannot load '{path}': nothing was saved.");
    }
}

/// <summary>A command that runs any action given by the test.</summary>
public sealed class StubCommand : ICommand
{
    private readonly Action<CommandLine> _action;

    public StubCommand(string name, Action<CommandLine>? action = null)
    {
        Name = name;
        _action = action ?? (_ => { });
    }

    public string Name { get; }
    public string Usage => $"{Name} <x>";
    public string Description => "Does nothing";

    public void Execute(CommandLine line) => _action(line);
}

/// <summary>A mode with no commands, used to test the mode selection.</summary>
public sealed class FakeMode : ICliMode
{
    public FakeMode(string option, string title)
    {
        Option = option;
        Title = title;
    }

    public string Option { get; }
    public string Title { get; }

    public CommandRegistry CreateCommands(ITerminal terminal) => new();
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

/// <summary>Runs a whole scripted session of a mode and returns what was printed.</summary>
public static class Session
{
    public static List<string> Run(ICliMode mode, params string[] input)
    {
        var terminal = new FakeTerminal(input);
        new Interpreter(mode.CreateCommands(terminal), terminal).Run();
        return terminal.Output;
    }
}

/// <summary>Stat generator that always returns the same stats.</summary>
public sealed class FixedStats : IStatGenerator
{
    public CharacterStats Generate(int rarity) => new(100, 5, 15);
}

/// <summary>Fake service: serves prepared characters and weapons from memory.</summary>
public sealed class FakeGenshinApi : IGenshinApi
{
    public Dictionary<string, CharacterDto> Characters { get; } = new();
    public Dictionary<string, WeaponDto> Weapons { get; } = new();
    public bool Fail { get; set; }

    public Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>(Check().Characters.Keys.ToList());

    public Task<CharacterDto> GetCharacterAsync(string id, CancellationToken cancellationToken = default)
        => Task.FromResult(Check().Characters.TryGetValue(id, out var c)
            ? c
            : throw new WebApiException($"Not found: characters/{id}."));

    public Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<string>>(Check().Weapons.Keys.ToList());

    public Task<WeaponDto> GetWeaponAsync(string id, CancellationToken cancellationToken = default)
        => Task.FromResult(Check().Weapons.TryGetValue(id, out var w)
            ? w
            : throw new WebApiException($"Not found: weapons/{id}."));

    private FakeGenshinApi Check()
        => Fail ? throw new WebApiException("Request failed: no connection.") : this;
}