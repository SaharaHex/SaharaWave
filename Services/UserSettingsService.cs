using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace SaharaWave.Services
{
    public static class UserSettingsService
    {
        private static readonly string CustomCountriesPath =
            Path.Combine(FileSystem.AppDataDirectory, "saharaWaveCustomCountries.json");

        //  Built-in enabled flags 
        public static bool IsCountryEnabled(string country)
        {
            return Preferences.Get($"Country_{country}", false);
        }

        public static void SetCountryEnabled(string country, bool enabled)
        {
            Preferences.Set($"Country_{country}", enabled);
        }

        //  Custom country JSON storage
        public static List<string> LoadCustomCountries()
        {
            try
            {
                if (!File.Exists(CustomCountriesPath))
                    return new List<string>();

                var json = File.ReadAllText(CustomCountriesPath);
                return JsonSerializer.Deserialize<List<string>>(json)
                       ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        private static void SaveCustomCountries(List<string> countries)
        {
            var json = JsonSerializer.Serialize(countries);
            File.WriteAllText(CustomCountriesPath, json);
        }

        //  Add custom country
        public static void AddCustomCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country))
                return;

            var list = LoadCustomCountries();

            if (!list.Contains(country, StringComparer.OrdinalIgnoreCase))
            {
                list.Add(country);
                SaveCustomCountries(list);
            }

            // Enable by default
            Preferences.Set($"Country_{country}", true);
        }

        //  Remove custom country
        public static void RemoveCustomCountry(string country)
        {
            var list = LoadCustomCountries();

            list.RemoveAll(c => c.Equals(country, StringComparison.OrdinalIgnoreCase));
            SaveCustomCountries(list);

            Preferences.Remove($"Country_{country}");
        }

        //  Get all countries (Built-in + Custom)
        public static IEnumerable<string> GetAllSavedCountries()
        {
            var builtIn = BuiltInCountries;
            var custom = LoadCustomCountries();

            return builtIn.Concat(custom);
        }
      
        //  Get only enabled countries
        public static IEnumerable<string> GetAllEnabledCountries()
        {
            return GetAllSavedCountries()
                .Where(c => IsCountryEnabled(c));
        }

        //  Built-in list
        public static readonly string[] BuiltInCountries =
        {
            "Canada", "Spain", "Italy", "Australia", "Brazil",
            "Mexico", "Japan", "China", "South Africa", "Egypt",
            "Malaysia", "Nigeria", "Russia", "Jamaica", "Hong Kong",
            "Norway"
        };
    }
}
