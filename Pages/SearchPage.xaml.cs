using SaharaWave.Models;
using SaharaWave.Services;
using SaharaWave.ViewModels;

namespace SaharaWave.Pages;

public partial class SearchPage : ContentPage
{
    // ViewModel instance that handles search logic and station data
    private readonly SearchViewModel _vm = new();

    public SearchPage()
    {
        InitializeComponent();
        // Bind the page UI to the SearchViewModel
        BindingContext = _vm;
    }

    // Triggered when a station is selected from the list
    private async void OnStationSelected(object sender, SelectionChangedEventArgs e)
    {
        // Ensure a valid station is selected
        if (e.CurrentSelection.FirstOrDefault() is RadioStationLite station)
        {
            // Navigate to the player page for the selected station
            var audio = App.Services.GetService<AudioService>();
            await Navigation.PushAsync(new PlayerPage(station, audio));
        }
    }

    // Adds pointer hover effects on desktop platforms (Windows / MacCatalyst)
    private void OnBorderLoaded(object sender, EventArgs e)
    {
#if WINDOWS || MACCATALYST
        if (sender is Border border)
        {
            // Prevent adding duplicate gesture recognizers
            if (!border.GestureRecognizers.OfType<PointerGestureRecognizer>().Any())
            {
                var pointer = new PointerGestureRecognizer();
                pointer.PointerEntered += OnItemPointerEntered;
                pointer.PointerExited += OnItemPointerExited;
                border.GestureRecognizers.Add(pointer);
            }
        }
#endif
    }

    // Desktop hover effect: highlight background + border
    private void OnItemPointerEntered(object sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            border.BackgroundColor = Color.FromArgb("#F0F0F0");
            border.Stroke = Color.FromArgb("#AAA");
        }
    }

    // Desktop hover effect: revert to default styling
    private void OnItemPointerExited(object sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            border.BackgroundColor = Colors.White;
            border.Stroke = Color.FromArgb("#DDD");
        }
    }

    private void OnReloadCountriesClicked(object sender, EventArgs e)
    {
        _vm.ReloadCountries();
    }

    private void OnReloadPressed(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            _ = btn.ScaleToAsync(1.2, 100); // Slight zoom
            btn.Opacity = 0.6;     // Dim effect
        }
    }

    private void OnReloadReleased(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            _ = btn.ScaleToAsync(1.0, 100); // Back to normal
            btn.Opacity = 1.0;
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
