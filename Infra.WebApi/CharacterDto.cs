namespace Infra.WebApi;

public sealed class CharacterDto
{
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string Vision { get; set; } = "";
    public string Weapon { get; set; } = "";
    public string Nation { get; set; } = "";
    public int Rarity { get; set; }
    public string Description { get; set; } = "";
    public List<TalentDto> SkillTalents { get; set; } = new();
}