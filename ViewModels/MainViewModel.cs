using System.Collections.ObjectModel;
using SaharaWave.Models;
using SaharaWave.Services;

namespace SaharaWave.ViewModels;

public class MainViewModel : BaseViewModel
{
    // Service responsible for storing and retrieving the user's favourite station UUIDs
    private readonly FavoritesService _favoritesService = new();

    // Service that communicates with the RadioBrowser API to fetch station data
    private readonly RadioBrowserService _radioService = new();

    // Stores the user's preferred favourites layout.
    private bool _useGridFavorites;

    // Convenience property for the standard list layout.
    public bool UseListFavorites => !UseGridFavorites;

    // Observable list of fully-loaded favourite stations, bound to the UI
    public ObservableCollection<RadioStation> FavoriteStations { get; } = new();

    public string FavoriteHeaderText =>
    FavoriteStations.Count == 0 ? "No Favourite Stations" : "Your Favourite Stations";

    // Page loading message 
    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>
    /// Loads the user's favourite stations by resolving each stored UUID
    /// into a full RadioStation model via the RadioBrowser API.
    /// </summary>
    public async Task LoadFavoritesAsync()
    {
        // Clear existing items before reloading
        FavoriteStations.Clear();

        // Retrieve stored favourite station UUIDs
        var favIds = _favoritesService.GetFavoriteIds();

        // If no favourites exist, nothing to load
        if (favIds.Count == 0)
        {
            OnPropertyChanged(nameof(FavoriteHeaderText));
            return;
        }

        var loadedStations = new List<RadioStation>();

        // Resolve each UUID into a full station model
        foreach (var id in favIds)
        {
            var station = await _radioService.GetStationByUuidAsync(id);

            // Only add stations that successfully resolved
            if (station != null)
                loadedStations.Add(station);
        }

        // Sort alphabetically by station name
        foreach (var station in loadedStations
                     .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase))
        {
            FavoriteStations.Add(station);
        }

        // Notify UI that the header text may have changed
        OnPropertyChanged(nameof(FavoriteHeaderText));
    }

    /// <summary>
    /// Gets or sets whether favourite stations should be
    /// displayed using the compact grid view.
    /// </summary>
    public bool UseGridFavorites
    {
        get => _useGridFavorites;
        set
        {
            if (_useGridFavorites == value)
                return;

            _useGridFavorites = value;

            // Save immediately
            Preferences.Set("UseGridFavorites", value);

            OnPropertyChanged();
            OnPropertyChanged(nameof(UseListFavorites));
        }
    }
}

