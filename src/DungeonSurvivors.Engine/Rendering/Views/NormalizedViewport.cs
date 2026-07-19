namespace DungeonSurvivors.Engine.Rendering.Views;

public readonly record struct NormalizedViewport(
    float X,
    float Y,
    float Width,
    float Height)
{
    public static NormalizedViewport Fullscreen =>
        new(0f, 0f, 1f, 1f);
}