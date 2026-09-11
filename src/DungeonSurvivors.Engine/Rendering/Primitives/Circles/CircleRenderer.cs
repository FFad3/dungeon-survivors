using System.Drawing;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

public struct CircleRenderer : IComponent
{
    public float Radius;
    public Color Color;
    public int Layer;
}
