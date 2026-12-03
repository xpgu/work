using Cli.Explorer;
using Cli.Presenter;
using Core.Explorer;
using Infra.Display;
using Infra.FileSystem;

try
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;

    IDisplay display = new ConsoleDisplay();

    // --script <file>: the input is taken from the file and echoed (demo, screenshots, video).
    int scriptAt = Array.IndexOf(args, "--script");
    string? scriptPath = scriptAt >= 0 && scriptAt + 1 < args.Length ? args[scriptAt + 1] : null;
    if (scriptPath is not null)
        display = new ScriptDisplay(File.ReadAllLines(scriptPath), display);

    // The first argument that is not an option (and not the script file) is the start directory.
    string start = args
        .Where((a, i) => !a.StartsWith("--") && (scriptPath is null || i != scriptAt + 1))
        .FirstOrDefault() ?? Environment.CurrentDirectory;

    IFileSystem fileSystem = new DiskFileSystem();
    ITerminal terminal = new DisplayTerminal(display);
    var browser = new DirectoryBrowser(fileSystem, Path.GetFullPath(start));
    var context = new ExplorerContext(terminal, browser, new FileService(fileSystem), new ExplorerView(terminal));

    new ExplorerRunner(context, terminal).Run();
}
catch (InputEndedException)
{
}
catch (Exception ex) when (ex is FileSystemException or IOException or UnauthorizedAccessException)
{
    Console.WriteLine("Error: " + ex.Message);
}