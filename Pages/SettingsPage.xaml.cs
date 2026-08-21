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
}
