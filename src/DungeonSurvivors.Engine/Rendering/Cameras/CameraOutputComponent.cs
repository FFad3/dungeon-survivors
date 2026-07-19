using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

public struct CameraOutputComponent
{
    public NormalizedViewport Viewport;
    public int RenderOrder;

    public static CameraOutputComponent Default => new()
    {
        Viewport = NormalizedViewport.Fullscreen,
        RenderOrder = 0
    };
}