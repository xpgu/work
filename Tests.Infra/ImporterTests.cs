using Core.Characters;
using Infra.WebApi;
using Xunit;

namespace InfraTests;

public class ImporterTests
{
    private readonly Game _game = new(new SilentLogger());
    private readonly FixedStats _stats = new();

    private GenshinImporter NewImporter() => new(_game, _stats);

    private static CharacterDto Hero(string name, string weapon, string talentText = "Deals damage.")
        => new()
        {
            Name = name,
            Weapon = weapon,
            Rarity = 4,
            Title = "Title",
            Vision = "Pyro",
            SkillTalents = { new TalentDto { Name = name + " attack", Description = talentText } }
        };

    private static CharacterDto HeroWithTalent(string name, string weapon, string talentName)
        => new()
        {
            Name = name,
            Weapon = weapon,
            Rarity = 4,
            SkillTalents = { new TalentDto { Name = talentName, Description = "Deals damage." } }
        };

    private static WeaponDto Weapon(string name, string type, int baseAttack, string? subStat = null)
        => new()
        {
            Name = name,
            Type = type,
            Rarity = 4,
            BaseAttack = baseAttack,
            SubStat = subStat,
            PassiveName = "Passive",
            PassiveDesc = "Does things."
        };

    // ----- characters -----

    [Theory]
    [InlineData("Sword", "Deals damage.", CharacterClass.Warrior)]
    [InlineData("Catalyst", "Deals damage.", CharacterClass.Mage)]
    [InlineData("Sword", "Restores HP, healing allies.", CharacterClass.Healer)]
    [InlineData("Catalyst", "Heals the party.", CharacterClass.Healer)]
    public void Class_is_chosen_by_weapon_and_by_healing(string weapon, string text, CharacterClass expected)
    {
        var character = NewImporter().ImportCharacter(Hero("Hero", weapon, text));

        Assert.Equal(expected, character.Class);
    }

    [Theory]
    [InlineData("Sword")]
    [InlineData("Claymore")]
    [InlineData("Polearm")]
    [InlineData("Bow")]
    public void Non_catalyst_weapons_make_warriors(string weapon)
    {
        var character = NewImporter().ImportCharacter(Hero("Hero", weapon));

        Assert.Equal(CharacterClass.Warrior, character.Class);
    }

    [Fact]
    public void Imported_character_keeps_the_data_of_the_service()
    {
        var dto = new CharacterDto
        {
            Name = "Albedo",
            Title = "Kreideprinz",
            Vision = "Geo",
            Weapon = "Sword",
            Rarity = 5,
            Description = "Alchemist"
        };

        var character = NewImporter().ImportCharacter(dto);

        Assert.Equal("Alchemist", character.Description);
        Assert.Equal("Kreideprinz", character.Profile!.Title);
        Assert.Equal("Geo", character.Profile.Element);
        Assert.Equal(5, character.Profile.Rarity);
        Assert.Same(character, _game.Characters.Get("Albedo"));
    }

    [Fact]
    public void Stats_are_generated_for_the_rarity_of_the_character()
    {
        var dto = new CharacterDto { Name = "Albedo", Weapon = "Sword", Rarity = 5 };

        var character = NewImporter().ImportCharacter(dto);

        Assert.Equal(5, _stats.LastRarity);
        Assert.Equal(100, character.MaxHealth);   // from FixedStats
        Assert.Equal(5, character.Armor);
        Assert.Equal(15, character.AttackPower);
    }

    [Fact]
    public void Talents_become_abilities_with_growing_power()
    {
        var dto = new CharacterDto
        {
            Name = "Albedo",
            Weapon = "Sword",
            Rarity = 5,
            SkillTalents =
            {
                new TalentDto { Name = "Normal", Description = "Hits.", Type = "NORMAL_ATTACK" },
                new TalentDto { Name = "Skill", Description = "Hits more.", Type = "ELEMENTAL_SKILL" },
                new TalentDto { Name = "Burst", Description = "Hits most.", Type = "ELEMENTAL_BURST" }
            }
        };

        var character = NewImporter().ImportCharacter(dto);

        Assert.Equal(new[] { "Normal", "Skill", "Burst" }, character.Abilities.Select(a => a.Name));
        Assert.Equal(new[] { 1, 2, 3 }, character.Abilities.Cast<DamageAbility>().Select(a => a.Multiplier));
        Assert.Equal(new[] { false, false, true }, character.Abilities.Cast<DamageAbility>().Select(a => a.IgnoresArmor));
        Assert.Equal("Hits more.", character.Abilities[1].Description);
    }

