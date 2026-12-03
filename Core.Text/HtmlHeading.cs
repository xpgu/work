namespace Core.Text;

/// <summary>HTML family: a heading rendered as an h1-h6 tag.</summary>
public sealed class HtmlHeading : Heading
{
    /// <summary>Creates an HTML heading.</summary>
    public HtmlHeading(string title, int level = 1) : base(title, level) { }

    /// <summary>Returns the heading as an HTML tag (levels above 6 become h6).</summary>
    public override string Render()
    {
        int level = Math.Min(Level, 6);
        return $"<h{level}>{System.Net.WebUtility.HtmlEncode(Title)}</h{level}>";
    }
}