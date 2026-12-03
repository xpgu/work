using Core.Explorer;

namespace Infra.FileSystem;

/// <summary>
/// IFileSystem on top of System.IO. Every I/O failure is turned into a FileSystemException
/// with a clear text, so the dispatcher can print it as "Error: ...".
/// </summary>
public sealed class DiskFileSystem : IFileSystem
{
    public bool DirectoryExists(string path) => Directory.Exists(path);

    public bool FileExists(string path) => File.Exists(path);

    public IReadOnlyList<FileEntry> List(string directory)
        => Guard<IReadOnlyList<FileEntry>>(() => new DirectoryInfo(directory)
            .EnumerateFileSystemInfos()
            .Select(ToEntry)
            .ToList(), directory);

    public long GetSize(string file) => Guard(() => new FileInfo(file).Length, file);

    public IReadOnlyList<string> ReadLines(string file)
        => Guard<IReadOnlyList<string>>(() => File.ReadAllLines(file), file);

    public void WriteLines(string file, IEnumerable<string> lines)
        => GuardAction(() => File.WriteAllLines(file, lines), file);

    /// <summary>Path.GetFullPath understands "..", "." and both kinds of separators of the platform.</summary>
    public string Resolve(string baseDirectory, string path)
        => Guard(() => Path.GetFullPath(path, baseDirectory), path);

    /// <summary>The parent directory, or null for the root of a drive.</summary>
    public string? GetParent(string path)
        => Guard(() => Directory.GetParent(path)?.FullName, path);

    private static FileEntry ToEntry(FileSystemInfo info)
        => info is FileInfo file
            ? new FileEntry(file.Name, file.FullName, false, file.Length)
            : new FileEntry(info.Name, info.FullName, true, 0);

    private static T Guard<T>(Func<T> action, string path)
    {
        try
        {
            return action();
        }
        catch (FileNotFoundException ex)
        {
            throw new FileSystemException($"File not found: {path}", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new FileSystemException($"Directory not found: {path}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                       or ArgumentException or NotSupportedException)
        {
            throw new FileSystemException($"Cannot access {path}: {ex.Message}", ex);
        }
    }

    private static void GuardAction(Action action, string path)
        => Guard<object?>(() =>
        {
            action();
            return null;
        }, path);
}