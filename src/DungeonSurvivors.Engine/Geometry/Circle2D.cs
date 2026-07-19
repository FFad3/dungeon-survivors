using System.Numerics;

namespace DungeonSurvivors.Engine.Geometry;

public readonly record struct Circle2D(
    float X,
    float Y,
    float Radius)
{
    public Circle2D(Vector2 center, float radius)
        : this(center.X, center.Y, radius)
    {
    }

    public Vector2 Center => new(X, Y);
}
