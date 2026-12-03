using Core.Characters;
using Xunit;

namespace CoreTests;

public class ObserverTests
{
    private sealed class RecordingObserver : IGameObserver
    {
        public List<GameEvent> Events { get; } = new();

        public void OnEvent(GameEvent gameEvent) => Events.Add(gameEvent);
    }

    private readonly ListLogger _log = new();
    private readonly RecordingObserver _observer = new();
    private readonly Game _game;

    public ObserverTests()
    {
        _game = new Game(_log);
        _game.Events.Subscribe(_observer);
    }

    private Character NewWarrior() => _game.CreateCharacter(CharacterClass.Warrior, "Conan");
    private Character NewMage() => _game.CreateCharacter(CharacterClass.Mage, "Merlin");
    private Character NewHealer() => _game.CreateCharacter(CharacterClass.Healer, "Mercy");

    // ----- events -----

    [Fact]
    public void Attack_publishes_the_attack_and_then_the_damage()
    {
        var warrior = NewWarrior();
        var mage = NewMage();

        warrior.Attack(mage);

        Assert.Equal(2, _observer.Events.Count);
        var attack = Assert.IsType<AttackPerformed>(_observer.Events[0]);
        Assert.Same(warrior, attack.Attacker);
        Assert.Same(mage, attack.Target);
        var damage = Assert.IsType<DamageTaken>(_observer.Events[1]);
        Assert.Same(mage, damage.Target);
        Assert.Equal(14, damage.Amount);
    }

    [Fact]
    public void Defend_and_equip_publish_their_events()
    {
        var warrior = NewWarrior();

        warrior.Defend();
        warrior.Equip(_game.Items.Get("Iron Sword"));

        Assert.Same(warrior, Assert.IsType<DefenseTaken>(_observer.Events[0]).Defender);
        var equipped = Assert.IsType<ItemEquipped>(_observer.Events[1]);
        Assert.Same(warrior, equipped.Owner);
        Assert.Equal("Iron Sword", equipped.Item.Name);
    }

    [Fact]
    public void Abilities_announce_themselves_before_their_effect()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        var healer = NewHealer();
        warrior.Learn(_game.Abilities.Get("Power Strike"));
        healer.Learn(_game.Abilities.Get("Holy Light"));

        warrior.UseAbility(mage);   // 15 * 2 - armor 1 = 29, Merlin has 41
        healer.UseAbility(mage);    // 41 + 30 does not fit, only 29 are restored

        Assert.Collection(_observer.Events,
            e => Assert.Same(warrior, Assert.IsType<AbilityUsed>(e).Actor),
            e => Assert.Equal(29, Assert.IsType<DamageTaken>(e).Amount),
            e => Assert.Same(healer, Assert.IsType<AbilityUsed>(e).Actor),
            e =>
            {
                var healed = Assert.IsType<Healed>(e);
                Assert.Equal(30, healed.Requested);
                Assert.Equal(29, healed.Restored);
            });
    }

    [Fact]
    public void Healed_event_tells_how_much_was_really_restored()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        var healer = NewHealer();
        healer.Learn(_game.Abilities.Get("Holy Light"));
        warrior.Attack(mage);   // 56 / 70
        _observer.Events.Clear();

        healer.UseAbility(mage);

        var healed = Assert.IsType<Healed>(_observer.Events[1]);
        Assert.Equal(30, healed.Requested);
        Assert.Equal(14, healed.Restored);
    }

    [Fact]
    public void Refused_actions_are_published()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        while (mage.IsAlive)
            warrior.Attack(mage);
        _observer.Events.Clear();

        mage.Attack(warrior);     // the actor is dead
        warrior.Attack(mage);     // the target is dead

        Assert.Same(mage, Assert.IsType<ActorIsDead>(_observer.Events[0]).Actor);
        Assert.Same(mage, Assert.IsType<TargetIsDead>(_observer.Events[1]).Target);
    }

    // ----- subscribing -----

    [Fact]
    public void Every_observer_gets_every_event()
    {
        var second = new RecordingObserver();
        _game.Events.Subscribe(second);

        NewWarrior().Defend();

        Assert.Single(_observer.Events);
        Assert.Single(second.Events);
    }

    [Fact]
    public void Unsubscribed_observer_stops_receiving()
    {
        var warrior = NewWarrior();
        warrior.Defend();

        _game.Events.Unsubscribe(_observer);
        warrior.Defend();

        Assert.Single(_observer.Events);
    }

    [Fact]
    public void Same_observer_is_added_only_once()
    {
        _game.Events.Subscribe(_observer);

        NewWarrior().Defend();

        Assert.Single(_observer.Events);
    }

    [Fact]
    public void Null_observer_and_null_event_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => _game.Events.Subscribe(null!));
        Assert.Throws<ArgumentNullException>(() => _game.Events.Publish(null!));
    }

    [Fact]
    public void Logger_is_just_one_of_the_observers()
    {
        NewWarrior().Attack(NewMage());

        Assert.Contains("Conan attacks Merlin.", _log.Messages);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", _log.Messages);
    }

    // ----- BattleStatistics -----

    [Fact]
    public void Statistics_count_events_per_character()
    {
        var warrior = NewWarrior();
        var mage = NewMage();
        var healer = NewHealer();
        warrior.Learn(_game.Abilities.Get("Power Strike"));
        healer.Learn(_game.Abilities.Get("Holy Light"));

        warrior.Attack(mage);          // 14, Merlin 56
        warrior.UseAbility(mage);      // 29, Merlin 27
        healer.UseAbility(mage);       // +30, Merlin 57

        Assert.Equal(new[]
        {
            new BattleRecord("Conan", 1, 1, 0, 0),
            new BattleRecord("Mercy", 0, 1, 0, 0),
            new BattleRecord("Merlin", 0, 0, 43, 30)
        }, _game.Statistics.Records);
    }

    [Fact]
    public void Statistics_are_empty_at_the_start_and_after_reset()
    {
        Assert.Empty(_game.Statistics.Records);

        NewWarrior().Attack(NewMage());
        Assert.NotEmpty(_game.Statistics.Records);

        _game.Statistics.Reset();
        Assert.Empty(_game.Statistics.Records);
    }
}