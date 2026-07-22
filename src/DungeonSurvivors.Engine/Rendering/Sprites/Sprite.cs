using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

/// <summary>
/// A drawable, resource-backed image: a texture plus the sub-rectangle of it to
/// sample. This is the lowest common denominator every asset source (atlas,
/// animation clip, tilemap) ultimately resolves to, and it stays blittable so it
/// can travel through the render command buffer like any primitive.
/// </summary>
public readonly record struct Sprite(TextureHandle Texture, Rectangle2D Source);
