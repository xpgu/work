using Cli.Explorer;
using Cli.Presenter;
using Core.Explorer;

namespace CliTests;

/// <summary>The files used by the state tests: a 20-line file, a 2-line file and a sub folder.</summary>
public static class ExplorerFiles
{
    public static MemoryFileSystem Create()
    {
        var fs = new MemoryFileSystem();
        fs.AddDirectory("/home/sub");
        fs.AddFile("/home/a.txt", Enumerable.Range(1, 20).Select(i => $"line {i}").ToArray());
        fs.AddFile("/home/short.txt", "alpha beta", "gamma");
        fs.AddFile("/home/sub/inner.txt", "inner");
        return fs;
    }
}

/// <summary>Runs a whole scripted session of the explorer on a fake terminal and keeps what happened.</summary>
public sealed class ExplorerSession
{
    private ExplorerSession(FakeTerminal terminal, ExplorerContext context)
    {
        Terminal = terminal;
        Context = context;
    }

    public FakeTerminal Terminal { get; }
    public ExplorerContext Context { get; }

    /// <summary>Everything the application printed.</summary>
    public List<string> Output => Terminal.Output;

    /// <summary>Every prompt the application showed (one per read line).</summary>
    public List<string> Prompts => Terminal.Prompts;

    /// <summary>Starts in /home; the session ends when the input is over.</summary>
    public static ExplorerSession Run(MemoryFileSystem fs, params string[] input)
    {
        var terminal = new FakeTerminal(input);
        var browser = new DirectoryBrowser(fs, "/home");
        var context = new ExplorerContext(terminal, browser, new FileService(fs), new ExplorerView(terminal));

        new ExplorerRunner(context, terminal).Run();
        return new ExplorerSession(terminal, context);
    }
}