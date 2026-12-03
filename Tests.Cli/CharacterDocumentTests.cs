using Cli.Presenter;
using Core.Characters;
using Core.Text;
using Xunit;

namespace CliTests;

public class CharacterDocumentTests
{
    private static Character Sample(Game game)
    {
        var c = game.CreateCharacter(CharacterClass.Warrior, "Albedo", new CharacterStats(100, 6, 18),
            "Chief alchemist.", new CharacterProfile("Kreideprinz", "Geo", 5));
        c.Learn(game.CreateDamageAbility("Solar Isotoma", 2, false, new[] { CharacterClass.Warrior }, "Creates an isotoma."));
        c.Equip(game.Items.Get("Iron Sword"));
        return c;
    }

    [Fact]
    public void Card_is_a_structured_text_with_sections()
    {
        var text = CharacterDocument.Build(Sample(new Game(new DisplayGameLogger(new FakeTerminal()))));

        var root = Assert.IsType<Heading>(Assert.Single(text.Children));
        Assert.Equal("Albedo", root.Title);
        Assert.Equal(new[] { "Stats", "Abilities", "Items" },
            root.Children.OfType<Heading>().Select(h => h.Title));
    }

    [Fact]
    public void Card_shows_stats_ability_description_and_items()
    {
        var terminal = new FakeTerminal();
        var text = CharacterDocument.Build(Sample(new Game(new DisplayGameLogger(terminal))));
        terminal.Output.Clear();

        new DocumentView(terminal).ShowTree(text, withIds: false);

        Assert.Contains("Chief alchemist.", terminal.Output);
        Assert.Contains("Attack: 23 (base 18)", terminal.Output);
        Assert.Contains("Creates an isotoma.", terminal.Output);
        Assert.Contains("Iron Sword", terminal.Output.Single(l => l.Contains("Iron Sword")));
    }
}