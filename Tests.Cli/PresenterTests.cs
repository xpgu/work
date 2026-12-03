using Cli.Presenter;
using Core.Characters;
using Core.Text;
using Xunit;

namespace CliTests;

public class PresenterTests
{
    // ----- terminal -----

    [Fact]
    public void DisplayTerminal_writes_the_prompt_and_reads_the_answer()
    {
        var display = new RecordingDisplay("answer");
        var terminal = new DisplayTerminal(display);

        string? result = terminal.ReadLine("Name: ");

        Assert.Equal("answer", result);
        Assert.Equal("Name: ", display.Output.ToString());
    }

    [Fact]
    public void DisplayTerminal_writes_lines_to_the_display()
    {
        var display = new RecordingDisplay();

        new DisplayTerminal(display).WriteLine("hello");

        Assert.Equal("hello" + Environment.NewLine, display.Output.ToString());
    }

    [Fact]
    public void DisplayTerminal_needs_a_display()
    {
        Assert.Throws<ArgumentNullException>(() => new DisplayTerminal(null!));
    }

    [Fact]
    public void Ask_trims_and_repeats_until_there_is_a_value()
    {
        var terminal = new FakeTerminal("", "   ", " Bob ");

        Assert.Equal("Bob", terminal.Ask("Name"));
        Assert.Equal(2, terminal.Output.Count(line => line == "Value is required."));
    }

    [Fact]
    public void AskInt_repeats_until_a_number_is_given()
    {
        var terminal = new FakeTerminal("x", "42");

        Assert.Equal(42, terminal.AskInt("Number"));
        Assert.Contains("Enter a whole number.", terminal.Output);
    }

    [Fact]
    public void Confirm_accepts_answers_starting_with_y()
    {
        Assert.True(new FakeTerminal("y").Confirm("Sure?"));
        Assert.True(new FakeTerminal("yes").Confirm("Sure?"));
        Assert.False(new FakeTerminal("n").Confirm("Sure?"));
    }

    [Fact]
    public void Ask_throws_when_the_input_is_over()
    {
        var terminal = new FakeTerminal();

        Assert.Throws<InputEndedException>(() => terminal.Ask("Name"));
    }

    // ----- logger -----

    [Fact]
    public void DisplayGameLogger_prints_through_the_terminal()
    {
        var terminal = new FakeTerminal();

        new DisplayGameLogger(terminal).Log("Conan attacks Merlin.");

        Assert.Equal("Conan attacks Merlin.", Assert.Single(terminal.Output));
    }

    // ----- views -----

    [Fact]
    public void CharactersView_lists_characters()
    {
        var terminal = new FakeTerminal();
        var game = new Game(new DisplayGameLogger(terminal));
        var view = new CharactersView(terminal);

        view.ListCharacters(game.Characters.All);
        Assert.Equal("(none)", Assert.Single(terminal.Output));

        terminal.Output.Clear();
        game.CreateCharacter(CharacterClass.Warrior, "Conan");
        view.ListCharacters(game.Characters.All);
        Assert.Equal("[1] Conan (Warrior) HP 120/120", Assert.Single(terminal.Output));
    }

    [Fact]
    public void CharactersView_lists_items_and_abilities()
    {
        var terminal = new FakeTerminal();
        var game = new Game(new DisplayGameLogger(terminal));
        var view = new CharactersView(terminal);

        view.ListItems(game.Items.All);
        view.ListAbilities(game.Abilities.All);

        Assert.Contains("[1] Iron Sword (attack +5, armor +0) can use: Warrior", terminal.Output);
        Assert.Contains("[2] Fireball (damage x2 attack, ignores armor) can use: Mage", terminal.Output);
        Assert.Contains("[3] Holy Light (heals 30 HP) can use: Healer", terminal.Output);
    }

    [Fact]
    public void CharactersView_shows_who_equips_an_item()
    {
        var terminal = new FakeTerminal();
        var game = new Game(new DisplayGameLogger(terminal));
        var view = new CharactersView(terminal);
        var sword = game.Items.Get("Iron Sword");

        terminal.Output.Clear();
        view.ShowItem(sword, game.Characters.All);
        Assert.Contains("  Equipped by:  (none)", terminal.Output);

        game.CreateCharacter(CharacterClass.Warrior, "Conan").Equip(sword);
        terminal.Output.Clear();
        view.ShowItem(sword, game.Characters.All);
        Assert.Contains("  Equipped by:  Conan [1]", terminal.Output);
    }

    [Fact]
    public void CharactersView_shows_one_character_in_full()
    {
        var terminal = new FakeTerminal();
        var game = new Game(new DisplayGameLogger(terminal));
        var conan = game.CreateCharacter(CharacterClass.Warrior, "Conan");
        conan.Equip(game.Items.Get("Iron Sword"));
        terminal.Output.Clear();

        new CharactersView(terminal).ShowCharacter(conan);

        Assert.Contains("[1] Conan", terminal.Output);
        Assert.Contains("  Attack:    20 (base 15)", terminal.Output);
        Assert.Contains("  Items:     Iron Sword [1]", terminal.Output);
        Assert.Contains("  Abilities: (none)", terminal.Output);
    }

    [Fact]
    public void DocumentView_prints_empty_document()
    {
        var terminal = new FakeTerminal();

        new DocumentView(terminal).ShowTree(new Text(), withIds: false);

        Assert.Equal("(empty)", Assert.Single(terminal.Output));
    }

    [Fact]
    public void DocumentView_prints_the_tree_with_and_without_ids()
    {
        var text = new TextBuilder().AddHeading("Intro").AddParagraph("Hello").Build();
        var intro = Assert.IsType<Heading>(Assert.Single(text.Children));
        var terminal = new FakeTerminal();
        var view = new DocumentView(terminal);

        view.ShowTree(text, withIds: false);
        Assert.Equal(new[] { "Intro", "Hello" }, terminal.Output);

        terminal.Output.Clear();
        view.ShowTree(text, withIds: true);
        Assert.Equal($"Intro  [{intro.Id}]", terminal.Output[0]);
    }
}