namespace Infra.WebApi;

/// <summary>One row of the character list in the interface.</summary>
public sealed record CharacterListItem(
    string Id, string Name, string Element, string Weapon, string Nation,
    int Rarity, string Stars, string ImageUrl);

/// <summary>One talent on the character card.</summary>
public sealed record TalentModel(string Name, string Description, string Kind);

/// <summary>Everything the interface needs to draw a character card.</summary>
public sealed record CharacterCardModel(
    string Id, string Name, string Title, string Element, string Weapon, string Nation,
    int Rarity, string Stars, string Description, string ImageUrl,
    IReadOnlyList<TalentModel> Talents);