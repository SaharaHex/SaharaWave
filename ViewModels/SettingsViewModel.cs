using SaharaWave.Models;
using SaharaWave.Services;
using System.Collections.ObjectModel;

namespace SaharaWave.ViewModels;

public class SettingsViewModel : BindableObject
{
    public ObservableCollection<SelectableCountry> OptionalCountries { get; }

    public SettingsViewModel()
    {
        // Extra Search Countries, If edited update LoadExtraCountries in SearchViewModel
        OptionalCountries = new ObservableCollection<SelectableCountry>
        {
            new() { Name = "Canada", IsEnabled = UserSettingsService.IsCountryEnabled("Canada") },
            new() { Name = "Spain", IsEnabled = UserSettingsService.IsCountryEnabled("Spain") },
            new() { Name = "Italy", IsEnabled = UserSettingsService.IsCountryEnabled("Italy") },
            new() { Name = "Australia", IsEnabled = UserSettingsService.IsCountryEnabled("Australia") },
            new() { Name = "Brazil", IsEnabled = UserSettingsService.IsCountryEnabled("Brazil") },
            new() { Name = "Mexico", IsEnabled = UserSettingsService.IsCountryEnabled("Mexico") },
            new() { Name = "Japan", IsEnabled = UserSettingsService.IsCountryEnabled("Japan") },
            new() { Name = "China", IsEnabled = UserSettingsService.IsCountryEnabled("China") },
            new() { Name = "South Africa", IsEnabled = UserSettingsService.IsCountryEnabled("South Africa") },
            new() { Name = "Egypt", IsEnabled = UserSettingsService.IsCountryEnabled("Egypt") },
            new() { Name = "Malaysia", IsEnabled = UserSettingsService.IsCountryEnabled("Malaysia") },
            new() { Name = "Nigeria", IsEnabled = UserSettingsService.IsCountryEnabled("Nigeria") },
            new() { Name = "Russia", IsEnabled = UserSettingsService.IsCountryEnabled("Russia") },
            new() { Name = "Jamaica", IsEnabled = UserSettingsService.IsCountryEnabled("Jamaica") },
            new() { Name = "Hong Kong", IsEnabled = UserSettingsService.IsCountryEnabled("Hong Kong") },
            new() { Name = "Norway", IsEnabled = UserSettingsService.IsCountryEnabled("Norway") }
        };

        // Sort alphabetically
        OptionalCountries = new ObservableCollection<SelectableCountry>(
            OptionalCountries.OrderBy(c => c.Name)
        );
    }

    public void Save()
    {
        foreach (var c in OptionalCountries)
            UserSettingsService.SetCountryEnabled(c.Name, c.IsEnabled);
    }
}
