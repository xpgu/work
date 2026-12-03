using Core.Explorer;

namespace CoreTests;

public class FileViewerTests
{
    private static FileDocument Document(int lines)
        => new("/f.txt", Enumerable.Range(1, lines).Select(i => $"line {i}"));

    [Fact]
    public void CurrentPage_StartsWithTheFirstFifteenLines()
    {
        var viewer = new FileViewer(Document(40));

        var page = viewer.CurrentPage;

        Assert.Equal(15, page.Count);
        Assert.Equal(new NumberedLine(1, "line 1"), page[0]);
        Assert.Equal(new NumberedLine(15, "line 15"), page[14]);
        Assert.Equal(40, viewer.Total);
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void Next_MovesPageByPage_AndStopsAtTheLastOne()
    {
        var viewer = new FileViewer(Document(40));

        Assert.True(viewer.Next());
        Assert.Equal(16, viewer.FirstLine);

        Assert.True(viewer.Next());
        Assert.Equal(31, viewer.FirstLine);
        Assert.Equal(10, viewer.CurrentPage.Count);

        Assert.False(viewer.Next());
        Assert.Equal(31, viewer.FirstLine);
    }

    [Fact]
    public void Previous_AtTheStart_ReturnsFalse()
        => Assert.False(new FileViewer(Document(40)).Previous());

    [Fact]
    public void Previous_GoesBack()
    {
        var viewer = new FileViewer(Document(40));
        viewer.Next();

        Assert.True(viewer.Previous());
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void Bottom_ShowsTheLastPageSizeLines_AndTopReturns()
    {
        var viewer = new FileViewer(Document(40));

        viewer.Bottom();
        Assert.Equal(26, viewer.FirstLine);
        Assert.Equal(15, viewer.CurrentPage.Count);
        Assert.False(viewer.Next());

        viewer.Top();
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void Bottom_OfAShortFile_StartsAtTheFirstLine()
    {
        var viewer = new FileViewer(Document(5));

        viewer.Bottom();

        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void GoTo_StartsThePageAtTheLine()
    {
        var viewer = new FileViewer(Document(40));

        Assert.True(viewer.GoTo(20));

        Assert.Equal(20, viewer.FirstLine);
        Assert.Equal("line 20", viewer.CurrentPage[0].Text);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(41)]
    public void GoTo_OutsideTheFile_ReturnsFalse(int line)
    {
        var viewer = new FileViewer(Document(40));

        Assert.False(viewer.GoTo(line));
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void GoTo_TheLastLine_Works()
        => Assert.True(new FileViewer(Document(40)).GoTo(40));

    [Fact]
    public void Find_IgnoresTheCase_AndContinuesAfterTheLastMatch()
    {
        var doc = new FileDocument("/f.txt", new[] { "Alpha", "beta", "GAMMA", "beta" });
        var viewer = new FileViewer(doc);

        Assert.True(viewer.Find("BETA"));
        Assert.Equal(2, viewer.FirstLine);

        Assert.True(viewer.Find("beta"));
        Assert.Equal(4, viewer.FirstLine);

        Assert.False(viewer.Find("beta"));
        Assert.Equal(4, viewer.FirstLine);
    }

    [Fact]
    public void Find_StartsFromTheCurrentPosition()
    {
        var doc = new FileDocument("/f.txt", new[] { "beta", "x", "beta" });
        var viewer = new FileViewer(doc);
        viewer.GoTo(2);

        Assert.True(viewer.Find("beta"));

        Assert.Equal(3, viewer.FirstLine);
    }

    [Fact]
    public void Find_Missing_ReturnsFalseAndKeepsThePage()
    {
        var viewer = new FileViewer(Document(40));

        Assert.False(viewer.Find("zzz"));
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void Find_EmptyText_ReturnsFalse()
        => Assert.False(new FileViewer(Document(5)).Find(""));

    [Fact]
    public void EmptyFile_HasAnEmptyPage_AndNowhereToGo()
    {
        var viewer = new FileViewer(new FileDocument("/e.txt", Array.Empty<string>()));

        Assert.Empty(viewer.CurrentPage);
        Assert.False(viewer.Next());
        Assert.False(viewer.Previous());
        Assert.False(viewer.GoTo(1));
        Assert.False(viewer.Find("x"));
    }

    [Fact]
    public void ShorterDocument_PullsThePageBack()
    {
        var doc = Document(40);
        var viewer = new FileViewer(doc);
        viewer.Bottom();

        for (int i = 0; i < 30; i++) doc.Remove(doc.LineCount - 1);

        Assert.Equal(10, viewer.CurrentPage.Count);
        Assert.Equal(1, viewer.FirstLine);
    }

    [Fact]
    public void CustomPageSize_IsUsed()
    {
        var viewer = new FileViewer(Document(40), pageSize: 5);

        Assert.Equal(5, viewer.CurrentPage.Count);
        viewer.Next();
        Assert.Equal(6, viewer.FirstLine);
    }

    [Fact]
    public void PageSize_BelowOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new FileViewer(Document(3), pageSize: 0));
}