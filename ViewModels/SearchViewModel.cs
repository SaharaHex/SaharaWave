using System.Collections.ObjectModel;
using System.Windows.Input;
using SaharaWave.Models;
using SaharaWave.Services;

namespace SaharaWave.ViewModels;

public class SearchViewModel : BindableObject
{
    // Service responsible for querying the RadioBrowser API
    private readonly RadioBrowserService _service = new();

    // Prevents overlapping search requests
    private bool _isBusy;

    // Prevents overlapping pagination requests
    private bool _isLoadingMore;

    // Current pagination page index
    private int _page = 0;

    // Current search query string
    private string _query = "";

    // Collection bound to the UI list of stations
    public ObservableCollection<RadioStation> Stations { get; } = new();

    // Command used by the UI to trigger pagination
    public ICommand LoadMoreCommand { get; }

    public ObservableCollection<string> Countries { get; } =
    new() { "Any", "United Kingdom", "United States", "Germany", "France" };

    public ObservableCollection<string> Languages { get; } =
        new() { "Any", "english", "spanish", "german", "french" };

    public ObservableCollection<string> Tags { get; } =
        new() { "Any", "pop", "rock", "news", "jazz", "classical", "sports", "talk" };

    public ObservableCollection<string> Codecs { get; } =
        new() { "Any", "MP3", "AAC", "OGG" };

    // Filter Options
    public string SelectedCountry { get; set; } = "Any";
    public string SelectedLanguage { get; set; } = "Any";
    public string SelectedTag { get; set; } = "Any";
    public string SelectedCodec { get; set; } = "Any";

    private readonly FavoritesService _favorites = new();

    public SearchViewModel()
    {
        // Bind LoadMoreCommand to async pagination logic
        LoadMoreCommand = new Command(async () => await LoadMoreAsync());
    }

    /// <summary>
    /// Starts a new search, resets pagination, and loads the first page.
    /// </summary>
    public async Task StartSearchAsync(string query)
    {
        // Avoid starting a new search while one is already running
        if (_isBusy)
            return;

        _isBusy = true;
        _query = query;
        _page = 0;

        // Clear previous results
        Stations.Clear();

        // Yield to UI thread to keep the interface responsive
        await Task.Yield();

        // Load first page of results
        await LoadMoreAsync();

        _isBusy = false;
    }

    /// <summary>
    /// Loads the next page of results and appends them to the collection.
    /// </summary>
    private async Task LoadMoreAsync()
    {
        // Prevent duplicate loads or invalid queries
        if (_isLoadingMore || string.IsNullOrWhiteSpace(_query))
            return;

        _isLoadingMore = true;

        // Yield to UI thread for smoother scrolling
        await Task.Yield();

        // Small delay to create a natural "infinite scroll" feel
        await Task.Delay(150);

        // Fetch next page of results
        var results = await _service.SearchStationsAsync(new StationSearchFilters
        {
            Query = _query,
            Page = _page,
            Limit = 30,
            Country = SelectedCountry != "Any" ? SelectedCountry : null,
            Language = SelectedLanguage != "Any" ? SelectedLanguage : null,
            Tag = SelectedTag != "Any" ? SelectedTag : null,
            Codec = SelectedCodec != "Any" ? SelectedCodec : null
        });


        // Append results to observable collection
        foreach (var station in results)
        {
            station.IsFavorite = _favorites.IsFavorite(station.StationUuid);
            Console.WriteLine($"Search '{_query}' page {_page} returned {results.Count} stations");
            Stations.Add(station);
        }

        // Advance pagination index
        _page++;

        _isLoadingMore = false;
    }

    /// <summary>
    /// Toggle favorite station selection
    /// </summary>
    public ICommand ToggleFavoriteCommand => new Command<RadioStation>(station =>
    {
        _favorites.ToggleFavorite(station);
        station.IsFavorite = _favorites.IsFavorite(station.StationUuid);
    });

}
