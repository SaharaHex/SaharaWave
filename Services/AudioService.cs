using LibVLCSharp.Shared;

// Alias prevents namespace conflicts on iOS / MacCatalyst
using VLCMediaPlayer = LibVLCSharp.Shared.MediaPlayer;

namespace SaharaWave.Services;

/// <summary>
/// Global audio engine for the entire app.
/// Ensures only ONE LibVLC MediaPlayer exists at any time.
/// PlayerPage uses this service instead of creating its own VLC instance.
/// </summary>
public class AudioService
{
    private readonly LibVLC _libVLC;
    private VLCMediaPlayer _player;

    // Normalization toggle
    private bool _normalizeEnabled = true;

    // Events forwarded to PlayerPage
    public event EventHandler? PlaybackError;
    public event EventHandler? PlaybackEnded;

    public AudioService()
    {
        Core.Initialize();
        _libVLC = new LibVLC();
        _player = CreatePlayer();
    }

    /// <summary>
    /// Creates a new MediaPlayer and attaches event forwarding.
    /// </summary>
    private VLCMediaPlayer CreatePlayer()
    {
        var p = new VLCMediaPlayer(_libVLC);

        p.EncounteredError += (s, e) => PlaybackError?.Invoke(s, e);
        p.EndReached += (s, e) => PlaybackEnded?.Invoke(s, e);

        return p;
    }

    /// <summary>
    /// Enables or disables normalization + compressor filters.
    /// </summary>
    public void SetNormalization(bool enabled)
    {
        _normalizeEnabled = enabled;
    }

    /// <summary>
    /// Plays a new stream URL. Stops previous playback first.
    /// </summary>
    public void Play(string url)
    {
        Stop();
        _player?.Dispose();
        _player = CreatePlayer();

        var media = new Media(_libVLC, url, FromType.FromLocation);

        if (_normalizeEnabled)
        {
            media.AddOption(":audio-filter=normvol,compressor");

            // Normalization
            media.AddOption(":normvol-level=2.0");

            // Compressor
            media.AddOption(":compressor-ratio=6.0");
            media.AddOption(":compressor-threshold=-18");
            media.AddOption(":compressor-knee=8.0");
            media.AddOption(":compressor-makeup=12.0");
            media.AddOption(":compressor-attack=25");
            media.AddOption(":compressor-release=250");

            media.AddOption(":audio-replay-gain-mode=track");
        }

        //media.AddOption(":audio-track=999"); // temporarily force VLC to drop the audio track, for testing

        _player.Play(media);
    }

    /// <summary>
    /// Stops playback if active.
    /// </summary>
    public void Stop()
    {
        if (_player != null && _player.IsPlaying)
            _player.Stop();
    }

    public void Pause() => _player?.Pause();
    public void Resume() => _player?.SetPause(false);

    public void SetVolume(int volume)
    {
        if (_player != null)
            _player.Volume = volume;
    }

    public int Volume => _player?.Volume ?? 0;
    public bool IsPlaying => _player?.IsPlaying ?? false;

    /// <summary>
    /// Used by PlayerPage for silence detection.
    /// </summary>
    public int AudioTrack => _player?.AudioTrack ?? -1;
}
