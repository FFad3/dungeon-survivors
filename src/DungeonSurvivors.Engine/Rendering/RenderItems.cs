using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering;

public static class RenderItems
{
    public static RenderItem Rectangle(
        Vector2 position,
        Vector2 size,
        Color color,
        int layer = 0)
    {
        return new RenderItem(
            type: RenderItemType.Rectangle,
            layer: layer,
            position: position,
            size: size,
            textureKey: default,
            color: color,
            text: null,
            fontSize: 0
        );
    }

    public static RenderItem Circle(
        Vector2 position,
        float radius,
        Color color,
        int layer = 0)
    {
        return new RenderItem(
            type: RenderItemType.Circle,
            layer: layer,
            position: position,
            size: new Vector2(radius, radius),
            textureKey: default,
            color: color,
            text: null,
            fontSize: 0
        );
    }

    public static RenderItem Sprite(
        TextureKey textureKey,
        Vector2 position,
        Vector2 size,
        Color tint,
        int layer = 0)
    {
        return new RenderItem(
            type: RenderItemType.Sprite,
            layer: layer,
            position: position,
            size: size,
            textureKey: textureKey,
            color: tint,
            text: null,
            fontSize: 0
        );
    }

    public static RenderItem Text(
        string text,
        Vector2 position,
        int fontSize,
        Color color,
        int layer = 0)
    {
        return new RenderItem(
            type: RenderItemType.Text,
            layer: layer,
            position: position,
            size: Vector2.Zero,
            textureKey: default,
            color: color,
            text: text,
            fontSize: fontSize
        );
    }
}