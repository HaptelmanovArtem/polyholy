using Microsoft.AspNetCore.Http.Extensions;

namespace PolyHoly.Polymarket;

public class GammaClient
{
    private readonly HttpClient _httpClient;

    public GammaClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async IAsyncEnumerable<IReadOnlyCollection<Event>> GetAllActiveEvents()
    {
        const int limit = 500;
        var offset = 0;

        while (true)
        {
            var events = await GetActiveEvents(limit, offset);
            yield return events;

            if (events.Count < limit)
                break;

            offset += limit;
        }
    }

    private async Task<IReadOnlyCollection<Event>> GetActiveEvents(int limit, int offset)
    {
        var uri = new UriBuilder("https://gamma-api.polymarket.com/events");
        var queryBuilder = new QueryBuilder
        {
            { "limit", limit.ToString() },
            { "offset", offset.ToString() },
            { "closed", "false" },
            { "active", "true" },
            { "order", "volume24hr" },
            { "ascending", "true" },
            { "tag_id", "2" }
        };

        uri.Query = queryBuilder.ToString();

        var response = await _httpClient.GetAsync(uri.Uri);
        response.EnsureSuccessStatusCode();
        var res = await response.Content.ReadFromJsonAsync<IEnumerable<Event>>();
        return res?.ToList() ?? [];
    }
}