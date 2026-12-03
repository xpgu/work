using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infra.WebApi;

/// <summary>HTTP implementation of IGenshinApi.</summary>
public sealed class GenshinApiClient : IGenshinApi
{
    // Web defaults: camelCase names, case-insensitive, numbers may come as strings.
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;

    public GenshinApiClient(HttpClient http)
        => _http = http ?? throw new ArgumentNullException(nameof(http));

    public async Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default)
        => await GetAsync<List<string>>("characters", cancellationToken);

    public Task<CharacterDto> GetCharacterAsync(string id, CancellationToken cancellationToken = default)
        => GetAsync<CharacterDto>($"characters/{Uri.EscapeDataString(id)}", cancellationToken);

    public async Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default)
        => await GetAsync<List<string>>("weapons", cancellationToken);

    public Task<WeaponDto> GetWeaponAsync(string id, CancellationToken cancellationToken = default)
        => GetAsync<WeaponDto>($"weapons/{Uri.EscapeDataString(id)}", cancellationToken);

    private async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        try
        {
            using var response = await _http.GetAsync(path, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new WebApiException($"Not found: {path}.");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>(Options, cancellationToken)
                ?? throw new WebApiException("The service returned an empty response.");
        }
        catch (HttpRequestException ex)
        {
            throw new WebApiException($"Request failed: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new WebApiException("The request timed out.", ex);
        }
        catch (JsonException ex)
        {
            throw new WebApiException("The service returned unexpected data.", ex);
        }
    }
}