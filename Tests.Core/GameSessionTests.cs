using Core.Characters;
using Xunit;

namespace CoreTests;

public class GameSessionTests
{
    private static Game NewGame() => new(new ListLogger());

    private static (Game Game, Character Conan, Character Merlin) TwoFighters()
    {
        var game = NewGame();
        var conan = game.CreateCharacter(CharacterClass.Warrior, "Conan");
        var merlin = game.CreateCharacter(CharacterClass.Mage, "Merlin");
        return (game, conan, merlin);
    }

    [Fact]
    public void First_named_character_acts_first()
    {
        var (game, conan, _) = TwoFighters();

        var session = game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Same(conan, session.Current);
        Assert.Equal(1, session.Turn);
        Assert.False(session.IsOver);
    }

    [Fact]
    public void Attack_passes_the_turn()
    {
        var (game, _, merlin) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.Attack(merlin);

        Assert.Equal(56, merlin.Health);
        Assert.Same(merlin, session.Current);
        Assert.Equal(2, session.Turn);
    }

    [Fact]
    public void Turns_go_around_in_order()
    {
        var (game, conan, merlin) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.Attack(merlin);
        session.Attack(conan);

        Assert.Same(conan, session.Current);
        Assert.Equal(3, session.Turn);
    }

    [Fact]
    public void Ability_is_used_and_defaults_to_the_first_known_one()
    {
        var (game, conan, merlin) = TwoFighters();
        conan.Learn(game.Abilities.Get("Power Strike"));
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.UseAbility(merlin);

        Assert.Equal(41, merlin.Health);   // 15 x 2 = 30, minus armor 1 = 29
    }

    [Fact]
    public void Character_without_abilities_cannot_use_one_and_keeps_the_turn()
    {
        var (game, conan, merlin) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Throws<InvalidOperationException>(() => session.UseAbility(merlin));

        Assert.Same(conan, session.Current);
        Assert.Equal(1, session.Turn);
    }

    [Fact]
    public void Defense_halves_the_next_hit()
    {
        var (game, _, merlin) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.Attack(merlin);    // turn 1: 14 damage, 56 HP left
        session.Defend();          // turn 2: Merlin defends
        session.Attack(merlin);    // turn 3: 14 / 2 = 7 damage

        Assert.Equal(49, merlin.Health);
    }

    [Fact]
    public void Defense_ends_at_the_start_of_the_own_next_turn()
    {
        var (game, conan, merlin) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.Defend();                  // Conan defends
        Assert.True(conan.IsDefending);

        session.Defend();                  // Merlin defends, Conan's turn starts again

        Assert.False(conan.IsDefending);
        Assert.True(merlin.IsDefending);
    }

    [Fact]
    public void Last_survivor_wins()
    {
        var game = NewGame();
        var hunter = game.CreateCharacter(CharacterClass.Warrior, "Hunter", new CharacterStats(50, 0, 100));
        var prey = game.CreateCharacter(CharacterClass.Mage, "Prey", new CharacterStats(10, 0, 1));
        var session = game.StartSession(new[] { "Hunter", "Prey" });

        session.Attack(prey);

        Assert.False(prey.IsAlive);
        Assert.True(session.IsOver);
        Assert.Same(hunter, session.Winner);
    }

    [Fact]
    public void Nobody_can_act_after_the_game_is_over()
    {
        var game = NewGame();
        var hunter = game.CreateCharacter(CharacterClass.Warrior, "Hunter", new CharacterStats(50, 0, 100));
        game.CreateCharacter(CharacterClass.Mage, "Prey", new CharacterStats(10, 0, 1));
        var session = game.StartSession(new[] { "Hunter", "Prey" });
        session.Attack(game.Characters.Get("Prey"));

        Assert.Throws<InvalidOperationException>(() => session.Attack(hunter));
        Assert.Throws<InvalidOperationException>(() => session.Defend());
    }

    [Fact]
    public void Dead_players_are_skipped()
    {
        var game = NewGame();
        game.CreateCharacter(CharacterClass.Warrior, "A", new CharacterStats(50, 0, 100));
        var b = game.CreateCharacter(CharacterClass.Mage, "B", new CharacterStats(10, 0, 1));
        var c = game.CreateCharacter(CharacterClass.Healer, "C", new CharacterStats(100, 0, 1));
        var session = game.StartSession(new[] { "A", "B", "C" });

        session.Attack(b);

        Assert.False(b.IsAlive);
        Assert.False(session.IsOver);
        Assert.Same(c, session.Current);
        Assert.Equal(2, session.Turn);
    }

