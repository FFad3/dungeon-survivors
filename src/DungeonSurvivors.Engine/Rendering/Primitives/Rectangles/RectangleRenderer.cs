using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

public struct RectangleRenderer : IComponent
{
    public Vector2 Size;
    public Color Color;
    public int Layer;
}