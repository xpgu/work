namespace CliTests;

/// <summary>Scenarios along the lines of the state diagram: Directory, View, Edit and the transitions between them.</summary>
public class ExplorerStateTests
{
    private static ExplorerSession Run(params string[] input)
        => ExplorerSession.Run(ExplorerFiles.Create(), input);

    // ----- start -----

    [Fact]
    public void Start_ShowsTheDirectoryAndThePathPrompt()
    {
        var session = Run();

        Assert.Equal("Type 'help' for the commands of the current mode.", session.Output[0]);
        Assert.Equal("/home", session.Output[1]);
        Assert.Equal("[dir]  sub/", session.Output[2]);
        Assert.Equal("/home> ", Assert.Single(session.Prompts));
    }

    // ----- Directory -> Directory -----

    [Fact]
    public void Cd_ChangesThePathAndShowsTheNewContent()
    {
        var session = Run("cd sub");

        Assert.Contains("/home/sub", session.Output);
        Assert.Contains("       inner.txt  (5 bytes)", session.Output);
        Assert.Equal(new[] { "/home> ", "/home/sub> " }, session.Prompts);
    }

    [Fact]
    public void Cd_DoubleDot_GoesUp()
    {
        var session = Run("cd sub", "cd ..");

        Assert.Equal("/home> ", session.Prompts[2]);
    }

    [Fact]
    public void Cd_MissingFolder_IsAnErrorAndTheStateStays()
    {
        var session = Run("cd nowhere");

        Assert.Contains("Error: Directory not found: nowhere", session.Output);
        Assert.Equal("/home> ", session.Prompts[1]);
    }

    [Fact]
    public void Cd_WithoutArgument_IsAnError()
    {
        var session = Run("cd");

        Assert.Contains("Error: Missing argument: path.", session.Output);
    }

    [Fact]
    public void Ls_ShowsTheContentAgain()
    {
        var session = Run("ls");

        Assert.Equal(2, session.Output.Count(l => l == "/home"));
    }

    // ----- Directory -> View -----

    [Fact]
    public void Open_ShowsTheFirstPageAndSwitchesThePrompt()
    {
        var session = Run("open a.txt");

        Assert.Contains("a.txt: lines 1-15 of 20", session.Output);
        Assert.Contains("   1 | line 1", session.Output);
        Assert.Contains("  15 | line 15", session.Output);
        Assert.DoesNotContain("  16 | line 16", session.Output);
        Assert.Equal("view a.txt> ", session.Prompts[1]);
        Assert.NotNull(session.Context.Document);
    }

    [Fact]
    public void Open_AFolder_IsAnErrorAndTheStateStays()
    {
        var session = Run("open sub");

        Assert.Contains("Error: Not a file: sub", session.Output);
        Assert.Equal("/home> ", session.Prompts[1]);
    }

    [Fact]
    public void Open_MissingFile_IsAnErrorAndTheStateStays()
    {
        var session = Run("open missing.txt");

        Assert.Contains("Error: File not found: missing.txt", session.Output);
        Assert.Equal("/home> ", session.Prompts[1]);
        Assert.Null(session.Context.Document);
    }

    [Fact]
    public void Open_BinaryFile_IsAnErrorAndTheStateStays()
    {
        var fs = ExplorerFiles.Create();
        fs.AddFile("/home/data.bin", "a\0b");

        var session = ExplorerSession.Run(fs, "open data.bin");

        Assert.Contains(session.Output, l => l.StartsWith("Error: Binary file"));
        Assert.Equal("/home> ", session.Prompts[1]);
    }

    // ----- View -> View -----

    [Fact]
    public void Next_ShowsTheNextPage_AndTheLastPageIsTheBorder()
    {
        var session = Run("open a.txt", "next", "next");

        Assert.Contains("a.txt: lines 16-20 of 20", session.Output);
        Assert.Contains("  16 | line 16", session.Output);
        Assert.Contains("Already at the last page.", session.Output);
    }

    [Fact]
    public void Prev_AtTheFirstPage_IsTheBorder()
    {
        var session = Run("open a.txt", "prev");

        Assert.Contains("Already at the first page.", session.Output);
    }

