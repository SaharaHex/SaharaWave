using SaharaWave.ViewModels;
using SaharaWave.Models;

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

    // Triggered whenever the search text changes
    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        // If the search box is empty, clear results immediately
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            _vm.Stations.Clear();
            return;
        }

        // Perform a trimmed search query
        await _vm.StartSearchAsync(e.NewTextValue.Trim());
    }

    // Fired when the CollectionView reaches the remaining-items threshold
    // Used for infinite scrolling / pagination
    private void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        _vm.LoadMoreCommand.Execute(null);
    }

    // Triggered when a station is selected from the list
    private async void OnStationSelected(object sender, SelectionChangedEventArgs e)
    {
        // Ensure a valid station is selected
        if (e.CurrentSelection.FirstOrDefault() is RadioStation station)
        {
            // Navigate to the player page for the selected station
            await Navigation.PushAsync(new PlayerPage(station));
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

                    // Register hover enter/exit events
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
}
