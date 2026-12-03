using System.Text;

namespace Core.Explorer;

/// <summary>
/// A file system that lives in memory. Paths look like "/a/b.txt".
/// It is the second implementation of IFileSystem (Strategy / DIP), so the logic
/// can be tested without a disk.
/// </summary>
public sealed class MemoryFileSystem : IFileSystem
{
    private readonly HashSet<string> _directories = new() { "/" };
    private readonly Dictionary<string, List<string>> _files = new();

    /// <summary>Creates a directory and all its missing parents.</summary>
    public void AddDirectory(string path)
    {
        string full = Normalize(path);
        while (true)
        {
            _directories.Add(full);
            string? parent = GetParent(full);
            if (parent is null) break;
            full = parent;
        }
    }

    /// <summary>Creates a file (and its directory, if needed) with the given lines.</summary>
    public void AddFile(string path, params string[] lines)
    {
        string full = Normalize(path);
        AddDirectory(GetParent(full) ?? "/");
        _files[full] = lines.ToList();
    }

    public bool DirectoryExists(string path) => _directories.Contains(Normalize(path));

    public bool FileExists(string path) => _files.ContainsKey(Normalize(path));

    public IReadOnlyList<FileEntry> List(string directory)
    {
        string dir = Normalize(directory);
        if (!_directories.Contains(dir))
            throw new FileSystemException($"Directory not found: {directory}");

        var folders = _directories
            .Where(d => GetParent(d) == dir)
            .Select(d => new FileEntry(NameOf(d), d, true, 0));

        var files = _files.Keys
            .Where(f => GetParent(f) == dir)
            .Select(f => new FileEntry(NameOf(f), f, false, SizeOf(_files[f])));

        return folders.Concat(files).ToList();
    }

    public long GetSize(string file) => SizeOf(Find(file));

    public IReadOnlyList<string> ReadLines(string file) => Find(file).ToList();

    public void WriteLines(string file, IEnumerable<string> lines)
    {
        string full = Normalize(file);
        if (_directories.Contains(full))
            throw new FileSystemException($"Not a file: {file}");

        string parent = GetParent(full) ?? "/";
        if (!_directories.Contains(parent))
            throw new FileSystemException($"Directory not found: {parent}");

        _files[full] = lines.ToList();
    }

    /// <summary>Joins the paths and removes "." and ".."; ".." at the root stays at the root.</summary>
    public string Resolve(string baseDirectory, string path)
    {
        string combined = path.StartsWith('/') ? path : baseDirectory + "/" + path;

        var parts = new List<string>();
        foreach (string part in combined.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (parts.Count > 0) parts.RemoveAt(parts.Count - 1);
                continue;
            }
            parts.Add(part);
        }

        return "/" + string.Join("/", parts);
    }

    public string? GetParent(string path)
    {
        string full = Normalize(path);
        if (full == "/") return null;

        int last = full.LastIndexOf('/');
        return last == 0 ? "/" : full[..last];
    }

    private string Normalize(string path) => Resolve("/", path);

    private static string NameOf(string fullPath) => fullPath[(fullPath.LastIndexOf('/') + 1)..];

    private static long SizeOf(List<string> lines)
        => Encoding.UTF8.GetByteCount(string.Join("\n", lines));

    private List<string> Find(string file)
    {
        if (!_files.TryGetValue(Normalize(file), out var lines))
            throw new FileSystemException($"File not found: {file}");

        return lines;
    }
}