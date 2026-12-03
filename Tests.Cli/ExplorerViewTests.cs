using Cli.Presenter;
using Core.Explorer;

namespace CliTests;

public class ExplorerViewTests
{
    [Fact]
    public void ShowDirectory_PrintsThePathFoldersAndFilesWithSizes()
    {
        var terminal = new FakeTerminal();
        var entries = new[]
        {
            new FileEntry("sub", "/h/sub", true, 0),
            new FileEntry("a.txt", "/h/a.txt", false, 123),
        };

        new ExplorerView(terminal).ShowDirectory("/h", entries);

        Assert.Equal(new[] { "/h", "[dir]  sub/", "       a.txt  (123 bytes)" }, terminal.Output);
    }

    [Fact]
    public void ShowDirectory_EmptyDirectory_SaysSo()
    {
        var terminal = new FakeTerminal();

        new ExplorerView(terminal).ShowDirectory("/h", Array.Empty<FileEntry>());

        Assert.Equal(new[] { "/h", "(empty directory)" }, terminal.Output);
    }

    [Fact]
    public void ShowPage_PrintsTheHeaderAndNumberedLines()
    {
        var terminal = new FakeTerminal();
        var page = new[] { new NumberedLine(1, "x"), new NumberedLine(2, "y") };

        new ExplorerView(terminal).ShowPage("f.txt", page, 40, 1);

        Assert.Equal(new[] { "f.txt: lines 1-2 of 40", "   1 | x", "   2 | y" }, terminal.Output);
    }

    [Fact]
    public void ShowPage_HeaderFollowsTheFirstLine()
    {
        var terminal = new FakeTerminal();
        var page = new[] { new NumberedLine(16, "p"), new NumberedLine(17, "q") };

        new ExplorerView(terminal).ShowPage("f.txt", page, 17, 16);

        Assert.Equal("f.txt: lines 16-17 of 17", terminal.Output[0]);
        Assert.Equal("  16 | p", terminal.Output[1]);
    }

    [Fact]
    public void ShowPage_EmptyFile_SaysSo()
    {
        var terminal = new FakeTerminal();

        new ExplorerView(terminal).ShowPage("f.txt", Array.Empty<NumberedLine>(), 0, 1);

        Assert.Equal("(empty file)", Assert.Single(terminal.Output));
    }

    [Fact]
    public void ShowLines_NumbersEveryLine()
    {
        var terminal = new FakeTerminal();

        new ExplorerView(terminal).ShowLines(new[] { "a", "b" });

        Assert.Equal(new[] { "   1 | a", "   2 | b" }, terminal.Output);
    }

    [Fact]
    public void ShowLines_NoLines_SaysEmptyFile()
    {
        var terminal = new FakeTerminal();

        new ExplorerView(terminal).ShowLines(Array.Empty<string>());

        Assert.Equal("(empty file)", Assert.Single(terminal.Output));
    }
}