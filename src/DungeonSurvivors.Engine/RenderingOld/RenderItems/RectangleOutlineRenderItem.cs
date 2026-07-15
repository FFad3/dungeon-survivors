using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct RectangleOutlineRenderItem(Vector2 center, Vector2 size, float thickness, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly Vector2 Size = size;
    public readonly float Thickness = thickness;
    public readonly Color Color = color;
}