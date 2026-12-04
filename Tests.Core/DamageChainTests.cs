using Core.Characters;
using Xunit;

namespace CoreTests;

public class DamageChainTests
{
    private sealed class FlatBonusHandler : DamageHandler
    {
        protected override int Process(int damage, DamageContext context) => damage + 10;
    }

    [Theory]
    [InlineData(15, 1, 14)]
    [InlineData(15, 15, 1)]
    [InlineData(3, 10, 1)]
    [InlineData(0, 0, 1)]
    public void Armor_handler_removes_armor_but_leaves_at_least_one(int damage, int armor, int expected)
        => Assert.Equal(expected, new ArmorHandler().Handle(damage, new DamageContext(armor, false)));

    [Theory]
    [InlineData(14, false, 14)]
    [InlineData(14, true, 7)]
    [InlineData(1, true, 1)]
    [InlineData(3, true, 1)]
    public void Defense_handler_halves_only_when_defending(int damage, bool defending, int expected)
        => Assert.Equal(expected, new DefenseHandler().Handle(damage, new DamageContext(0, defending)));

    [Fact]
    public void Default_chain_gives_the_same_result_as_the_formula_with_minimum_one()
    {
        for (int damage = 0; damage <= 60; damage++)
        {
            for (int armor = 0; armor <= 40; armor++)
            {
                foreach (bool defending in new[] { false, true })
                {
                    int dealt = Math.Max(1, damage - armor);
                    int expected = defending ? Math.Max(1, dealt / 2) : dealt;

                    Assert.Equal(expected, DamageCalculator.Calculate(damage, armor, defending));
                }
            }
        }
    }

    [Fact]
    public void Order_of_the_handlers_matters()
    {
        var armorFirst = new ArmorHandler();
        armorFirst.SetNext(new DefenseHandler());
        var defenseFirst = new DefenseHandler();
        defenseFirst.SetNext(new ArmorHandler());
        var context = new DamageContext(1, true);

        Assert.Equal(7, armorFirst.Handle(15, context));     // (15 - 1) / 2
        Assert.Equal(6, defenseFirst.Handle(15, context));   // 15 / 2 - 1
    }

    [Fact]
    public void New_rule_can_be_added_without_changing_the_others()
    {
        var chain = new ArmorHandler();
        chain.SetNext(new FlatBonusHandler()).SetNext(new DefenseHandler());

        Assert.Equal((14 + 10) / 2, chain.Handle(15, new DamageContext(1, true)));
    }

    [Fact]
    public void SetNext_returns_the_linked_handler()
    {
        var first = new ArmorHandler();
        var second = new DefenseHandler();

        Assert.Same(second, first.SetNext(second));
    }
}