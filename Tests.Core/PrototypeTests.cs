using Core.Text;
using Xunit;

namespace CoreTests;

public class PrototypeTests
{
    private static Heading BuildTree()
    {
        var root = new Heading("Root", 1);
        var sub = new Heading("Sub", 2);
        root.Add(new Paragraph("first"));
        root.Add(sub);
        sub.Add(new Link("Docs", "https://x.test"));
        sub.Add(new Image("Logo", "logo.png"));
        return root;
    }

    [Fact]
    public void Clone_of_a_leaf_has_the_same_content_but_is_a_new_object()
    {
        var original = new Paragraph("Hello");

        var copy = Assert.IsType<Paragraph>(original.Clone());

        Assert.NotSame(original, copy);
        Assert.Equal("Hello", copy.Content);
        Assert.NotEqual(original.Id, copy.Id);
    }

    [Fact]
    public void Clone_is_detached_from_the_parent()
    {
        var parent = new Heading("H");
        var original = new Paragraph("Hello");
        parent.Add(original);

        var copy = original.Clone();

        Assert.Null(copy.Parent);
        Assert.Same(parent, original.Parent);
        Assert.Single(parent.Children);
    }

    [Fact]
    public void Clone_keeps_the_concrete_type()
    {
        var copy = Assert.IsType<HtmlParagraph>(new HtmlParagraph("x").Clone());

        Assert.Equal("<p>x</p>", copy.Render());
        Assert.IsType<HtmlHeading>(new HtmlHeading("H", 2).Clone());
    }

    [Fact]
    public void Clone_of_a_container_is_deep()
    {
        var original = BuildTree();

        var copy = Assert.IsType<Heading>(original.Clone());

        Assert.Equal("Root", copy.Title);
        Assert.Equal(1, copy.Level);
        Assert.Equal(original.Descendants().Select(e => e.Render()), copy.Descendants().Select(e => e.Render()));
        Assert.All(original.Descendants().Zip(copy.Descendants()), pair => Assert.NotSame(pair.First, pair.Second));
    }

    [Fact]
    public void Cloned_children_belong_to_the_copy()
    {
        var copy = Assert.IsType<Heading>(BuildTree().Clone());

        Assert.All(copy.Children, child => Assert.Same(copy, child.Parent));
        var sub = Assert.IsType<Heading>(copy.Children[1]);
        Assert.All(sub.Children, child => Assert.Same(sub, child.Parent));
    }

    [Fact]
    public void Changing_the_copy_does_not_change_the_original()
    {
        var original = BuildTree();
        var copy = Assert.IsType<Heading>(original.Clone());

        copy.Add(new Paragraph("extra"));
        copy.Remove(copy.Children[0]);

        Assert.Equal(2, original.Children.Count);
        Assert.Equal("first", Assert.IsType<Paragraph>(original.Children[0]).Content);
    }

    [Fact]
    public void All_ids_of_the_original_and_the_copy_are_unique()
    {
        var original = BuildTree();
        var copy = original.Clone();

        var ids = original.Descendants().Concat(((CompositeElement)copy).Descendants())
            .Select(e => e.Id).Append(original.Id).Append(copy.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Clone_of_a_root_is_a_root_with_a_copy_of_everything()
    {
        var text = new TextBuilder().AddHeading("A").AddParagraph("p").Build();

        var copy = Assert.IsType<Text>(text.Clone());

        Assert.NotSame(text, copy);
        Assert.Null(copy.Parent);
        Assert.Equal(text.ToString(), copy.ToString());
    }

    [Fact]
    public void Clone_can_be_added_next_to_the_original()
    {
        var parent = new Heading("H");
        var original = new Paragraph("x");
        parent.Add(original);

        parent.Add(original.Clone());

        Assert.Equal(2, parent.Children.Count);
    }
}

public class PrototypeRegistryTests
{
    [Fact]
    public void Created_element_equals_the_registered_one_but_is_new()
    {
        var registry = new PrototypeRegistry();
        var prototype = new Paragraph("Hello");
        registry.Register("greeting", prototype);

        var created = Assert.IsType<Paragraph>(registry.Create("greeting"));

        Assert.NotSame(prototype, created);
        Assert.Equal("Hello", created.Content);
    }

    [Fact]
    public void Registry_keeps_its_own_copy()
    {
        var registry = new PrototypeRegistry();
        var heading = new Heading("H");
        heading.Add(new Paragraph("a"));
        registry.Register("h", heading);

        heading.Add(new Paragraph("late"));

        var created = Assert.IsType<Heading>(registry.Create("h"));
        Assert.Single(created.Children);
    }

    [Fact]
    public void Every_create_returns_a_fresh_clone()
    {
        var registry = new PrototypeRegistry();
        registry.Register("p", new Paragraph("x"));

        var first = registry.Create("p");
        var second = registry.Create("p");

        Assert.NotSame(first, second);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(first.Render(), second.Render());
    }

    [Fact]
    public void Names_are_sorted_and_ignore_case()
    {
        var registry = new PrototypeRegistry();
        registry.Register("b", new Paragraph("1"));
        registry.Register("A", new Paragraph("2"));

        Assert.Equal(new[] { "A", "b" }, registry.Names);
        Assert.True(registry.Contains("a"));
        Assert.False(registry.Contains("c"));
        Assert.Equal("1", Assert.IsType<Paragraph>(registry.Create("B")).Content);
    }

    [Fact]
    public void Duplicate_name_is_rejected()
    {
        var registry = new PrototypeRegistry();
        registry.Register("p", new Paragraph("x"));

        var error = Assert.Throws<InvalidOperationException>(() => registry.Register("P", new Paragraph("y")));

        Assert.Contains("already exists", error.Message);
    }

    [Fact]
    public void Unknown_name_throws()
    {
        var error = Assert.Throws<KeyNotFoundException>(() => new PrototypeRegistry().Create("nothing"));

        Assert.Contains("nothing", error.Message);
    }

    [Fact]
    public void Bad_arguments_are_rejected()
    {
        var registry = new PrototypeRegistry();

        Assert.ThrowsAny<ArgumentException>(() => registry.Register(" ", new Paragraph("x")));
        Assert.ThrowsAny<ArgumentException>(() => registry.Register("x", null!));
    }
}