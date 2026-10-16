using SaharaWave.Models;
using SaharaWave.Services;
using SaharaWave.ViewModels;

namespace SaharaWave.Pages;

public partial class SettingsPage : ContentPage
{
    private readonly FavoritesService _favorites = new();

    public SettingsPage()
    {
        InitializeComponent();
        BindingContext = new SettingsViewModel();

        var volume = Preferences.Get("DefaultVolume", 70);

        DefaultVolumeSlider.Value = volume;
        DefaultVolumeLabel.Text = $"{volume}%";
    }

    private async void OnClearFavoritesClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Confirm",
            "Are you sure you want to remove all favourite stations?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        // Delete the JSON file
        var path = Path.Combine(FileSystem.AppDataDirectory, "saharaWaveFavorites.json");

        if (File.Exists(path))
            File.Delete(path);

        await DisplayAlertAsync("Done", "Favourite stations have been cleared.", "OK");

        // Refresh MainPage
        await Navigation.PopAsync();
    }

    private void OnLightThemeClicked(object sender, EventArgs e)
    {
        Preferences.Set("AppTheme", "Light");
        Application.Current.UserAppTheme = AppTheme.Light;
    }

    private void OnDarkThemeClicked(object sender, EventArgs e)
    {
        Preferences.Set("AppTheme", "Dark");
        Application.Current.UserAppTheme = AppTheme.Dark;
    }

    private void OnSystemThemeClicked(object sender, EventArgs e)
    {
        Preferences.Set("AppTheme", "System");
        Application.Current.UserAppTheme = AppTheme.Unspecified;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (BindingContext is SettingsViewModel vm)
            vm.Save();   // Save all checkbox selections
    }

    private async void OnAddCountryClicked(object sender, EventArgs e)
    {
        string name = CustomCountryEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync("Error", "Please enter a valid country name.", "OK");
            return;
        }

        var countries = await RadioBrowserService.LoadCountriesAsync();

        var match = countries.FirstOrDefault(
            c => c.Name.Equals(
            name,
            StringComparison.OrdinalIgnoreCase));

        if (match == null)
        {
            await DisplayAlertAsync(
                "Invalid Country",
                $"'{name}' is not a recognised Radio Browser country.",
                "OK");

            return;
        }

        // Use the official name from countries.json
        name = match.Name;

        if (BindingContext is SettingsViewModel vm)
        {
            // Prevent duplicates
            if (vm.OptionalCountries.Any(c =>
                c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                await DisplayAlertAsync("Info", "This country is already in the list.", "OK");
                return;
            }

            // Add new selectable country
            vm.OptionalCountries.Add(new SelectableCountry
            {
                Name = name,
                IsEnabled = true,
                IsCustom = true
            });

            vm.SortCountries();

            // Save immediately to JSON + enable flag
            UserSettingsService.AddCustomCountry(name);

            CustomCountryEntry.Text = "";
            await DisplayAlertAsync("Added", $"{name} has been added.", "OK");
        }
    }

    // Only used to import up to date countries list
    private async void OnExportCountriesClicked(object sender, EventArgs e)
    {
        var service = new RadioBrowserService();

        await service.ExportCountriesJsonAsync();

        await DisplayAlertAsync(
            "Done",
            "countries.json exported",
            "OK");
    }

    // Set default volume
    private void OnDefaultVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        int volume = (int)e.NewValue;

        Preferences.Set("DefaultVolume", volume);

        DefaultVolumeLabel.Text = $"{volume}%";
    }
}
