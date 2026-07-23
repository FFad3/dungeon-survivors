namespace DungeonSurvivors.Engine.Audio;

/// <summary>
/// Opaque, blittable reference to a streamed music/ambience track owned by the
/// platform layer. Unlike <see cref="SoundHandle"/> (fully decoded one-shots),
/// music is streamed and must be pumped every frame by the backend.
/// </summary>
public readonly record struct MusicHandle(int Id)
{
    public static MusicHandle Invalid => new(-1);

    public bool IsValid => Id >= 0;
}
