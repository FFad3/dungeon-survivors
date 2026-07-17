using System.Numerics;

namespace DungeonSurvivors.Engine.Geometry;

public readonly record struct Rectangle2D(
    float X,
    float Y,
    float Width,
    float Height)
{
    public Rectangle2D(Vector2 transformPosition, Vector2 rectangleRendererSize)
        : this(transformPosition.X, transformPosition.Y, rectangleRendererSize.X, rectangleRendererSize.Y)
    {
    }
}