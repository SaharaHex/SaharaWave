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
    private bool _isLoading;

    // Current pagination page index
    private int _page = 0;
    private bool _hasMoreResults = true;

    // Current search query string
    private string _query = "";
    private string _searchText = "";
    private string _statusMessage = "";

    // Collection bound to the UI list of stations
    public ObservableCollection<RadioStationLite> Stations { get; } = new();

    // Command used by the UI to trigger pagination
    public ICommand LoadMoreCommand { get; }

    public ObservableCollection<string> Countries { get; } =
    new() { "Any", "United Kingdom", "United States", "France", "Germany"};

    private readonly string[] DefaultCountries =
    {
        "Any", "United Kingdom", "United States", "France", "Germany"
    };

    public ObservableCollection<string> Languages { get; } =
        new() { "Any", "english", "spanish", "french", "arabic", "german", "russian"};

    public ObservableCollection<string> Tags { get; } =
        new() { "Any", "pop", "classical", "jazz", "news", "rock", "sports", "talk" };

    public ObservableCollection<string> Codecs { get; } =
        new() { "Any", "MP3", "AAC", "OGG" };

    private CancellationTokenSource _debounceCts;
    private const int DebounceDelay = 2000; // 2 second

    /// <summary>
    /// Bindable Search Text
    /// </summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();

                // Trigger search when user types
                TriggerSearchIfTextPresent();
            }
        }
    }

    /// <summary>
    /// Filters (with auto-search)
    /// </summary>
    private string _selectedCountry = "Any";
    public string SelectedCountry
    {
        get => _selectedCountry;
        set
        {
            if (_selectedCountry != value)
            {
                _selectedCountry = value;
                OnPropertyChanged();
                TriggerSearchIfTextPresent();
            }
        }
    }

    private string _selectedLanguage = "Any";
    public string SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (_selectedLanguage != value)
            {
                _selectedLanguage = value;
                OnPropertyChanged();
                TriggerSearchIfTextPresent();
            }
        }
    }

    private string _selectedTag = "Any";
    public string SelectedTag
    {
        get => _selectedTag;
        set
        {
            if (_selectedTag != value)
            {
                _selectedTag = value;
                OnPropertyChanged();
                TriggerSearchIfTextPresent();
            }
        }
    }

    private string _selectedCodec = "Any";
    public string SelectedCodec
    {
        get => _selectedCodec;
        set
        {
            if (_selectedCodec != value)
            {
                _selectedCodec = value;
                OnPropertyChanged();
                TriggerSearchIfTextPresent();
            }
        }
    }

    private readonly FavoritesService _favorites = new();

    public SearchViewModel()
    {
        // Bind LoadMoreCommand to async pagination logic
        LoadMoreCommand = new Command(async () => await LoadMoreAsync());
        LoadExtraCountries();
    }
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Trigger search when filters or text change
    /// </summary>
    private void TriggerSearchIfTextPresent()
    {
        // Cancel previous debounce
        _debounceCts?.Cancel();
        _debounceCts = new CancellationTokenSource();

        _ = DebounceSearchAsync(_debounceCts.Token);
    }

    /// <summary>
    /// Waits for a short debounce delay before executing the search.
    /// </summary>
    private async Task DebounceSearchAsync(CancellationToken token)
    {
        try
        {
            // Wait for user to stop typing
            await Task.Delay(DebounceDelay, token);

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                StatusMessage = "Search text is empty";
                Stations.Clear();
                return;
            }

            StatusMessage = "Searching…";

            await StartSearchAsync(SearchText.Trim());
        }
        catch (TaskCanceledException)
        {
            // User typed again — ignore
        }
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
        IsLoading = true;
        StatusMessage = "Searching…";

        _query = query;
        _page = 0;
        _hasMoreResults = true;   //reset

        // Clear previous results
        Stations.Clear();

        // Yield to UI thread to keep the interface responsive
        await Task.Yield();

        // Load first page of results
        await LoadMoreAsync();

        //StatusMessage = "";
        IsLoading = false;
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
        IsLoading = true;
        StatusMessage = "Loading more stations…";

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

        // If no results, stop infinite scroll
        if (results.Count == 0)
        {
            _hasMoreResults = false;
            if (_page == 0) // First page: nothing found at all
            {
                StatusMessage = "No stations found — try adding filters to narrow the search";
            }
            else // Later pages: user reached the end of the list
            {                
                StatusMessage = "No more stations";
            }
            IsLoading = false;
            _isLoadingMore = false;
            return;
        }

        // Append results to observable collection
        foreach (var station in results)
        {
            station.IsFavorite = _favorites.IsFavorite(station.StationUuid);
            Console.WriteLine($"Search '{_query}' page {_page} returned {results.Count} stations");
            Stations.Add(station);
        }

        // Advance pagination index
        _page++;

        StatusMessage = "";
        IsLoading = false;
        _isLoadingMore = false;
    }

    /// <summary>
    /// Toggle favorite station selection
    /// </summary>
    public ICommand ToggleFavoriteCommand => new Command<RadioStationLite>(station =>
    {
        _favorites.ToggleFavorite(station.StationUuid);
        station.IsFavorite = _favorites.IsFavorite(station.StationUuid);
    });

    /// <summary>
    /// Load built-in + custom enabled countries
    /// </summary>
    private void LoadExtraCountries()
    {
        Countries.Clear();

        // Add default countries
        foreach (var c in DefaultCountries)
            Countries.Add(c);

        // Add enabled built-in + custom countries
        var enabled = UserSettingsService.GetAllEnabledCountries();

        foreach (var country in enabled)
        {
            if (!Countries.Contains(country))
                Countries.Add(country);
        }
    }

    /// <summary>
    /// Reload built-in + custom enabled countries
    /// </summary>
    public void ReloadCountries()
    {
        LoadExtraCountries();
        SelectedCountry = SelectedLanguage = SelectedTag = SelectedCodec = "Any"; // default
    }


}
