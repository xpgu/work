using Core.Explorer;
using Infra.FileSystem;

namespace InfraTests;

/// <summary>Tests of the real file system in a temporary folder that is deleted at the end of every test.</summary>
public sealed class DiskFileSystemTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly DiskFileSystem _fs = new();

    public DiskFileSystemTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "sub"));
        File.WriteAllLines(Path.Combine(_root, "a.txt"), new[] { "one", "two" });
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private string P(string name) => Path.Combine(_root, name);

    [Fact]
    public void List_ReturnsFoldersAndFilesWithSizes()
    {
        var entries = _fs.List(_root);

        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, e => e.Name == "sub" && e.IsDirectory);
        var file = Assert.Single(entries, e => !e.IsDirectory);
        Assert.Equal("a.txt", file.Name);
        Assert.Equal(P("a.txt"), file.FullPath);
        Assert.Equal(new FileInfo(P("a.txt")).Length, file.Size);
    }

    [Fact]
    public void List_MissingDirectory_Throws()
        => Assert.Throws<FileSystemException>(() => _fs.List(P("nowhere")));

    [Fact]
    public void ExistenceChecks_DistinguishFilesAndDirectories()
    {
        Assert.True(_fs.DirectoryExists(P("sub")));
        Assert.False(_fs.DirectoryExists(P("a.txt")));
        Assert.True(_fs.FileExists(P("a.txt")));
        Assert.False(_fs.FileExists(P("sub")));
    }

    [Fact]
    public void ReadLines_ReturnsTheLines()
        => Assert.Equal(new[] { "one", "two" }, _fs.ReadLines(P("a.txt")));

    [Fact]
    public void ReadLines_MissingFile_Throws()
        => Assert.Throws<FileSystemException>(() => _fs.ReadLines(P("none.txt")));

    [Fact]
    public void ReadLines_OfADirectory_Throws()
        => Assert.Throws<FileSystemException>(() => _fs.ReadLines(P("sub")));

    [Fact]
    public void GetSize_ReturnsTheLengthOfTheFile()
        => Assert.Equal(new FileInfo(P("a.txt")).Length, _fs.GetSize(P("a.txt")));

    [Fact]
    public void GetSize_MissingFile_Throws()
        => Assert.Throws<FileSystemException>(() => _fs.GetSize(P("none.txt")));

    [Fact]
    public void WriteLines_ReplacesTheContentOfTheFile()
    {
        _fs.WriteLines(P("a.txt"), new[] { "new" });

        Assert.Equal(new[] { "new" }, File.ReadAllLines(P("a.txt")));
    }

    [Fact]
    public void WriteLines_CreatesANewFile()
    {
        _fs.WriteLines(P("b.txt"), new[] { "x", "y" });

        Assert.Equal(new[] { "x", "y" }, File.ReadAllLines(P("b.txt")));
    }

    [Fact]
    public void WriteLines_MissingDirectory_Throws()
        => Assert.Throws<FileSystemException>(() => _fs.WriteLines(P(Path.Combine("nowhere", "b.txt")), new[] { "x" }));

    [Fact]
    public void Resolve_JoinsRelativePaths()
        => Assert.Equal(P("sub"), _fs.Resolve(_root, "sub"));

    [Fact]
    public void Resolve_UnderstandsDoubleDot()
        => Assert.Equal(_root, _fs.Resolve(P("sub"), ".."));

    [Fact]
    public void Resolve_AbsolutePathIgnoresTheBase()
        => Assert.Equal(P("sub"), _fs.Resolve(P("a-folder"), P("sub")));

    [Fact]
    public void GetParent_ReturnsTheParentFolder()
        => Assert.Equal(_root, _fs.GetParent(P("sub")));

    [Fact]
    public void GetParent_OfTheRootOfTheDrive_IsNull()
        => Assert.Null(_fs.GetParent(Path.GetPathRoot(_root)!));
}