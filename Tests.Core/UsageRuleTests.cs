using Core.Characters;
using Xunit;

namespace CoreTests;

public class UsageRuleTests
{
    [Fact]
    public void Empty_rule_allows_everyone()
    {
        var rule = new UsageRule(Array.Empty<CharacterClass>());

        foreach (var kind in Enum.GetValues<CharacterClass>())
            Assert.True(rule.Allows(kind));

        Assert.Equal("anyone", rule.ToString());
    }

    [Fact]
    public void Rule_allows_only_listed_classes()
    {
        var rule = new UsageRule(new[] { CharacterClass.Mage });

        Assert.True(rule.Allows(CharacterClass.Mage));
        Assert.False(rule.Allows(CharacterClass.Warrior));
        Assert.False(rule.Allows(CharacterClass.Healer));
    }
}