    [Fact]
    public void Dead_target_is_rejected_and_the_turn_is_kept()
    {
        var game = NewGame();
        var a = game.CreateCharacter(CharacterClass.Warrior, "A", new CharacterStats(50, 0, 100));
        var b = game.CreateCharacter(CharacterClass.Mage, "B", new CharacterStats(10, 0, 1));
        var c = game.CreateCharacter(CharacterClass.Healer, "C", new CharacterStats(100, 0, 1));
        var session = game.StartSession(new[] { "A", "B", "C" });
        session.Attack(b);

        Assert.Throws<InvalidOperationException>(() => session.Attack(b));

        Assert.Same(c, session.Current);
        Assert.Equal(2, session.Turn);
        Assert.True(a.IsAlive);
    }

    [Fact]
    public void Attacking_oneself_is_rejected_and_the_turn_is_kept()
    {
        var (game, conan, _) = TwoFighters();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Throws<InvalidOperationException>(() => session.Attack(conan));

        Assert.Same(conan, session.Current);
        Assert.Equal(1, session.Turn);
    }

    [Fact]
    public void Damage_ability_cannot_target_oneself_but_healing_can()
    {
        var game = NewGame();
        var conan = game.CreateCharacter(CharacterClass.Warrior, "Conan");
        var mercy = game.CreateCharacter(CharacterClass.Healer, "Mercy");
        conan.Learn(game.Abilities.Get("Power Strike"));
        mercy.Learn(game.Abilities.Get("Holy Light"));

        var session = game.StartSession(new[] { "Mercy", "Conan" });
        session.UseAbility(mercy);                                          // healing oneself is fine

        Assert.Same(conan, session.Current);
        Assert.Throws<InvalidOperationException>(() => session.UseAbility(conan));
    }

    [Fact]
    public void Target_outside_the_game_is_rejected()
    {
        var (game, _, _) = TwoFighters();
        var mercy = game.CreateCharacter(CharacterClass.Healer, "Mercy");
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Throws<InvalidOperationException>(() => session.Attack(mercy));
    }

    [Fact]
    public void Game_needs_at_least_two_characters()
    {
        var (game, _, _) = TwoFighters();

        Assert.Throws<InvalidOperationException>(() => game.StartSession(new[] { "Conan" }));
    }

    [Fact]
    public void Same_character_cannot_join_twice()
    {
        var (game, _, _) = TwoFighters();

        Assert.Throws<InvalidOperationException>(() => game.StartSession(new[] { "Conan", "conan" }));
    }

    [Fact]
    public void Dead_character_cannot_join()
    {
        var (game, conan, merlin) = TwoFighters();
        game.CreateCharacter(CharacterClass.Healer, "Weak", new CharacterStats(1, 0, 1));
        merlin.Attack(game.Characters.Get("Weak"));

        Assert.Throws<InvalidOperationException>(() => game.StartSession(new[] { "Conan", "Weak" }));
        Assert.True(conan.IsAlive);
    }

    [Fact]
    public void Second_game_cannot_start_until_the_first_one_ends()
    {
        var (game, _, _) = TwoFighters();
        game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Throws<InvalidOperationException>(() => game.StartSession(new[] { "Conan", "Merlin" }));

        game.EndSession();
        Assert.NotNull(game.StartSession(new[] { "Conan", "Merlin" }));
    }

    [Fact]
    public void Characters_cannot_be_added_while_a_game_is_in_progress()
    {
        var (game, _, _) = TwoFighters();
        game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Throws<InvalidOperationException>(() => game.CreateCharacter(CharacterClass.Healer, "Mercy"));

        game.EndSession();
        Assert.NotNull(game.CreateCharacter(CharacterClass.Healer, "Mercy"));
    }

    [Fact]
    public void Defense_never_reduces_a_hit_to_zero()
    {
        var game = NewGame();
        var attacker = game.CreateCharacter(CharacterClass.Warrior, "A", new CharacterStats(50, 0, 1));
        var target = game.CreateCharacter(CharacterClass.Mage, "B", new CharacterStats(10, 100, 1));

        target.Defend();
        attacker.Attack(target);

        Assert.Equal(9, target.Health);
    }
}