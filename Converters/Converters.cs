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
}
