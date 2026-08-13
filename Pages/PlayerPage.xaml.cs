using LibVLCSharp.Shared;
using SaharaWave.Models;
using SaharaWave.Services;
using SaharaWave.ViewModels;
using System.Runtime.InteropServices;
using VLCMediaPlayer = LibVLCSharp.Shared.MediaPlayer;

namespace SaharaWave.Pages;

public partial class PlayerPage : ContentPage
{
    // Core LibVLC engine instance
    private LibVLC _libVLC;

    // Media player wrapper used to control playback
    private VLCMediaPlayer _mediaPlayer;

    // Tracks whether playback is currently paused
    private bool _isPaused = false;

    // Improve sound
    private bool _normalizeEnabled = true;
    private string _currentStreamUrl;

    // No sound check 
    private IDispatcherTimer _silenceTimer;

    private readonly RadioStation _station;
    private readonly StationInfoViewModel _vm;
    private readonly FavoritesService _favorites = new();

    public PlayerPage(RadioStation station)
    {
        InitializeComponent();

        // Display station name (fallback if missing)
        StationName.Text = station.Name ?? "Now Playing";

        // Prefer resolved URL; fallback to original
        var streamUrl = station.UrlResolved ?? station.Url;

        // Validate stream URL before attempting playback
        if (string.IsNullOrWhiteSpace(streamUrl))
        {
            MainThread.InvokeOnMainThreadAsync(() =>
                DisplayAlertAsync("Error", "This station has no valid stream URL.", "OK")
            );
            return;
        }

        _currentStreamUrl = streamUrl;

        // Initialize LibVLC native libraries
        Core.Initialize();

        // Create LibVLC engine + media player
        _libVLC = new LibVLC();
        _mediaPlayer = new VLCMediaPlayer(_libVLC);

        _mediaPlayer.EncounteredError += OnPlaybackError;
        _mediaPlayer.EndReached += OnPlaybackEnded;

        // Silence detection timer (checks every 5 seconds)
        _silenceTimer = Dispatcher.CreateTimer();
        _silenceTimer.Interval = TimeSpan.FromSeconds(5);
        _silenceTimer.Tick += CheckForSilence;
        _silenceTimer.Start();

        // Set default volume level
        _mediaPlayer.Volume = 70;

        StartPlayback(_currentStreamUrl);

        _station = station;   // store station

        // Create ViewModel from station data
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

        // Initialize favourite state from JSON file
        _vm.IsFavorite = _favorites.IsFavorite(station.StationUuid);

        BindingContext = _vm; // store ViewModel
    }

    // Load and begin playback of the stream
    private void StartPlayback(string url)
    {        
        var media = new Media(_libVLC, url, FromType.FromLocation);

        if (_normalizeEnabled)
        {
            // Combine filters in one option
            media.AddOption(":audio-filter=normvol,compressor");

            // Normalizer settings
            media.AddOption(":normvol-level=1.0"); // 1.0 = target normalized loudness

            // Optional: enable compressor (helps with stations that vary wildly)
            media.AddOption(":compressor-ratio=3.0"); // mild compression
            media.AddOption(":compressor-threshold=-12"); // threshold in dB
            media.AddOption(":compressor-knee=4.0");
            media.AddOption(":compressor-makeup=6.0"); // boosts quiet parts

            // Optional: ReplayGain (if stream supports it)
            media.AddOption(":audio-replay-gain-mode=track");
            media.AddOption(":audio-replay-gain-preamp=0");
            media.AddOption(":audio-replay-gain-default=0");
        }

        //media.AddOption(":audio-track=999"); // temporarily force VLC to drop the audio track, for testing

        ShowStatus(""); // clear text
        _mediaPlayer.Play(media); // begin playback
    }


    // Handles play/pause toggle button
    private void OnPlayPauseClicked(object sender, EventArgs e)
    {
        if (_isPaused)
        {
            // Resume playback
            _mediaPlayer.SetPause(false);
            PlayPauseButton.Text = "Pause";
            _isPaused = false;
        }
        else
        {
            // Pause playback
            _mediaPlayer.Pause();
            PlayPauseButton.Text = "Resume";
            _isPaused = true;
        }
    }

    // Updates player volume when slider changes
    private void OnVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        int volume = (int)e.NewValue;

        _mediaPlayer.Volume = volume;
        VolumeLabel.Text = $"Volume: {volume}";
    }

    // Cleanup when navigating away from the page
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        try
        {
            // Stop playback and release unmanaged resources
            _silenceTimer?.Stop(); // Stop this first
            _mediaPlayer?.Stop();
            _mediaPlayer?.Dispose();
            _libVLC?.Dispose();
        }
        catch
        {
            // Suppress cleanup exceptions — safe fallback
        }
    }

    // Show error messages
    private void ShowStatus(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            try
            {
                if (StatusLabel != null)
                    StatusLabel.Text = message;
            }
            catch
            {
                // UI is not available — ignore
            }
        });
    }

    private async void OnPlaybackError(object? sender, EventArgs e)
    {
        ShowStatus("⚠️ This station could not be played. The stream may be offline or unsupported.");
    }

    private async void OnPlaybackEnded(object? sender, EventArgs e)
    {
        ShowStatus("⚠️ The station stopped unexpectedly. It may have gone offline.");
    }

    private void CheckForSilence(object? sender, EventArgs e)
    {       
        try
        {
            if (_mediaPlayer == null || _mediaPlayer.Media == null)
                return;

            // Only check when VLC thinks it's playing
            if (_mediaPlayer.IsPlaying && _mediaPlayer.Volume > 0)
            {
                int track = _mediaPlayer.AudioTrack;
                // If no audio track is present, stream is silent
                if (track == -1)
                {
                    ShowStatus("🔇 The station is connected but no sound is being played.");
                }
            }
        }
        catch (COMException)
        {
            // VLC is in a transitional state — ignore silently
        }
        catch
        {
            // Ignore any other transient errors
        }
    }


    // Normalization On/Off
    private void OnNormalizeClicked(object sender, EventArgs e)
    {
        _normalizeEnabled = !_normalizeEnabled;

        NormalizeButton.Text = _normalizeEnabled
            ? "Normalization: ON"
            : "Normalization: OFF";

        // Restart playback with new settings
        _mediaPlayer.Stop();
        StartPlayback(_currentStreamUrl);
    }

    // Back To Search
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // Toggle favorite station selection
    private void OnFavoriteClicked(object sender, EventArgs e)
    {
        _favorites.ToggleFavorite(_station);
        _vm.IsFavorite = _favorites.IsFavorite(_station.StationUuid);
    }
}
