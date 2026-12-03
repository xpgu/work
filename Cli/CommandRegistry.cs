namespace Cli.Commands;

public sealed class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<ICommand> All => _commands.Values;
    public void Register(ICommand command) => _commands.Add(command.Name, command);
    public bool TryGet(string name, out ICommand? command) => _commands.TryGetValue(name, out command);
}
/// <remarks>Command pattern: stores the commands by name, so a new command is one Register call.</remarks>