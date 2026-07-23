using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Audio;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// Audio sub-system behind <see cref="RaylibAssetManager"/>: loads and owns the
/// native sounds/streams, plays them, and holds the mix (master/music volume).
/// Needs the audio device (<see cref="RaylibAudioDevice"/>) initialised first;
/// as with textures, load inside the game loop rather than before <c>host.Run()</c>.
///
/// Phase 1 has no polyphony: per-shot volume/pan/pitch live on the shared
/// <see cref="Sound"/>, so overlapping plays of the same clip share them.
/// Per-voice control comes with sound aliasing in a later phase.
/// </summary>
internal sealed class RaylibAudioAssets : IAudioAssets, IDisposable
{
    private readonly List<Sound> _sounds = [];
    private readonly List<Music> _music = [];

    private float _masterVolume = 1f;
    private float _musicVolume = 1f;
    private Music _currentMusic;
    private bool _musicActive;

    public float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Math.Clamp(value, 0f, 1f);
            ApplyMusicVolume();
        }
    }

    public float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = Math.Clamp(value, 0f, 1f);
            ApplyMusicVolume();
        }
    }

    public SoundHandle LoadSound(string path)
    {
        var sound = Raylib_cs.Raylib.LoadSound(ResolvePath(path));
        _sounds.Add(sound);
        return new SoundHandle(_sounds.Count - 1);
    }

    public MusicHandle LoadMusic(string path)
    {
        var music = Raylib_cs.Raylib.LoadMusicStream(ResolvePath(path));
        _music.Add(music);
        return new MusicHandle(_music.Count - 1);
    }

    public void Unload(SoundHandle sound)
    {
        if (!sound.IsValid || sound.Id >= _sounds.Count)
            return;

        var native = _sounds[sound.Id];
        if (native.Stream.Buffer != IntPtr.Zero)
            Raylib_cs.Raylib.UnloadSound(native);

        _sounds[sound.Id] = default;
    }

    public void Unload(MusicHandle music)
    {
        if (!music.IsValid || music.Id >= _music.Count)
            return;

        var native = _music[music.Id];
        if (native.Stream.Buffer != IntPtr.Zero)
            Raylib_cs.Raylib.UnloadMusicStream(native);

        _music[music.Id] = default;
    }

    public void PlayOneShot(SoundHandle sound, float volume = 1f, float pan = 0.5f, float pitch = 1f)
    {
        if (!sound.IsValid || _masterVolume <= 0f)
            return;

        var native = ResolveSound(sound);
        Raylib_cs.Raylib.SetSoundVolume(native, Math.Clamp(volume, 0f, 1f) * _masterVolume);
        Raylib_cs.Raylib.SetSoundPan(native, Math.Clamp(pan, 0f, 1f));
        Raylib_cs.Raylib.SetSoundPitch(native, MathF.Max(pitch, 0.01f));
        Raylib_cs.Raylib.PlaySound(native);
    }

    public void PlayMusic(MusicHandle music, bool loop = true)
    {
        if (!music.IsValid)
            return;

        var native = ResolveMusic(music);
        native.Looping = loop;

        if (_musicActive)
            Raylib_cs.Raylib.StopMusicStream(_currentMusic);

        _currentMusic = native;
        _musicActive = true;
        Raylib_cs.Raylib.PlayMusicStream(_currentMusic);
        ApplyMusicVolume();
    }

    public void StopMusic()
    {
        if (!_musicActive)
            return;

        Raylib_cs.Raylib.StopMusicStream(_currentMusic);
        _musicActive = false;
        _currentMusic = default;
    }

    public void Update()
    {
        if (_musicActive)
            Raylib_cs.Raylib.UpdateMusicStream(_currentMusic);
    }

    private void ApplyMusicVolume()
    {
        if (_musicActive)
            Raylib_cs.Raylib.SetMusicVolume(_currentMusic, _musicVolume * _masterVolume);
    }

    private Sound ResolveSound(SoundHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _sounds.Count)
            throw new ArgumentOutOfRangeException(
                nameof(handle), handle, "Sound handle does not refer to a loaded sound.");

        return _sounds[handle.Id];
    }

    private Music ResolveMusic(MusicHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _music.Count)
            throw new ArgumentOutOfRangeException(
                nameof(handle), handle, "Music handle does not refer to a loaded stream.");

        return _music[handle.Id];
    }

    private static string ResolvePath(string path)
        => Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);

    public void Dispose()
    {
        foreach (var sound in _sounds)
        {
            if (sound.Stream.Buffer != IntPtr.Zero)
                Raylib_cs.Raylib.UnloadSound(sound);
        }

        foreach (var music in _music)
        {
            if (music.Stream.Buffer != IntPtr.Zero)
                Raylib_cs.Raylib.UnloadMusicStream(music);
        }

        _sounds.Clear();
        _music.Clear();
    }
}
