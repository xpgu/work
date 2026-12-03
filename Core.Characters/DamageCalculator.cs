namespace Core.Characters;

/// <summary>
/// Calculates the damage a character really takes. The rules are a chain of handlers (Chain of Responsibility),
/// the order matters: armor first, then the defensive stance.
/// </summary>
internal static class DamageCalculator
{
    private static readonly DamageHandler Chain = CreateChain();

    /// <summary>Same result as the former formula, now produced by the chain.</summary>
    public static int Calculate(int damage, int armor, bool isDefending)
        => Chain.Handle(damage, new DamageContext(armor, isDefending));

    private static DamageHandler CreateChain()
    {
        var first = new ArmorHandler();
        first.SetNext(new DefenseHandler());
        return first;
    }
}