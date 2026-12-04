using Cli.Commands.Chars;
using Infra.WebApi;
using Xunit;

namespace CliTests;

public class BatchImportScenarioTests
{
    private static CharacterDto Hero(string name, string weapon) => new()
    {
        Name = name,
        Weapon = weapon,
        Rarity = 4,
        SkillTalents = { new TalentDto { Name = name + " strike", Description = "Deals damage." } }
    };

    private static FakeGenshinApi Api()
    {
        var api = new FakeGenshinApi();
        api.Characters["albedo"] = Hero("Albedo", "Sword");
        api.Characters["amber"] = Hero("Amber", "Bow");
        api.Characters["barbara"] = Hero("Barbara", "Catalyst");
        return api;
    }

    private static List<string> Run(FakeGenshinApi api, params string[] input)
        => Session.Run(new CharsMode(new FakeGameStore(), api, new FixedStats()), input);

    [Fact]
    public void Import_all_creates_every_character()
    {
        var output = Run(Api(), "remote import char --all", "ls char", "exit");

        Assert.Contains("Imported 3, skipped 0.", output);
        Assert.Contains(output, l => l.Contains("Albedo") && l.Contains("(Warrior)"));
        Assert.Contains(output, l => l.Contains("Barbara") && l.Contains("(Mage)"));
    }

    [Fact]
    public void Import_all_can_be_filtered()
    {
        var output = Run(Api(), "remote import char --all --filter ba", "exit");

        Assert.Contains("Imported 1, skipped 0.", output);
    }

    [Fact]
    public void Second_import_skips_existing_characters()
    {
        var output = Run(Api(), "remote import char --all", "remote import char --all", "exit");

        Assert.Contains("Imported 0, skipped 3.", output);
        Assert.Contains("Skipped albedo (already imported).", output);
    }

    [Fact]
    public void Import_is_not_allowed_during_a_game()
    {
        var output = Run(Api(),
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "play start Conan Merlin",
            "remote import char --all",
            "exit");

        Assert.Contains("Error: Cannot import characters while a game is in progress.", output);
    }
}