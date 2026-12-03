using Core.Explorer;

namespace CoreTests;

public class FileDocumentTests
{
    private static FileDocument Create() => new("/a.txt", new[] { "one", "two", "three" });

    [Fact]
    public void NewDocument_HasTheLinesAndIsNotModified()
    {
        var doc = Create();

        Assert.Equal(new[] { "one", "two", "three" }, doc.Lines);
        Assert.Equal(3, doc.LineCount);
        Assert.False(doc.IsModified);
        Assert.Equal("a.txt", doc.FileName);
    }

    [Fact]
    public void Append_AddsALineAtTheEnd()
    {
        var doc = Create();
        doc.Append("four");
        Assert.Equal(new[] { "one", "two", "three", "four" }, doc.Lines);
    }

    [Fact]
    public void Append_EmptyLine_IsAllowed()
    {
        var doc = Create();
        doc.Append("");
        Assert.Equal(4, doc.LineCount);
        Assert.Equal("", doc.Lines[3]);
    }

    [Fact]
    public void Insert_PutsTheLineAtTheIndex()
    {
        var doc = Create();
        doc.Insert(1, "new");
        Assert.Equal(new[] { "one", "new", "two", "three" }, doc.Lines);
    }

    [Fact]
    public void Insert_AtLineCount_AppendsTheLine()
    {
        var doc = Create();
        doc.Insert(3, "end");
        Assert.Equal("end", doc.Lines[3]);
    }

    [Fact]
    public void Insert_AfterTheEnd_Throws()
        => Assert.Throws<InvalidOperationException>(() => Create().Insert(4, "x"));

    [Fact]
    public void Replace_ChangesOnlyThatLine()
    {
        var doc = Create();
        doc.Replace(2, "THREE");
        Assert.Equal(new[] { "one", "two", "THREE" }, doc.Lines);
    }

    [Fact]
    public void Remove_DeletesTheLine()
    {
        var doc = Create();
        doc.Remove(0);
        Assert.Equal(new[] { "two", "three" }, doc.Lines);
    }

    [Fact]
    public void Remove_WithWrongIndex_Throws()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Create().Remove(98));
        Assert.Equal("Line 99 does not exist (the file has 3 lines).", ex.Message);
    }

    [Fact]
    public void Replace_WithNegativeIndex_Throws()
        => Assert.Throws<InvalidOperationException>(() => Create().Replace(-1, "x"));

    [Fact]
    public void EmptyDocument_HasNoLinesToRemove()
    {
        var doc = new FileDocument("/e.txt", Array.Empty<string>());

        Assert.Equal(0, doc.LineCount);
        Assert.Throws<InvalidOperationException>(() => doc.Remove(0));
    }

    [Fact]
    public void Undo_ThenRedo_RestoresTheEdit()
    {
        var doc = Create();
        doc.Append("four");

        doc.Undo();
        Assert.Equal(3, doc.LineCount);

        doc.Redo();
        Assert.Equal(4, doc.LineCount);
    }

    [Fact]
    public void Undo_SeveralTimes_GoesBackStepByStep()
    {
        var doc = Create();
        doc.Append("a");
        doc.Append("b");

        doc.Undo();
        doc.Undo();

        Assert.Equal(3, doc.LineCount);
        Assert.False(doc.CanUndo);

        doc.Redo();
        doc.Redo();

        Assert.Equal(new[] { "one", "two", "three", "a", "b" }, doc.Lines);
    }

    [Fact]
    public void Undo_RestoresTheOldTextOfAReplacedLine()
    {
        var doc = Create();
        doc.Replace(0, "ONE");

        doc.Undo();

        Assert.Equal("one", doc.Lines[0]);
    }

    [Fact]
    public void NewEdit_ClearsRedo()
    {
        var doc = Create();
        doc.Append("four");
        doc.Undo();
        Assert.True(doc.CanRedo);

        doc.Append("other");

        Assert.False(doc.CanRedo);
    }

    [Fact]
    public void Undo_WithoutHistory_Throws()
        => Assert.Throws<InvalidOperationException>(() => Create().Undo());

    [Fact]
    public void Redo_WithoutHistory_Throws()
        => Assert.Throws<InvalidOperationException>(() => Create().Redo());

    [Fact]
    public void IsModified_TrueAfterAnEdit_FalseAfterMarkSaved()
    {
        var doc = Create();
        doc.Append("four");
        Assert.True(doc.IsModified);

        doc.MarkSaved();

        Assert.False(doc.IsModified);
    }

    [Fact]
    public void IsModified_FalseAfterUndoToTheSavedState()
    {
        var doc = Create();
        doc.Append("four");

        doc.Undo();

        Assert.False(doc.IsModified);
    }

    [Fact]
    public void Revert_ReturnsToTheSavedContent()
    {
        var doc = Create();
        doc.Append("four");

        doc.Revert();

        Assert.Equal(new[] { "one", "two", "three" }, doc.Lines);
        Assert.False(doc.CanUndo);
        Assert.False(doc.CanRedo);
        Assert.False(doc.IsModified);
    }

    [Fact]
    public void Revert_GoesBackToTheLastSavedContent_NotTheOriginal()
    {
        var doc = Create();
        doc.Append("four");
        doc.MarkSaved();
        doc.Append("five");

        doc.Revert();

        Assert.Equal(new[] { "one", "two", "three", "four" }, doc.Lines);
    }
}