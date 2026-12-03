using Cli.Commands;
using Cli.Commands.Chars;
using Cli.Commands.Documents;
using Cli.Presenter;
using Infra.Data;
using Infra.Display;
using Infra.WebApi;

try
{
    IDisplay display = new ConsoleDisplay();

    int scriptAt = Array.IndexOf(args, "--script");
    if (scriptAt >= 0 && scriptAt + 1 < args.Length)
        display = new ScriptDisplay(File.ReadAllLines(args[scriptAt + 1]), display);

    ITerminal terminal = new DisplayTerminal(display);

    // The slash at the end of the address is required: relative paths are glued to it.
    using var http = new HttpClient
    {
        BaseAddress = new Uri("https://genshin.jmp.blue/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    // "--data <folder>" reads the data from local files instead of the internet.
    int dataAt = Array.IndexOf(args, "--data");
    IGenshinApi api = dataAt >= 0 && dataAt + 1 < args.Length
        ? new FileGenshinApi(args[dataAt + 1])
        : new GenshinApiClient(http);

    var modes = new ICliMode[]
    {
        new TextMode(new JsonDocumentStore()),
        new CharsMode(new JsonGameStore(), api, new RarityStatGenerator())
    };

    var mode = ModeSelector.Choose(args, modes, terminal);
    new Interpreter(mode.CreateCommands(terminal), terminal).Run();
}
catch (InputEndedException)
{
    // The input is over (end of a script): finish quietly.
}