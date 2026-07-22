using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

internal sealed class CameraRenderSystem
{
    public void Execute(IWorld world, RenderFrame frame, in WindowSize windowSize)
    {
        foreach (var view in world.Actors.Query<Transform2D, Camera2DComponent, CameraOutputComponent>())
        {
            ref readonly var transform = ref view.Get<Transform2D>();
            ref readonly var camera = ref view.Get<Camera2DComponent>();
            ref readonly var output = ref view.Get<CameraOutputComponent>();

            var viewport = ResolveViewport(output.Viewport, windowSize);
            var descriptor = new RenderViewDescription
            (
                new Camera2D(
                    viewport.Center,
                    transform.Position,
                    0f,
                    camera.Zoom
                ),
                viewport,
                output.RenderOrder
            );

            frame.AddView(descriptor);
        }
    }

    private static Viewport ResolveViewport(in NormalizedViewport source, in WindowSize windowSize)
    {
        return new Viewport(
            (int)(source.X * windowSize.Width),
            (int)(source.Y * windowSize.Height),
            (int)(source.Width * windowSize.Width),
            (int)(source.Height * windowSize.Height)
        );
    }
}