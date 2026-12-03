using Core.Explorer;

namespace CoreTests;

public class DirectoryBrowserTests
{
    private static MemoryFileSystem CreateFileSystem()
    {
        var fs = new MemoryFileSystem();
        fs.AddDirectory("/home/beta");
        fs.AddDirectory("/home/alpha");
        fs.AddFile("/home/Z.txt", "z");
        fs.AddFile("/home/a.txt", "a");
        return fs;
    }

    [Fact]
    public void Entries_FoldersFirstThenFilesEachByName()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        Assert.Equal(new[] { "alpha", "beta", "a.txt", "Z.txt" }, browser.Entries.Select(e => e.Name));
    }

    [Fact]
    public void Constructor_MissingStartDirectory_Throws()
        => Assert.Throws<FileSystemException>(() => new DirectoryBrowser(CreateFileSystem(), "/nowhere"));

    [Fact]
    public void ChangeTo_ExistingFolder_ChangesThePath()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        browser.ChangeTo("alpha");

        Assert.Equal("/home/alpha", browser.CurrentPath);
    }

    [Fact]
    public void ChangeTo_AbsolutePath_Works()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        browser.ChangeTo("/home/beta");

        Assert.Equal("/home/beta", browser.CurrentPath);
    }

    [Fact]
    public void ChangeTo_DoubleDot_GoesUp()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home/alpha");

        browser.ChangeTo("..");

        Assert.Equal("/home", browser.CurrentPath);
    }

    [Fact]
    public void ChangeTo_DoubleDotAtTheRoot_StaysAtTheRoot()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/");

        browser.ChangeTo("..");

        Assert.Equal("/", browser.CurrentPath);
    }

    [Fact]
    public void ChangeTo_MissingFolder_ThrowsAndKeepsThePath()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        var ex = Assert.Throws<FileSystemException>(() => browser.ChangeTo("nowhere"));

        Assert.Equal("Directory not found: nowhere", ex.Message);
        Assert.Equal("/home", browser.CurrentPath);
    }

    [Fact]
    public void ChangeTo_AFile_Throws()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        Assert.Throws<FileSystemException>(() => browser.ChangeTo("a.txt"));
    }

    [Fact]
    public void ResolveFile_ReturnsTheAbsolutePath()
        => Assert.Equal("/home/a.txt", new DirectoryBrowser(CreateFileSystem(), "/home").ResolveFile("a.txt"));

    [Fact]
    public void ResolveFile_Folder_Throws()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        var ex = Assert.Throws<FileSystemException>(() => browser.ResolveFile("alpha"));

        Assert.Equal("Not a file: alpha", ex.Message);
    }

    [Fact]
    public void ResolveFile_Missing_Throws()
    {
        var browser = new DirectoryBrowser(CreateFileSystem(), "/home");

        var ex = Assert.Throws<FileSystemException>(() => browser.ResolveFile("none.txt"));

        Assert.Equal("File not found: none.txt", ex.Message);
    }
}