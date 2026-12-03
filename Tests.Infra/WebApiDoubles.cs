using System.Net;
using System.Text;

namespace InfraTests;

/// <summary>Fake HTTP handler: answers from prepared routes and remembers the requested paths.</summary>
public sealed class FakeHttpHandler : HttpMessageHandler
{
    private readonly Dictionary<string, (HttpStatusCode Code, string Body)> _routes = new();

    public List<string> Requests { get; } = new();

    public void Add(string path, string json, HttpStatusCode code = HttpStatusCode.OK)
        => _routes[path] = (code, json);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string path = request.RequestUri!.AbsolutePath;
        Requests.Add(path);

        if (!_routes.TryGetValue(path, out var route))
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

        return Task.FromResult(new HttpResponseMessage(route.Code)
        {
            Content = new StringContent(route.Body, Encoding.UTF8, "application/json")
        });
    }
}

/// <summary>Handler that fails like a broken network.</summary>
public sealed class BrokenNetworkHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => throw new HttpRequestException("no connection");
}

public static class SampleJson
{
    public const string Albedo = """
        {
          "name": "Albedo", "title": "Kreideprinz", "vision": "Geo", "weapon": "Sword",
          "nation": "Mondstadt", "rarity": 5, "description": "The Chief Alchemist of Mondstadt.",
          "skillTalents": [
            { "name": "Favonius Bladework - Weiss", "description": "Performs rapid strikes.", "type": "NORMAL_ATTACK" },
            { "name": "Abiogenesis: Solar Isotoma", "description": "Creates a Solar Isotoma.", "type": "ELEMENTAL_SKILL" },
            { "name": "Rite of Progeniture: Tectonic Tide", "description": "Unleashes Geo blades.", "type": "ELEMENTAL_BURST" }
          ],
          "passiveTalents": []
        }
        """;

    public const string SkywardBlade = """
        {
          "name": "Skyward Blade", "type": "Sword", "rarity": 5, "baseAttack": 46,
          "subStat": "Energy Recharge", "passiveName": "Sky-Piercing Fang",
          "passiveDesc": "Increases Crit Rate.", "location": "Gacha"
        }
        """;
}