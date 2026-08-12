using System;
using System.Collections.Generic;
using System.Text;

namespace SaharaWave.Models
{
    public class StationSearchFilters
    {
        public string? Query { get; set; }
        public int Page { get; set; }           // Current pagination page index
        public int Limit { get; set; } = 30;    // Item size to return 

        public string? Country { get; set; }    // Country of origin for the station
        public string? Language { get; set; }   // Language tag (english, spanish, german, french)
        public string? Tag { get; set; }        // Comma‑separated tags (genre, category, etc.) 
        public string? Codec { get; set; }      // Audio codec used by the stream (e.g., MP3, AAC)
    }
}
