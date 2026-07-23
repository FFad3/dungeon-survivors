namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// Owns the Raylib audio device lifetime — the audio-side peer of
/// <see cref="RaylibWindow"/> (which owns the display/GL context). Create it
/// once at startup, before any audio is loaded, and dispose it last, after the
/// audio assets that depend on it have been unloaded.
/// </summary>
public sealed class RaylibAudioDevice : IDisposable
{
    public RaylibAudioDevice()
    {
        Raylib_cs.Raylib.InitAudioDevice();
    }

    public bool IsReady => Raylib_cs.Raylib.IsAudioDeviceReady();

    public void Dispose()
    {
        Raylib_cs.Raylib.CloseAudioDevice();
    }
}
