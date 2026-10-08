using System;
using System.Collections.Generic;
using System.Text;

namespace SaharaWave.Models
{
    // Represents a country returned by the Radio Browser API
    public class RadioBrowserCountry
    {
        public string Name { get; set; } = "";
        public string Iso_3166_1 { get; set; } = "";
        public int StationCount { get; set; }
    }
}
