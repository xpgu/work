using Cli.Presenter;
using Core.Characters;
using Infra.WebApi;

namespace Cli.Commands.Chars;

/// <summary>
/// remote ls &lt;char|weapon&gt; [--filter text]: lists what the remote database has.
/// remote import &lt;char|weapon&gt; &lt;id&gt;: creates a virtual character or item from the remote data.
/// remote import char --all [--filter text]: imports many characters at once (not allowed during a game).
/// </summary>
public sealed class RemoteCommand : ICommand
{
    private readonly IGenshinApi _api;
    private readonly GenshinImporter _importer;
    private readonly CharacterBatchImporter _batch;
    private readonly ITerminal _terminal;

    public RemoteCommand(IGenshinApi api, GenshinImporter importer, CharacterBatchImporter batch, ITerminal terminal)
    {
        _api = api;
        _importer = importer;
        _batch = batch;
        _terminal = terminal;
    }

    public string Name => "remote";
    public string Usage => "remote <ls|import> <char|weapon> [id | --all] [--filter text]";
    public string Description => "Lists or imports characters and weapons from the remote database";

    public void Execute(CommandLine line)
    {
        string action = line.Arg(0, "ls|import").ToLowerInvariant();
        string what = line.Arg(1, "char|weapon").ToLowerInvariant();

        if (what is not ("char" or "weapon"))
            throw new CommandException($"Unknown category '{what}'. Use char or weapon.");

        switch (action)
        {
            case "ls": List(what, line.Option("filter")); break;
            case "import":
                if (what == "char" && line.HasOption("all")) ImportAll(line.Option("filter"));
                else Import(what, line.Arg(2, "id"));
                break;
            default: throw new CommandException($"Unknown action '{action}'. Use ls or import.");
        }
    }

    private void List(string what, string? filter)
    {
        // The console has no synchronization context, so waiting for the task is safe.
        var ids = (what == "char" ? _api.GetCharacterIdsAsync() : _api.GetWeaponIdsAsync())
            .GetAwaiter().GetResult();

        var shown = ids.Where(id => filter is null || id.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        foreach (string id in shown)
            _terminal.WriteLine(id);

        _terminal.WriteLine($"Found {shown.Count} of {ids.Count}.");
    }

    private void ImportAll(string? filter)
    {
        var result = _batch.ImportAsync(filter).GetAwaiter().GetResult();

        foreach (var c in result.Imported)
            _terminal.WriteLine($"Imported {c.Class} '{c.Name}' [{c.Id}]: HP {c.MaxHealth}, attack {c.AttackPower}, armor {c.Armor}.");
        foreach (string s in result.Skipped)
            _terminal.WriteLine($"Skipped {s}.");

        _terminal.WriteLine($"Imported {result.Imported.Count}, skipped {result.Skipped.Count}.");
    }

    private void Import(string what, string id)
    {
        if (what == "char")
        {
            var c = _importer.ImportCharacter(_api.GetCharacterAsync(id).GetAwaiter().GetResult());
            _terminal.WriteLine($"Imported {c.Class} '{c.Name}' [{c.Id}]: HP {c.MaxHealth}, attack {c.AttackPower}, armor {c.Armor}.");
        }
        else
        {
            var item = _importer.ImportWeapon(_api.GetWeaponAsync(id).GetAwaiter().GetResult());
            _terminal.WriteLine($"Imported item '{item.Name}' [{item.Id}]: attack +{item.AttackBonus}, armor +{item.ArmorBonus}.");
        }
    }
}