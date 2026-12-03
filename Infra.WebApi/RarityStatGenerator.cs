using Core.Characters;

namespace Infra.WebApi;

/// <summary>Random stats from a range that depends on the rarity of the character.</summary>
public sealed class RarityStatGenerator : IStatGenerator
{
    private readonly Random _random;

    /// <summary>Creates a generator; a seeded Random makes the results repeatable (used in tests).</summary>
    public RarityStatGenerator(Random? random = null) => _random = random ?? Random.Shared;

    /// <inheritdoc />
    public CharacterStats Generate(int rarity)
    {
        var (health, armor, attack) = rarity switch
        {
            >= 5 => ((100, 140), (4, 8), (14, 22)),
            4 => ((70, 110), (2, 6), (10, 16)),
            _ => ((60, 90), (1, 4), (8, 12))
        };

        return new CharacterStats(Next(health), Next(armor), Next(attack));
    }

    private int Next((int Min, int Max) range) => _random.Next(range.Min, range.Max + 1);
}