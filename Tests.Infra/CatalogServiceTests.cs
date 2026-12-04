using Infra.WebApi;
using Xunit;

namespace InfraTests;

public class CatalogServiceTests
{
    private sealed class StubApi : IGenshinApi
    {
        public Dictionary<string, CharacterDto> Characters { get; } = new();
        public HashSet<string> Broken { get; } = new();
        public bool NetworkDown { get; set; }

        public Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default)
        {
            if (NetworkDown)
                throw new WebApiException("no connection");
            return Task.FromResult<IReadOnlyList<string>>(Characters.Keys.Concat(Broken).ToList());
        }

        public Task<CharacterDto> GetCharacterAsync(string id, CancellationToken cancellationToken = default)
        {
            if (Broken.Contains(id) || !Characters.TryGetValue(id, out var dto))
                throw new WebApiException($"Character not found: {id}.");
            return Task.FromResult(dto);
        }

        public Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<WeaponDto> GetWeaponAsync(string id, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }

    private static CharacterDto Hero(string name, int rarity, string vision = "Pyro") => new()
    {
        Name = name,
        Rarity = rarity,
        Vision = vision,
        Weapon = "Sword",
        Nation = "Mondstadt",
        Title = "Title",
        Description = "About.",
        SkillTalents = { new TalentDto { Name = "Strike", Description = "Hits.", Type = "NORMAL_ATTACK" } }
    };

    [Fact]
    public async Task List_is_sorted_by_rarity_then_name()
    {
        var api = new StubApi();
        api.Characters["bennett"] = Hero("Bennett", 4);
        api.Characters["albedo"] = Hero("Albedo", 5);
        api.Characters["amber"] = Hero("Amber", 4);

        var list = await new CharacterCatalogService(api).GetListAsync();

        Assert.Equal(new[] { "Albedo", "Amber", "Bennett" }, list.Select(i => i.Name).ToArray());
        Assert.Equal("★★★★★", list[0].Stars);
        Assert.Equal("https://genshin.jmp.blue/characters/albedo/icon", list[0].ImageUrl);
    }

    [Fact]
    public async Task List_can_be_filtered_by_element()
    {
        var api = new StubApi();
        api.Characters["albedo"] = Hero("Albedo", 5, "Geo");
        api.Characters["amber"] = Hero("Amber", 4, "Pyro");

        var list = await new CharacterCatalogService(api).GetListAsync("geo");

        Assert.Equal("Albedo", Assert.Single(list).Name);
    }

    [Fact]
    public async Task Empty_service_gives_an_empty_list()
    {
        var list = await new CharacterCatalogService(new StubApi()).GetListAsync();

        Assert.Empty(list);
    }

    [Fact]
    public async Task Broken_record_is_skipped()
    {
        var api = new StubApi();
        api.Characters["albedo"] = Hero("Albedo", 5);
        api.Broken.Add("broken-hero");

        var list = await new CharacterCatalogService(api).GetListAsync();

        Assert.Equal("Albedo", Assert.Single(list).Name);
    }

    [Fact]
    public async Task Network_failure_of_the_list_is_passed_on()
    {
        var api = new StubApi { NetworkDown = true };

        await Assert.ThrowsAsync<WebApiException>(() => new CharacterCatalogService(api).GetListAsync());
    }

    [Fact]
    public async Task Missing_fields_get_safe_defaults()
    {
        var api = new StubApi();
        api.Characters["ghost"] = new CharacterDto { Rarity = 99 };

        var card = await new CharacterCatalogService(api).GetCardAsync("ghost");

        Assert.Equal("ghost", card.Name);
        Assert.Equal("Unknown", card.Element);
        Assert.Equal("No description.", card.Description);
        Assert.Equal(5, card.Rarity);
        Assert.Empty(card.Talents);
    }

    [Fact]
    public async Task Card_maps_talents_with_readable_kinds()
    {
        var api = new StubApi();
        api.Characters["albedo"] = Hero("Albedo", 5);

        var card = await new CharacterCatalogService(api).GetCardAsync("albedo");

        var talent = Assert.Single(card.Talents);
        Assert.Equal("Normal attack", talent.Kind);
        Assert.Equal("Albedo", card.Name);
    }

    [Fact]
    public async Task Unknown_character_is_an_error()
    {
        await Assert.ThrowsAsync<WebApiException>(
            () => new CharacterCatalogService(new StubApi()).GetCardAsync("nobody"));
    }
}