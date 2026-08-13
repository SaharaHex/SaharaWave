using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SaharaWave.Models;

public class RadioStation
{
    // Identity
    [JsonPropertyName("stationuuid")]
    public string? StationUuid { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }       // Display name of the radio station
    [JsonPropertyName("homepage")]
    public string? Homepage { get; set; }
    [JsonPropertyName("favicon")]
    public string? Favicon { get; set; }    // URL to the station's favicon or logo

    // Stream URLs
    [JsonPropertyName("url")]
    public string? Url { get; set; }        // Original stream URL provided by the API
    [JsonPropertyName("url_resolved")]
    public string? UrlResolved { get; set; } // Fully resolved streaming URL (preferred when available)

    // Metadata
    [JsonPropertyName("country")]
    public string? Country { get; set; }    // Country of origin for the station
    [JsonPropertyName("countrycode")]
    public string? CountryCode { get; set; }
    [JsonPropertyName("state")]
    public string? State { get; set; }
    [JsonPropertyName("language")]
    public string? Language { get; set; }
    [JsonPropertyName("tags")]
    public string? Tags { get; set; }       // Comma‑separated tags (genre, category, etc.)

    // Audio technical info
    [JsonPropertyName("codec")]
    public string? Codec { get; set; }     // Audio codec used by the stream (e.g., MP3, AAC)
    [JsonPropertyName("bitrate")]
    public int Bitrate { get; set; }       // Stream bitrate in kbps
    [JsonPropertyName("hls")]
    public int Hls { get; set; }


    // Popularity
    [JsonPropertyName("votes")]
    public int Votes { get; set; }
    [JsonPropertyName("clickcount")]
    public int ClickCount { get; set; }
    [JsonPropertyName("clicktrend")]
    public int ClickTrend { get; set; }

    // Health / reliability
    [JsonPropertyName("lastcheckok")]
    public int LastCheckOk { get; set; }
    [JsonPropertyName("lastchecktime_iso8601")]
    public string? LastCheckTimeIso8601 { get; set; }
    [JsonPropertyName("lastcheckoktime_iso8601")]
    public string? LastCheckOkTimeIso8601 { get; set; }

    // Geo
    [JsonPropertyName("geo_lat")]
    public double? GeoLat { get; set; }
    [JsonPropertyName("geo_long")]
    public double? GeoLong { get; set; }

    // Favourite station
    public bool IsFavorite { get; set; }
}
