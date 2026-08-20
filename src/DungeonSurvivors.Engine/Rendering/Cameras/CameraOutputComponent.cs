using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

public struct CameraOutputComponent
{
    public NormalizedViewport Viewport;
    public int Order;

    public static CameraOutputComponent Default => new()
    {
        Viewport = NormalizedViewport.Fullscreen,
        Order = 0
    };
}