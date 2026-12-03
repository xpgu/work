namespace Core.Explorer;

/// <summary>Opens files as documents and saves them back, with clear errors for files that cannot be edited.</summary>
public sealed class FileService
{
    /// <summary>Bigger files are refused: the whole file is kept in memory.</summary>
    public const long MaxSizeBytes = 1024 * 1024;

    private readonly IFileSystem _fileSystem;

    public FileService(IFileSystem fileSystem)
    {
        ArgumentNullException.ThrowIfNull(fileSystem);

        _fileSystem = fileSystem;
    }

    /// <summary>Reads a text file into a document.</summary>
    public FileDocument Open(string path)
    {
        if (!_fileSystem.FileExists(path))
            throw new FileSystemException($"File not found: {path}");

        if (_fileSystem.GetSize(path) > MaxSizeBytes)
            throw new FileSystemException($"File is too large (the limit is 1 MB): {path}");

        var lines = _fileSystem.ReadLines(path);
        if (lines.Any(l => l.Contains('\0')))
            throw new FileSystemException($"Binary file cannot be opened: {path}");

        return new FileDocument(path, lines);
    }

    /// <summary>Writes the document to its file and marks it as saved.</summary>
    public void Save(FileDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        _fileSystem.WriteLines(document.FilePath, document.Lines);
        document.MarkSaved();
    }
}