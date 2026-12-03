using System.Text.Json;

namespace Infra.WebApi;

/// <summary>
/// Reads the same data as the remote service, but from local JSON files:
/// &lt;root&gt;/characters/&lt;id&gt;.json and &lt;root&gt;/weapons/&lt;id&gt;.json. Works without internet.
/// </summary>
public sealed class FileGenshinApi : IGenshinApi
{
    // The same settings as in GenshinApiClient: camelCase names, case-insensitive, numbers may be strings.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private readonly string _root;

    /// <summary>Creates a source that reads files from the given folder.</summary>
    public FileGenshinApi(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _root = root;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default)
        => ListIdsAsync("characters");

    /// <inheritdoc />
    public Task<CharacterDto> GetCharacterAsync(string id, CancellationToken cancellationToken = default)
        => ReadAsync<CharacterDto>("characters", id, cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default)
        => ListIdsAsync("weapons");

    /// <inheritdoc />
    public Task<WeaponDto> GetWeaponAsync(string id, CancellationToken cancellationToken = default)
        => ReadAsync<WeaponDto>("weapons", id, cancellationToken);

    private Task<IReadOnlyList<string>> ListIdsAsync(string folder)
    {
        string path = Path.Combine(_root, folder);
        try
        {
            if (!Directory.Exists(path))
                throw new WebApiException($"Folder not found: {path}.");

            IReadOnlyList<string> ids = Directory.GetFiles(path, "*.json")
                .Select(file => Path.GetFileNameWithoutExtension(file))
                .OfType<string>()
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return Task.FromResult(ids);
        }
        catch (WebApiException ex)
        {
            return Task.FromException<IReadOnlyList<string>>(ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Task.FromException<IReadOnlyList<string>>(
                new WebApiException($"Cannot read '{path}': {ex.Message}", ex));
        }
    }

    private async Task<T> ReadAsync<T>(string folder, string id, CancellationToken cancellationToken)
        where T : class
    {
        // An id is a file name: anything with a path in it is rejected.
        if (string.IsNullOrWhiteSpace(id) || id != Path.GetFileName(id))
            throw new WebApiException($"Not found: {folder}/{id}.");

        string path = Path.Combine(_root, folder, id + ".json");
        if (!File.Exists(path))
            throw new WebApiException($"Not found: {folder}/{id}.");

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, Options, cancellationToken)
                ?? throw new WebApiException("The file is empty.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new WebApiException($"Cannot read '{path}': {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new WebApiException($"The file '{path}' has unexpected data.", ex);
        }
    }
}