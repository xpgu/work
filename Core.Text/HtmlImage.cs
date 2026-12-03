namespace Core.Text;

/// <summary>HTML family: an image rendered as an img tag.</summary>
public sealed class HtmlImage : Image
{
    /// <summary>Creates an HTML image.</summary>
    public HtmlImage(string description, string path) : base(description, path) { }

    /// <summary>Returns the image as an HTML tag.</summary>
    public override string Render()
        => $"<img src=\"{System.Net.WebUtility.HtmlEncode(Path)}\" alt=\"{System.Net.WebUtility.HtmlEncode(Description)}\">";
}