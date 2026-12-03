using Core.Text;
using Xunit;

namespace CoreTests;

public class TextFactoryTests
{
    private static readonly string Nl = Environment.NewLine;

    private static Text BuildSample(ITextFactory? factory = null)
        => new TextBuilder(factory)
            .AddHeading("A")
            .AddParagraph("p")
            .AddHeading("B", 2)
            .AddLink("Docs", "https://x.test")
            .AddImage("Logo", "logo.png")
            .Build();

    // ----- Singleton -----

    [Fact]
    public void Factories_have_no_public_constructors()
    {
        Assert.Empty(typeof(PlainTextFactory).GetConstructors());
        Assert.Empty(typeof(HtmlTextFactory).GetConstructors());
    }

    [Fact]
    public void Instance_is_always_the_same_object()
    {
        Assert.Same(PlainTextFactory.Instance, PlainTextFactory.Instance);
        Assert.Same(HtmlTextFactory.Instance, HtmlTextFactory.Instance);
    }

    [Fact]
    public void Instance_is_the_same_when_taken_from_many_threads()
    {
        var seen = new System.Collections.Concurrent.ConcurrentBag<ITextFactory>();

        Parallel.For(0, 200, _ => seen.Add(HtmlTextFactory.Instance));

        Assert.Single(seen.Distinct());
    }

    [Fact]
    public void Factories_have_names()
    {
        Assert.Equal("plain", PlainTextFactory.Instance.Name);
        Assert.Equal("html", HtmlTextFactory.Instance.Name);
    }

    // ----- Abstract Factory: families -----

    [Fact]
    public void Plain_factory_creates_plain_elements()
    {
        ITextFactory f = PlainTextFactory.Instance;

        Assert.IsType<Text>(f.CreateText());
        Assert.IsType<Heading>(f.CreateHeading("H", 2));
        Assert.IsType<Paragraph>(f.CreateParagraph("p"));
        Assert.IsType<Link>(f.CreateLink("c", "u"));
        Assert.IsType<Image>(f.CreateImage("d", "p"));
    }

    [Fact]
    public void Html_factory_creates_html_elements()
    {
        ITextFactory f = HtmlTextFactory.Instance;

        Assert.IsType<HtmlText>(f.CreateText());
        Assert.IsType<HtmlHeading>(f.CreateHeading("H", 2));
        Assert.IsType<HtmlParagraph>(f.CreateParagraph("p"));
        Assert.IsType<HtmlLink>(f.CreateLink("c", "u"));
        Assert.IsType<HtmlImage>(f.CreateImage("d", "p"));
    }

    [Fact]
    public void Factories_give_the_data_to_the_elements()
    {
        var heading = HtmlTextFactory.Instance.CreateHeading("Title", 3);
        var link = HtmlTextFactory.Instance.CreateLink("Docs", "https://x.test");
        var image = HtmlTextFactory.Instance.CreateImage("Logo", "logo.png");

        Assert.Equal("Title", heading.Title);
        Assert.Equal(3, heading.Level);
        Assert.Equal("Docs", link.Caption);
        Assert.Equal("https://x.test", link.Url);
        Assert.Equal("Logo", image.Description);
        Assert.Equal("logo.png", image.Path);
    }

    [Fact]
    public void Every_call_creates_a_new_element()
    {
        Assert.NotSame(PlainTextFactory.Instance.CreateParagraph("p"), PlainTextFactory.Instance.CreateParagraph("p"));
        Assert.NotSame(HtmlTextFactory.Instance.CreateText(), HtmlTextFactory.Instance.CreateText());
    }

    // ----- HTML representation -----

    [Theory]
    [InlineData(1, "<h1>Title</h1>")]
    [InlineData(3, "<h3>Title</h3>")]
    [InlineData(6, "<h6>Title</h6>")]
    [InlineData(9, "<h6>Title</h6>")]
    public void Html_heading_uses_its_level(int level, string expected)
        => Assert.Equal(expected, HtmlTextFactory.Instance.CreateHeading("Title", level).Render());

    [Fact]
    public void Plain_heading_is_still_indented_by_level()
        => Assert.Equal("    Title", PlainTextFactory.Instance.CreateHeading("Title", 2).Render());

    [Fact]
    public void Html_content_is_escaped()
    {
        var f = HtmlTextFactory.Instance;

        Assert.Equal("<p>&lt;b&gt;Tom &amp; Jerry&lt;/b&gt;</p>", f.CreateParagraph("<b>Tom & Jerry</b>").Render());
        Assert.Equal("<a href=\"https://x.test/?a=1&amp;b=2\">say &quot;hi&quot;</a>",
            f.CreateLink("say \"hi\"", "https://x.test/?a=1&b=2").Render());
        Assert.Equal("<img src=\"logo.png\" alt=\"Logo\">", f.CreateImage("Logo", "logo.png").Render());
    }

