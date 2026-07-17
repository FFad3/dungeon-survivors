using DungeonSurvivors.Engine.Rendering.Cameras;

namespace DungeonSurvivors.Engine.Rendering.Views;

public readonly record struct RenderView(Viewport Viewport, Camera2D? Camera)
{
    public static RenderView World(in Viewport viewport, in Camera2D camera) => new(viewport, camera);
    public static RenderView Screen(in Viewport viewport) => new(viewport, null);
}