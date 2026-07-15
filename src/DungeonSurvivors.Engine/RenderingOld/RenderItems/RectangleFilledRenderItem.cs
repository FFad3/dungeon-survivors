using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct RectangleFilledRenderItem(Vector2 center, Vector2 size, Color color) : IRenderItem
{
    public readonly Vector2 Center = center;
    public readonly Vector2 Size = size;
    public readonly Color Color = color;
}