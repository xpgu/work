using Cli.Presenter;
using Core.Text;

namespace Cli.Commands.Documents;

/// <summary>
/// template ls | save &lt;name&gt; &lt;elem&gt; | add &lt;name&gt;: ready-made elements that are cloned on demand.
/// Prototype pattern: the registry keeps prototypes and gives out fresh copies.
/// </summary>
public sealed class TemplateCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly PrototypeRegistry _templates;
    private readonly ITerminal _terminal;

    /// <summary>Creates the command.</summary>
    public TemplateCommand(TextNavigator navigator, PrototypeRegistry templates, ITerminal terminal)
    {
        _navigator = navigator;
        _templates = templates;
        _terminal = terminal;
    }

    /// <inheritdoc />
    public string Name => "template";

    /// <inheritdoc />
    public string Usage => "template <ls | save <name> <elem> | add <name>>";

    /// <inheritdoc />
    public string Description => "Lists templates, saves an element as a template, or adds a template";

    /// <inheritdoc />
    public void Execute(CommandLine line)
    {
        string action = line.Arg(0, "ls|save|add").ToLowerInvariant();

        switch (action)
        {
            case "ls":
                List();
                break;
            case "save":
                Save(line.Arg(1, "name"), line.Arg(2, "elem"));
                break;
            case "add":
                Add(line.Arg(1, "name"));
                break;
            default:
                throw new CommandException($"Unknown action '{action}'. Use ls, save or add.");
        }
    }

    private void List()
    {
        var names = _templates.Names.ToList();
        if (names.Count == 0)
        {
            _terminal.WriteLine("(none)");
            return;
        }

        foreach (string name in names)
            _terminal.WriteLine(name);
    }

    private void Save(string name, string key)
    {
        var element = _navigator.FindChild(key);
        _templates.Register(name, element);
        _terminal.WriteLine($"Saved template '{name}' from '{element.Name}'.");
    }

    private void Add(string name)
    {
        var element = _templates.Create(name);
        _navigator.Current.Add(element);
        _terminal.WriteLine($"Added template '{name}' as '{element.Name}' [{element.Id}].");
    }
}