    [Fact]
    public void Talents_without_a_type_are_ordered_by_position()
    {
        var dto = new CharacterDto
        {
            Name = "Albedo",
            Weapon = "Sword",
            Rarity = 5,
            SkillTalents =
            {
                new TalentDto { Name = "A", Description = "Hits." },
                new TalentDto { Name = "B", Description = "Hits." },
                new TalentDto { Name = "C", Description = "Hits." },
                new TalentDto { Name = "D", Description = "Hits." }
            }
        };

        var character = NewImporter().ImportCharacter(dto);

        Assert.Equal(new[] { 1, 2, 3, 3 }, character.Abilities.Cast<DamageAbility>().Select(a => a.Multiplier));
    }

    [Theory]
    [InlineData("NORMAL_ATTACK", 15)]
    [InlineData("ELEMENTAL_SKILL", 30)]
    [InlineData("ELEMENTAL_BURST", 45)]
    public void Healing_talents_become_heal_abilities(string type, int amount)
    {
        var dto = new CharacterDto
        {
            Name = "Barbara",
            Weapon = "Catalyst",
            Rarity = 4,
            SkillTalents = { new TalentDto { Name = "Melody", Description = "Heals nearby allies.", Type = type } }
        };

        var character = NewImporter().ImportCharacter(dto);

        var ability = Assert.IsType<HealAbility>(Assert.Single(character.Abilities));
        Assert.Equal(amount, ability.Amount);
        Assert.Equal(CharacterClass.Healer, character.Class);
    }

    [Fact]
    public void Abilities_are_limited_to_the_class_of_the_character()
    {
        var character = NewImporter().ImportCharacter(Hero("Albedo", "Sword"));

        var usage = Assert.Single(character.Abilities).Usage;
        Assert.True(usage.Allows(CharacterClass.Warrior));
        Assert.False(usage.Allows(CharacterClass.Mage));
        Assert.False(usage.Allows(CharacterClass.Healer));
    }

    [Fact]
    public void Same_talent_is_created_only_once()
    {
        var importer = NewImporter();

        var first = importer.ImportCharacter(HeroWithTalent("Albedo", "Sword", "Shared"));
        var second = importer.ImportCharacter(HeroWithTalent("Diluc", "Claymore", "Shared"));

        Assert.Equal(1, _game.Abilities.All.Count(a => a.Name == "Shared"));
        Assert.Same(first.Abilities[0], second.Abilities[0]);
    }

    [Fact]
    public void Importing_the_same_character_twice_is_rejected()
    {
        var importer = NewImporter();
        importer.ImportCharacter(Hero("Amber", "Bow"));

        Assert.Throws<InvalidOperationException>(() => importer.ImportCharacter(Hero("Amber", "Bow")));
        Assert.Single(_game.Characters.All);
    }

    [Fact]
    public void Character_without_talents_has_no_abilities()
    {
        var dto = new CharacterDto { Name = "Nobody", Weapon = "Sword", Rarity = 3 };

        var character = NewImporter().ImportCharacter(dto);

        Assert.Empty(character.Abilities);
    }

    [Fact]
    public void Null_data_is_rejected()
    {
        var importer = NewImporter();

        Assert.Throws<ArgumentNullException>(() => importer.ImportCharacter(null!));
        Assert.Throws<ArgumentNullException>(() => importer.ImportWeapon(null!));
    }

    [Fact]
    public void Importer_needs_its_dependencies()
    {
        Assert.Throws<ArgumentNullException>(() => new GenshinImporter(null!, _stats));
        Assert.Throws<ArgumentNullException>(() => new GenshinImporter(_game, null!));
    }

    // ----- weapons -----

