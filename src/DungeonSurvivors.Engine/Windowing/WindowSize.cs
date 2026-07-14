namespace DungeonSurvivors.Engine.Windowing;

public readonly record struct WindowSize
{
    private const int MinSize = 0;

    public WindowSize(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(width, MinSize);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(height, MinSize);

        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }
}