    [Fact]
    public void Prev_GoesBackToTheFirstPage()
    {
        var session = Run("open a.txt", "next", "prev");

        Assert.Equal(2, session.Output.Count(l => l == "a.txt: lines 1-15 of 20"));
    }

    [Fact]
    public void Top_AndBottom_JumpToTheEnds()
    {
        var session = Run("open a.txt", "bottom", "top");

        Assert.Contains("a.txt: lines 6-20 of 20", session.Output);
        Assert.Equal(2, session.Output.Count(l => l == "a.txt: lines 1-15 of 20"));
    }

    [Fact]
    public void Goto_StartsThePageAtTheLine()
    {
        var session = Run("open a.txt", "goto 10");

        Assert.Contains("a.txt: lines 10-20 of 20", session.Output);
    }

    [Fact]
    public void Goto_MissingLine_IsAnError()
    {
        var session = Run("open a.txt", "goto 99");

        Assert.Contains("Error: Line 99 does not exist (the file has 20 lines).", session.Output);
    }

    [Fact]
    public void Goto_NotANumber_IsAnError()
    {
        var session = Run("open a.txt", "goto abc");

        Assert.Contains(session.Output, l => l.StartsWith("Error: Number expected"));
    }

    [Fact]
    public void Find_JumpsToTheLine_IgnoringTheCase()
    {
        var session = Run("open a.txt", "find LINE 18");

        Assert.Contains("a.txt: lines 18-20 of 20", session.Output);
    }

    [Fact]
    public void Find_NothingFound_IsReported()
    {
        var session = Run("open a.txt", "find zzz");

        Assert.Contains("Not found: zzz.", session.Output);
    }

    [Fact]
    public void Page_ShowsTheCurrentPageAgain()
    {
        var session = Run("open a.txt", "page");

        Assert.Equal(2, session.Output.Count(l => l == "a.txt: lines 1-15 of 20"));
    }

    [Fact]
    public void Info_ShowsLinesWordsAndModified()
    {
        var session = Run("open short.txt", "info");

        Assert.Contains("Lines: 2", session.Output);
        Assert.Contains("Words: 3", session.Output);
        Assert.Contains("Modified: no", session.Output);
    }

    // ----- View -> Edit -> View -----

    [Fact]
    public void Edit_SwitchesToTheEditPrompt_AndDoneReturnsToView()
    {
        var session = Run("open short.txt", "edit", "done");

        Assert.Equal(
            new[] { "/home> ", "view short.txt> ", "edit short.txt> ", "view short.txt> " },
            session.Prompts);
        Assert.Contains("Edit mode: type 'help' for commands.", session.Output);
        Assert.Contains("   1 | alpha beta", session.Output);
    }

    [Fact]
    public void Done_WithoutChanges_DoesNotAsk()
    {
        var session = Run("open short.txt", "edit", "done");

        Assert.DoesNotContain("Save changes? (y/n): ", session.Prompts);
    }

    // ----- Edit -----

    [Fact]
    public void Append_WithoutText_StartsTheInputDialog()
    {
        var session = Run("open short.txt", "edit", "append", "new one", "new two", "", "show");

        Assert.Contains("+ ", session.Prompts);
        Assert.Contains("Appended 2 line(s).", session.Output);
        Assert.Contains("   3 | new one", session.Output);
        Assert.Contains("   4 | new two", session.Output);
    }

    [Fact]
    public void Append_WithText_AddsOneLine()
    {
        var session = Run("open short.txt", "edit", "append hello world", "show");

        Assert.Contains("   3 | hello world", session.Output);
    }

    [Fact]
    public void Insert_PutsTheLineBeforeTheGivenOne()
    {
        var session = Run("open short.txt", "edit", "insert 1 first", "show");

        Assert.Contains("   1 | first", session.Output);
        Assert.Contains("   2 | alpha beta", session.Output);
    }

    [Fact]
    public void Set_ReplacesTheLine()
    {
        var session = Run("open short.txt", "edit", "set 2 GAMMA", "show");

        Assert.Contains("   2 | GAMMA", session.Output);
    }

