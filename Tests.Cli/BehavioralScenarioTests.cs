using Cli.Commands.Chars;
using Cli.Commands.Documents;
using Infra.Data;
using Xunit;

namespace CliTests;

public class BehavioralScenarioTests
{
    // If the constructor of CharsMode in your project differs, copy it from CharsScenarioTests.
    private static List<string> RunChars(params string[] input)
        => Session.Run(new CharsMode(new FakeGameStore(), new FakeGenshinApi(), new FixedStats()), input);

    private static List<string> RunText(params string[] input)
        => Session.Run(new TextMode(new JsonDocumentStore()), input);

    // ----- Observer: battle -----

    [Fact]
    public void Battle_without_fights_says_so()
    {
        var output = RunChars("battle", "exit");

        Assert.Contains("(no battles yet)", output);
    }

    [Fact]
    public void Battle_reports_the_statistics_collected_by_the_observer()
    {
        var output = RunChars(
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "add ability --char_id Conan --id \"Power Strike\"",
            "act ability Conan Merlin",
            "act attack Conan Merlin",
            "battle",
            "exit");

        Assert.Contains("Conan: attacks 1, abilities 1, damage taken 0, health restored 0", output);
        Assert.Contains("Merlin: attacks 0, abilities 0, damage taken 43, health restored 0", output);
    }

    [Fact]
    public void Game_messages_are_still_printed_through_the_observer()
    {
        var output = RunChars(
            "create char", "warrior", "Conan",
            "create char", "mage", "Merlin",
            "act attack Conan Merlin",
            "exit");

        Assert.Contains("Conan attacks Merlin.", output);
        Assert.Contains("Merlin takes 14 damage (56/70 HP).", output);
    }

    // ----- Visitor: stats -----

    private static readonly string[] SampleDocument =
    {
        "add container heading", "Report",
        "cd Report",
        "add leaf paragraph", "one two three",
        "add container heading", "Details",
        "cd Details",
        "add leaf paragraph", "four five",
        "add leaf link", "Docs", "https://x.test"
    };

    [Fact]
    public void Stats_describe_the_whole_document()
    {
        var output = RunText(SampleDocument.Append("stats --whole").Append("exit").ToArray());

        Assert.Contains("Headings:   2", output);
        Assert.Contains("Paragraphs: 2", output);
        Assert.Contains("Links:      1", output);
        Assert.Contains("Images:     0", output);
        Assert.Contains("Words:      5", output);
        Assert.Contains("Max depth:  2", output);
    }

    [Fact]
    public void Stats_without_the_option_describe_the_current_container()
    {
        var output = RunText(SampleDocument.Append("stats").Append("exit").ToArray());

        Assert.Contains("Headings:   1", output);
        Assert.Contains("Paragraphs: 1", output);
        Assert.Contains("Words:      2", output);
        Assert.Contains("Max depth:  1", output);
    }

    [Fact]
    public void Stats_of_an_empty_document_are_zero()
    {
        var output = RunText("stats", "exit");

        Assert.Contains("Headings:   0", output);
        Assert.Contains("Words:      0", output);
    }
}