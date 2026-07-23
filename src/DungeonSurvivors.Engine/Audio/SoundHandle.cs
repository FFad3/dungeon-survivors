namespace DungeonSurvivors.Engine.Audio;

/// <summary>
/// Opaque, blittable reference to a short sound effect owned by the platform
/// layer. Mirrors <see cref="Rendering.TextureHandle"/>: the engine core never
/// touches the native sound; it only carries the handle, which the audio
/// backend resolves back to a concrete sound when playing.
/// </summary>
public readonly record struct SoundHandle(int Id)
{
    public static SoundHandle Invalid => new(-1);

    public bool IsValid => Id >= 0;
}
