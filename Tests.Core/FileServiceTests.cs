using Core.Explorer;

namespace CoreTests;

public class FileServiceTests
{
    private static MemoryFileSystem CreateFileSystem()
    {
        var fs = new MemoryFileSystem();
        fs.AddFile("/home/a.txt", "one", "two");
        fs.AddFile("/home/binary.bin", "ab\0cd");
        fs.AddFile("/home/big.txt", new string('a', 1024 * 1024 + 1));
        return fs;
    }

    [Fact]
    public void Open_ReadsTheLinesOfTheFile()
    {
        var doc = new FileService(CreateFileSystem()).Open("/home/a.txt");

        Assert.Equal(new[] { "one", "two" }, doc.Lines);
        Assert.Equal("/home/a.txt", doc.FilePath);
        Assert.False(doc.IsModified);
    }

    [Fact]
    public void Open_MissingFile_Throws()
    {
        var ex = Assert.Throws<FileSystemException>(() => new FileService(CreateFileSystem()).Open("/home/none.txt"));

        Assert.Contains("not found", ex.Message);
    }

    [Fact]
    public void Open_BinaryFile_Throws()
    {
        var ex = Assert.Throws<FileSystemException>(() => new FileService(CreateFileSystem()).Open("/home/binary.bin"));

        Assert.Contains("Binary", ex.Message);
    }

    [Fact]
    public void Open_FileBiggerThanOneMegabyte_Throws()
    {
        var ex = Assert.Throws<FileSystemException>(() => new FileService(CreateFileSystem()).Open("/home/big.txt"));

        Assert.Contains("too large", ex.Message);
    }

    [Fact]
    public void Save_WritesTheLinesAndMarksTheDocumentSaved()
    {
        var fs = CreateFileSystem();
        var service = new FileService(fs);
        var doc = service.Open("/home/a.txt");
        doc.Append("three");
        Assert.True(doc.IsModified);

        service.Save(doc);

        Assert.Equal(new[] { "one", "two", "three" }, fs.ReadLines("/home/a.txt"));
        Assert.False(doc.IsModified);
    }
}