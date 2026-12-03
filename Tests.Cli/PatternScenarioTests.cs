using Cli.Commands.Documents;
using Core.Text;
using Infra.Data;
using Xunit;

namespace CliTests;

public class PatternScenarioTests
{
    private static List<string> Run(params string[] input)
        => Session.Run(new TextMode(new JsonDocumentStore()), input);

    // ----- Prototype: cp -----

    [Fact]
    public void Cp_duplicates_an_element()
    {
        var output = Run(
            "add container heading", "Intro",
            "cd Intro",
            "add leaf paragraph", "Hello",
            "cp paragraph",
            "print",
            "exit");

        Assert.Contains(output, line => line.StartsWith("Copied 'paragraph'"));
        Assert.Equal(2, output.Count(line => line == "Hello"));
    }

    [Fact]
    public void Cp_copies_a_whole_subtree()
    {
        var output = Run(
            "add container heading", "Intro",
            "cd Intro",
            "add container heading", "Sub",
            "cd Sub",
            "add leaf paragraph", "Deep",
            "cd /",
            "cp Intro",
            "print --whole",
            "exit");

        Assert.Equal(2, output.Count(line => line == "Intro"));
        Assert.Equal(2, output.Count(line => line == "    Sub"));
        Assert.Equal(2, output.Count(line => line == "Deep"));
    }

    [Fact]
    public void Cp_mistakes_are_reported()
    {
        var output = Run("cp", "cp nothing", "cp --id", "exit");

        Assert.Contains("Error: Missing argument: elem.", output);
        Assert.Contains("Error: 'nothing' not found here.", output);
        Assert.Contains("Error: Specify an id after --id.", output);
    }

    // ----- Prototype: templates -----

    [Fact]
    public void Default_templates_are_listed_and_can_be_added()
    {
        var output = Run("template ls", "template add divider", "print --whole", "exit");

        Assert.Contains("divider", output);
        Assert.Contains("signature", output);
        Assert.Contains(output, line => line.StartsWith("Added template 'divider'"));
        Assert.Contains(new string('-', 30), output);
    }

    [Fact]
    public void Element_can_be_saved_as_a_template_and_used_again()
    {
        var output = Run(
            "add leaf paragraph", "Greetings",
            "template save greeting paragraph",
            "template add greeting",
            "template add greeting",
            "print --whole",
            "exit");

        Assert.Contains("Saved template 'greeting' from 'paragraph'.", output);
        Assert.Equal(3, output.Count(line => line == "Greetings"));
    }

    [Fact]
    public void Template_does_not_depend_on_the_original_element()
    {
        var output = Run(
            "add leaf paragraph", "Greetings",
            "template save greeting paragraph",
            "rm paragraph", "y",
            "template add greeting",
            "print --whole",
            "exit");

        Assert.Equal(1, output.Count(line => line == "Greetings"));
    }

    [Fact]
    public void Template_mistakes_are_reported()
    {
        var output = Run(
            "template",
            "template foo",
            "template add nothing",
            "add leaf paragraph", "x",
            "template save divider paragraph",
            "template save only-name",
            "exit");

        Assert.Contains("Error: Missing argument: ls|save|add.", output);
        Assert.Contains("Error: Unknown action 'foo'. Use ls, save or add.", output);
        Assert.Contains("Error: Template 'nothing' not found.", output);
        Assert.Contains("Error: Template 'divider' already exists.", output);
        Assert.Contains("Error: Missing argument: elem.", output);
    }

    // ----- Abstract Factory: export -----

    [Fact]
    public void Export_prints_the_document_in_the_chosen_representation()
    {
        var output = Run(
            "add container heading", "Intro",
            "cd Intro",
            "add leaf paragraph", "<b>Hi</b>",
            "export html",
            "export plain",
            "exit");

        Assert.Contains("<article>", output);
        Assert.Contains("<h1>Intro</h1>", output);
        Assert.Contains("<p>&lt;b&gt;Hi&lt;/b&gt;</p>", output);
        Assert.Contains("</article>", output);
        Assert.Contains("<b>Hi</b>", output);   // plain export prints the raw text
    }

    [Fact]
    public void Export_does_not_change_the_document()
    {
        var output = Run(
            "add container heading", "Intro",
            "export html",
            "print --whole",
            "exit");

        Assert.Equal(1, output.Count(line => line == "Intro"));   // only the print, the export printed an h1 tag
        Assert.Contains("<h1>Intro</h1>", output);
    }

    [Fact]
    public void Export_of_an_empty_document()
    {
        var output = Run("export html", "export plain", "exit");

        Assert.Contains("<article></article>", output);
        Assert.Contains("(empty)", output);
    }

    [Fact]
    public void Export_mistakes_are_reported()
    {
        var output = Run("export", "export pdf", "exit");

        Assert.Contains("Error: Missing argument: format.", output);
        Assert.Contains("Error: Unknown format 'pdf'. Available: html, plain.", output);
    }

    [Fact]
    public void Mode_can_work_with_another_family_of_elements()
    {
        var mode = new TextMode(new JsonDocumentStore(), HtmlTextFactory.Instance);

        var output = Session.Run(mode,
            "add container heading", "Intro",
            "print --whole",
            "export plain",
            "exit");

        Assert.Contains("<h1>Intro</h1>", output);   // the new heading was made by the HTML factory
        Assert.Contains("Intro", output);            // the plain export of the same document
    }
}