    [Fact]
    public void Del_RemovesTheLine()
    {
        var session = Run("open short.txt", "edit", "del 1", "show");

        Assert.Contains("   1 | gamma", session.Output);
    }

    [Theory]
    [InlineData("del 99", "Error: Line 99 does not exist (the file has 2 lines).")]
    [InlineData("set 0 x", "Error: Line 0 does not exist (the file has 2 lines).")]
    [InlineData("insert 4 x", "Error: Line 4 does not exist (the file has 2 lines).")]
    public void WrongLineNumbers_AreErrors(string command, string expected)
    {
        var session = Run("open short.txt", "edit", command);

        Assert.Contains(expected, session.Output);
    }

    [Fact]
    public void Set_WithoutText_IsAnError()
    {
        var session = Run("open short.txt", "edit", "set 1");

        Assert.Contains("Error: Missing argument: text.", session.Output);
    }

    [Fact]
    public void Undo_CancelsTheChange()
    {
        var session = Run("open short.txt", "edit", "append x", "undo", "show");

        Assert.Contains("Undone.", session.Output);
        Assert.DoesNotContain("   3 | x", session.Output);
    }

    [Fact]
    public void Redo_RepeatsTheCancelledChange()
    {
        var session = Run("open short.txt", "edit", "append x", "undo", "redo", "show");

        Assert.Contains("Redone.", session.Output);
        Assert.Contains("   3 | x", session.Output);
    }

    [Fact]
    public void Undo_WithNothingToUndo_IsAnError()
    {
        var session = Run("open short.txt", "edit", "undo");

        Assert.Contains("Error: Nothing to undo.", session.Output);
    }

    [Fact]
    public void Save_WritesTheFile()
    {
        var fs = ExplorerFiles.Create();

        var session = ExplorerSession.Run(fs, "open short.txt", "edit", "append saved line", "save");

        Assert.Contains("Saved short.txt.", session.Output);
        Assert.Equal(new[] { "alpha beta", "gamma", "saved line" }, fs.ReadLines("/home/short.txt"));
    }

    [Fact]
    public void Edits_AreNotWrittenBeforeSave()
    {
        var fs = ExplorerFiles.Create();

        ExplorerSession.Run(fs, "open short.txt", "edit", "append x");

        Assert.Equal(2, fs.ReadLines("/home/short.txt").Count);
    }

    // ----- unsaved changes -----

    [Fact]
    public void Prompt_ShowsAStarWhileThereAreUnsavedChanges()
    {
        var session = Run("open short.txt", "edit", "append x", "undo");

        Assert.Equal("edit short.txt> ", session.Prompts[2]);
        Assert.Equal("edit short.txt*> ", session.Prompts[3]);
        Assert.Equal("edit short.txt> ", session.Prompts[4]);
    }

    [Fact]
    public void Done_WithChanges_AsksAndYesSaves()
    {
        var fs = ExplorerFiles.Create();

        var session = ExplorerSession.Run(fs, "open short.txt", "edit", "append x", "done", "y");

        Assert.Contains("Save changes? (y/n): ", session.Prompts);
        Assert.Equal(new[] { "alpha beta", "gamma", "x" }, fs.ReadLines("/home/short.txt"));
        Assert.Equal("view short.txt> ", session.Prompts[^1]);
    }

    [Fact]
    public void Done_WithChanges_UpperCaseYesAlsoSaves()
    {
        var fs = ExplorerFiles.Create();

        ExplorerSession.Run(fs, "open short.txt", "edit", "append x", "done", "Y");

        Assert.Equal(3, fs.ReadLines("/home/short.txt").Count);
    }

    [Fact]
    public void Done_WithChanges_NoDiscardsThem()
    {
        var fs = ExplorerFiles.Create();

        var session = ExplorerSession.Run(fs, "open short.txt", "edit", "append x", "done", "n");

        Assert.Contains("Changes discarded.", session.Output);
        Assert.Equal(2, fs.ReadLines("/home/short.txt").Count);
        Assert.Equal("view short.txt> ", session.Prompts[^1]);
        Assert.False(session.Context.Document!.IsModified);
    }

