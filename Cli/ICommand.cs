namespace Cli.Commands;

public interface ICommand
{
    string Name { get; }
    string Usage { get; }
    string Description { get; }
    void Execute(CommandLine line);
}

/// <remarks>Command pattern: every terminal command is an object with one Execute method.</remarks>