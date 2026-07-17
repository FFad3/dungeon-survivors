using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering.Views;

public readonly record struct RelativeViewport
{
    public RelativeViewport(
        float x,
        float y,
        float width,
        float height)
    {
        if (x is < 0f or > 1f)
            throw new ArgumentOutOfRangeException(nameof(x));

        if (y is < 0f or > 1f)
            throw new ArgumentOutOfRangeException(nameof(y));

        if (width <= 0f || x + width > 1f)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0f || y + height > 1f)
            throw new ArgumentOutOfRangeException(nameof(height));

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public float X { get; }

    public float Y { get; }

    public float Width { get; }

    public float Height { get; }

    public static RelativeViewport Fullscreen =>
        new(0f, 0f, 1f, 1f);
}