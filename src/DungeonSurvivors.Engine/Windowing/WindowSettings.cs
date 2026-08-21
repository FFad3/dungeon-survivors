namespace DungeonSurvivors.Engine.Windowing;

public sealed class WindowSettings
{
    public string Title { get; init; } = "Game";
    public WindowInfo Info { get; init; } = new(1280, 720);
}