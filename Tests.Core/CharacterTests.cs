using Core.Characters;
using Xunit;

namespace CoreTests;

public class CharacterTests
{
    private readonly ListLogger _log = new();
    private readonly Game _game;

    public CharacterTests() => _game = new Game(_log);

    private Character NewWarrior() => _game.CreateCharacter(CharacterClass.Warrior, "Conan");
    private Character NewMage() => _game.CreateCharacter(CharacterClass.Mage, "Merlin");
    private Character NewHealer() => _game.CreateCharacter(CharacterClass.Healer, "Mercy");

    [Theory]
    [InlineData(CharacterClass.Warrior, 120, 5, 15)]
    [InlineData(CharacterClass.Mage, 70, 1, 12)]
    [InlineData(CharacterClass.Healer, 90, 3, 8)]
    public void Each_class_has_its_own_stats(CharacterClass kind, int health, int armor, int attack)
    {
        var character = _game.CreateCharacter(kind, "Hero");

        Assert.Equal(kind, character.Class);
        Assert.Equal(health, character.Health);
        Assert.Equal(health, character.MaxHealth);
        Assert.Equal(armor, character.Armor);
        Assert.Equal(attack, character.AttackPower);
        Assert.True(character.IsAlive);
    }

    [Fact]
    public void Attack_removes_attack_minus_armor()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        warrior.Attack(mage);   // 15 - 1 = 14

        Assert.Equal(56, mage.Health);
        Assert.Contains("Conan attacks Merlin.", _log.Messages);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", _log.Messages);
    }

    [Fact]
    public void Damage_is_never_less_than_one()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        mage.Equip(_game.CreateItem("Shield", 0, 100, new[] { CharacterClass.Mage }));

        warrior.Attack(mage);

        Assert.Equal(69, mage.Health);
    }

    [Fact]
    public void Defend_halves_only_the_next_attack()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        mage.Defend();
        warrior.Attack(mage);   // 14 / 2 = 7
        Assert.Equal(63, mage.Health);

        warrior.Attack(mage);   // stance is over: 14
        Assert.Equal(49, mage.Health);
    }

    [Fact]
    public void Health_never_goes_below_zero()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        for (int i = 0; i < 10; i++)
            warrior.Attack(mage);

        Assert.Equal(0, mage.Health);
        Assert.False(mage.IsAlive);
    }

    [Fact]
    public void Dead_character_cannot_act()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        while (mage.IsAlive)
            warrior.Attack(mage);

        mage.Attack(warrior);

        Assert.Equal(120, warrior.Health);
        Assert.Contains("Merlin is dead and cannot act.", _log.Messages);
    }

    [Fact]
    public void Dead_target_cannot_be_attacked()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        while (mage.IsAlive)
            warrior.Attack(mage);

        warrior.Attack(mage);

        Assert.Equal(0, mage.Health);
        Assert.Contains("Merlin is already dead.", _log.Messages);
    }

    [Fact]
    public void Equipping_an_item_adds_its_bonuses()
    {
        var warrior = NewWarrior();
        var sword = _game.Items.Get("Iron Sword");

        warrior.Equip(sword);

        Assert.Equal(20, warrior.TotalAttack);
        Assert.Same(sword, Assert.Single(warrior.Items));
        Assert.Contains("Conan equips Iron Sword.", _log.Messages);
    }

    [Fact]
    public void Armor_bonus_of_an_item_is_counted()
    {
        var mage = NewMage();

        mage.Equip(_game.Items.Get("Magic Robe"));

        Assert.Equal(4, mage.TotalArmor);
    }

    [Fact]
    public void Item_for_another_class_cannot_be_equipped()
    {
        var mage = NewMage();

        Assert.Throws<InvalidOperationException>(() => mage.Equip(_game.Items.Get("Iron Sword")));
    }

    [Fact]
    public void Item_without_restrictions_fits_everyone()
    {
        var ring = _game.CreateItem("Ring", 1, 1, Array.Empty<CharacterClass>());
        var warrior = NewWarrior();
        var mage = NewMage();

        warrior.Equip(ring);
        mage.Equip(ring);

        Assert.Equal(16, warrior.TotalAttack);
        Assert.Equal(13, mage.TotalAttack);
    }

    [Fact]
    public void Ability_for_another_class_cannot_be_learned()
    {
        var warrior = NewWarrior();

        Assert.Throws<InvalidOperationException>(() => warrior.Learn(_game.Abilities.Get("Fireball")));
    }

    [Fact]
    public void Ability_cannot_be_learned_twice()
    {
        var warrior = NewWarrior();
        var strike = _game.Abilities.Get("Power Strike");
        warrior.Learn(strike);

        Assert.Throws<InvalidOperationException>(() => warrior.Learn(strike));
    }

    [Fact]
    public void Using_an_ability_without_knowing_any_throws()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        Assert.Throws<InvalidOperationException>(() => warrior.UseAbility(mage));
    }

    [Fact]
    public void Using_an_unknown_ability_throws()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        Assert.Throws<InvalidOperationException>(
            () => warrior.UseAbility(mage, _game.Abilities.Get("Fireball")));
    }

    [Fact]
    public void Power_Strike_doubles_the_attack()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        warrior.Learn(_game.Abilities.Get("Power Strike"));

        warrior.UseAbility(mage);   // 15 * 2 = 30, armor 1 -> 29

        Assert.Equal(41, mage.Health);
    }

    [Fact]
    public void Fireball_ignores_armor()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        mage.Learn(_game.Abilities.Get("Fireball"));

        mage.UseAbility(warrior);   // 12 * 2 + armor 5 = 29, armor 5 -> 24

        Assert.Equal(96, warrior.Health);
    }

    [Fact]
    public void Heal_restores_health()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        var healer = NewHealer();
        healer.Learn(_game.Abilities.Get("Holy Light"));
        for (int i = 0; i < 3; i++)
            warrior.Attack(mage);   // 70 - 3 * 14 = 28

        healer.UseAbility(mage);

        Assert.Equal(58, mage.Health);
    }

    [Fact]
    public void Heal_does_not_exceed_max_health()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        var healer = NewHealer();
        healer.Learn(_game.Abilities.Get("Holy Light"));
        warrior.Attack(mage);   // 56

        healer.UseAbility(mage);

        Assert.Equal(70, mage.Health);
        Assert.Contains("Merlin heals 30 HP (70/70 HP).", _log.Messages);
    }
}