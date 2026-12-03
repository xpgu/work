using Core.Explorer;

namespace CoreTests;

public class MemoryFileSystemTests
{
    private static MemoryFileSystem Create()
    {
        var fs = new MemoryFileSystem();
        fs.AddDirectory("/docs");
        fs.AddFile("/docs/a.txt", "one", "two");
        fs.AddFile("/readme.txt", "hello");
        return fs;
    }

    [Fact]
    public void List_ReturnsDirectoriesAndFilesOfTheDirectory()
    {
        var entries = Create().List("/");

        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, e => e.Name == "docs" && e.IsDirectory && e.FullPath == "/docs");
        Assert.Contains(entries, e => e.Name == "readme.txt" && !e.IsDirectory && e.FullPath == "/readme.txt");
    }

    [Fact]
    public void List_DoesNotReturnNestedEntries()
        => Assert.DoesNotContain(Create().List("/"), e => e.Name == "a.txt");

    [Fact]
    public void List_MissingDirectory_Throws()
        => Assert.Throws<FileSystemException>(() => Create().List("/nowhere"));

    [Fact]
    public void AddFile_CreatesMissingDirectories()
    {
        var fs = new MemoryFileSystem();

        fs.AddFile("/a/b/c.txt", "x");

        Assert.True(fs.DirectoryExists("/a/b"));
        Assert.True(fs.FileExists("/a/b/c.txt"));
    }

    [Fact]
    public void ReadLines_ReturnsTheLinesOfTheFile()
        => Assert.Equal(new[] { "one", "two" }, Create().ReadLines("/docs/a.txt"));

    [Fact]
    public void ReadLines_MissingFile_Throws()
        => Assert.Throws<FileSystemException>(() => Create().ReadLines("/docs/missing.txt"));

    [Fact]
    public void ReadLines_Directory_Throws()
        => Assert.Throws<FileSystemException>(() => Create().ReadLines("/docs"));

    [Fact]
    public void WriteLines_ReplacesTheContent()
    {
        var fs = Create();

        fs.WriteLines("/docs/a.txt", new[] { "new" });

        Assert.Equal(new[] { "new" }, fs.ReadLines("/docs/a.txt"));
    }

    [Fact]
    public void WriteLines_CreatesANewFileInAnExistingDirectory()
    {
        var fs = Create();

        fs.WriteLines("/docs/b.txt", new[] { "x" });

        Assert.True(fs.FileExists("/docs/b.txt"));
    }

    [Fact]
    public void WriteLines_MissingDirectory_Throws()
        => Assert.Throws<FileSystemException>(() => Create().WriteLines("/nowhere/b.txt", new[] { "x" }));

    [Fact]
    public void WriteLines_ToADirectory_Throws()
        => Assert.Throws<FileSystemException>(() => Create().WriteLines("/docs", new[] { "x" }));

    [Fact]
    public void ExistenceChecks_DistinguishFilesAndDirectories()
    {
        var fs = Create();

        Assert.True(fs.DirectoryExists("/docs"));
        Assert.False(fs.DirectoryExists("/docs/a.txt"));
        Assert.True(fs.FileExists("/docs/a.txt"));
        Assert.False(fs.FileExists("/docs"));
    }

    [Fact]
    public void GetSize_IsTheNumberOfBytesOfTheText()
        => Assert.Equal(7, Create().GetSize("/docs/a.txt"));   // "one\ntwo"

    [Fact]
    public void GetSize_MissingFile_Throws()
        => Assert.Throws<FileSystemException>(() => Create().GetSize("/nope.txt"));

    [Theory]
    [InlineData("/a/b", "c.txt", "/a/b/c.txt")]
    [InlineData("/a/b", "..", "/a")]
    [InlineData("/a/b", "../c", "/a/c")]
    [InlineData("/a/b", "/x", "/x")]
    [InlineData("/a/b", ".", "/a/b")]
    [InlineData("/a/b/", "./c", "/a/b/c")]
    [InlineData("/", "..", "/")]
    [InlineData("/a", "../../..", "/")]
    public void Resolve_HandlesRelativeAndAbsolutePaths(string baseDirectory, string path, string expected)
        => Assert.Equal(expected, new MemoryFileSystem().Resolve(baseDirectory, path));

    [Theory]
    [InlineData("/a/b", "/a")]
    [InlineData("/a", "/")]
    public void GetParent_ReturnsTheParent(string path, string expected)
        => Assert.Equal(expected, new MemoryFileSystem().GetParent(path));

    [Fact]
    public void GetParent_OfTheRoot_IsNull()
        => Assert.Null(new MemoryFileSystem().GetParent("/"));
}