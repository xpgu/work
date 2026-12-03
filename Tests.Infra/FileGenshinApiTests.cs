using Core.Characters;
using Infra.WebApi;
using Xunit;

namespace InfraTests;

/// <summary>A temporary folder with the same layout as the sample data.</summary>
public sealed class TempFolder : IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "genshin-" + Guid.NewGuid());

    public TempFolder()
    {
        Directory.CreateDirectory(Path.Combine(Root, "characters"));
        Directory.CreateDirectory(Path.Combine(Root, "weapons"));
    }

    public void Write(string folder, string id, string json)
        => File.WriteAllText(Path.Combine(Root, folder, id + ".json"), json);

    public void Dispose()
    {
        if (Directory.Exists(Root))
            Directory.Delete(Root, recursive: true);
    }
}

public class FileGenshinApiTests
{
    [Fact]
    public async Task Ids_are_the_sorted_file_names()
    {
        using var folder = new TempFolder();
        folder.Write("characters", "amber", SampleJson.Albedo);
        folder.Write("characters", "albedo", SampleJson.Albedo);
        var api = new FileGenshinApi(folder.Root);

        var ids = await api.GetCharacterIdsAsync();

        Assert.Equal(new[] { "albedo", "amber" }, ids);
    }

    [Fact]
    public async Task Weapon_ids_are_listed()
    {
        using var folder = new TempFolder();
        folder.Write("weapons", "skyward-blade", SampleJson.SkywardBlade);
        var api = new FileGenshinApi(folder.Root);

        var ids = await api.GetWeaponIdsAsync();

        Assert.Equal(new[] { "skyward-blade" }, ids);
    }

    [Fact]
    public async Task Character_is_read_and_parsed()
    {
        using var folder = new TempFolder();
        folder.Write("characters", "albedo", SampleJson.Albedo);
        var api = new FileGenshinApi(folder.Root);

        var dto = await api.GetCharacterAsync("albedo");

        Assert.Equal("Albedo", dto.Name);
        Assert.Equal(5, dto.Rarity);
        Assert.Equal(3, dto.SkillTalents.Count);
    }

    [Fact]
    public async Task Weapon_is_read_and_parsed()
    {
        using var folder = new TempFolder();
        folder.Write("weapons", "skyward-blade", SampleJson.SkywardBlade);
        var api = new FileGenshinApi(folder.Root);

        var dto = await api.GetWeaponAsync("skyward-blade");

        Assert.Equal("Skyward Blade", dto.Name);
        Assert.Equal(46, dto.BaseAttack);
    }

    [Fact]
    public async Task Missing_file_gives_the_same_error_as_the_network_client()
    {
        using var folder = new TempFolder();
        var api = new FileGenshinApi(folder.Root);

        var error = await Assert.ThrowsAsync<WebApiException>(() => api.GetCharacterAsync("nobody"));

        Assert.Equal("Not found: characters/nobody.", error.Message);
    }

    [Fact]
    public async Task Ids_with_a_path_are_rejected()
    {
        using var folder = new TempFolder();
        var api = new FileGenshinApi(folder.Root);

        await Assert.ThrowsAsync<WebApiException>(() => api.GetCharacterAsync("../secret"));
    }

    [Fact]
    public async Task Broken_json_gives_a_clear_error()
    {
        using var folder = new TempFolder();
        folder.Write("characters", "broken", "{ this is not json");
        var api = new FileGenshinApi(folder.Root);

        await Assert.ThrowsAsync<WebApiException>(() => api.GetCharacterAsync("broken"));
    }

    [Fact]
    public async Task Empty_json_value_gives_a_clear_error()
    {
        using var folder = new TempFolder();
        folder.Write("weapons", "nothing", "null");
        var api = new FileGenshinApi(folder.Root);

        await Assert.ThrowsAsync<WebApiException>(() => api.GetWeaponAsync("nothing"));
    }

    [Fact]
    public async Task Missing_data_folder_gives_a_clear_error()
    {
        var api = new FileGenshinApi(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));

        await Assert.ThrowsAsync<WebApiException>(() => api.GetCharacterIdsAsync());
    }

    [Fact]
    public void Folder_is_required()
    {
        Assert.Throws<ArgumentException>(() => new FileGenshinApi("  "));
    }

    [Fact]
    public async Task Sample_data_can_be_read_and_imported()
    {
        var api = new FileGenshinApi(FindSampleData());
        var game = new Game(new SilentLogger());
        var importer = new GenshinImporter(game, new FixedStats());

        foreach (string id in await api.GetCharacterIdsAsync())
            importer.ImportCharacter(await api.GetCharacterAsync(id));

        foreach (string id in await api.GetWeaponIdsAsync())
            importer.ImportWeapon(await api.GetWeaponAsync(id));

        Assert.Equal(4, game.Characters.All.Count);
        Assert.Equal(5, game.Items.All.Count);   // 2 default items + 3 weapons
        Assert.Equal(CharacterClass.Warrior, game.Characters.Get("Albedo").Class);
        Assert.Equal(CharacterClass.Mage, game.Characters.Get("Mona").Class);
        Assert.Equal(CharacterClass.Healer, game.Characters.Get("Barbara").Class);
    }

    /// <summary>Walks up from the test folder to the solution folder that holds sample-data.</summary>
    private static string FindSampleData()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "sample-data")))
            dir = dir.Parent;

        return dir is null
            ? throw new DirectoryNotFoundException("The sample-data folder was not found above the test folder.")
            : Path.Combine(dir.FullName, "sample-data");
    }
}