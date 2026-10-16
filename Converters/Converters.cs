using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace SaharaWave.Converters
{
    /// <summary>
    /// A simple value converter used in XAML bindings to determine whether a string
    /// is non‑empty. This is typically used to control visibility of UI elements
    /// </summary>
    public class StringNotEmptyConverter : IValueConverter
    {
        /// <summary>
        /// Converts a string value into a boolean indicating whether
        /// the string contains any non‑whitespace characters.
        ///
        /// Returns:
        ///     true  → string is not null/empty/whitespace
        ///     false → string is null, empty, or whitespace
        ///
        /// This is used by XAML bindings such as:
        ///     IsVisible="{Binding StatusMessage, Converter={StaticResource StringNotEmptyConverter}}"
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !string.IsNullOrWhiteSpace(value as string);
        }

        /// <summary>
        /// ConvertBack is not used for visibility converters.
        /// Throwing NotImplementedException makes it clear that
        /// reverse conversion is intentionally unsupported.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts a station's favicon URL into a valid image source.
    /// 
    /// Logic:
    ///     - If the favicon string is null, empty, or whitespace → return default_icon.png
    ///     - If the favicon does NOT start with "http://" or "https://" → return default_icon.png
    ///     - Otherwise → return the original favicon URL
    /// </summary>
    public class FaviconFallbackConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var favicon = value as string;

            // Return default icon if favicon is null, empty, whitespace, or not a valid HTTP/HTTPS URL
            if (string.IsNullOrWhiteSpace(favicon) ||
                !(favicon.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                  favicon.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
            {
                return "default_icon.png";
            }

            return favicon;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts a boolean stream status value into a user-friendly string
    /// suitable for display in the Player page.
    /// </summary>
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return value is bool b && b
                ? "✅ Online"
                : "❌ Offline";
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Inverts a boolean value.
    ///
    /// Returns:
    ///     true  → false
    ///     false → true
    ///
    /// This is used by XAML bindings such as:
    ///     IsVisible="{Binding UseGridFavorites,
    ///                 Converter={StaticResource InverseBoolConverter}}"
    ///
    /// allowing one control to be shown while another is hidden.
    /// </summary>
    public class InverseBoolConverter : IValueConverter
    {
        /// <summary>
        /// Inverts the incoming boolean value.
        /// </summary>
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return !(value as bool? ?? false);
        }

        /// <summary>
        /// Inverts the incoming boolean value when converting back.
        /// </summary>
        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return !(value as bool? ?? false);
        }
    }
}
