namespace DungeonSurvivors.Engine.Windowing;

public sealed class WindowSettings
{
    public string Title { get; init; } = "Game";
    public WindowSize Size { get; init; } = new(1280, 720);
}