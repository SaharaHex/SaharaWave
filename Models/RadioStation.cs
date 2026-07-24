using System;
using System.Collections.Generic;
using System.Text;

namespace SaharaWave.Models;

public class RadioStation
{
    // Display name of the radio station
    public string? name { get; set; }

    // Fully resolved streaming URL (preferred when available)
    public string? url_resolved { get; set; }

    // Original stream URL provided by the API
    public string? url { get; set; }

    // Country of origin for the station
    public string? country { get; set; }

    // Audio codec used by the stream (e.g., MP3, AAC)
    public string? codec { get; set; }

    // Stream bitrate in kbps
    public int bitrate { get; set; }

    // URL to the station's favicon or logo
    public string? favicon { get; set; }

    // Comma‑separated tags (genre, category, etc.)
    public string? tags { get; set; }
}
