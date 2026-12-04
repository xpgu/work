using Core.Characters;

namespace Infra.WebApi;

/// <summary>What a batch import did: who was created and what was skipped (with the reason).</summary>
public sealed record BatchImportResult(IReadOnlyList<Character> Imported, IReadOnlyList<string> Skipped);

/// <summary>Imports many characters from the remote service in one go.</summary>
public sealed class CharacterBatchImporter
{
    private readonly Game _game;
    private readonly IGenshinApi _api;
    private readonly GenshinImporter _importer;

    /// <summary>Creates an importer that registers the characters in the given game.</summary>
    public CharacterBatchImporter(Game game, IGenshinApi api, GenshinImporter importer)
    {
        _game = game ?? throw new ArgumentNullException(nameof(game));
        _api = api ?? throw new ArgumentNullException(nameof(api));
        _importer = importer ?? throw new ArgumentNullException(nameof(importer));
    }

    /// <summary>
    /// Imports every character whose id contains the filter (all of them if there is no filter).
    /// Existing characters and broken records are skipped. Not allowed while a game is in progress.
    /// </summary>
    public async Task<BatchImportResult> ImportAsync(string? filter = null, CancellationToken cancellationToken = default)
    {
        if (_game.Session is { IsOver: false })
            throw new InvalidOperationException("Cannot import characters while a game is in progress.");

        var ids = await _api.GetCharacterIdsAsync(cancellationToken);
        var imported = new List<Character>();
        var skipped = new List<string>();

        foreach (string id in ids.Where(i => filter is null || i.Contains(filter, StringComparison.OrdinalIgnoreCase)))
        {
            CharacterDto dto;
            try
            {
                dto = await _api.GetCharacterAsync(id, cancellationToken);
            }
            catch (WebApiException ex)
            {
                skipped.Add($"{id} ({ex.Message})");
                continue;
            }

            if (_game.Characters.All.Any(c => c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase)))
            {
                skipped.Add($"{id} (already imported)");
                continue;
            }

            imported.Add(_importer.ImportCharacter(dto));
        }

        return new BatchImportResult(imported, skipped);
    }
}