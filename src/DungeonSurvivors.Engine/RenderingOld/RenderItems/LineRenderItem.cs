using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct LineRenderItem(Vector2 startPos, Vector2 endPos, float thickness, Color color) : IRenderItem
{
    public readonly Vector2 StartPos = startPos;
    public readonly Vector2 EndPos = endPos;
    public readonly float Thickness = thickness;
    public readonly Color Color = color;
}