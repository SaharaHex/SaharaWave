using SaharaWave.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace SaharaWave.Services;

public class RadioBrowserService
{
    // Shared HttpClient instance with a reasonable timeout
    private readonly HttpClient _http = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public RadioBrowserService()
    {
        // Radio Browser requires a meaningful User-Agent
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("SaharaWave/1.0 (https://saharahex.uk)");
    }

    // List of RadioBrowser API mirrors for redundancy and failover
    private readonly string[] MIRRORS =
    {
        "https://de1.api.radio-browser.info",
        "https://nl1.api.radio-browser.info",
        "https://fr1.api.radio-browser.info",
        "https://uk1.api.radio-browser.info"
    };

    /// <summary>
    /// Performs a resilient GET request against multiple RadioBrowser mirrors.
    /// Each mirror is attempted up to 3 times before falling back to the next.
    /// Returns an empty list if all mirrors fail.
    /// </summary>
    public async Task<List<RadioStation>> SafeApiGetAsync(string path, Dictionary<string, object> parameters)
    {
        foreach (var mirror in MIRRORS)
        {
            var url = $"{mirror}{path}";

            // Convert parameters into URL-encoded query string
            var query = new FormUrlEncodedContent(parameters.ToDictionary(
                kv => kv.Key,
                kv => kv.Value.ToString()
            ));

            // Retry each mirror up to 3 times
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var fullUrl = $"{url}?{await query.ReadAsStringAsync()}";
                    Console.WriteLine($"Requesting: {fullUrl}");

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    // Attempt to fetch and deserialize JSON into RadioStation list
                    var result = await _http.GetFromJsonAsync<List<RadioStation>>(fullUrl, options);

                    if (result != null && result.Count > 0)
                    {
                        Console.WriteLine($"Got {result.Count} stations from {url}");
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"RadioBrowser error on {url}: {ex.Message}");
                }
            }
        }

        // All mirrors failed — return empty result
        return new List<RadioStation>();
    }

    /// <summary>
    /// Search stations by name with pagination support.
    /// </summary>
    public async Task<List<RadioStation>> SearchByNameAsync(string name, int page = 0, int limit = 30)
    {
        int offset = page * limit;

        var results = await SafeApiGetAsync("/json/stations/search", new()
        {
            ["name_like"] = name,
            ["hidebroken"] = "true",
            ["limit"] = limit.ToString(),
            ["offset"] = offset.ToString()
        });

        return results
            .Where(s => !string.IsNullOrWhiteSpace(s.Name) &&
                        s.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Search stations by tag (genre, category, etc.).
    /// </summary>
    public Task<List<RadioStation>> SearchByTagAsync(string tag, int page = 0, int limit = 30)
    {
        int offset = page * limit;

        return SafeApiGetAsync("/json/stations/search", new()
        {
            ["tag"] = tag,
            ["hidebroken"] = "true",
            ["limit"] = limit.ToString(),
            ["offset"] = offset.ToString()
        });
    }

    /// <summary>
    /// Search stations by country name.
    /// </summary>
    public Task<List<RadioStation>> SearchByCountryAsync(string country, int page = 0, int limit = 30)
    {
        int offset = page * limit;

        return SafeApiGetAsync("/json/stations/search", new()
        {
            ["country"] = country,
            ["hidebroken"] = "true",
            ["limit"] = limit.ToString(),
            ["offset"] = offset.ToString()
        });
    }

    /// <summary>
    /// Search stations by filter options (if null set to Any).
    /// </summary>
    public async Task<List<RadioStation>> SearchStationsAsync(StationSearchFilters filters)
    {
        // Fetch a larger chunk from API to avoid missing valid matches
        const int ApiFetchLimit = 20000;

        var query = new Dictionary<string, object>
        {
            ["name_like"] = filters.Query,
            ["hidebroken"] = "true",
            ["limit"] = ApiFetchLimit.ToString(),
            ["offset"] = "0" // always fetch from start
        };

        if (!string.IsNullOrWhiteSpace(filters.Country))
            query["country"] = filters.Country;

        if (!string.IsNullOrWhiteSpace(filters.Language))
            query["language"] = filters.Language;

        if (!string.IsNullOrWhiteSpace(filters.Tag) && filters.Tag != "Any")
            query["tag"] = filters.Tag;

        if (!string.IsNullOrWhiteSpace(filters.Codec))
            query["codec"] = filters.Codec;

        var results = await SafeApiGetAsync("/json/stations/search", query);

        // Local name filtering
        if (!string.IsNullOrWhiteSpace(filters.Query))
        {
            results = results
                .Where(s => !string.IsNullOrWhiteSpace(s.Name) &&
                            s.Name.StartsWith(filters.Query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Apply paging locally
        return results
            .Skip(filters.Page * filters.Limit)
            .Take(filters.Limit)
            .ToList();
    }


    /// <summary>
    /// Fetches a single radio station from the RadioBrowser API using its UUID.
    /// Returns null if the request fails or the station cannot be resolved.
    /// </summary>
    public async Task<RadioStation?> GetStationByUuidAsync(string uuid)
    {
        try
        {
            var result = await SafeApiGetAsync("/json/stations/byuuid", new()
            {
                ["uuids"] = uuid
            });

            return result.FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }
}
