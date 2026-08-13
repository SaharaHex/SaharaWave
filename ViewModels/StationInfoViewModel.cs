using CommunityToolkit.Mvvm.ComponentModel;

namespace SaharaWave.ViewModels;

/// <summary>
/// ViewModel representing full metadata for a Radio Browser station.
/// Suitable for PlayerPage or search results.
/// </summary>
public partial class StationInfoViewModel : ObservableObject
{
    // Identity
    [ObservableProperty] private string? stationuuid;
    [ObservableProperty] private string? name;
    [ObservableProperty] private string? homepage;
    [ObservableProperty] private string? favicon;

    // Stream URLs
    [ObservableProperty] private string? url;
    [ObservableProperty] private string? urlResolved;

    // Metadata
    [ObservableProperty] private string? country;
    [ObservableProperty] private string? countrycode;
    [ObservableProperty] private string? state;
    [ObservableProperty] private string? language;
    [ObservableProperty] private string? tags;

    // Audio technical info
    [ObservableProperty] private string? codec;
    [ObservableProperty] private int bitrate;
    [ObservableProperty] private int hls;

    // Popularity
    [ObservableProperty] private int votes;
    [ObservableProperty] private int clickcount;
    [ObservableProperty] private int clicktrend;

    // Health / reliability
    [ObservableProperty] private int lastcheckok;
    [ObservableProperty] private string? lastchecktimeIso8601;
    [ObservableProperty] private string? lastcheckoktimeIso8601;

    // Geo
    [ObservableProperty] private double? geoLat;
    [ObservableProperty] private double? geoLong;

    // Convenience computed properties (use PascalCase properties)
    public bool IsStreamWorking => Lastcheckok == 1;

    public string DisplayBitrate => Bitrate > 0 ? $"{Bitrate} kbps" : "Unknown";

    public string DisplayCodec =>
        string.IsNullOrWhiteSpace(Codec) ? "Unknown" : Codec.ToUpperInvariant();

    public string DisplayLocation =>
        string.IsNullOrWhiteSpace(State)
            ? $"{Country} ({Countrycode})"
            : $"{State}, {Country} ({Countrycode})";

    public string[] TagList =>
        string.IsNullOrWhiteSpace(Tags)
            ? Array.Empty<string>()
            : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public string DisplayTags =>
    TagList.Length == 0
        ? "No tags"
        : string.Join(", ", TagList);

    private bool _isFavorite;

    // Indicates whether the station is currently favourited
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite != value)
            {
                _isFavorite = value;
                OnPropertyChanged();    // Notify bindings that IsFavorite changed
                OnPropertyChanged(nameof(FavoriteIcon));
            }
        }
    }

    public string FavoriteIcon => IsFavorite ? "❤️" : "🤍";

}
