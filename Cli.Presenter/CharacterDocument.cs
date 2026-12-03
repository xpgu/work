using Core.Characters;
using Core.Text;

namespace Cli.Presenter;

/// <summary>Builds a character card as a structured text (Core.Text).</summary>
public static class CharacterDocument
{
    public static Text Build(Character c)
    {
        ArgumentNullException.ThrowIfNull(c);

        var builder = new TextBuilder().AddHeading(c.Name, 1);

        if (c.Profile is { } p)
        {
            builder.AddParagraph($"{p.Title}, {p.Element}, rarity {p.Rarity}");

            // The link to the picture is shown only when the character has one.
            if (!string.IsNullOrWhiteSpace(p.ImageUrl))
                builder.AddLink("Image", p.ImageUrl);
        }
        if (c.Description.Length > 0)
            builder.AddParagraph(c.Description);

        builder.AddHeading("Stats", 2)
            .AddParagraph($"Class: {c.Class}")
            .AddParagraph($"Health: {c.Health}/{c.MaxHealth}")
            .AddParagraph($"Attack: {c.TotalAttack} (base {c.AttackPower})")
            .AddParagraph($"Armor: {c.TotalArmor} (base {c.Armor})");

        builder.AddHeading("Abilities", 2);
        if (c.Abilities.Count == 0)
            builder.AddParagraph("(none)");
        foreach (var ability in c.Abilities)
        {
            builder.AddHeading(ability.Name, 3)
                .AddParagraph(ability.Description.Length > 0 ? ability.Description : ability.Describe());
        }

        builder.AddHeading("Items", 2);
        if (c.Items.Count == 0)
            builder.AddParagraph("(none)");
        foreach (var item in c.Items)
            builder.AddParagraph($"{item.Name} (attack +{item.AttackBonus}, armor +{item.ArmorBonus})");

        return builder.Build();
    }
}