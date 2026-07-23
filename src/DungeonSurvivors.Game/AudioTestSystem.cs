using DungeonSurvivors.Engine.Audio;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Systems;

/// <summary>
/// Phase 1 audio smoke test. Loads a beep once and plays it on Space — proving
/// the whole audio path flows through <c>context.Assets.Audio</c>
/// (load + playback under one asset category). Delete once real gameplay sounds
/// exist.
/// </summary>
public sealed class AudioTestSystem : ISystem
{
    private SoundHandle _beep = SoundHandle.Invalid;
    private bool _loaded;

    public void Update(in SystemUpdateContext context)
    {
        // Load lazily inside the loop: the audio device (and asset manager) are
        // only ready once the engine is running.
        if (!_loaded)
        {
            _beep = context.Assets.Audio.LoadSound("assets/audio/beep.wav");
            _loaded = true;
        }

        if (context.Input.Keyboard.WasKeyPressed(Key.Space))
            context.Assets.Audio.PlayOneShot(_beep, volume: 0.8f);
    }
}
