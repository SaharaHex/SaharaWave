using System.Text.Json.Serialization;

namespace SaharaWave.Models;

public class RadioStationLite
{
    // Identity
    [JsonPropertyName("stationuuid")]
    public string? StationUuid { get; set; }

    // Display name
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    // Country
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    // Bitrate
    [JsonPropertyName("bitrate")]
    public int Bitrate { get; set; }

    // Favicon URL
    [JsonPropertyName("favicon")]
    public string? Favicon { get; set; }

    // Stream URL (needed for PlayerPage)
    [JsonPropertyName("url_resolved")]
    public string? UrlResolved { get; set; }

    // Local-only property (not from API)
    public bool IsFavorite { get; set; }

    // Conversion helper
    public static RadioStationLite FromFull(RadioStation full)
    {
        return new RadioStationLite
        {
            StationUuid = full.StationUuid,
            Name = full.Name,
            Country = full.Country,
            Bitrate = full.Bitrate,
            Favicon = full.Favicon,
            UrlResolved = full.UrlResolved,
            IsFavorite = full.IsFavorite
        };
    }
    // Conversion helper
    public RadioStation ToFull()
    {
        return new RadioStation
        {
            StationUuid = StationUuid,
            Name = Name,
            Country = Country,
            Bitrate = Bitrate,
            Favicon = Favicon,
            UrlResolved = UrlResolved,
            IsFavorite = IsFavorite
        };
    }
}