    [Fact]
    public void Exit_InTheEditMode_WorksLikeDone()
    {
        var fs = ExplorerFiles.Create();

        var session = ExplorerSession.Run(fs, "open short.txt", "edit", "append x", "exit", "n");

        Assert.Contains("Changes discarded.", session.Output);
        Assert.Equal("view short.txt> ", session.Prompts[^1]);
    }

    // ----- View -> Directory -----

    [Fact]
    public void Close_ReturnsToTheDirectoryAndReleasesTheDocument()
    {
        var session = Run("open short.txt", "close");

        Assert.Equal("/home> ", session.Prompts[2]);
        Assert.Null(session.Context.Document);
        Assert.Null(session.Context.Viewer);
    }

    [Fact]
    public void Exit_InTheViewMode_WorksLikeClose()
    {
        var session = Run("open short.txt", "exit");

        Assert.Equal("/home> ", session.Prompts[2]);
        Assert.Null(session.Context.Document);
        Assert.False(session.Context.IsFinished);
    }

    // ----- end -----

    [Fact]
    public void Exit_InTheDirectoryMode_FinishesTheApplication()
    {
        var session = Run("exit", "ls");

        Assert.True(session.Context.IsFinished);
        Assert.Single(session.Prompts);
    }

    [Fact]
    public void InputEndingInTheMiddleOfADialog_EndsWithoutAnException()
    {
        var session = Run("open short.txt", "edit", "append", "partial");

        Assert.DoesNotContain(session.Output, l => l.StartsWith("Appended"));
    }

    [Fact]
    public void InputEndingInTheMiddleOfTheQuestion_EndsWithoutAnException()
    {
        var session = Run("open short.txt", "edit", "append x", "done");

        Assert.Equal("Save changes? (y/n): ", session.Prompts[^1]);
    }

    [Fact]
    public void EmptyLines_AreSkipped()
    {
        var session = Run("", "   ", "exit");

        Assert.Equal(3, session.Prompts.Count);
        Assert.True(session.Context.IsFinished);
    }

    // ----- commands of other modes, help -----

    [Fact]
    public void CommandOfAnotherMode_IsUnknown()
    {
        var session = Run("next");

        Assert.Contains("Unknown command: next. Type 'help'.", session.Output);
    }

    [Fact]
    public void Help_InTheDirectoryMode_ShowsOnlyItsCommands()
    {
        var session = Run("help");

        Assert.Contains(session.Output, l => l.Contains("cd <path>"));
        Assert.DoesNotContain(session.Output, l => l.Contains("Shows the next page"));
        Assert.DoesNotContain(session.Output, l => l.Contains("Cancels the last change"));
    }

    [Fact]
    public void Help_InTheViewMode_ShowsTheViewCommands()
    {
        var session = Run("open short.txt", "help");

        Assert.Contains(session.Output, l => l.Contains("Shows the next page"));
        Assert.DoesNotContain(session.Output, l => l.Contains("cd <path>"));
    }

    [Fact]
    public void Help_InTheEditMode_ShowsTheEditCommands()
    {
        var session = Run("open short.txt", "edit", "help");

        Assert.Contains(session.Output, l => l.Contains("Cancels the last change"));
        Assert.DoesNotContain(session.Output, l => l.Contains("Shows the next page"));
    }

    // ----- the whole diagram in one session -----

    [Fact]
    public void FullPath_ThroughAllStatesOfTheDiagram()
    {
        var fs = ExplorerFiles.Create();

        var session = ExplorerSession.Run(fs,
            "ls", "cd sub", "cd ..",
            "open short.txt", "next",
            "edit", "append hi", "save", "done",
            "close", "exit");

        Assert.Equal(
            new[]
            {
                "/home> ", "/home> ", "/home/sub> ", "/home> ",
                "view short.txt> ", "view short.txt> ",
                "edit short.txt> ", "edit short.txt*> ", "edit short.txt> ",
                "view short.txt> ", "/home> ",
            },
            session.Prompts);
        Assert.Equal(new[] { "alpha beta", "gamma", "hi" }, fs.ReadLines("/home/short.txt"));
        Assert.True(session.Context.IsFinished);
        Assert.Null(session.Context.Document);
    }
}