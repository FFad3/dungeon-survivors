using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct SquareOutlineRenderItem(Vector2 center, float size, float thickness, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly float Size = size;
    public readonly float Thickness = thickness;
    public readonly Color Color = color;
}