    [Fact]
    public void Html_document_is_wrapped_and_rendered_in_order()
    {
        var text = BuildSample(HtmlTextFactory.Instance);

        Assert.Equal(
            "<article>" + Nl + "<h1>A</h1>" + Nl + "<p>p</p>" + Nl + "<h2>B</h2>" + Nl
            + "<a href=\"https://x.test\">Docs</a>" + Nl + "<img src=\"logo.png\" alt=\"Logo\">" + Nl + "</article>",
            text.ToString());
    }

    [Fact]
    public void Empty_html_document_is_an_empty_article()
        => Assert.Equal("<article></article>", HtmlTextFactory.Instance.CreateText().ToString());

    [Fact]
    public void Contents_use_the_representation_of_the_headings()
        => Assert.Equal("<h1>A</h1>" + Nl + "<h2>B</h2>" + Nl, BuildSample(HtmlTextFactory.Instance).GetContents());

    // ----- Builder with a factory -----

    [Fact]
    public void Builder_uses_the_given_factory()
    {
        var text = BuildSample(HtmlTextFactory.Instance);

        Assert.IsType<HtmlText>(text);
        var a = Assert.IsType<HtmlHeading>(Assert.Single(text.Children));
        Assert.IsType<HtmlParagraph>(a.Children[0]);
        Assert.IsType<HtmlHeading>(a.Children[1]);
    }

    [Fact]
    public void Builder_without_a_factory_makes_plain_elements()
    {
        var text = BuildSample();

        Assert.IsType<Text>(text);
        Assert.IsType<Heading>(Assert.Single(text.Children));
    }

    [Fact]
    public void Builder_keeps_its_factory_for_the_next_document()
    {
        var builder = new TextBuilder(HtmlTextFactory.Instance).AddParagraph("first");
        builder.Build();

        var second = builder.AddParagraph("second").Build();

        Assert.IsType<HtmlText>(second);
        Assert.IsType<HtmlParagraph>(Assert.Single(second.Children));
    }

    // ----- Abstract Factory: conversion between families -----

    [Fact]
    public void Document_can_be_converted_to_another_family()
    {
        var html = BuildSample().ConvertTo(HtmlTextFactory.Instance);

        Assert.IsType<HtmlText>(html);
        Assert.Equal(BuildSample(HtmlTextFactory.Instance).ToString(), html.ToString());
    }

    [Fact]
    public void Conversion_keeps_the_nesting()
    {
        var html = BuildSample().ConvertTo(HtmlTextFactory.Instance);

        var a = Assert.IsType<HtmlHeading>(Assert.Single(html.Children));
        Assert.IsType<HtmlParagraph>(a.Children[0]);
        var b = Assert.IsType<HtmlHeading>(a.Children[1]);
        Assert.IsType<HtmlLink>(b.Children[0]);
        Assert.IsType<HtmlImage>(b.Children[1]);
        Assert.Same(a, b.Parent);
        Assert.Same(html, a.Parent);
    }

    [Fact]
    public void Conversion_there_and_back_gives_the_same_text()
    {
        var plain = BuildSample();

        var back = plain.ConvertTo(HtmlTextFactory.Instance).ConvertTo(PlainTextFactory.Instance);

        Assert.Equal(plain.ToString(), back.ToString());
    }

    [Fact]
    public void Conversion_does_not_touch_the_source()
    {
        var plain = BuildSample();
        string before = plain.ToString();

        var html = plain.ConvertTo(HtmlTextFactory.Instance);

        Assert.Equal(before, plain.ToString());
        Assert.IsType<Heading>(plain.Children[0]);
        Assert.NotEqual(plain.Children[0].Id, html.Children[0].Id);
    }

    [Fact]
    public void Single_element_can_be_converted()
        => Assert.IsType<HtmlParagraph>(new Paragraph("x").ConvertTo(HtmlTextFactory.Instance));

    [Fact]
    public void Conversion_needs_a_factory()
    {
        Assert.Throws<ArgumentNullException>(() => BuildSample().ConvertTo(null!));
        Assert.Throws<ArgumentNullException>(() => new Paragraph("x").ConvertTo(null!));
    }

    // ----- one root -----

    [Fact]
    public void Document_root_cannot_be_nested()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new Heading("H").Add(new Text()));
        Assert.Contains("root", error.Message);

        Assert.Throws<InvalidOperationException>(() => new Text().Add(new Text()));
    }
}