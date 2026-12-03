using Infra.Display;
using Xunit;

namespace InfraTests;

public class ScriptDisplayTests
{
    [Fact]
    public void Lines_are_read_in_order_and_then_input_ends()
    {
        var display = new ScriptDisplay(new[] { "first", "second" }, new RecordingDisplay());

        Assert.Equal("first", display.ReadLine());
        Assert.Equal("second", display.ReadLine());
        Assert.Null(display.ReadLine());
    }

    [Fact]
    public void Comment_lines_are_skipped()
    {
        var display = new ScriptDisplay(new[] { "# comment", "   # indented comment", "command" },
            new RecordingDisplay());

        Assert.Equal("command", display.ReadLine());
        Assert.Null(display.ReadLine());
    }

    [Fact]
    public void Empty_script_ends_immediately()
    {
        var display = new ScriptDisplay(Array.Empty<string>(), new RecordingDisplay());

        Assert.Null(display.ReadLine());
    }

    [Fact]
    public void Read_lines_are_echoed_to_the_output()
    {
        var output = new RecordingDisplay();
        var display = new ScriptDisplay(new[] { "ls char" }, output);

        display.ReadLine();

        Assert.Equal("ls char" + Environment.NewLine, output.Output.ToString());
    }

    [Fact]
    public void Writing_goes_to_the_output()
    {
        var output = new RecordingDisplay();
        var display = new ScriptDisplay(Array.Empty<string>(), output);

        display.Write("> ");
        display.WriteLine("hello");

        Assert.Equal("> hello" + Environment.NewLine, output.Output.ToString());
    }
}

public class ConsoleDisplayTests
{
    [Fact]
    public void Console_display_uses_the_console()
    {
        var oldOut = Console.Out;
        var oldIn = Console.In;
        try
        {
            var writer = new StringWriter();
            Console.SetOut(writer);
            Console.SetIn(new StringReader("typed"));
            var display = new ConsoleDisplay();

            display.Write("a");
            display.WriteLine("b");

            Assert.Equal("typed", display.ReadLine());
            Assert.Equal("ab" + Environment.NewLine, writer.ToString());
        }
        finally
        {
            Console.SetOut(oldOut);
            Console.SetIn(oldIn);
        }
    }
}