using System.Numerics;

namespace DungeonSurvivors.Engine.Rendering.Views;

public readonly record struct NormalizedViewport
{
    public NormalizedViewport(Vector2 position, Vector2 size)
    {
        if (!float.IsFinite(position.X) ||
            !float.IsFinite(position.Y) ||
            position.X < 0f ||
            position.Y < 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(position),
                "Viewport position must be finite and non-negative.");
        }

        if (!float.IsFinite(size.X) ||
            !float.IsFinite(size.Y) ||
            size.X <= 0f ||
            size.Y <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Viewport size must be finite and positive.");
        }

        if (position.X + size.X > 1f ||
            position.Y + size.Y > 1f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Viewport must fit inside normalized output bounds.");
        }

        Position = position;
        Size = size;
    }

    public Vector2 Position { get; }
    public Vector2 Size { get; }

    public static NormalizedViewport Fullscreen => new(Vector2.Zero, Vector2.One);
    public static NormalizedViewport LeftHalf => new(Vector2.Zero, new Vector2(0.5f, 1f));
    public static NormalizedViewport RightHalf => new(new Vector2(0.5f, 0f), new Vector2(0.5f, 1f));
    public static NormalizedViewport TopHalf => new(Vector2.Zero, new Vector2(1f, 0.5f));
    public static NormalizedViewport BottomHalf => new(new Vector2(0f, 0.5f), new Vector2(1f, 0.5f));
}
