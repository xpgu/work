namespace Infra.WebApi;

/// <summary>What the application needs from the remote service. Can be replaced by any other source.</summary>
public interface IGenshinApi
{
    Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default);
    Task<CharacterDto> GetCharacterAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default);
    Task<WeaponDto> GetWeaponAsync(string id, CancellationToken cancellationToken = default);
}