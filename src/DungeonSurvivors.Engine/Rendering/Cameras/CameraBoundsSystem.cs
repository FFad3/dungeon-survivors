using System.Numerics;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

/// <summary>
/// Works out what each camera can see and writes it to its
/// <see cref="CameraBounds"/>.
/// </summary>
/// <remarks>
/// Belongs in <see cref="UpdateStage.LateUpdate"/> after whatever moves the
/// camera — <see cref="CameraFollowSystem"/>, usually. Rendering runs after the
/// last stage, so bounds written here describe the frame that is about to be
/// drawn rather than the previous one.
/// </remarks>
public sealed class CameraBoundsSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var outputSize = new Vector2(context.WindowInfo.Width, context.WindowInfo.Height);

        // Four components, and the query only hands out two or three at a time, so
        // this walks entity references. There are a handful of cameras at most.
        foreach (var entity in context.World.Query()
                     .With<Transform2D>()
                     .With<Camera2DComponent>()
                     .With<CameraOutputComponent>()
                     .With<CameraBounds>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var camera = ref entity.Get<Camera2DComponent>();
            ref readonly var output = ref entity.Get<CameraOutputComponent>();

            var zoom = camera.Zoom > 0f ? camera.Zoom : 1f;

            // The camera fills its own viewport, not the whole window; a split-screen
            // half sees half as much world at the same zoom.
            var size = outputSize * output.Viewport.Size / zoom;
            var topLeft = transform.Position - size * 0.5f;

            entity.Get<CameraBounds>().World = new Rectangle2D(topLeft, size);
        }
    }
}
