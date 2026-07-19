using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

internal sealed class CameraRenderSystem
{
    public void Execute(IWorldContext world, RenderFrame frame, in WindowSize windowSize)
    {
        foreach (var entity in world.Ecs.Queries.With<Transform2D, Camera2DComponent, CameraOutputComponent>())
        {
            ref readonly var transform = ref world.Ecs.Components.Get<Transform2D>(entity);
            ref readonly var camera = ref world.Ecs.Components.Get<Camera2DComponent>(entity);
            ref readonly var output = ref world.Ecs.Components.Get<CameraOutputComponent>(entity);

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