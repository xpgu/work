using Core.Characters;

namespace Infra.WebApi;

/// <summary>Adapter: turns data of the remote service into objects of Core.Characters.</summary>
public sealed class GenshinImporter
{
    /// <summary>Where the pictures of the characters live: this address plus "{id}/icon".</summary>
    public const string ImageBaseUrl = "https://genshin.jmp.blue/characters/";

    private readonly Game _game;
    private readonly IStatGenerator _stats;

    /// <summary>Creates an importer that registers the imported objects in the given game.</summary>
    public GenshinImporter(Game game, IStatGenerator stats)
    {
        _game = game ?? throw new ArgumentNullException(nameof(game));
        _stats = stats ?? throw new ArgumentNullException(nameof(stats));
    }

    /// <summary>Creates a virtual character from the data of the service and registers it in the game.</summary>
    public Character ImportCharacter(CharacterDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var kind = ClassFor(dto);
        var profile = new CharacterProfile(dto.Title, dto.Vision, dto.Rarity, ImageUrlFor(dto.Name));
        var character = _game.CreateCharacter(kind, dto.Name, _stats.Generate(dto.Rarity), dto.Description, profile);

        for (int i = 0; i < dto.SkillTalents.Count; i++)
            character.Learn(GetOrCreateAbility(dto.SkillTalents[i], i, kind));

        return character;
    }

    /// <summary>Creates an item from a weapon of the service and registers it in the game.</summary>
    public Item ImportWeapon(WeaponDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        int attack = Math.Max(1, dto.BaseAttack / 5);
        int armor = dto.SubStat?.Contains("DEF", StringComparison.OrdinalIgnoreCase) == true ? 2 : 0;
        var allowed = IsCatalyst(dto.Type)
            ? new[] { CharacterClass.Mage, CharacterClass.Healer }
            : new[] { CharacterClass.Warrior, CharacterClass.Healer };

        string description = $"{dto.Type}, rarity {dto.Rarity}. {dto.PassiveName}: {dto.PassiveDesc}".Trim();
        return _game.CreateItem(dto.Name, attack, armor, allowed, description);
    }

    /// <summary>
    /// The address of the picture of a character. The id of the service is the name in lower case
    /// with hyphens instead of spaces ("Hu Tao" becomes "hu-tao"). Returns null when the name is empty.
    /// </summary>
    public static string? ImageUrlFor(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        string id = string.Join('-', name.Trim().ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return $"{ImageBaseUrl}{id}/icon";
    }

    /// <summary>The class is decided by healing in the talents and by the weapon type.</summary>
    public static CharacterClass ClassFor(CharacterDto dto)
    {
        if (dto.SkillTalents.Any(t => Heals(t.Description)))
            return CharacterClass.Healer;

        return IsCatalyst(dto.Weapon) ? CharacterClass.Mage : CharacterClass.Warrior;
    }

    private Ability GetOrCreateAbility(TalentDto talent, int index, CharacterClass kind)
    {
        var existing = _game.Abilities.All
            .FirstOrDefault(a => a.Name.Equals(talent.Name, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
            return existing;

        int tier = (talent.Type ?? DefaultType(index)) switch
        {
            "NORMAL_ATTACK" => 1,
            "ELEMENTAL_SKILL" => 2,
            _ => 3
        };
        var allowed = new[] { kind };

        return Heals(talent.Description)
            ? _game.CreateHealAbility(talent.Name, 15 * tier, allowed, talent.Description)
            : _game.CreateDamageAbility(talent.Name, tier, ignoresArmor: tier == 3, allowed, talent.Description);
    }

    private static string DefaultType(int index)
        => index switch { 0 => "NORMAL_ATTACK", 1 => "ELEMENTAL_SKILL", _ => "ELEMENTAL_BURST" };

    private static bool Heals(string text) => text.Contains("heal", StringComparison.OrdinalIgnoreCase);

    private static bool IsCatalyst(string weaponType)
        => weaponType.Equals("Catalyst", StringComparison.OrdinalIgnoreCase);
}