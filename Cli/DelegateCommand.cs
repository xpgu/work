namespace Cli.Commands;

/// <summary>Command pattern: a command whose action is a method or a lambda.</summary>
public sealed class DelegateCommand : ICommand
{
    private readonly Action<CommandLine> _action;

    public DelegateCommand(string name, string usage, string description, Action<CommandLine> action)
    {
        Name = name;
        Usage = usage;
        Description = description;
        _action = action;
    }

    public string Name { get; }
    public string Usage { get; }
    public string Description { get; }

    public void Execute(CommandLine line) => _action(line);
}