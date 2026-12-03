using Infra.WebApi;
using Xunit;

namespace InfraTests;

public class StatGeneratorTests
{
    [Theory]
    [InlineData(6, 100, 140, 4, 8, 14, 22)]
    [InlineData(5, 100, 140, 4, 8, 14, 22)]
    [InlineData(4, 70, 110, 2, 6, 10, 16)]
    [InlineData(3, 60, 90, 1, 4, 8, 12)]
    [InlineData(1, 60, 90, 1, 4, 8, 12)]
    [InlineData(0, 60, 90, 1, 4, 8, 12)]
    public void Stats_stay_inside_the_range_of_the_rarity(
        int rarity, int minHealth, int maxHealth, int minArmor, int maxArmor, int minAttack, int maxAttack)
    {
        var generator = new RarityStatGenerator(new Random(1));

        for (int i = 0; i < 300; i++)
        {
            var stats = generator.Generate(rarity);

            Assert.InRange(stats.Health, minHealth, maxHealth);
            Assert.InRange(stats.Armor, minArmor, maxArmor);
            Assert.InRange(stats.Attack, minAttack, maxAttack);
        }
    }

    [Fact]
    public void Same_seed_gives_the_same_stats()
    {
        var first = new RarityStatGenerator(new Random(42));
        var second = new RarityStatGenerator(new Random(42));

        for (int i = 0; i < 10; i++)
            Assert.Equal(first.Generate(5), second.Generate(5));
    }

    [Fact]
    public void Generator_works_without_a_seed()
    {
        var stats = new RarityStatGenerator().Generate(5);

        Assert.InRange(stats.Health, 100, 140);
    }

    [Fact]
    public void Stats_are_not_all_the_same()
    {
        var generator = new RarityStatGenerator(new Random(3));

        int different = Enumerable.Range(0, 100).Select(_ => generator.Generate(5).Health).Distinct().Count();

        Assert.True(different > 1);
    }

    [Fact]
    public void Higher_rarity_is_stronger_on_average()
    {
        double Average(int rarity)
        {
            var generator = new RarityStatGenerator(new Random(7));
            return Enumerable.Range(0, 500).Average(_ => generator.Generate(rarity).Health);
        }

        Assert.True(Average(5) > Average(4));
        Assert.True(Average(4) > Average(3));
    }
}