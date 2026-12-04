namespace Infra.WebApi;

/// <summary>Prepares remote data for a graphical interface: ready-to-show models, no console, no game rules.</summary>
public sealed class CharacterCatalogService
{
    private const string Unknown = "Unknown";

    private readonly IGenshinApi _api;

    /// <summary>Creates a service that reads from the given source (the web service, local files or a stub).</summary>
    public CharacterCatalogService(IGenshinApi api)
        => _api = api ?? throw new ArgumentNullException(nameof(api));

    /// <summary>
    /// The list of characters, highest rarity first, then by name. The filter looks in the id, name and element.
    /// A broken record is skipped; a failure of the whole list is passed on as WebApiException.
    /// </summary>
    public async Task<IReadOnlyList<CharacterListItem>> GetListAsync(string? filter = null, CancellationToken cancellationToken = default)
    {
        var ids = await _api.GetCharacterIdsAsync(cancellationToken);
        var items = new List<CharacterListItem>();

        foreach (string id in ids)
        {
            CharacterDto dto;
            try
            {
                dto = await _api.GetCharacterAsync(id, cancellationToken);
            }
            catch (WebApiException)
            {
                continue;   // one broken record must not hide the others
            }

            var item = ToListItem(id, dto);
            if (Matches(item, id, filter))
                items.Add(item);
        }

        return items.OrderByDescending(i => i.Rarity)
                    .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
    }

    /// <summary>The card of one character. Errors of the service are passed on as WebApiException.</summary>
    public async Task<CharacterCardModel> GetCardAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var dto = await _api.GetCharacterAsync(id, cancellationToken);
        int rarity = ClampRarity(dto.Rarity);

        var talents = (dto.SkillTalents ?? new())
            .Where(t => !string.IsNullOrWhiteSpace(t.Name))
            .Select(t => new TalentModel(t.Name.Trim(), t.Description?.Trim() ?? "", KindOf(t.Type)))
            .ToList();

        return new CharacterCardModel(
            id,
            NameOf(id, dto),
            dto.Title?.Trim() ?? "",
            OrUnknown(dto.Vision),
            OrUnknown(dto.Weapon),
            OrUnknown(dto.Nation),
            rarity,
            new string('★', rarity),
            string.IsNullOrWhiteSpace(dto.Description) ? "No description." : dto.Description.Trim(),
            ImageUrlFor(id),
            talents);
    }

    private static CharacterListItem ToListItem(string id, CharacterDto dto)
    {
        int rarity = ClampRarity(dto.Rarity);
        return new CharacterListItem(id, NameOf(id, dto), OrUnknown(dto.Vision), OrUnknown(dto.Weapon),
            OrUnknown(dto.Nation), rarity, new string('★', rarity), ImageUrlFor(id));
    }

    private static bool Matches(CharacterListItem item, string id, string? filter)
        => string.IsNullOrWhiteSpace(filter)
           || id.Contains(filter, StringComparison.OrdinalIgnoreCase)
           || item.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)
           || item.Element.Contains(filter, StringComparison.OrdinalIgnoreCase);

    private static string ImageUrlFor(string id) => $"{GenshinImporter.ImageBaseUrl}{id}/icon";

    private static string NameOf(string id, CharacterDto dto)
        => string.IsNullOrWhiteSpace(dto.Name) ? id : dto.Name.Trim();

    private static string OrUnknown(string? text)
        => string.IsNullOrWhiteSpace(text) ? Unknown : text.Trim();

    private static int ClampRarity(int rarity) => Math.Clamp(rarity, 0, 5);

    private static string KindOf(string? type) => type switch
    {
        "NORMAL_ATTACK" => "Normal attack",
        "ELEMENTAL_SKILL" => "Elemental skill",
        "ELEMENTAL_BURST" => "Elemental burst",
        _ => "Talent"
    };
}