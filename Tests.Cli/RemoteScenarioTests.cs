using Cli.Commands.Chars;
using Infra.WebApi;
using Xunit;

namespace CliTests;

public class RemoteScenarioTests
{
    private static FakeGenshinApi NewApi()
    {
        var api = new FakeGenshinApi();
        api.Characters["albedo"] = new CharacterDto
        {
            Name = "Albedo",
            Weapon = "Sword",
            Rarity = 5,
            Vision = "Geo",
            Description = "Alchemist.",
            SkillTalents = { new TalentDto { Name = "Isotoma", Description = "Hits." } }
        };
        api.Characters["amber"] = new CharacterDto
        {
            Name = "Amber",
            Weapon = "Bow",
            Rarity = 4,
            Vision = "Pyro",
            Description = "Scout."
        };
        api.Weapons["skyward-blade"] = new WeaponDto
        {
            Name = "Skyward Blade",
            Type = "Sword",
            Rarity = 5,
            BaseAttack = 46
        };
        return api;
    }

    private static List<string> Run(FakeGenshinApi api, params string[] input)
        => Session.Run(new CharsMode(new FakeGameStore(), api, new FixedStats()), input);

    [Fact]
    public void Import_equip_and_show_the_card()
    {
        var output = Run(NewApi(),
            "remote import char albedo",
            "remote import weapon skyward-blade",
            "add item --char_id Albedo --id \"Skyward Blade\"",
            "card Albedo",
            "exit");

        Assert.Contains("Imported Warrior 'Albedo' [1]: HP 100, attack 15, armor 5.", output);
        Assert.Contains("Imported item 'Skyward Blade' [3]: attack +9, armor +0.", output);
        Assert.Contains("Alchemist.", output);
        Assert.Contains("Attack: 24 (base 15)", output);     // 15 + 46 / 5
    }

    [Fact]
    public void Imported_talents_become_abilities_of_the_game()
    {
        var output = Run(NewApi(), "remote import char albedo", "ls ability", "exit");

        Assert.Contains("[4] Isotoma (damage x1 attack) can use: Warrior", output);
    }

    [Fact]
    public void Remote_ls_lists_ids_and_the_count()
    {
        var output = Run(NewApi(), "remote ls char", "exit");

        Assert.Contains("albedo", output);
        Assert.Contains("amber", output);
        Assert.Contains("Found 2 of 2.", output);
    }

    [Fact]
    public void Remote_ls_can_filter()
    {
        var output = Run(NewApi(), "remote ls char --filter alb", "exit");

        Assert.Contains("albedo", output);
        Assert.DoesNotContain("amber", output);
        Assert.Contains("Found 1 of 2.", output);
    }

    [Fact]
    public void Remote_ls_lists_weapons()
    {
        var output = Run(NewApi(), "remote ls weapon", "exit");

        Assert.Contains("skyward-blade", output);
        Assert.Contains("Found 1 of 1.", output);
    }

    [Fact]
    public void Unknown_remote_id_is_reported()
    {
        var output = Run(NewApi(), "remote import char nobody", "exit");

        Assert.Contains("Error: Not found: characters/nobody.", output);
    }

    [Fact]
    public void Same_character_cannot_be_imported_twice()
    {
        var output = Run(NewApi(),
            "remote import char albedo",
            "remote import char albedo",
            "exit");

        Assert.Contains("Error: 'Albedo' already exists.", output);
    }

    [Fact]
    public void Network_failure_is_reported_and_the_session_goes_on()
    {
        var api = NewApi();
        api.Fail = true;

        var output = Run(api, "remote ls char", "ls char", "exit");

        Assert.Contains("Error: Request failed: no connection.", output);
        Assert.Contains("Type 'help' for commands, 'exit' to quit.", output);
    }

    [Fact]
    public void Remote_arguments_are_checked()
    {
        var output = Run(NewApi(),
            "remote",
            "remote foo char",
            "remote ls abc",
            "remote import char",
            "exit");

        Assert.Contains("Error: Missing argument: ls|import.", output);
        Assert.Contains("Error: Unknown action 'foo'. Use ls or import.", output);
        Assert.Contains("Error: Unknown category 'abc'. Use char or weapon.", output);
        Assert.Contains("Error: Missing argument: id.", output);
    }

    [Fact]
    public void Card_mistakes_are_reported()
    {
        var output = Run(NewApi(), "card Nobody", "card", "exit");

        Assert.Contains("Error: Not found: Nobody.", output);
        Assert.Contains("Error: Missing argument: char.", output);
    }

    [Fact]
    public void Card_of_a_fresh_character_has_empty_sections()
    {
        var output = Run(NewApi(),
            "create char", "warrior", "Conan",
            "card Conan",
            "exit");

        Assert.Contains("Conan", output);
        Assert.Contains("(none)", output);
    }

    [Fact]
    public void Item_of_another_class_cannot_be_equipped()
    {
        var output = Run(NewApi(),
            "remote import weapon skyward-blade",
            "create char", "mage", "Merlin",
            "add item --char_id Merlin --id \"Skyward Blade\"",
            "exit");

        Assert.Contains("Error: Merlin (Mage) cannot use Skyward Blade.", output);
    }
}