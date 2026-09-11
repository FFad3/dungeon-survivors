using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

public struct LineRenderer : IComponent
{
    /// <summary>Start point relative to the entity's <c>Transform2D.Position</c>.</summary>
    public Vector2 Start;

    /// <summary>End point relative to the entity's <c>Transform2D.Position</c>.</summary>
    public Vector2 End;

    public float Thickness;
    public Color Color;
    public int Layer;
}
