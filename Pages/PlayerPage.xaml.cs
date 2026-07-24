using LibVLCSharp.Shared;
using SaharaWave.Models;
using SaharaWave.ViewModels;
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

        // Set default volume level
        _mediaPlayer.Volume = 70;

        StartPlayback(_currentStreamUrl);

        // Create ViewModel from station data
        var vm = new StationInfoViewModel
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

        BindingContext = vm;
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
            _mediaPlayer?.Stop();
            _mediaPlayer?.Dispose();
            _libVLC?.Dispose();
        }
        catch
        {
            // Suppress cleanup exceptions — safe fallback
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

}
