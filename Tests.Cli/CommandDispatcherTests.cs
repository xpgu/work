using Cli.Commands;
using Cli.Presenter;

namespace CliTests;

public class CommandDispatcherTests
{
    private static CommandRegistry RegistryWith(params ICommand[] commands)
    {
        var registry = new CommandRegistry();
        foreach (var command in commands) registry.Register(command);
        return registry;
    }

    [Fact]
    public void Dispatch_RunsTheCommandWithTheParsedLine()
    {
        CommandLine? received = null;
        var registry = RegistryWith(new StubCommand("hello", line => received = line));

        new CommandDispatcher(new FakeTerminal()).Dispatch(registry, "hello a \"b c\" --x 1");

        Assert.NotNull(received);
        Assert.Equal(new[] { "a", "b c" }, received!.Args);
        Assert.Equal("1", received.Option("x"));
    }

    [Fact]
    public void Dispatch_UnknownCommand_IsReported()
    {
        var terminal = new FakeTerminal();

        new CommandDispatcher(terminal).Dispatch(new CommandRegistry(), "foo");

        Assert.Equal("Unknown command: foo. Type 'help'.", Assert.Single(terminal.Output));
    }

    [Fact]
    public void Dispatch_CommandException_IsPrintedAsError()
    {
        var terminal = new FakeTerminal();
        var registry = RegistryWith(new StubCommand("boom", _ => throw new CommandException("bad input")));

        new CommandDispatcher(terminal).Dispatch(registry, "boom");

        Assert.Equal("Error: bad input", Assert.Single(terminal.Output));
    }

    [Fact]
    public void Dispatch_InvalidOperation_IsPrintedAsError()
    {
        var terminal = new FakeTerminal();
        var registry = RegistryWith(new StubCommand("boom", _ => throw new InvalidOperationException("not now")));

        new CommandDispatcher(terminal).Dispatch(registry, "boom");

        Assert.Equal("Error: not now", Assert.Single(terminal.Output));
    }

    [Fact]
    public void Dispatch_BrokenLine_IsPrintedAsError()
    {
        var terminal = new FakeTerminal();

        new CommandDispatcher(terminal).Dispatch(new CommandRegistry(), "say \"unclosed");

        Assert.Equal("Error: Unclosed quote.", Assert.Single(terminal.Output));
    }

    [Fact]
    public void Help_PrintsTheCommandsOfTheGivenRegistry()
    {
        var terminal = new FakeTerminal();
        var registry = RegistryWith(new StubCommand("hello"));

        new CommandDispatcher(terminal).Dispatch(registry, "help");

        var line = Assert.Single(terminal.Output);
        Assert.Contains("hello <x>", line);
        Assert.Contains("Does nothing", line);
    }

    [Fact]
    public void Help_ShowsOnlyTheRegistryThatIsPassed()
    {
        var terminal = new FakeTerminal();
        var dispatcher = new CommandDispatcher(terminal);
        var first = RegistryWith(new StubCommand("one"));
        var second = RegistryWith(new StubCommand("two"));

        dispatcher.Dispatch(first, "help");
        dispatcher.Dispatch(second, "help");

        Assert.Contains("one", terminal.Output[0]);
        Assert.DoesNotContain("two", terminal.Output[0]);
        Assert.Contains("two", terminal.Output[1]);
    }

    [Fact]
    public void Dispatch_InputEnded_PassesOutside()
    {
        var registry = RegistryWith(new StubCommand("ask", _ => throw new InputEndedException()));

        Assert.Throws<InputEndedException>(() => new CommandDispatcher(new FakeTerminal()).Dispatch(registry, "ask"));
    }
}