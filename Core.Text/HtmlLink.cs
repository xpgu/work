namespace Core.Text;

/// <summary>HTML family: a link rendered as an a tag.</summary>
public sealed class HtmlLink : Link
{
    /// <summary>Creates an HTML link.</summary>
    public HtmlLink(string caption, string url) : base(caption, url) { }

    /// <summary>Returns the link as an HTML tag.</summary>
    public override string Render()
        => $"<a href=\"{System.Net.WebUtility.HtmlEncode(Url)}\">{System.Net.WebUtility.HtmlEncode(Caption)}</a>";
}