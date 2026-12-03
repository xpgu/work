using Core.Characters;
using Infra.Data;
using Xunit;

namespace InfraTests;

public class JsonGameStoreTests
{
    private static Game NewGame() => new(new SilentLogger());

    [Fact]
    public void Saved_game_can_be_loaded_back()
    {
        var game = NewGame();
        var conan = game.CreateCharacter(CharacterClass.Warrior, "Conan");
        var merlin = game.CreateCharacter(CharacterClass.Mage, "Merlin");
        conan.Learn(game.Abilities.Get("Power Strike"));
        conan.Equip(game.Items.Get("Iron Sword"));
        conan.Attack(merlin);   // Merlin: 70 - 19 = 51
        using var file = new TempFile();
        var store = new JsonGameStore();

        store.Save(game.CreateSnapshot(), file.FullPath);
        var other = NewGame();
        other.Restore(store.Load(file.FullPath));

        var restoredConan = other.Characters.Get("Conan");
        Assert.Equal(51, other.Characters.Get("Merlin").Health);
        Assert.Equal(CharacterClass.Mage, other.Characters.Get("Merlin").Class);
        Assert.Equal("Power Strike", Assert.Single(restoredConan.Abilities).Name);
        Assert.Equal("Iron Sword", Assert.Single(restoredConan.Items).Name);
        Assert.Equal(20, restoredConan.TotalAttack);
    }

    [Fact]
    public void Custom_content_survives_the_round_trip()
    {
        var game = NewGame();
        game.CreateHealAbility("Mega Heal", 55, new[] { CharacterClass.Healer });
        game.CreateItem("Dagger", 3, 1, new[] { CharacterClass.Warrior });
        using var file = new TempFile();
        var store = new JsonGameStore();

        store.Save(game.CreateSnapshot(), file.FullPath);
        var other = NewGame();
        other.Restore(store.Load(file.FullPath));

        Assert.Equal(55, Assert.IsType<HealAbility>(other.Abilities.Get("Mega Heal")).Amount);
        Assert.Equal(3, other.Items.Get("Dagger").AttackBonus);
    }

    [Fact]
    public void File_is_readable_json_with_class_names()
    {
        var game = NewGame();
        game.CreateCharacter(CharacterClass.Warrior, "Conan");
        using var file = new TempFile();

        new JsonGameStore().Save(game.CreateSnapshot(), file.FullPath);

        string json = File.ReadAllText(file.FullPath);
        Assert.Contains("\"Conan\"", json);
        Assert.Contains("\"Warrior\"", json);
    }

    [Fact]
    public void Loading_a_missing_file_gives_a_clear_error()
    {
        using var file = new TempFile();

        var error = Assert.Throws<InvalidOperationException>(() => new JsonGameStore().Load(file.FullPath));

        Assert.Contains("Cannot load", error.Message);
    }

    [Fact]
    public void Loading_broken_json_gives_a_clear_error()
    {
        using var file = new TempFile();
        File.WriteAllText(file.FullPath, "{ this is not json");

        Assert.Throws<InvalidOperationException>(() => new JsonGameStore().Load(file.FullPath));
    }

    [Fact]
    public void Loading_an_empty_json_value_gives_a_clear_error()
    {
        using var file = new TempFile();
        File.WriteAllText(file.FullPath, "null");

        Assert.Throws<InvalidOperationException>(() => new JsonGameStore().Load(file.FullPath));
    }

    [Fact]
    public void Saving_to_a_missing_folder_gives_a_clear_error()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "game.json");

        Assert.Throws<InvalidOperationException>(
            () => new JsonGameStore().Save(NewGame().CreateSnapshot(), path));
    }
}