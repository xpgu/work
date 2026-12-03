namespace Core.Characters;

/// <summary>A defensive stance halves the damage.</summary>
internal sealed class DefenseHandler : DamageHandler
{
    protected override int Process(int damage, DamageContext context)
        => context.IsDefending ? damage / 2 : damage;
}