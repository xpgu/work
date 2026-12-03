using Cli.Presenter;
using Core.Text;
using Infra.Data;

namespace Cli.Commands.Documents;

/// <summary>load &lt;file&gt;: replaces the document with the one from a file.</summary>
public sealed class LoadDocumentCommand : ICommand
{
    private readonly TextNavigator _navigator;
    private readonly IDocumentStore _store;
    private readonly ITerminal _terminal;

    public LoadDocumentCommand(TextNavigator navigator, IDocumentStore store, ITerminal terminal)
    {
        _navigator = navigator;
        _store = store;
        _terminal = terminal;
    }

    public string Name => "load";
    public string Usage => "load <file>";
    public string Description => "Replaces the document with the one from a file";

    public void Execute(CommandLine line)
    {
        string path = line.Arg(0, "file");
        _navigator.Replace(_store.Load(path));
        _terminal.WriteLine($"Document loaded from {path}.");
    }
}