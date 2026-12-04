using Core.Characters;
using Xunit;

namespace CoreTests;

public class SessionSnapshotTests
{
    private static Game NewGame() => new(new ListLogger());

    private static Game GameInProgress()
    {
        var game = NewGame();
        game.CreateCharacter(CharacterClass.Warrior, "Conan");
        game.CreateCharacter(CharacterClass.Mage, "Merlin");
        var session = game.StartSession(new[] { "Conan", "Merlin" });
        session.Attack(game.Characters.Get("Merlin"));
        return game;
    }

    [Fact]
    public void Game_in_progress_is_restored_with_turn_order_and_history()
    {
        var game = GameInProgress();

        var other = NewGame();
        other.Restore(game.CreateSnapshot());

        Assert.NotNull(other.Session);
        Assert.Equal("Merlin", other.Session!.Current.Name);
        Assert.Equal(2, other.Session.Turn);
        Assert.Equal(56, other.Characters.Get("Merlin").Health);
        Assert.Equal(game.History.Entries.ToArray(), other.History.Entries.ToArray());
    }

    [Fact]
    public void Restored_game_can_be_played_on()
    {
        var other = NewGame();
        other.Restore(GameInProgress().CreateSnapshot());

        other.Session!.Attack(other.Characters.Get("Conan"));   // Merlin: 12 - armor 5 = 7

        Assert.Equal(113, other.Characters.Get("Conan").Health);
        Assert.Equal("Conan", other.Session.Current.Name);
        Assert.Equal(3, other.Session.Turn);
    }

    [Fact]
    public void Defensive_stance_is_saved()
    {
        var game = GameInProgress();
        game.Session!.Defend();                       // Merlin defends

        var other = NewGame();
        other.Restore(game.CreateSnapshot());

        Assert.True(other.Characters.Get("Merlin").IsDefending);
    }

    [Fact]
    public void Finished_game_is_restored_with_its_winner()
    {
        var game = NewGame();
        game.CreateCharacter(CharacterClass.Warrior, "Hunter", new CharacterStats(50, 0, 100));
        game.CreateCharacter(CharacterClass.Mage, "Prey", new CharacterStats(10, 0, 1));
        game.StartSession(new[] { "Hunter", "Prey" }).Attack(game.Characters.Get("Prey"));

        var other = NewGame();
        other.Restore(game.CreateSnapshot());

        Assert.True(other.Session!.IsOver);
        Assert.Equal("Hunter", other.Session.Winner!.Name);
    }

    [Fact]
    public void Old_save_without_a_session_still_loads()
    {
        var old = GameInProgress().CreateSnapshot() with { Session = null, History = null };

        var game = NewGame();
        game.Restore(old);

        Assert.Null(game.Session);
        Assert.Empty(game.History.Entries);
        Assert.Equal(56, game.Characters.Get("Merlin").Health);
    }

    [Fact]
    public void Loading_a_save_stops_the_running_game()
    {
        var game = GameInProgress();
        var withoutSession = game.CreateSnapshot() with { Session = null };

        game.Restore(withoutSession);

        Assert.Null(game.Session);
    }

    [Fact]
    public void Damaged_session_is_rejected()
    {
        var state = GameInProgress().CreateSnapshot()
            with
        { Session = new SessionState(new[] { "Conan", "Merlin" }, "Mercy", 1) };

        Assert.Throws<InvalidOperationException>(() => NewGame().Restore(state));
    }
}