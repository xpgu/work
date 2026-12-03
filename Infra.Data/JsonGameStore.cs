using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Characters;

namespace Infra.Data;

/// <summary>Stores the game state as a JSON file.</summary>
public sealed class JsonGameStore : IGameStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public void Save(GameState state, string path)
    {
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(state, Options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Cannot save '{path}': {ex.Message}", ex);
        }
    }

    public GameState Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<GameState>(File.ReadAllText(path), Options)
                   ?? throw new InvalidOperationException("The file is empty.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new InvalidOperationException($"Cannot load '{path}': {ex.Message}", ex);
        }
    }
}