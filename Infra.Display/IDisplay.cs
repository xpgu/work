namespace Infra.Display;

/// <summary>Abstraction of the console: all text goes in and out through it.</summary>
public interface IDisplay
{
    void Write(string text);
    void WriteLine(string text = "");
    string? ReadLine();
}