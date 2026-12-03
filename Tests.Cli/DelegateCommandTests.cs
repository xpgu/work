using Cli.Commands;

namespace CliTests;

public class DelegateCommandTests
{
    [Fact]
    public void Properties_AreTheGivenOnes()
    {
        var command = new DelegateCommand("go", "go <where>", "Goes somewhere", _ => { });

        Assert.Equal("go", command.Name);
        Assert.Equal("go <where>", command.Usage);
        Assert.Equal("Goes somewhere", command.Description);
    }

    [Fact]
    public void Execute_RunsTheActionWithTheLine()
    {
        CommandLine? received = null;
        var command = new DelegateCommand("go", "go", "Goes", line => received = line);
        var line = CommandLine.Parse("go home");

        command.Execute(line);

        Assert.Same(line, received);
    }

    [Fact]
    public void Execute_ExceptionOfTheActionIsNotHidden()
    {
        var command = new DelegateCommand("go", "go", "Goes", _ => throw new CommandException("no"));

        Assert.Throws<CommandException>(() => command.Execute(CommandLine.Parse("go")));
    }

    [Fact]
    public void Works_InARegistry()
    {
        int runs = 0;
        var registry = new CommandRegistry();
        registry.Register(new DelegateCommand("go", "go", "Goes", _ => runs++));

        Assert.True(registry.TryGet("GO", out var command));
        command!.Execute(CommandLine.Parse("go"));

        Assert.Equal(1, runs);
    }
}