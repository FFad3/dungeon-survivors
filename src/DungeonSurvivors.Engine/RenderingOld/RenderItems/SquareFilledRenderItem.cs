using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct SquareFilledRenderItem(Vector2 center, float size, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly float Size = size;
    public readonly Color Color = color;
}