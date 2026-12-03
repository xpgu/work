namespace Core.Text;

/// <summary>HTML family: a paragraph rendered as a p tag.</summary>
public sealed class HtmlParagraph : Paragraph
{
    /// <summary>Creates an HTML paragraph.</summary>
    public HtmlParagraph(string content) : base(content) { }

    /// <summary>Returns the paragraph as an HTML tag.</summary>
    public override string Render() => $"<p>{System.Net.WebUtility.HtmlEncode(Content)}</p>";
}