namespace Core.Explorer;

/// <summary>
/// Knows the current directory and moves between directories.
/// It works only through IFileSystem, so it does not care whether the files are on a disk or in memory.
/// </summary>
public sealed class DirectoryBrowser
{
    private readonly IFileSystem _fileSystem;

    /// <summary>Starts in the given (absolute) directory; fails if it does not exist.</summary>
    public DirectoryBrowser(IFileSystem fileSystem, string startDirectory)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);
        ArgumentNullException.ThrowIfNull(startDirectory);

        _fileSystem = fileSystem;
        if (!fileSystem.DirectoryExists(startDirectory))
            throw new FileSystemException($"Directory not found: {startDirectory}");

        CurrentPath = fileSystem.Resolve(startDirectory, ".");
    }

    /// <summary>The absolute path of the current directory.</summary>
    public string CurrentPath { get; private set; }

    /// <summary>The content of the current directory: folders first, then files, each group by name.</summary>
    public IReadOnlyList<FileEntry> Entries
        => _fileSystem.List(CurrentPath)
            .OrderByDescending(e => e.IsDirectory)
            .ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>Moves to another directory (relative to the current one, or absolute; ".." goes up).</summary>
    public void ChangeTo(string path)
    {
        string target = _fileSystem.Resolve(CurrentPath, path);
        if (!_fileSystem.DirectoryExists(target))
            throw new FileSystemException($"Directory not found: {path}");

        CurrentPath = target;
    }

    /// <summary>Returns the absolute path of a file of the current directory; fails if it is not a file.</summary>
    public string ResolveFile(string path)
    {
        string full = _fileSystem.Resolve(CurrentPath, path);
        if (_fileSystem.DirectoryExists(full))
            throw new FileSystemException($"Not a file: {path}");
        if (!_fileSystem.FileExists(full))
            throw new FileSystemException($"File not found: {path}");

        return full;
    }
}