using Core.Characters;
using Infra.Data;
using Xunit;

namespace InfraTests;

public class JsonGameStoreStatsTests
{
    [Fact]
    public void Stats_description_and_profile_survive_the_json_file()
    {
        var game = new Game(new SilentLogger());
        game.CreateCharacter(CharacterClass.Mage, "Albedo", new CharacterStats(100, 6, 18),
            "Alchemist", new CharacterProfile("Kreideprinz", "Geo", 5));
        using var file = new TempFile();
        var store = new JsonGameStore();

        store.Save(game.CreateSnapshot(), file.FullPath);
        var other = new Game(new SilentLogger());
        other.Restore(store.Load(file.FullPath));

        var c = other.Characters.Get("Albedo");
        Assert.Equal(100, c.MaxHealth);
        Assert.Equal(18, c.AttackPower);
        Assert.Equal("Alchemist", c.Description);
        Assert.Equal("Geo", c.Profile!.Element);
    }
}