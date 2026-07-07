namespace DungeonSurvivors.Engine.Raylib;

public sealed class RaylibGameHostOptions
{
    public int Width { get; init; } = 1280;
    public int Height { get; init; } = 720;
    public string Title { get; init; } = "Dungeon Survivors";
    public int TargetFps { get; init; } = 144;
    public RaylibRenderOptions RenderOptions { get; init; } = new();
}