namespace DungeonSurvivors.Engine.Windowing;

public sealed class WindowSettings
{
    public string Title { get; init; } = "Game";
    public WindowInfo Info { get; init; } = new(1280, 720);
    public WindowMode Mode { get; init; } = WindowMode.Windowed;
}

public enum WindowMode
{
    Windowed,
    Fullscreen
}