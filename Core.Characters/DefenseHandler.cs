namespace Core.Characters;

/// <summary>A defensive stance halves the damage, but a hit still deals at least one point.</summary>
internal sealed class DefenseHandler : DamageHandler
{
    protected override int Process(int damage, DamageContext context)
        => context.IsDefending ? Math.Max(1, damage / 2) : damage;
}