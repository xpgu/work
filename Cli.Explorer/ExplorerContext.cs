using Cli.Presenter;
using Core.Explorer;

namespace Cli.Explorer;

/// <summary>
/// State pattern: the context. It holds the current state and the data the states share,
/// and it is the only place where states are switched.
/// </summary>
public sealed class ExplorerContext
{
    public ExplorerContext(ITerminal terminal, DirectoryBrowser browser, FileService files, ExplorerView view)
    {
        Terminal = terminal;
        Browser = browser;
        Files = files;
        View = view;

        DirectoryMode = new DirectoryState(this);
        ViewMode = new ViewState(this);
        EditMode = new EditState(this);
        State = DirectoryMode;
    }

    public ITerminal Terminal { get; }
    public DirectoryBrowser Browser { get; }
    public FileService Files { get; }
    public ExplorerView View { get; }

    public ExplorerState DirectoryMode { get; }
    public ExplorerState ViewMode { get; }
    public ExplorerState EditMode { get; }

    public ExplorerState State { get; private set; }
    public bool IsFinished { get; private set; }

    /// <summary>The file that is open in the view and edit modes (null in the directory mode).</summary>
    public FileDocument? Document { get; private set; }
    public FileViewer? Viewer { get; private set; }

    /// <summary>Enters the first state: the directory mode.</summary>
    public void Start() => TransitionTo(DirectoryMode);

    /// <summary>Switches the state and lets the new state show its content.</summary>
    public void TransitionTo(ExplorerState next)
    {
        State = next;
        next.Enter();
    }

    /// <summary>Directory -> View: opens the file and shows its first page.</summary>
    public void OpenFile(string path)
    {
        var document = Files.Open(path);   // fails before anything changes
        Document = document;
        Viewer = new FileViewer(document);
        TransitionTo(ViewMode);
    }

    /// <summary>View -> Directory: forgets the file.</summary>
    public void CloseFile()
    {
        Document = null;
        Viewer = null;
        TransitionTo(DirectoryMode);
    }

    /// <summary>Asks the runner to stop.</summary>
    public void Finish() => IsFinished = true;
}