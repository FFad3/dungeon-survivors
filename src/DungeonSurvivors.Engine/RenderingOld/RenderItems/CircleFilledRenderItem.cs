using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering.RenderItems;

public struct CircleFilledRenderItem(Vector2 center, float radius, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly float Radius = radius;
    public readonly Color Color = color;
}