namespace Core.Text;

/// <summary>HTML family: the document root wraps the content in an article tag.</summary>
public sealed class HtmlText : Text
{
    /// <summary>Returns the document as HTML.</summary>
    public override string ToString()
    {
        string body = base.ToString();

        return body.Length == 0
            ? "<article></article>"
            : "<article>" + Environment.NewLine + body + Environment.NewLine + "</article>";
    }
}