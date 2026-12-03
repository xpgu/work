using Cli.Commands;
using Cli.Presenter;
using Xunit;

namespace CliTests;

public class InterpreterTests
{
    private static List<string> Run(CommandRegistry registry, params string[] input)
    {
        var terminal = new FakeTerminal(input);
        new Interpreter(registry, terminal).Run();
        return terminal.Output;
    }

    [Fact]
    public void Greets_and_stops_when_input_ends()
    {
        var output = Run(new CommandRegistry());

        Assert.Equal("Type 'help' for commands, 'exit' to quit.", Assert.Single(output));
    }

    [Fact]
    public void Command_receives_the_parsed_line()
    {
        CommandLine? received = null;
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("hello", line => received = line));

        Run(registry, "hello a --x 1", "exit");

        Assert.NotNull(received);
        Assert.Equal("hello", received!.Name);
        Assert.Equal("a", Assert.Single(received.Args));
        Assert.Equal("1", received.Option("x"));
    }

    [Fact]
    public void Exit_stops_the_loop()
    {
        int runs = 0;
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("hello", _ => runs++));

        Run(registry, "exit", "hello");

        Assert.Equal(0, runs);
    }

    [Fact]
    public void Unknown_command_is_reported()
    {
        var output = Run(new CommandRegistry(), "foo", "exit");

        Assert.Contains("Unknown command: foo. Type 'help'.", output);
    }

    [Fact]
    public void Help_lists_the_commands()
    {
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("hello"));

        var output = Run(registry, "help", "exit");

        Assert.Contains(output, line => line.Contains("hello <x>") && line.Contains("Does nothing"));
    }

    [Fact]
    public void Command_errors_are_printed_and_the_loop_goes_on()
    {
        int runs = 0;
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("bad", _ => throw new CommandException("boom")));
        registry.Register(new StubCommand("worse", _ => throw new KeyNotFoundException("lost")));
        registry.Register(new StubCommand("good", _ => runs++));

        var output = Run(registry, "bad", "worse", "good", "exit");

        Assert.Contains("Error: boom", output);
        Assert.Contains("Error: lost", output);
        Assert.Equal(1, runs);
    }

    [Fact]
    public void Bad_command_line_is_reported()
    {
        var output = Run(new CommandRegistry(), "add \"oops", "exit");

        Assert.Contains("Error: Unclosed quote.", output);
    }

    [Fact]
    public void Input_ending_inside_a_command_stops_quietly()
    {
        int runs = 0;
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("boom", _ => throw new InputEndedException()));
        registry.Register(new StubCommand("after", _ => runs++));

        Run(registry, "boom", "after");

        Assert.Equal(0, runs);
    }
}

public class ModeSelectorTests
{
    private static readonly ICliMode[] Modes =
    {
        new FakeMode("--text", "Text"),
        new FakeMode("--chars", "Characters")
    };

    [Fact]
    public void Mode_is_taken_from_the_arguments()
    {
        var terminal = new FakeTerminal();

        var mode = ModeSelector.Choose(new[] { "--script", "x.txt", "--CHARS" }, Modes, terminal);

        Assert.Equal("--chars", mode.Option);
        Assert.Empty(terminal.Prompts);
    }

    [Fact]
    public void Mode_is_chosen_from_the_menu()
    {
        var terminal = new FakeTerminal("2");

        var mode = ModeSelector.Choose(Array.Empty<string>(), Modes, terminal);

        Assert.Equal("--chars", mode.Option);
        Assert.Contains("Choose mode:", terminal.Output);
    }

    [Fact]
    public void Wrong_answers_are_asked_again()
    {
        var terminal = new FakeTerminal("9", "abc", "1");

        var mode = ModeSelector.Choose(Array.Empty<string>(), Modes, terminal);

        Assert.Equal("--text", mode.Option);
        Assert.Equal(2, terminal.Output.Count(line => line == "Unknown mode."));
    }

    [Fact]
    public void Ended_input_throws()
    {
        var terminal = new FakeTerminal();

        Assert.Throws<InputEndedException>(
            () => ModeSelector.Choose(Array.Empty<string>(), Modes, terminal));
    }
}