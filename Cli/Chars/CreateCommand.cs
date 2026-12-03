using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// create &lt;char|item|ability&gt;: creates a new object, asking for all data in a dialog.
/// </summary>
public sealed class CreateCommand : ICommand
{
    private readonly Game _game;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public CreateCommand(Game game, ITerminal terminal)
    {
        _game = game;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "create";

    /// <inheritdoc />
    public string Usage => "create <char|item|ability>";

    /// <inheritdoc />
    public string Description => "Creates a new object in a dialog";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string what = line.Arg(0, "char|item|ability").ToLowerInvariant();

        switch (what)
        {
            case "char":
                CreateCharacter();
                break;
            case "item":
                CreateItem();
                break;
            case "ability":
                CreateAbility();
                break;
            default:
                throw new CommandException($"Unknown category '{what}'. Use char, item or ability.");
        }
    }

    private void CreateCharacter()
    {
        var kind = _terminal.AskClass();
        string name = _terminal.Ask("Name");

        Report("character", _game.CreateCharacter(kind, name));
    }

    private void CreateItem()
    {
        string name = _terminal.Ask("Name");
        int attack = _terminal.AskInt("Attack bonus");
        int armor = _terminal.AskInt("Armor bonus");
        var allowed = _terminal.AskClasses();

        Report("item", _game.CreateItem(name, attack, armor, allowed));
    }

    private void CreateAbility()
    {
        string name = _terminal.Ask("Name");
        string type = _terminal.Ask("Type (damage/heal)").ToLowerInvariant();

        switch (type)
        {
            case "damage":
                {
                    int multiplier = _terminal.AskInt("Attack multiplier");
                    if (multiplier <= 0)
                        throw new CommandException("Multiplier must be positive.");

                    bool ignoresArmor = _terminal.Confirm("Ignores armor?");
                    var allowed = _terminal.AskClasses();
                    Report("ability", _game.CreateDamageAbility(name, multiplier, ignoresArmor, allowed));
                    break;
                }
            case "heal":
                {
                    int amount = _terminal.AskInt("Heal amount");
                    if (amount <= 0)
                        throw new CommandException("Heal amount must be positive.");

                    var allowed = _terminal.AskClasses();
                    Report("ability", _game.CreateHealAbility(name, amount, allowed));
                    break;
                }
            default:
                throw new CommandException($"Unknown ability type '{type}'. Use damage or heal.");
        }
    }

    private void Report(string what, GameEntity entity)
        => _terminal.WriteLine($"Created {what} '{entity.Name}' with id {entity.Id}.");
}