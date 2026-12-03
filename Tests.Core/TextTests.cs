using Core.Text;
using Xunit;

namespace CoreTests;

public class TextTests
{
    // ----- elements -----

    [Fact]
    public void Heading_level_is_at_least_one()
    {
        Assert.Equal(1, new Heading("Title", 0).Level);
    }

    [Fact]
    public void Heading_needs_a_title()
    {
        Assert.Throws<ArgumentException>(() => new Heading("  "));
    }

    [Fact]
    public void Heading_is_indented_by_level()
    {
        Assert.Equal("Title", new Heading("Title", 1).Render());
        Assert.Equal(new string(' ', 8) + "Sub", new Heading("Sub", 3).Render());
    }

    [Fact]
    public void Elements_render_as_plain_text()
    {
        Assert.Equal("Hello", new Paragraph("Hello").Render());
        Assert.Equal("Site (https://example.com)", new Link("Site", "https://example.com").Render());
        Assert.Equal("[Image: Logo] logo.png", new Image("Logo", "logo.png").Render());
    }

    // ----- containers -----

    [Fact]
    public void Add_sets_the_parent()
    {
        var heading = new Heading("H");
        var paragraph = new Paragraph("text");

        heading.Add(paragraph);

        Assert.Same(heading, paragraph.Parent);
        Assert.Single(heading.Children);
    }

    [Fact]
    public void Element_cannot_have_two_parents()
    {
        var paragraph = new Paragraph("text");
        new Heading("A").Add(paragraph);

        Assert.Throws<InvalidOperationException>(() => new Heading("B").Add(paragraph));
    }

    [Fact]
    public void Remove_detaches_the_element()
    {
        var heading = new Heading("H");
        var paragraph = new Paragraph("text");
        heading.Add(paragraph);

        Assert.True(heading.Remove(paragraph));
        Assert.Null(paragraph.Parent);
        Assert.False(heading.Remove(paragraph));
    }

    [Fact]
    public void Descendants_go_in_document_order()
    {
        var text = new Text();
        var a = new Heading("A");
        var b = new Heading("B", 2);
        var p1 = new Paragraph("p1");
        var p2 = new Paragraph("p2");
        text.Add(a);
        a.Add(b);
        b.Add(p1);
        a.Add(p2);

        Assert.Equal(new TextElement[] { a, b, p1, p2 }, text.Descendants());
    }

    [Fact]
    public void Text_renders_every_element_on_its_own_line()
    {
        var text = new TextBuilder().AddHeading("Title").AddParagraph("Hello").Build();

        Assert.Equal("Title" + Environment.NewLine + "Hello", text.ToString());
    }

    [Fact]
    public void Contents_lists_only_headings()
    {
        var text = new TextBuilder()
            .AddHeading("A")
            .AddParagraph("not in contents")
            .AddHeading("B", 2)
            .Build();

        Assert.Equal("A" + Environment.NewLine + "    B" + Environment.NewLine, text.GetContents());
    }

    // ----- builder -----

    [Fact]
    public void Builder_nests_headings_by_level()
    {
        var text = new TextBuilder()
            .AddHeading("A", 1)
            .AddHeading("B", 2)
            .AddHeading("C", 2)
            .AddHeading("D", 1)
            .Build();

        Assert.Equal(2, text.Children.Count);
        var a = Assert.IsType<Heading>(text.Children[0]);
        Assert.Equal(2, a.Children.Count);
    }

    [Fact]
    public void Builder_puts_content_into_the_last_heading()
    {
        var text = new TextBuilder().AddHeading("A").AddParagraph("p").Build();

        var a = Assert.IsType<Heading>(Assert.Single(text.Children));
        Assert.IsType<Paragraph>(Assert.Single(a.Children));
    }

    [Fact]
    public void Builder_starts_a_new_text_after_build()
    {
        var builder = new TextBuilder().AddParagraph("first");
        var first = builder.Build();
        var second = builder.Build();

        Assert.Single(first.Children);
        Assert.Empty(second.Children);
    }

    [Fact]
    public void Builder_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => new TextBuilder().Add(null!));
    }
}