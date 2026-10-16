using CommunityToolkit.Mvvm.ComponentModel;
using SaharaWave.Models;
using SaharaWave.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SaharaWave.ViewModels;

public class SettingsViewModel : BindableObject
{
    public ObservableCollection<SelectableCountry> OptionalCountries { get; }
        = new ObservableCollection<SelectableCountry>();

    public ICommand DeleteCountryCommand { get; }

    private bool _useGridFavorites;

    public SettingsViewModel()
    {
        DeleteCountryCommand = new Command<string>(DeleteCountry);

        _useGridFavorites = Preferences.Get("UseGridFavorites", false);

        LoadCountries();
    }

    /// <summary>
    /// Loads all countries into the collection:
    /// - Built‑in countries from UserSettingsService
    /// - Custom countries stored in JSON
    /// Applies enabled flags and sorts the final list.
    /// </summary>
    private void LoadCountries()
    {
        OptionalCountries.Clear();

        // Load built-in
        foreach (var name in UserSettingsService.BuiltInCountries)
        {
            OptionalCountries.Add(new SelectableCountry
            {
                Name = name,
                IsEnabled = UserSettingsService.IsCountryEnabled(name),
                IsCustom = false
            });
        }

        // Load custom from JSON
        foreach (var name in UserSettingsService.LoadCustomCountries())
        {
            OptionalCountries.Add(new SelectableCountry
            {
                Name = name,
                IsEnabled = UserSettingsService.IsCountryEnabled(name),
                IsCustom = true
            });
        }

        SortCountries();
    }

    /// <summary>
    /// Sorts the country list alphabetically
    /// </summary>
    public void SortCountries()
    {
        var sorted = OptionalCountries.OrderBy(c => c.Name).ToList();

        OptionalCountries.Clear();
        foreach (var c in sorted)
            OptionalCountries.Add(c);
    }

    /// <summary>
    /// Removes a country from the list. If the country is custom,
    /// it also removes the entry from JSON storage via UserSettingsService.
    /// </summary>
    private void DeleteCountry(string name)
    {
        var item = OptionalCountries.FirstOrDefault(c =>
            c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (item == null)
            return;

        OptionalCountries.Remove(item);

        if (item.IsCustom)
            UserSettingsService.RemoveCustomCountry(name);

        SortCountries();
    }

    /// <summary>
    /// Saves all country enabled/disabled states to preferences.
    /// Called when the Settings page disappears.
    /// </summary>
    public void Save()
    {
        foreach (var c in OptionalCountries)
            UserSettingsService.SetCountryEnabled(c.Name, c.IsEnabled);
    }

    public bool UseGridFavorites
    {
        get => _useGridFavorites;
        set
        {
            if (_useGridFavorites == value)
                return;

            _useGridFavorites = value;

            Preferences.Set("UseGridFavorites", value);

            OnPropertyChanged();
        }
    }
}
