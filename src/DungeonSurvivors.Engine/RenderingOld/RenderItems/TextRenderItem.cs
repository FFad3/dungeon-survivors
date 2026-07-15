using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.RenderingOld.RenderItems;

public struct TextRenderItem(string text, Vector2 position, int fontSize, Color color) : IRenderItem
{
    public readonly string Text = text;
    public readonly Vector2 Position = position;
    public readonly int FontSize = fontSize;
    public readonly Color Color = color;
}