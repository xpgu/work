using Core.Text;
using Xunit;

namespace CoreTests;

public class TextNavigatorTests
{
    private static (TextNavigator Nav, Heading Intro, Heading Details) Create()
    {
        var root = new Text();
        var intro = new Heading("Intro", 1);
        var details = new Heading("Details", 2);
        root.Add(intro);
        intro.Add(details);
        return (new TextNavigator(root), intro, details);
    }

    [Fact]
    public void Starts_at_the_root()
    {
        var (nav, _, _) = Create();

        Assert.Equal("/", nav.Path);
        Assert.Same(nav.Root, nav.Current);
    }

    [Fact]
    public void Go_follows_a_relative_path()
    {
        var (nav, _, details) = Create();

        nav.Go("Intro/Details");

        Assert.Equal("/Intro/Details", nav.Path);
        Assert.Same(details, nav.Current);
    }

    [Fact]
    public void Go_follows_an_absolute_path()
    {
        var (nav, intro, _) = Create();
        nav.Go("Intro/Details");

        nav.Go("/Intro");

        Assert.Same(intro, nav.Current);

        nav.Go("/");
        Assert.Equal("/", nav.Path);
    }

    [Fact]
    public void Go_understands_dot_dot()
    {
        var (nav, _, _) = Create();
        nav.Go("Intro/Details");

        nav.Go("..");

        Assert.Equal("/Intro", nav.Path);
    }

    [Fact]
    public void Up_moves_to_the_parent_and_fails_at_the_root()
    {
        var (nav, _, _) = Create();
        nav.Go("Intro");

        nav.Up();
        Assert.Equal("/", nav.Path);

        Assert.Throws<InvalidOperationException>(() => nav.Up());
        Assert.Throws<InvalidOperationException>(() => nav.Go(".."));
    }

    [Fact]
    public void Go_to_a_missing_container_throws()
    {
        var (nav, _, _) = Create();

        Assert.Throws<InvalidOperationException>(() => nav.Go("Nowhere"));
    }

    [Fact]
    public void GoToId_finds_a_container()
    {
        var (nav, _, details) = Create();

        nav.GoToId(details.Id);

        Assert.Equal("/Intro/Details", nav.Path);
        Assert.Throws<InvalidOperationException>(() => nav.GoToId("no-such-id"));
    }

    [Fact]
    public void FindChild_works_by_name_and_by_id()
    {
        var (nav, intro, _) = Create();

        Assert.Same(intro, nav.FindChild("intro"));
        Assert.Same(intro, nav.FindChild(intro.Id));
        Assert.Throws<InvalidOperationException>(() => nav.FindChild("missing"));
    }

    [Fact]
    public void FindChild_reports_ambiguous_names()
    {
        var (nav, _, _) = Create();
        nav.Current.Add(new Paragraph("one"));
        nav.Current.Add(new Paragraph("two"));

        Assert.Throws<InvalidOperationException>(() => nav.FindChild("paragraph"));
    }

    [Fact]
    public void RemoveCurrent_removes_the_container_and_goes_up()
    {
        var (nav, _, _) = Create();
        nav.Go("Intro");

        nav.RemoveCurrent();

        Assert.Equal("/", nav.Path);
        Assert.Empty(nav.Root.Children);
        Assert.Throws<InvalidOperationException>(() => nav.RemoveCurrent());
    }

    [Fact]
    public void Replace_swaps_the_whole_document()
    {
        var (nav, _, _) = Create();
        nav.Go("Intro");
        var other = new Text();

        nav.Replace(other);

        Assert.Same(other, nav.Root);
        Assert.Same(other, nav.Current);
        Assert.Throws<ArgumentNullException>(() => nav.Replace(null!));
    }
}