using System.Net;
using Infra.WebApi;
using Xunit;

namespace InfraTests;

public class GenshinApiClientTests
{
    private static (GenshinApiClient Api, FakeHttpHandler Handler) Create()
    {
        var handler = new FakeHttpHandler();
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };
        return (new GenshinApiClient(http), handler);
    }

    [Fact]
    public async Task Character_is_downloaded_and_parsed()
    {
        var (api, handler) = Create();
        handler.Add("/characters/albedo", SampleJson.Albedo);

        var dto = await api.GetCharacterAsync("albedo");

        Assert.Equal("Albedo", dto.Name);
        Assert.Equal(5, dto.Rarity);
        Assert.Equal(3, dto.SkillTalents.Count);
        Assert.Equal(new[] { "/characters/albedo" }, handler.Requests);
    }

    [Fact]
    public async Task Missing_entity_gives_a_clear_error()
    {
        var (api, _) = Create();

        var error = await Assert.ThrowsAsync<WebApiException>(() => api.GetCharacterAsync("nobody"));

        Assert.Contains("Not found", error.Message);
    }
}