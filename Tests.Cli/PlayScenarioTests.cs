using Cli.Commands.Chars;
using Xunit;

namespace CliTests;

public class PlayScenarioTests
{
    private static List<string> Run(params string[] input)
        => Session.Run(new CharsMode(new FakeGameStore(), new FakeGenshinApi(), new FixedStats()), input);

    private static readonly string[] Fighters =
    {
        "create char", "warrior", "Conan",
        "create char", "mage", "Merlin"
    };

    private static List<string> RunWithFighters(params string[] commands)
        => Run(Fighters.Concat(commands).Append("exit").ToArray());

    [Fact]
    public void Turn_based_fight_shows_events_and_status()
    {
        var output = RunWithFighters(
            "play start Conan Merlin",
            "play attack Merlin",
            "play defend",
            "play status");

        Assert.Contains("Turn order: Conan, Merlin.", output);
        Assert.Contains("--- Turn 1: Conan (120/120 HP) ---", output);
        Assert.Contains("Conan attacks Merlin.", output);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", output);
        Assert.Contains("--- Turn 2: Merlin (56/70 HP) ---", output);
        Assert.Contains("Merlin takes a defensive stance.", output);
        Assert.Contains("Turn 3, current: Conan", output);
        Assert.Contains(output, l => l.StartsWith("> Conan") && l.Contains("120/120 HP"));
        Assert.Contains(output, l => l.StartsWith("  Merlin") && l.Contains("56/70 HP") && l.EndsWith("defending"));
    }

    [Fact]
    public void History_lists_the_steps()
    {
        var output = RunWithFighters(
            "play start Conan Merlin",
            "play attack Merlin",
            "play history");

        Assert.Contains("  1 | --- Turn 1: Conan (120/120 HP) ---", output);
        Assert.Contains("  1 | Conan attacks Merlin.", output);
    }

    [Fact]
    public void History_can_be_limited()
    {
        var output = RunWithFighters(
            "play start Conan Merlin",
            "play attack Merlin",
            "play history --last 1");

        Assert.Contains("  2 | --- Turn 2: Merlin (56/70 HP) ---", output);
        Assert.DoesNotContain("  1 | Conan attacks Merlin.", output);
    }

    [Fact]
    public void Actions_need_a_running_game()
    {
        var output = Run("play attack Merlin", "exit");

        Assert.Contains("Error: No game in progress. Use 'play start <character> <character> ...'.", output);
    }

    [Fact]
    public void Attacking_oneself_is_an_error()
    {
        var output = RunWithFighters("play start Conan Merlin", "play attack Conan");

        Assert.Contains("Error: Conan cannot attack themselves.", output);
    }

    [Fact]
    public void Game_can_be_ended()
    {
        var output = RunWithFighters("play start Conan Merlin", "play end", "play status");

        Assert.Contains("Game ended.", output);
        Assert.Contains("Error: No game in progress. Use 'play start <character> <character> ...'.", output);
    }

    [Fact]
    public void Unknown_action_is_an_error()
    {
        var output = Run("play dance", "exit");

        Assert.Contains("Error: Unknown action 'dance'. Use start, attack, ability, defend, status, history or end.", output);
    }
}