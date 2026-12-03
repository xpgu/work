namespace Core.Characters;

/// <summary>
/// Observer: turns game events into the log lines the game always wrote, so the output stays the same.
/// </summary>
internal sealed class LogObserver : IGameObserver
{
    private readonly IGameLogger _logger;

    public LogObserver(IGameLogger logger) => _logger = logger;

    public void OnEvent(GameEvent gameEvent)
    {
        string? message = gameEvent switch
        {
            AttackPerformed e => $"{e.Attacker.Name} attacks {e.Target.Name}.",
            DefenseTaken e => $"{e.Defender.Name} takes a defensive stance.",
            ItemEquipped e => $"{e.Owner.Name} equips {e.Item.Name}.",
            AbilityUsed e => $"{e.Actor.Name} uses {e.Ability.Name} on {e.Target.Name}!",
            DamageTaken e => $"{e.Target.Name} takes {e.Amount} damage ({e.Target.Health}/{e.Target.MaxHealth} HP).",
            Healed e => $"{e.Target.Name} heals {e.Requested} HP ({e.Target.Health}/{e.Target.MaxHealth} HP).",
            ActorIsDead e => $"{e.Actor.Name} is dead and cannot act.",
            TargetIsDead e => $"{e.Target.Name} is already dead.",
            _ => null
        };

        if (message is not null)
            _logger.Log(message);
    }
}