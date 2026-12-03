using System.Text.Json;
using Core.Text;

namespace Infra.Data;

/// <summary>JSON implementation of IDocumentStore.</summary>
public sealed class JsonDocumentStore : IDocumentStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly ITextFactory _factory;

    /// <summary>Creates a store; the factory decides which family of elements a loaded document gets.</summary>
    public JsonDocumentStore(ITextFactory? factory = null)
        => _factory = factory ?? PlainTextFactory.Instance;

    /// <inheritdoc />
    public void Save(Text document, string path)
    {
        var dto = new DocumentDto { Elements = document.Children.Select(DocumentMapper.ToDto).ToList() };

        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(dto, Options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Cannot save '{path}': {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public Text Load(string path)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<DocumentDto>(File.ReadAllText(path))
                      ?? throw new InvalidOperationException("The file is empty.");
            return DocumentMapper.ToDocument(dto.Elements, _factory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new InvalidOperationException($"Cannot load '{path}': {ex.Message}", ex);
        }
    }
}