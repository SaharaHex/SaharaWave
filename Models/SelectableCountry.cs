using System;
using System.Collections.Generic;
using System.Text;

namespace SaharaWave.Models
{
    // Helper class for Settings Page (option: Extra Search Countries)
    public class SelectableCountry
    {
        public string Name { get; set; }
        public bool IsEnabled { get; set; }

        // mark custom countries
        public bool IsCustom { get; set; }
    }
}
