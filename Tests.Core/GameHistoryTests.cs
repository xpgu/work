using Core.Characters;
using Xunit;

namespace CoreTests;

public class GameHistoryTests
{
    private static Game NewGame(ListLogger? logger = null)
    {
        var game = new Game(logger ?? new ListLogger());
        game.CreateCharacter(CharacterClass.Warrior, "Conan");
        game.CreateCharacter(CharacterClass.Mage, "Merlin");
        return game;
    }

    [Fact]
    public void Start_writes_the_first_turn_header()
    {
        var game = NewGame();

        game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Contains(game.History.Entries,
            e => e.Turn == 1 && e.Text == "--- Turn 1: Conan (120/120 HP) ---");
    }

    [Fact]
    public void Actions_are_recorded_with_their_turn_numbers()
    {
        var game = NewGame();
        var session = game.StartSession(new[] { "Conan", "Merlin" });

        session.Attack(game.Characters.Get("Merlin"));

        Assert.Contains(game.History.Entries, e => e.Turn == 1 && e.Text == "Conan attacks Merlin.");
        Assert.Contains(game.History.Entries, e => e.Turn == 1 && e.Text == "Merlin takes 14 damage (56/70 HP).");
        Assert.Contains(game.History.Entries, e => e.Turn == 2 && e.Text == "--- Turn 2: Merlin (56/70 HP) ---");
    }

    [Fact]
    public void Events_outside_a_game_belong_to_turn_zero()
    {
        var game = NewGame();

        game.Characters.Get("Conan").Attack(game.Characters.Get("Merlin"));

        Assert.All(game.History.Entries, e => Assert.Equal(0, e.Turn));
        Assert.NotEmpty(game.History.Entries);
    }

    [Fact]
    public void New_game_starts_with_a_clean_history()
    {
        var game = NewGame();
        var session = game.StartSession(new[] { "Conan", "Merlin" });
        session.Attack(game.Characters.Get("Merlin"));
        game.EndSession();

        game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Single(game.History.Entries);   // only the header of turn 1
    }

    [Fact]
    public void Failed_start_keeps_the_old_history()
    {
        var game = NewGame();
        game.Characters.Get("Conan").Attack(game.Characters.Get("Merlin"));
        int before = game.History.Entries.Count;

        Assert.Throws<InvalidOperationException>(() => game.StartSession(new[] { "Conan" }));

        Assert.Equal(before, game.History.Entries.Count);
    }

    [Fact]
    public void Turn_headers_also_reach_the_log()
    {
        var logger = new ListLogger();
        var game = NewGame(logger);

        game.StartSession(new[] { "Conan", "Merlin" });

        Assert.Contains("--- Turn 1: Conan (120/120 HP) ---", logger.Messages);
    }
}