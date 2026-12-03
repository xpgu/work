using Core.Characters;
using Xunit;

namespace CoreTests;

public class ImportSupportTests
{
    private readonly Game _game = new(new ListLogger());

    [Fact]
    public void Character_can_be_created_with_custom_stats()
    {
        var c = _game.CreateCharacter(CharacterClass.Mage, "Albedo", new CharacterStats(100, 6, 18));

        Assert.Equal(100, c.MaxHealth);
        Assert.Equal(6, c.Armor);
        Assert.Equal(18, c.AttackPower);
    }

    [Fact]
    public void Description_and_profile_are_kept()
    {
        var c = _game.CreateCharacter(CharacterClass.Warrior, "Albedo", null,
            "Chief alchemist", new CharacterProfile("Kreideprinz", "Geo", 5));

        Assert.Equal("Chief alchemist", c.Description);
        Assert.Equal("Geo", c.Profile!.Element);
        Assert.Equal(5, c.Profile.Rarity);
    }

    [Fact]
    public void Items_and_abilities_can_have_descriptions()
    {
        var item = _game.CreateItem("Blade", 5, 0, new[] { CharacterClass.Warrior }, "Sharp");
        var damage = _game.CreateDamageAbility("Smash", 2, false, new[] { CharacterClass.Warrior }, "Hits hard");
        var heal = _game.CreateHealAbility("Mend", 10, new[] { CharacterClass.Healer }, "Heals");

        Assert.Equal("Sharp", item.Description);
        Assert.Equal("Hits hard", damage.Description);
        Assert.Equal("Heals", heal.Description);
    }

    [Fact]
    public void Content_created_the_old_way_has_an_empty_description()
    {
        Assert.Equal("", _game.CreateCharacter(CharacterClass.Healer, "Mercy").Description);
        Assert.Equal("", _game.Items.Get("Iron Sword").Description);
    }

    [Fact]
    public void Health_must_be_positive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _game.CreateCharacter(CharacterClass.Mage, "Ghost", new CharacterStats(0, 1, 1)));
    }
}