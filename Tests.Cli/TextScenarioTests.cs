using Cli.Commands.Documents;
using Infra.Data;
using Xunit;

namespace CliTests;

public class TextScenarioTests
{
    private static List<string> Run(params string[] input)
        => Session.Run(new TextMode(new JsonDocumentStore()), input);

    [Fact]
    public void Build_and_print_a_document()
    {
        var output = Run(
            "add container heading", "Intro",
            "cd Intro",
            "add leaf paragraph", "Hello world",
            "add leaf link", "Site", "https://example.com",
            "up",
            "print --whole",
            "exit");

        Assert.Contains(output, line => line.StartsWith("Added heading 'Intro'"));
        Assert.Contains("/Intro", output);
        Assert.Contains("Intro", output);
        Assert.Contains("Hello world", output);
        Assert.Contains("Site (https://example.com)", output);
    }

    [Fact]
    public void Empty_document_prints_empty()
    {
        var output = Run("print", "exit");

        Assert.Contains("(empty)", output);
    }

    [Fact]
    public void Print_can_show_ids()
    {
        var output = Run("add container heading", "Intro", "print --whole --id", "exit");

        Assert.Contains(output, line => line.StartsWith("Intro  ["));
    }

    [Fact]
    public void Pwd_follows_the_nesting()
    {
        var output = Run(
            "add container heading", "A",
            "cd A",
            "add container heading", "B",
            "cd B",
            "pwd",
            "exit");

        Assert.Contains("/A/B", output);
    }

    [Fact]
    public void Rm_asks_for_confirmation()
    {
        var output = Run(
            "add container heading", "Intro",
            "rm Intro", "n",
            "print --whole",
            "rm Intro", "y",
            "print --whole",
            "exit");

        Assert.Contains("Cancelled.", output);
        Assert.Contains("Removed 'Intro'.", output);
        Assert.Contains("(empty)", output);
    }

    [Fact]
    public void Saved_document_comes_back_after_load()
    {
        using var file = new TempFile();

        var output = Run(
            "add container heading", "Intro",
            $"save \"{file.FullPath}\"",
            "rm Intro", "y",
            "print --whole",
            $"load \"{file.FullPath}\"",
            "print --whole",
            "exit");

        Assert.Contains($"Document saved to {file.FullPath}.", output);
        Assert.Contains($"Document loaded from {file.FullPath}.", output);
        int emptyAt = output.IndexOf("(empty)");
        int introAt = output.LastIndexOf("Intro");
        Assert.True(emptyAt >= 0);
        Assert.True(introAt > emptyAt);
    }

    [Fact]
    public void Mistakes_are_reported_and_the_session_goes_on()
    {
        var output = Run(
            "cd Nowhere",
            "up",
            "add leaf banana",
            "load nofile-for-tests.json",
            "foo",
            "exit");

        Assert.Contains("Error: No container 'Nowhere'.", output);
        Assert.Contains("Error: Already at the root.", output);
        Assert.Contains(output, line => line.StartsWith("Error: Unknown leaf type 'banana'."));
        Assert.Contains(output, line => line.StartsWith("Error: Cannot load 'nofile-for-tests.json'"));
        Assert.Contains("Unknown command: foo. Type 'help'.", output);
    }
}