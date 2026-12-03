using Cli.Commands.Chars;
using Xunit;

namespace CliTests;

public class CharsScenarioTests
{
    private static List<string> Run(params string[] input)
        => Session.Run(new CharsMode(new FakeGameStore(), new FakeGenshinApi(), new FixedStats()), input);

    [Fact]
    public void Create_two_characters_and_fight()
    {
        var output = Run(
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "act attack Conan Merlin",
            "ls char",
            "exit");

        Assert.Contains("Created character 'Conan' with id 1.", output);
        Assert.Contains("Created character 'Merlin' with id 2.", output);
        Assert.Contains("Conan attacks Merlin.", output);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", output);
        Assert.Contains("[1] Conan (Warrior) HP 120/120", output);
        Assert.Contains("[2] Merlin (Mage) HP 56/70", output);
    }

    [Fact]
    public void Default_items_and_abilities_are_listed()
    {
        var output = Run("ls item", "ls ability", "exit");

        Assert.Contains("[1] Iron Sword (attack +5, armor +0) can use: Warrior", output);
        Assert.Contains("[2] Magic Robe (attack +0, armor +3) can use: Mage", output);
        Assert.Contains("[1] Power Strike (damage x2 attack) can use: Warrior", output);
    }

    [Fact]
    public void Item_can_be_given_to_a_character()
    {
        var output = Run(
            "create char", "warrior", "Conan",
            "add item --char_id Conan --id \"Iron Sword\"",
            "ls char --id Conan",
            "exit");

        Assert.Contains("Conan equips Iron Sword.", output);
        Assert.Contains("  Attack:    20 (base 15)", output);
    }

    [Fact]
    public void Healer_restores_health_with_an_ability()
    {
        var output = Run(
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "create char", "healer", "Mercy",
            "act attack Conan Merlin",
            "add ability --char_id Mercy --id \"Holy Light\"",
            "act heal Mercy Merlin",
            "exit");

        Assert.Contains("Mercy learned Holy Light.", output);
        Assert.Contains("Mercy uses Holy Light on Merlin!", output);
        Assert.Contains("Merlin heals 30 HP (70/70 HP).", output);
    }

    [Fact]
    public void New_item_can_be_created_in_a_dialog()
    {
        var output = Run(
            "create item", "Dagger", "3", "0", "warrior, mage",
            "ls item --id Dagger",
            "exit");

        Assert.Contains("Created item 'Dagger' with id 3.", output);
        Assert.Contains("  Attack bonus: +3", output);
    }

    [Fact]
    public void Save_and_load_go_through_the_store()
    {
        var store = new FakeGameStore();

        var output = Session.Run(new CharsMode(store, new FakeGenshinApi(), new FixedStats()),
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "save game.json",
            "act attack Conan Merlin",
            "load game.json",
            "ls char",
            "exit");

        Assert.Contains("Game saved to game.json.", output);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", output);
        Assert.Contains("Game loaded from game.json.", output);
        Assert.Contains("[2] Merlin (Mage) HP 70/70", output);
        Assert.DoesNotContain("[2] Merlin (Mage) HP 56/70", output);
        Assert.Equal("game.json", store.LastPath);
        Assert.Equal(2, store.Saved!.Characters.Length);
    }

    [Fact]
    public void Mistakes_are_reported_and_the_session_goes_on()
    {
        var output = Run(
            "act attack Nobody Merlin",
            "ls abc",
            "ls char --id",
            "load missing.json",
            "create char", "warrior", "Conan",
            "create char", "mage", "Conan",
            "add item --char_id Conan --id \"Magic Robe\"",
            "ls char",
            "exit");

        Assert.Contains("Error: Not found: Nobody.", output);
        Assert.Contains("Error: Unknown category 'abc'. Use char, item or ability.", output);
        Assert.Contains("Error: Specify an id or a name after --id.", output);
        Assert.Contains("Error: Cannot load 'missing.json': nothing was saved.", output);
        Assert.Contains("Error: 'Conan' already exists.", output);
        Assert.Contains("Error: Conan (Warrior) cannot use Magic Robe.", output);
        Assert.Contains("[1] Conan (Warrior) HP 120/120", output);
    }

    [Fact]
    public void Input_ending_inside_a_dialog_does_not_crash()
    {
        var output = Run("create char");

        Assert.Equal("Type 'help' for commands, 'exit' to quit.", output[0]);
    }
}