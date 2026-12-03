using Core.Text;
using Infra.Data;
using Xunit;

namespace InfraTests;

public class JsonDocumentStoreTests
{
    private static Text BuildSample() => new TextBuilder()
        .AddHeading("Intro")
        .AddParagraph("Hello")
        .AddHeading("Details", 2)
        .AddLink("Site", "https://example.com")
        .AddImage("Logo", "logo.png")
        .Build();

    [Fact]
    public void Saved_document_can_be_loaded_back()
    {
        var original = BuildSample();
        using var file = new TempFile();
        var store = new JsonDocumentStore();

        store.Save(original, file.FullPath);
        var loaded = store.Load(file.FullPath);

        Assert.NotSame(original, loaded);
        Assert.Equal(original.ToString(), loaded.ToString());
    }

    [Fact]
    public void Structure_and_element_types_are_kept()
    {
        using var file = new TempFile();
        var store = new JsonDocumentStore();

        store.Save(BuildSample(), file.FullPath);
        var loaded = store.Load(file.FullPath);

        var intro = Assert.IsType<Heading>(Assert.Single(loaded.Children));
        Assert.Equal(1, intro.Level);
        Assert.Equal(2, intro.Children.Count);
        Assert.IsType<Paragraph>(intro.Children[0]);

        var details = Assert.IsType<Heading>(intro.Children[1]);
        Assert.Equal(2, details.Level);
        Assert.Equal("https://example.com", Assert.IsType<Link>(details.Children[0]).Url);
        Assert.Equal("logo.png", Assert.IsType<Image>(details.Children[1]).Path);
    }

    [Fact]
    public void Empty_document_round_trip()
    {
        using var file = new TempFile();
        var store = new JsonDocumentStore();

        store.Save(new Text(), file.FullPath);

        Assert.Empty(store.Load(file.FullPath).Children);
    }

    [Fact]
    public void Unknown_element_type_is_rejected()
    {
        using var file = new TempFile();
        File.WriteAllText(file.FullPath, "{\"Elements\":[{\"Type\":\"banana\"}]}");

        Assert.Throws<InvalidOperationException>(() => new JsonDocumentStore().Load(file.FullPath));
    }

    [Fact]
    public void Loading_a_missing_file_gives_a_clear_error()
    {
        using var file = new TempFile();

        var error = Assert.Throws<InvalidOperationException>(() => new JsonDocumentStore().Load(file.FullPath));

        Assert.Contains("Cannot load", error.Message);
    }

    [Fact]
    public void Loading_broken_json_gives_a_clear_error()
    {
        using var file = new TempFile();
        File.WriteAllText(file.FullPath, "[[[");

        Assert.Throws<InvalidOperationException>(() => new JsonDocumentStore().Load(file.FullPath));
    }

    [Fact]
    public void Saving_to_a_missing_folder_gives_a_clear_error()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "doc.json");

        Assert.Throws<InvalidOperationException>(() => new JsonDocumentStore().Save(new Text(), path));
    }
}