    [Theory]
    [InlineData(46, 9)]
    [InlineData(44, 8)]
    [InlineData(3, 1)]
    [InlineData(0, 1)]
    public void Attack_bonus_is_a_fifth_of_the_base_attack(int baseAttack, int expectedBonus)
    {
        var item = NewImporter().ImportWeapon(Weapon("Blade", "Sword", baseAttack));

        Assert.Equal(expectedBonus, item.AttackBonus);
    }

    [Theory]
    [InlineData("DEF%", 2)]
    [InlineData("def%", 2)]
    [InlineData("Energy Recharge", 0)]
    [InlineData(null, 0)]
    public void Armor_bonus_comes_from_the_defense_substat(string? subStat, int expectedBonus)
    {
        var item = NewImporter().ImportWeapon(Weapon("Blade", "Sword", 40, subStat));

        Assert.Equal(expectedBonus, item.ArmorBonus);
    }

    [Theory]
    [InlineData("Sword", true, true, false)]
    [InlineData("Claymore", true, true, false)]
    [InlineData("Polearm", true, true, false)]
    [InlineData("Bow", true, true, false)]
    [InlineData("Catalyst", false, true, true)]
    [InlineData("catalyst", false, true, true)]
    public void Weapon_type_decides_who_can_use_it(string type, bool warrior, bool healer, bool mage)
    {
        var item = NewImporter().ImportWeapon(Weapon("W", type, 40));

        Assert.Equal(warrior, item.Usage.Allows(CharacterClass.Warrior));
        Assert.Equal(healer, item.Usage.Allows(CharacterClass.Healer));
        Assert.Equal(mage, item.Usage.Allows(CharacterClass.Mage));
    }

    [Fact]
    public void Weapon_description_mentions_the_passive()
    {
        var dto = new WeaponDto
        {
            Name = "Skyward Blade",
            Type = "Sword",
            Rarity = 5,
            BaseAttack = 46,
            PassiveName = "Sky-Piercing Fang",
            PassiveDesc = "Increases Crit Rate."
        };

        var item = NewImporter().ImportWeapon(dto);

        Assert.Equal("Sword, rarity 5. Sky-Piercing Fang: Increases Crit Rate.", item.Description);
    }

    [Fact]
    public void Weapon_is_registered_in_the_game()
    {
        var item = NewImporter().ImportWeapon(Weapon("Skyward Blade", "Sword", 46));

        Assert.Same(item, _game.Items.Get("Skyward Blade"));
        Assert.Equal(3, item.Id);   // two default items exist already
    }

    [Fact]
    public void Importing_the_same_weapon_twice_is_rejected()
    {
        var importer = NewImporter();
        importer.ImportWeapon(Weapon("Blade", "Sword", 40));

        Assert.Throws<InvalidOperationException>(() => importer.ImportWeapon(Weapon("Blade", "Sword", 40)));
    }

    // ----- both together -----

    [Fact]
    public void Imported_sword_can_be_equipped_by_an_imported_warrior()
    {
        var importer = NewImporter();
        var hero = importer.ImportCharacter(Hero("Albedo", "Sword"));
        var sword = importer.ImportWeapon(Weapon("Blade", "Sword", 46));

        hero.Equip(sword);

        Assert.Equal(15 + 9, hero.TotalAttack);   // FixedStats attack + 46 / 5
    }

    [Fact]
    public void Imported_catalyst_cannot_be_equipped_by_a_warrior()
    {
        var importer = NewImporter();
        var hero = importer.ImportCharacter(Hero("Albedo", "Sword"));
        var catalyst = importer.ImportWeapon(Weapon("Book", "Catalyst", 40));

        Assert.Throws<InvalidOperationException>(() => hero.Equip(catalyst));
    }

    [Fact]
    public void Imported_sword_can_be_equipped_by_an_imported_healer()
    {
        var importer = NewImporter();
        var healer = importer.ImportCharacter(Hero("Mercy", "Sword", "Heals allies."));
        var sword = importer.ImportWeapon(Weapon("Blade", "Sword", 40));

        healer.Equip(sword);

        Assert.Equal(CharacterClass.Healer, healer.Class);
        Assert.Same(sword, Assert.Single(healer.Items));
    }
}