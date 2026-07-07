using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering;

public readonly struct RenderItem
{
    public readonly RenderItemType Type;
    public readonly int Layer;

    public readonly Vector2 Position; // środek
    public readonly Vector2 Size;

    public readonly TextureKey TextureKey;

    public readonly Color Color;

    public readonly string? Text;
    public readonly int FontSize;

    internal RenderItem(
        RenderItemType type,
        int layer,
        Vector2 position,
        Vector2 size,
        TextureKey textureKey,
        Color color,
        string? text,
        int fontSize)
    {
        Type = type;
        Layer = layer;

        Position = position;
        Size = size;

        TextureKey = textureKey;

        Color = color;

        Text = text;
        FontSize = fontSize;
    }
}