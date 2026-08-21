namespace DungeonSurvivors.Engine.Windowing;

public readonly record struct WindowInfo
{
    private const int MinSize = 0;

    public WindowInfo(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(width, MinSize);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(height, MinSize);

        Width = width;
        Height = height;
    }

    public int Width { get; }
    public int Height { get; }
    public float AspectRatio => (float)Width / Height;
}