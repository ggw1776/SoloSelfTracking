using SoloSelfTracking.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoloSelfTracking.Utilities.API;


public class PoELadderApiAdapter
{
    private readonly HttpClient _httpClient;

    public PoELadderApiAdapter(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<JsonElement> GetUserLaddersAsync(string user, CancellationToken cancellationToken = default)
    {
        return GetAsync($"/api/v1/users/{user}/stashfound", cancellationToken);
    }

    public Task<JsonElement> GetUserOwnershipAsync(string user, string ladder, CancellationToken cancellationToken = default)
    {
        return GetAsync($"/api/v1/users/{user}/leagues/{Uri.EscapeDataString(ladder)}/stashfound", cancellationToken);
    }

    public Task<JsonElement> GetUserFiltersAsync(string user, CancellationToken cancellationToken = default)
    {
        return GetAsync($"/api/v1/users/{user}/filters", cancellationToken);
    }

    public Task<JsonElement> GetFilteredUserOwnershipAsync(string user, string ladder, string? display = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["display"] = display,
            ["status"] = status
        };

        var url = $"/api/v1/users/{user}/leagues/{Uri.EscapeDataString(ladder)}/filters";

        return GetAsync(BuildUrl(url, query), cancellationToken);
    }

    private async Task<JsonElement> GetAsync(string url, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"PoE Ladder API returned {(int)response.StatusCode} " + $"({response.ReasonPhrase}). Response: {responseBody}",
                null,
                response.StatusCode);
        }

        using var document = JsonDocument.Parse(responseBody);
        return document.RootElement.Clone();
    }

    private static string BuildUrl(string path, Dictionary<string, string?> parameters)
    {
        var query = string.Join("&", parameters.Where(x => x.Value != null).Select(x => $"{Uri.EscapeDataString(x.Key)}=" + $"{Uri.EscapeDataString(x.Value!)}"));

        return string.IsNullOrEmpty(query) ? path : $"{path}?{query}";
    }

    public async Task<List<LadderItemTier>> GetCurioItemTiersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<LadderItemTier>>("https://poeladder.com/api/v1/curio") ?? throw new InvalidOperationException("The Curio endpoint returned no data.");
    }

    public async Task<List<LadderItemTier>> GetUniqueItemTiersAsync(string ladderIdentifier)
    {
        var items = new List<LadderItemTier>();

        for (int tier = 0; tier <= 5; tier++)
        {
            var url = "https://poeladder.com/api/v1/export/uniques"
                + $"?ladderIdentifier={Uri.EscapeDataString(ladderIdentifier)}"
                + $"&tier={tier}"
                + "&excludeLeagueUniques=1";

            var result = await _httpClient.GetFromJsonAsync<LadderUniqueExportResponse>(url) ?? throw new InvalidOperationException($"The export endpoint returned no data for T{tier}.");

            items.AddRange(result.Uniques);
        }

        return items;
    }

    public class LadderUniqueExportResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("uniques")]
        public List<LadderItemTier> Uniques { get; set; } = new();
    }
}
