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

        // Ensure first letter is uppercase
        name = char.ToUpper(name[0]) + name.Substring(1);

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
}
