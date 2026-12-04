namespace Core.Characters;

/// <summary>Turns a game event into a readable line. The log and the history share it.</summary>
internal static class EventDescriber
{
    /// <summary>Returns the text of the event, or null if the event is not worth showing.</summary>
    public static string? Describe(GameEvent gameEvent) => gameEvent switch
    {
        AttackPerformed e => $"{e.Attacker.Name} attacks {e.Target.Name}.",
        DefenseTaken e => $"{e.Defender.Name} takes a defensive stance.",
        ItemEquipped e => $"{e.Owner.Name} equips {e.Item.Name}.",
        AbilityUsed e => $"{e.Actor.Name} uses {e.Ability.Name} on {e.Target.Name}!",
        DamageTaken e => $"{e.Target.Name} takes {e.Amount} damage ({e.Target.Health}/{e.Target.MaxHealth} HP).",
        Healed e => $"{e.Target.Name} heals {e.Requested} HP ({e.Target.Health}/{e.Target.MaxHealth} HP).",
        ActorIsDead e => $"{e.Actor.Name} is dead and cannot act.",
        TargetIsDead e => $"{e.Target.Name} is already dead.",
        TurnStarted e => $"--- Turn {e.Turn}: {e.Actor.Name} ({e.Actor.Health}/{e.Actor.MaxHealth} HP) ---",
        GameOver e => e.Winner is null ? "Game over." : $"Game over. {e.Winner.Name} wins!",
        _ => null
    };
}