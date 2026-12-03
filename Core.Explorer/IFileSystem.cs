namespace Core.Explorer;

/// <summary>
/// Everything the explorer needs from a file system.
/// It hides the disk, so the logic can be tested with an in-memory implementation.
/// </summary>
public interface IFileSystem
{
    bool DirectoryExists(string path);
    bool FileExists(string path);
    IReadOnlyList<FileEntry> List(string directory);
    long GetSize(string file);
    IReadOnlyList<string> ReadLines(string file);
    void WriteLines(string file, IEnumerable<string> lines);

    /// <summary>Returns an absolute path; understands ".." and ".".</summary>
    string Resolve(string baseDirectory, string path);

    /// <summary>Returns the parent directory, or null for the root.</summary>
    string? GetParent(string path);
}

/// <summary>One item of a directory listing.</summary>
public sealed record FileEntry(string Name, string FullPath, bool IsDirectory, long Size);

/// <summary>Any failure of the file system (the dispatcher prints it as an error).</summary>
public sealed class FileSystemException : InvalidOperationException
{
    public FileSystemException(string message) : base(message) { }
    public FileSystemException(string message, Exception inner) : base(message, inner) { }
}