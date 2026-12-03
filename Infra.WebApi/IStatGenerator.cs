using Core.Characters;

namespace Infra.WebApi;

/// <summary>Produces stats for characters, because the service does not provide them.</summary>
public interface IStatGenerator
{
    CharacterStats Generate(int rarity);
}

/// <remarks>Strategy pattern: the way of generating stats is replaceable.</remarks>