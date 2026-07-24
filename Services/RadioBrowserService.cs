using System.Net.Http.Json;
using SaharaWave.Models;

namespace SaharaWave.Services;

public class RadioBrowserService
{
    // Shared HttpClient instance with a reasonable timeout
    private readonly HttpClient _http = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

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

                    // Attempt to fetch and deserialize JSON into RadioStation list
                    var result = await _http.GetFromJsonAsync<List<RadioStation>>(fullUrl);

                    if (result != null)
                        return result;
                }
                catch
                {
                    // Swallow errors and continue to next attempt/mirror
                }
            }
        }

        // All mirrors failed — return empty result
        return new List<RadioStation>();
    }

    /// <summary>
    /// Search stations by name with pagination support.
    /// </summary>
    public Task<List<RadioStation>> SearchByNameAsync(string name, int page = 0, int limit = 30)
    {
        int offset = page * limit;

        return SafeApiGetAsync("/json/stations/search", new()
        {
            ["name"] = name,
            ["hidebroken"] = "true",
            ["limit"] = limit.ToString(),
            ["offset"] = offset.ToString()
        });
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
}
