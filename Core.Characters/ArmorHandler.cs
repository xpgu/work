namespace Core.Characters;

/// <summary>Armor reduces the damage, but an attack always deals at least one point.</summary>
internal sealed class ArmorHandler : DamageHandler
{
    protected override int Process(int damage, DamageContext context)
        => Math.Max(1, damage - context.Armor);
}