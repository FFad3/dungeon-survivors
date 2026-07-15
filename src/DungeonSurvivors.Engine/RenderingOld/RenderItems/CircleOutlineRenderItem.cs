using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct CircleOutlineRenderItem(Vector2 center, float radius, float thickness, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly float Radius = radius;
    public readonly float Thickness = thickness;
    public readonly Color Color = color;
}