using Core.Text;

namespace Cli.Presenter;

/// <summary>Prints the document tree to the terminal.</summary>
public sealed class DocumentView
{
    private readonly ITerminal _terminal;

    /// <summary>Creates a view that writes to the given terminal.</summary>
    public DocumentView(ITerminal terminal)
        => _terminal = terminal ?? throw new ArgumentNullException(nameof(terminal));

    /// <summary>Prints the element and everything inside it, optionally with ids.</summary>
    public void ShowTree(TextElement start, bool withIds)
    {
        ArgumentNullException.ThrowIfNull(start);

        if (start is Text { Children.Count: 0 })
        {
            _terminal.WriteLine("(empty)");
            return;
        }

        Print(start, withIds);
    }

    private void Print(TextElement element, bool withIds)
    {
        if (element is not Text)
            _terminal.WriteLine(withIds ? $"{element.Render()}  [{element.Id}]" : element.Render());

        if (element is CompositeElement composite)
        {
            foreach (var child in composite.Children)
                Print(child, withIds);
        }
    }
}