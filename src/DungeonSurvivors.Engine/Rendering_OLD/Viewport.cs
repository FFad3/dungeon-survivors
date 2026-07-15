using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering_OLD;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Viewport
{
    public Viewport(int x, int y, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(width, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(height, 0);

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public int X { get; }

    public int Y { get; }

    public int Width { get; }

    public int Height { get; }

    public Vector2 Center => new Vector2(X + Width / 2f, Y + Height / 2f);

    public static Viewport New(int x, int y, int width, int height) => new(x, y, width, height);
}