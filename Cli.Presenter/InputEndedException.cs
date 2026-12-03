namespace Cli.Presenter;

/// <summary>Thrown when the input is over (end of a script or Ctrl+Z).</summary>
public sealed class InputEndedException : Exception
{
    public InputEndedException() : base("Input ended.") { }
}