using SaharaWave.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace SaharaWave.Services;

public class RadioBrowserService
{
    // Shared HttpClient instance with a reasonable timeout
    private static readonly HttpClient _http = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public RadioBrowserService()
    {
        // Radio Browser requires a meaningful User-Agent
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("SaharaWave/1.0 (https://saharahex.uk)");
        _http.DefaultRequestHeaders.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue("gzip"));
    }

    // List of RadioBrowser API mirrors for redundancy and failover
    private readonly string[] MIRRORS =
    {
        "https://de1.api.radio-browser.info",
        "https://nl1.api.radio-browser.info",
        "https://fr1.api.radio-browser.info",
        "https://uk1.api.radio-browser.info",
        "https://us1.api.radio-browser.info",
        "https://ca1.api.radio-browser.info",
        "https://at1.api.radio-browser.info",
        "https://ch1.api.radio-browser.info",
        "https://api.radio-browser.info" // global fallback
    };

    /// <summary>
    /// Performs a resilient GET request against multiple RadioBrowser mirrors.
    /// Each mirror is attempted up to 3 times before falling back to the next.
    /// Returns an empty list if all mirrors fail.
    /// </summary>
    public async Task<List<RadioStation>> SafeApiGetAsync(string path, Dictionary<string, object> parameters, CancellationToken token = default)
    {
        // Build query string once , Convert parameters into URL-encoded query string
        var queryString = string.Join("&",
            parameters.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value.ToString())}"));

        foreach (var mirror in MIRRORS)
        {
            var fullUrl = $"{mirror}{path}?{queryString}";
            Console.WriteLine($"Trying mirror: {fullUrl}");

            // Retry each mirror up to 3 times
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {                    
                    using var stream = await _http.GetStreamAsync(fullUrl, token)
                                                  .ConfigureAwait(false);
                    // Attempt to fetch and deserialize JSON into RadioStation list
                    var result = await JsonSerializer.DeserializeAsync<List<RadioStation>>(
                        stream,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                        token).ConfigureAwait(false);

                    if (result != null && result.Count > 0)
                    {
                        Console.WriteLine($"Success: {result.Count} stations from {mirror}");
                        return result;
                    }

                    // If result is empty, no need to retry this mirror
                    Console.WriteLine($"Empty result from {mirror}, moving on.");
                    break;
                }
                catch (HttpRequestException ex)
                {
                    // Network/DNS failure → move to next mirror immediately
                    Console.WriteLine($"Mirror failed (network): {mirror} - {ex.Message}");
                    break;
                }
                catch (TaskCanceledException)
                {
                    // Timeout → move to next mirror
                    Console.WriteLine($"Mirror timed out: {mirror}");
                    break;
                }
                catch (Exception ex) when (attempt == 3)
                {
                    // Only log on final attempt
                    Console.WriteLine($"Mirror failed after retries: {mirror} - {ex.Message}");
                }
            }
        }

        Console.WriteLine("All mirrors failed."); // All mirrors failed — return empty result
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
    public async Task<List<RadioStationLite>> SearchStationsAsync(StationSearchFilters filters)
    {
        const int BatchSize = 10000;
        const int TotalBatches = 3; // Run in three batches

        var allResults = new List<RadioStationLite>();

        for (int batch = 0; batch < TotalBatches; batch++)
        {
            int offset = batch * BatchSize;

            var query = new Dictionary<string, object>
            {
                ["name_like"] = filters.Query,
                ["hidebroken"] = "true",
                ["limit"] = BatchSize.ToString(),
                ["offset"] = offset.ToString()
            };

            if (!string.IsNullOrWhiteSpace(filters.Country))
                query["country"] = filters.Country;

            if (!string.IsNullOrWhiteSpace(filters.Language))
                query["language"] = filters.Language;

            if (!string.IsNullOrWhiteSpace(filters.Tag) && filters.Tag != "Any")
                query["tag"] = filters.Tag;

            if (!string.IsNullOrWhiteSpace(filters.Codec))
                query["codec"] = filters.Codec;

            var batchResults = await SafeApiGetAsync("/json/stations/search", query);

            if (batchResults.Count == 0)
                break; // no more results available

            // Convert to Lite + filter immediately (Android-friendly)
            foreach (var s in batchResults)
            {
                if (string.IsNullOrWhiteSpace(s.Name))
                    continue;

                if (!string.IsNullOrWhiteSpace(filters.Query))
                {
                    var searchWords = filters.Query
                        .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    bool matches = searchWords.All(word =>
                        s.Name.Contains(
                            word,
                            StringComparison.OrdinalIgnoreCase));

                    if (!matches)
                        continue;
                }

                var lite = new RadioStationLite
                {
                    StationUuid = s.StationUuid,
                    Name = s.Name,
                    Country = s.Country,
                    Bitrate = s.Bitrate,
                    Favicon = s.Favicon,
                    UrlResolved = s.UrlResolved,
                    IsFavorite = s.IsFavorite
                };

                allResults.Add(lite);
            }

            // Stop early if we already have enough for paging
            if (allResults.Count >= (filters.Page + 1) * filters.Limit)
                break;
        }

        // Apply paging locally
        return allResults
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

    /// <summary>
    /// Downloads the current list of countries from the Radio Browser API.
    ///
    /// The request is attempted against all configured API mirrors until
    /// a successful response is received. Country names are used for
    /// validation and lookup within SaharaWave.
    ///
    /// Returns:
    ///     A list of RadioBrowserCountry objects when successful.
    ///     An empty list if all mirrors fail.
    /// </summary>
    public async Task<List<RadioBrowserCountry>> GetCountriesAsync(
    CancellationToken token = default)
    {
        foreach (var mirror in MIRRORS)
        {
            try
            {
                var url = $"{mirror}/json/countries";

                using var stream = await _http.GetStreamAsync(url, token);

                var result =
                    await JsonSerializer.DeserializeAsync<List<RadioBrowserCountry>>(
                        stream,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        },
                        token);

                if (result?.Count > 0)
                    return result;
            }
            catch
            {
            }
        }

        return [];
    }

    /// <summary>
    /// Downloads the latest country list from Radio Browser and exports it
    /// as a formatted JSON file.
    ///
    /// The exported file can be copied into:
    ///     Resources\Raw\countries.json
    ///
    /// This allows SaharaWave to validate country names locally without
    /// requiring an internet connection.
    ///
    /// In DEBUG builds the generated file is automatically opened for
    /// convenience.
    /// </summary>
    public async Task ExportCountriesJsonAsync()
    {
        var countries = await GetCountriesAsync();

        var json = JsonSerializer.Serialize(
            countries.OrderBy(c => c.Name),
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        var path = Path.Combine(
            FileSystem.AppDataDirectory,
            "countries.json");

        await File.WriteAllTextAsync(path, json);

        Console.WriteLine(path);

        #if DEBUG
                await Launcher.Default.OpenAsync(
                new OpenFileRequest
                {
                    File = new ReadOnlyFile(path)
                });
        #endif
    }

    /// <summary>
    /// Loads the bundled countries.json file from the application package.
    ///
    /// This method is used to validate custom country names entered by
    /// the user. The returned country names match the official Radio Browser
    /// naming and capitalisation exactly.
    ///
    /// Returns:
    ///     A list of RadioBrowserCountry objects.
    ///     An empty list if deserialization fails.
    /// </summary>
    public static async Task<List<RadioBrowserCountry>> LoadCountriesAsync()
    {
        using var stream =
            await FileSystem.OpenAppPackageFileAsync(
                "countries.json");

        using var reader =
            new StreamReader(stream);

        var json =
            await reader.ReadToEndAsync();

        return JsonSerializer.Deserialize<
            List<RadioBrowserCountry>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
                ?? [];
    }
}
