using Cli.Presenter;
using Core.Text;
using Infra.Data;

namespace Cli.Commands.Documents;

/// <summary>save &lt;file&gt;: saves the whole document through the store.</summary>
public sealed class SaveDocumentCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly IDocumentStore _store;
    private readonly ITerminal _terminal;

    public SaveDocumentCommand(TextNavigator navigator, IDocumentStore store, ITerminal terminal)
    {
        _navigator = navigator;
        _store = store;
        _terminal = terminal;
    }

    public string Name => "save";
    public string Usage => "save <file>";
    public string Description => "Saves the whole document to a file";

    public void Execute(CommandLine line)
    {
        string path = line.Arg(0, "file");
        _store.Save(_navigator.Root, path);
        _terminal.WriteLine($"Document saved to {path}.");
    }
}