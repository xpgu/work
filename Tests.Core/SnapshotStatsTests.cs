using Core.Characters;
using Xunit;

namespace CoreTests;

public class SnapshotStatsTests
{
    private static Game NewGame() => new(new ListLogger());

    [Fact]
    public void Restore_keeps_custom_stats_description_and_profile()
    {
        var game = NewGame();
        game.CreateCharacter(CharacterClass.Mage, "Albedo", new CharacterStats(100, 6, 18),
            "Alchemist", new CharacterProfile("Kreideprinz", "Geo", 5));
        var snapshot = game.CreateSnapshot();

        var other = NewGame();
        other.Restore(snapshot);

        var c = other.Characters.Get("Albedo");
        Assert.Equal(100, c.MaxHealth);
        Assert.Equal(6, c.Armor);
        Assert.Equal(18, c.AttackPower);
        Assert.Equal("Alchemist", c.Description);
        Assert.Equal("Geo", c.Profile!.Element);
        Assert.Equal(5, c.Profile.Rarity);
    }

    [Fact]
    public void Old_state_without_stats_gets_default_stats()
    {
        var old = new GameState(
            Array.Empty<AbilityState>(),
            Array.Empty<ItemState>(),
            new[] { new CharacterState(CharacterClass.Warrior, "Conan", 100, Array.Empty<string>(), Array.Empty<string>()) });
        var game = NewGame();

        game.Restore(old);

        var c = game.Characters.Get("Conan");
        Assert.Equal(120, c.MaxHealth);
        Assert.Equal(100, c.Health);
        Assert.Equal("", c.Description);
        Assert.Null(c.Profile);
    }
}