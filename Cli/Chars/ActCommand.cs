using Cli.Presenter;
using Core.Characters;

namespace Cli.Commands.Chars;

/// <summary>
/// act &lt;attack|heal|ability&gt; &lt;actor&gt; &lt;target&gt; [--id id/name]: performs an action on a target.
/// </summary>
public sealed class ActCommand : ICommand
{
    private readonly Game _game;

    /// <summary>Creates the command.</summary>
    public ActCommand(Game game) => _game = game;

    /// <inheritdoc />
    public string Name => "act";

    /// <inheritdoc />
    public string Usage => "act <attack|heal|ability> <actor> <target> [--id <id/name>]";

    /// <inheritdoc />
    public string Description => "Performs an action on a target";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string action = line.Arg(0, "attack|heal|ability").ToLowerInvariant();
        var actor = _game.Characters.Get(line.Arg(1, "actor"));
        var target = _game.Characters.Get(line.Arg(2, "target"));

        switch (action)
        {
            case "attack":
                actor.Attack(target);
                break;
            case "heal":
                actor.UseAbility(target, Pick<HealAbility>(actor, line.Option("id")));
                break;
            case "ability":
                actor.UseAbility(target, Pick<Ability>(actor, line.Option("id")));
                break;
            default:
                throw new CommandException($"Unknown action '{action}'. Use attack, heal or ability.");
        }
    }

    private static Ability Pick<T>(Character actor, string? key) where T : Ability
    {
        var pool = actor.Abilities.OfType<T>();
        var ability = key is null ? pool.FirstOrDefault() : pool.FirstOrDefault(a => a.Matches(key));

        return ability ?? throw new CommandException($"{actor.Name} has no suitable ability.");
    }
}