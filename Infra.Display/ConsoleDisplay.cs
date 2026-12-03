namespace Infra.Display;

public sealed class ConsoleDisplay : IDisplay
{
    public void Write(string text) => Console.Write(text);
    public void WriteLine(string text = "") => Console.WriteLine(text);
    public string? ReadLine() => Console.ReadLine();
}