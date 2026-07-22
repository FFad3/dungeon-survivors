using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

/// <summary>
/// Component that draws a <see cref="Sprites.Sprite"/> at the entity's transform.
/// Mirrors the shape of the primitive renderers (Size/Color/Layer) so the two
/// live side by side, but carries a texture-backed sprite rather than raw geometry.
/// </summary>
public struct SpriteRenderer
{
    public Sprite Sprite;

    /// <summary>Destination size in world units; the source is scaled to fit.</summary>
    public Vector2 Size;

    /// <summary>Multiplied with the texture; use <see cref="Color.White"/> for the texture as-is.</summary>
    public Color Tint;

    public int Layer;
}
