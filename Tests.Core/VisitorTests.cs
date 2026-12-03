using Core.Text;
using Xunit;

namespace CoreTests;

public class VisitorTests
{
    private sealed class KindRecorder : ITextVisitor
    {
        public List<string> Kinds { get; } = new();

        public void Visit(Text text) => Kinds.Add("text");
        public void Visit(Heading heading) => Kinds.Add("heading");
        public void Visit(Paragraph paragraph) => Kinds.Add("paragraph");
        public void Visit(Link link) => Kinds.Add("link");
        public void Visit(Image image) => Kinds.Add("image");
    }

    private sealed class TitleCollector : TextVisitor
    {
        public List<string> Titles { get; } = new();

        public override void Visit(Heading heading)
        {
            Titles.Add(heading.Title);
            base.Visit(heading);
        }
    }

    private static Text BuildSample(ITextFactory? factory = null)
        => new TextBuilder(factory)
            .AddHeading("A")
            .AddParagraph("one two three")
            .AddHeading("B", 2)
            .AddLink("Docs", "https://x.test")
            .AddImage("Logo", "logo.png")
            .AddParagraph("four five")
            .Build();

    // ----- Accept -----

    [Theory]
    [InlineData("plain")]
    [InlineData("html")]
    public void Every_element_calls_the_matching_visit_method(string family)
    {
        ITextFactory factory = family == "html" ? HtmlTextFactory.Instance : PlainTextFactory.Instance;
        var elements = new TextElement[]
        {
            factory.CreateText(), factory.CreateHeading("H"), factory.CreateParagraph("p"),
            factory.CreateLink("c", "u"), factory.CreateImage("d", "p")
        };
        var recorder = new KindRecorder();

        foreach (var element in elements)
            element.Accept(recorder);

        Assert.Equal(new[] { "text", "heading", "paragraph", "link", "image" }, recorder.Kinds);
    }

    [Fact]
    public void Accept_needs_a_visitor()
    {
        Assert.Throws<ArgumentNullException>(() => new Paragraph("x").Accept(null!));
        Assert.Throws<ArgumentNullException>(() => new Text().Accept(null!));
    }

    // ----- default traversal -----

    [Fact]
    public void Default_visitor_walks_through_the_whole_tree()
    {
        var collector = new TitleCollector();

        BuildSample().Accept(collector);

        Assert.Equal(new[] { "A", "B" }, collector.Titles);
    }

    [Fact]
    public void Visitor_does_not_change_the_document()
    {
        var text = BuildSample();
        string before = text.ToString();

        text.Accept(new TextStatisticsVisitor());

        Assert.Equal(before, text.ToString());
    }

    // ----- statistics -----

    [Fact]
    public void Statistics_describe_the_document()
    {
        var visitor = new TextStatisticsVisitor();

        BuildSample().Accept(visitor);

        Assert.Equal(2, visitor.Headings);
        Assert.Equal(2, visitor.Paragraphs);
        Assert.Equal(1, visitor.Links);
        Assert.Equal(1, visitor.Images);
        Assert.Equal(5, visitor.Words);
        Assert.Equal(2, visitor.MaxDepth);
    }

    [Fact]
    public void Statistics_of_an_empty_document_are_zero()
    {
        var visitor = new TextStatisticsVisitor();

        new Text().Accept(visitor);

        Assert.Equal(0, visitor.Headings + visitor.Paragraphs + visitor.Links + visitor.Images + visitor.Words + visitor.MaxDepth);
    }

    [Fact]
    public void Statistics_are_the_same_for_every_family_of_elements()
    {
        var plain = new TextStatisticsVisitor();
        var html = new TextStatisticsVisitor();

        BuildSample().Accept(plain);
        BuildSample(HtmlTextFactory.Instance).Accept(html);

        Assert.Equal((plain.Headings, plain.Paragraphs, plain.Links, plain.Images, plain.Words, plain.MaxDepth),
            (html.Headings, html.Paragraphs, html.Links, html.Images, html.Words, html.MaxDepth));
    }

    [Fact]
    public void Statistics_can_be_taken_from_a_part_of_the_document()
    {
        var text = BuildSample();
        var visitor = new TextStatisticsVisitor();

        text.Children[0].Accept(visitor);   // the heading A with everything inside

        Assert.Equal(2, visitor.Headings);
        Assert.Equal(2, visitor.MaxDepth);
    }

    [Fact]
    public void Words_are_counted_across_any_whitespace()
    {
        var visitor = new TextStatisticsVisitor();

        new Paragraph("  one\t two\n three  ").Accept(visitor);

        Assert.Equal(3, visitor.Words);
    }
}