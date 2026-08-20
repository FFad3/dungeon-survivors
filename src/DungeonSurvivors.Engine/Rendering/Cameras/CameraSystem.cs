using System.Numerics;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

internal sealed class CameraRenderSystem
{
    public void Execute(World world, RenderFrame frame, in WindowSize windowSize)
    {
        foreach (var view in world.Query()
                     .With<Transform2D>()
                     .With<Camera2DComponent>()
                     .With<CameraOutputComponent>()
                )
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
        var outputSize = new Vector2(windowSize.Width, windowSize.Height);
        var position = source.Position * outputSize;
        var size = source.Size * outputSize;

        return new Viewport(
            (int)position.X,
            (int)position.Y,
            (int)size.X,
            (int)size.Y
        );
    }
}
