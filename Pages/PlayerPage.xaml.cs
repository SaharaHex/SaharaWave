using SaharaWave.Models;
using SaharaWave.Services;
using SaharaWave.ViewModels;
using System.Runtime.InteropServices;

namespace SaharaWave.Pages;

/// <summary>
/// Player UI page. All audio is handled by AudioService.
/// This page only manages UI, timers, silence detection, favorites, and metadata.
/// </summary>
public partial class PlayerPage : ContentPage
{
    private readonly AudioService _audio;

    private bool _isPaused = false;
    private bool _isClosing = false;
    private bool _normalizeEnabled = true;
    private string _currentStreamUrl;

    private IDispatcherTimer _silenceTimer;

    private readonly RadioStation _station;
    private readonly StationInfoViewModel _vm;
    private readonly FavoritesService _favorites = new();

    public PlayerPage(RadioStation station, AudioService audio)
    {
        InitializeComponent();

        _audio = audio;

        // Subscribe to audio events
        _audio.PlaybackError += OnPlaybackError;
        _audio.PlaybackEnded += OnPlaybackEnded;

        // Network connectivity monitoring
        Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;

        StationName.Text = station.Name ?? "Now Playing";

        var streamUrl = station.UrlResolved ?? station.Url;

        if (string.IsNullOrWhiteSpace(streamUrl))
        {
            MainThread.InvokeOnMainThreadAsync(() =>
                DisplayAlertAsync("Error", "This station has no valid stream URL.", "OK")
            );
            return;
        }

        _currentStreamUrl = streamUrl;

        // Silence detection timer
        _silenceTimer = Dispatcher.CreateTimer();
        _silenceTimer.Interval = TimeSpan.FromSeconds(5);
        _silenceTimer.Tick += CheckForSilence;
        _silenceTimer.Start();

        // User-selected default volume
        int defaultVolume =
            Preferences.Get("DefaultVolume", 70);

        VolumeSlider.Value = defaultVolume;
        VolumeLabel.Text = $"Volume: {defaultVolume}";
       
        // Start playback
        _audio.Play(_currentStreamUrl);
        _audio.SetVolume(defaultVolume);

        _station = station;

        // Build ViewModel
        _vm = new StationInfoViewModel
        {
            Stationuuid = station.StationUuid,
            Name = station.Name,
            Homepage = station.Homepage,
            Favicon = station.Favicon,
            Url = station.Url,
            UrlResolved = station.UrlResolved,
            Country = station.Country,
            Countrycode = station.CountryCode,
            State = station.State,
            Language = station.Language,
            Tags = station.Tags,
            Codec = station.Codec,
            Bitrate = station.Bitrate,
            Hls = station.Hls,
            Votes = station.Votes,
            Clickcount = station.ClickCount,
            Clicktrend = station.ClickTrend,
            Lastcheckok = station.LastCheckOk,
            LastchecktimeIso8601 = station.LastCheckTimeIso8601,
            LastcheckoktimeIso8601 = station.LastCheckOkTimeIso8601,
            GeoLat = station.GeoLat,
            GeoLong = station.GeoLong
        };

        _vm.IsFavorite = _favorites.IsFavorite(station.StationUuid);

        BindingContext = _vm;
    }

    // Swich from Lite to Full RadioStation object
    public PlayerPage(RadioStationLite lite, AudioService audio)
    : this(lite.ToFull(), audio)
    {
    }

    // Pause / Resume
    private void OnPlayPauseClicked(object sender, EventArgs e)
    {
        if (_isPaused)
        {
            _audio.Resume();
            PlayPauseButton.Text = "Pause";
            _isPaused = false;
        }
        else
        {
            _audio.Pause();
            PlayPauseButton.Text = "Resume";
            _isPaused = true;
        }
    }

    // Volume slider
    private void OnVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        int volume = (int)e.NewValue;
        _audio.SetVolume(volume);
        VolumeLabel.Text = $"Volume: {volume}";
    }

    // Cleanup
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _isClosing = true;

        // Unsubscribe events
        Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
        _audio.PlaybackError -= OnPlaybackError;
        _audio.PlaybackEnded -= OnPlaybackEnded;

        try
        {
            _silenceTimer?.Stop();
            _audio.Stop();
        }
        catch { }
    }

    // UI status
    private void ShowStatus(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (StatusLabel != null)
                StatusLabel.Text = message;
        });
    }

    /// Clears any current playback status message.
    private void ClearStatus()
    {
        ShowStatus(string.Empty);
    }

    // Error event from AudioService
    private void OnPlaybackError(object? sender, EventArgs e)
    {
        ShowStatus("⚠️ This station could not be played. The stream may be offline or unsupported.");
    }

    // End-of-stream event from AudioService
    private void OnPlaybackEnded(object? sender, EventArgs e)
    {
        ShowStatus("⚠️ The station stopped unexpectedly. It may have gone offline.");
    }

    // Silence detection
    private void CheckForSilence(object? sender, EventArgs e)
    {
        try
        {
            if (!_audio.IsPlaying)
                return;

            if (_audio.Volume > 0)
            {
                int track = _audio.AudioTrack;

                if (track == -1)
                {
                    ShowStatus("🔇 The station is connected but no sound is being played.");
                }
            }
        }
        catch (COMException)
        {
            // VLC transitional state
        }
        catch
        {
            // Ignore
        }
    }

    /// <summary>
    /// Called whenever the device's internet connectivity changes.
    /// Automatically attempts to reconnect when internet access returns.
    /// </summary>
    private void OnConnectivityChanged( object? sender, ConnectivityChangedEventArgs e)
    {
        if (_isClosing)
            return;

        if (e.NetworkAccess != NetworkAccess.Internet)
        {
            ShowStatus(
                "📡 Internet connection lost. Waiting for connection...");
            return;
        }

        if (_audio.IsPlaying)
        {
            ClearStatus();
            return;
        }

        ShowStatus(
            "📶 Internet connection restored. Reconnecting...");

        _audio.Stop();
        _audio.Play(_currentStreamUrl);

        ClearStatus();
    }

    // Normalization toggle
    private void OnNormalizeClicked(object sender, EventArgs e)
    {
        ClearStatus();

        _normalizeEnabled = !_normalizeEnabled;

        NormalizeButton.Text = _normalizeEnabled
            ? "Normalization: ON"
            : "Normalization: OFF";

        _audio.Stop();
        _audio.SetNormalization(_normalizeEnabled);
        _audio.Play(_currentStreamUrl);

        // Playback restarted
        _isPaused = false;
        PlayPauseButton.Text = "Pause";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void OnFavoriteClicked(object sender, EventArgs e)
    {
        _favorites.ToggleFavorite(_station.StationUuid);
        _vm.IsFavorite = _favorites.IsFavorite(_station.StationUuid);
    }
}
