namespace Infra.WebApi;

public sealed class WeaponDto
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Rarity { get; set; }
    public int BaseAttack { get; set; }
    public string? SubStat { get; set; }
    public string PassiveName { get; set; } = "";
    public string PassiveDesc { get; set; } = "";
}