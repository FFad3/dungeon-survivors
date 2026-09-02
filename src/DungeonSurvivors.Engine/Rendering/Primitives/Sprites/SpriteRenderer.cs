using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Geometry;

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

    /// <summary>
    /// Mirrors the sprite horizontally when drawn.
    /// </summary>
    /// <remarks>
    /// Directional art is usually authored for one side only; flipping is what
    /// makes a west-facing run out of an east-facing one without doubling the
    /// number of frames an artist has to produce.
    /// </remarks>
    public bool FlipX;

    public int Layer;
}


/// <summary>
/// A drawable, resource-backed image: a texture plus the sub-rectangle of it to
/// sample. This is the lowest common denominator every asset source (atlas,
/// animation clip, tilemap) ultimately resolves to, and it stays blittable so it
/// can travel through the render command buffer like any primitive.
/// </summary>
public readonly record struct Sprite(TextureHandle Texture, Rectangle2D Source);