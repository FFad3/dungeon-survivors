using DungeonSurvivors.Engine.Audio;

namespace DungeonSurvivors.Engine.Assets;

/// <summary>
/// The audio subsystem, reached via <see cref="IAssetManager.Audio"/>. Audio
/// clips are assets, so loading lives here alongside playback and the mix
/// (master/music volume) — one member for everything audio. Sounds are
/// fire-and-forget one-shots; music is a single streamed track.
/// </summary>
public interface IAudioAssets
{
    /// <summary>Global gain applied to everything (0..1).</summary>
    float MasterVolume { get; set; }

    /// <summary>Gain applied to the music track, before <see cref="MasterVolume"/> (0..1).</summary>
    float MusicVolume { get; set; }

    SoundHandle LoadSound(string path);

    MusicHandle LoadMusic(string path);

    void Unload(SoundHandle sound);

    void Unload(MusicHandle music);

    /// <summary>
    /// Plays a fire-and-forget sound effect. <paramref name="volume"/> is the
    /// per-shot gain (0..1) before master; <paramref name="pan"/> is 0 left,
    /// 0.5 centre, 1 right; <paramref name="pitch"/> multiplies playback speed.
    /// </summary>
    void PlayOneShot(SoundHandle sound, float volume = 1f, float pan = 0.5f, float pitch = 1f);

    /// <summary>Starts the given track as the single active music stream.</summary>
    void PlayMusic(MusicHandle music, bool loop = true);

    /// <summary>Stops the active music stream, if any.</summary>
    void StopMusic();

    /// <summary>
    /// Per-frame pump for streamed audio. Called by the engine loop once per
    /// frame; gameplay does not need to call it.
    /// </summary>
    void Update();
}
