using Cli.Commands;
using Xunit;

namespace CliTests;

public class CommandLineTests
{
    [Fact]
    public void Parse_splits_name_arguments_and_options()
    {
        var line = CommandLine.Parse("ls char --id 1");

        Assert.Equal("ls", line.Name);
        Assert.Equal("char", Assert.Single(line.Args));
        Assert.True(line.HasOption("id"));
        Assert.Equal("1", line.Option("id"));
    }

    [Fact]
    public void Option_without_a_value_is_a_flag()
    {
        var line = CommandLine.Parse("print --whole --id");

        Assert.True(line.HasOption("whole"));
        Assert.Null(line.Option("whole"));
        Assert.True(line.HasOption("id"));
        Assert.False(line.HasOption("other"));
    }

    [Fact]
    public void Quotes_keep_words_together()
    {
        var line = CommandLine.Parse("add \"two words\" x");

        Assert.Equal(new[] { "two words", "x" }, line.Args);
    }

    [Fact]
    public void Option_names_ignore_case()
    {
        var line = CommandLine.Parse("ls --ID 5");

        Assert.Equal("5", line.Option("id"));
    }

    [Fact]
    public void Missing_argument_throws()
    {
        var line = CommandLine.Parse("ls");

        var error = Assert.Throws<CommandException>(() => line.Arg(0, "what"));

        Assert.Equal("Missing argument: what.", error.Message);
    }

    [Fact]
    public void Empty_input_throws()
    {
        Assert.Throws<CommandException>(() => CommandLine.Parse("   "));
    }

    [Fact]
    public void Unclosed_quote_throws()
    {
        Assert.Throws<CommandException>(() => CommandLine.Parse("add \"oops"));
    }
}

public class CommandRegistryTests
{
    [Fact]
    public void Registered_command_is_found_ignoring_case()
    {
        var registry = new CommandRegistry();
        var command = new StubCommand("hello");
        registry.Register(command);

        Assert.True(registry.TryGet("HELLO", out var found));
        Assert.Same(command, found);
    }

    [Fact]
    public void Unknown_command_is_not_found()
    {
        var registry = new CommandRegistry();

        Assert.False(registry.TryGet("nothing", out _));
    }

    [Fact]
    public void Same_name_cannot_be_registered_twice()
    {
        var registry = new CommandRegistry();
        registry.Register(new StubCommand("hello"));

        Assert.Throws<ArgumentException>(() => registry.Register(new StubCommand("hello")));
    }
}