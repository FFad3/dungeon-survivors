namespace DungeonSurvivors.Engine.Rendering;

/// <summary>
/// Opaque, blittable reference to a GPU texture owned by the platform layer.
/// The engine core never touches the native texture; it only carries the handle,
/// which the renderer resolves back to a concrete texture when drawing.
/// </summary>
public readonly record struct TextureHandle(int Id)
{
    public static TextureHandle Invalid => new(-1);

    public bool IsValid => Id >= 0;
}
