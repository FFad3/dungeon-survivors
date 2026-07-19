using System.Numerics;

namespace DungeonSurvivors.Engine.Geometry;

public readonly record struct Line2D(
    Vector2 Start,
    Vector2 End);
