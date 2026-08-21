using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Storage;

namespace SaharaWave.Services
{
    public static class UserSettingsService
    {
        public static bool IsCountryEnabled(string country)
        {
            return Preferences.Get($"Country_{country}", false);
        }

        public static void SetCountryEnabled(string country, bool enabled)
        {
            Preferences.Set($"Country_{country}", enabled);
        }
    }
}
