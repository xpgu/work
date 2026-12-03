using Core.Characters;

namespace Infra.Data;

/// <summary>Saves and loads the game state. Any storage format can implement it.</summary>
public interface IGameStore
{
    void Save(GameState state, string path);
    GameState Load(string path);
}

/// <remarks>Strategy pattern: the way of saving is replaceable, JSON is one implementation.</remarks>
