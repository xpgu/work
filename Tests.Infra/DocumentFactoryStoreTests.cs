using Core.Text;
using Infra.Data;
using Xunit;

namespace InfraTests;

public class DocumentFactoryStoreTests
{
    private static Text Sample(ITextFactory? factory = null)
        => new TextBuilder(factory)
            .AddHeading("Intro")
            .AddParagraph("Hello")
            .AddHeading("Details", 2)
            .AddLink("Site", "https://example.com")
            .Build();

    [Fact]
    public void Document_is_loaded_into_the_chosen_family()
    {
        using var file = new TempFile();
        new JsonDocumentStore().Save(Sample(), file.FullPath);

        var loaded = new JsonDocumentStore(HtmlTextFactory.Instance).Load(file.FullPath);

        Assert.IsType<HtmlText>(loaded);
        var intro = Assert.IsType<HtmlHeading>(Assert.Single(loaded.Children));
        Assert.IsType<HtmlParagraph>(intro.Children[0]);
        var details = Assert.IsType<HtmlHeading>(intro.Children[1]);
        Assert.IsType<HtmlLink>(Assert.Single(details.Children));
        Assert.Equal("<h1>Intro</h1>", intro.Render());
    }

    [Fact]
    public void Default_store_loads_plain_elements()
    {
        using var file = new TempFile();
        new JsonDocumentStore().Save(Sample(), file.FullPath);

        var loaded = new JsonDocumentStore().Load(file.FullPath);

        Assert.IsType<Text>(loaded);
        Assert.IsType<Heading>(Assert.Single(loaded.Children));
    }

    [Fact]
    public void Both_families_are_saved_to_the_same_file_content()
    {
        using var plainFile = new TempFile();
        using var htmlFile = new TempFile();
        var store = new JsonDocumentStore();

        store.Save(Sample(), plainFile.FullPath);
        store.Save(Sample(HtmlTextFactory.Instance), htmlFile.FullPath);

        Assert.Equal(File.ReadAllText(plainFile.FullPath), File.ReadAllText(htmlFile.FullPath));
    }

    [Fact]
    public void Html_document_survives_a_round_trip_through_a_file()
    {
        using var file = new TempFile();
        var store = new JsonDocumentStore(HtmlTextFactory.Instance);
        var original = Sample(HtmlTextFactory.Instance);

        store.Save(original, file.FullPath);
        var loaded = store.Load(file.FullPath);

        Assert.NotSame(original, loaded);
        Assert.Equal(original.ToString(), loaded.ToString());
    }
}