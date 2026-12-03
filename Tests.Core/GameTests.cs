using Core.Characters;
using Xunit;

namespace CoreTests;

public class GameTests
{
    private readonly ListLogger _log = new();
    private readonly Game _game;

    public GameTests() => _game = new Game(_log);

    [Fact]
    public void Logger_is_required()
    {
        Assert.Throws<ArgumentNullException>(() => new Game(null!));
    }

    [Fact]
    public void New_game_has_default_content_and_no_characters()
    {
        Assert.Equal(3, _game.Abilities.All.Count);
        Assert.Equal(2, _game.Items.All.Count);
        Assert.Empty(_game.Characters.All);
    }

    [Fact]
    public void Ids_are_given_in_order()
    {
        var first = _game.CreateCharacter(CharacterClass.Warrior, "Conan");
        var second = _game.CreateCharacter(CharacterClass.Mage, "Merlin");

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void Catalog_finds_by_id_and_by_name()
    {
        var conan = _game.CreateCharacter(CharacterClass.Warrior, "Conan");

        Assert.Same(conan, _game.Characters.Get("1"));
        Assert.Same(conan, _game.Characters.Get("conan"));
    }

    [Fact]
    public void Catalog_throws_when_nothing_is_found()
    {
        Assert.Throws<KeyNotFoundException>(() => _game.Characters.Get("Nobody"));
    }

    [Fact]
    public void Names_must_be_unique()
    {
        _game.CreateCharacter(CharacterClass.Warrior, "Conan");

        Assert.Throws<InvalidOperationException>(
            () => _game.CreateCharacter(CharacterClass.Mage, "conan"));
    }

    [Fact]
    public void Custom_content_can_be_created()
    {
        var item = _game.CreateItem("Dagger", 3, 0, new[] { CharacterClass.Warrior });
        var heal = _game.CreateHealAbility("Mega Heal", 55, new[] { CharacterClass.Healer });
        var damage = _game.CreateDamageAbility("Smash", 3, true, new[] { CharacterClass.Warrior });

        Assert.Equal(3, item.AttackBonus);
        Assert.Equal(55, Assert.IsType<HealAbility>(heal).Amount);
        Assert.True(Assert.IsType<DamageAbility>(damage).IgnoresArmor);
    }

    [Fact]
    public void Snapshot_contains_everything()
    {
        var conan = _game.CreateCharacter(CharacterClass.Warrior, "Conan");
        conan.Learn(_game.Abilities.Get("Power Strike"));
        conan.Equip(_game.Items.Get("Iron Sword"));

        var snapshot = _game.CreateSnapshot();

        Assert.Equal(3, snapshot.Abilities.Length);
        Assert.Equal(2, snapshot.Items.Length);
        var saved = Assert.Single(snapshot.Characters);
        Assert.Equal("Conan", saved.Name);
        Assert.Equal(CharacterClass.Warrior, saved.Class);
        Assert.Equal(new[] { "Power Strike" }, saved.Abilities);
        Assert.Equal(new[] { "Iron Sword" }, saved.Items);
    }

    [Fact]
    public void Restore_brings_back_the_saved_state()
    {
        var conan = _game.CreateCharacter(CharacterClass.Warrior, "Conan");
        var merlin = _game.CreateCharacter(CharacterClass.Mage, "Merlin");
        conan.Learn(_game.Abilities.Get("Power Strike"));
        conan.Equip(_game.Items.Get("Iron Sword"));
        conan.Attack(merlin);   // 20 - 1 = 19 -> 51
        var snapshot = _game.CreateSnapshot();

        conan.Attack(merlin);   // 32
        _game.CreateItem("Extra", 1, 1, Array.Empty<CharacterClass>());

        _game.Restore(snapshot);

        var restoredConan = _game.Characters.Get("Conan");
        var restoredMerlin = _game.Characters.Get("Merlin");
        Assert.Equal(2, _game.Characters.All.Count);
        Assert.Equal(1, restoredConan.Id);
        Assert.Equal(51, restoredMerlin.Health);
        Assert.Equal(20, restoredConan.TotalAttack);
        Assert.Equal("Power Strike", Assert.Single(restoredConan.Abilities).Name);
        Assert.Throws<KeyNotFoundException>(() => _game.Items.Get("Extra"));
    }

    [Fact]
    public void Restore_rejects_an_unknown_ability_kind()
    {
        var broken = new GameState(
            new[] { new AbilityState("poison", "Venom", 1, false, Array.Empty<CharacterClass>()) },
            Array.Empty<ItemState>(),
            Array.Empty<CharacterState>());

        Assert.Throws<InvalidOperationException>(() => _game.Restore(broken));
    }

    [Fact]
    public void Restore_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => _game.Restore(null!));
    }

    [Fact]
    public void Run_plays_the_demo_fight()
    {
        _game.Run();

        Assert.Contains("=== Game ===", _log.Messages);
        Assert.Equal(3, _game.Characters.All.Count);
    }
}