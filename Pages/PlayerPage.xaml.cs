using LibVLCSharp.Shared;
using SaharaWave.Models;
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

    public PlayerPage(RadioStation station)
    {
        InitializeComponent();

        // Display station name (fallback if missing)
        StationName.Text = station.name ?? "Now Playing";

        // Prefer resolved URL; fallback to original
        var streamUrl = station.url_resolved ?? station.url;

        // Validate stream URL before attempting playback
        if (string.IsNullOrWhiteSpace(streamUrl))
        {
            MainThread.InvokeOnMainThreadAsync(() =>
                DisplayAlertAsync("Error", "This station has no valid stream URL.", "OK")
            );
            return;
        }

        // Initialize LibVLC native libraries
        Core.Initialize();

        // Create LibVLC engine + media player
        _libVLC = new LibVLC();
        _mediaPlayer = new VLCMediaPlayer(_libVLC);

        // Set default volume level
        _mediaPlayer.Volume = 70;

        // Load and begin playback of the stream
        var media = new Media(_libVLC, streamUrl, FromType.FromLocation);
        _mediaPlayer.Play(media);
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
}
