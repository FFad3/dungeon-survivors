using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal sealed class CircleRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        var writer = commands.GetWriter<DrawCircleCommand>();
        world.Query()
            .With<Transform2D>()
            .With<CircleRenderer>()
            .ForEach((ref Transform2D transform, ref CircleRenderer circleRenderer) =>
            {
                var circle = new Circle2D(transform.Position, circleRenderer.Radius);
                writer.Write(new DrawCircleCommand(circle, circleRenderer.Color), circleRenderer.Layer);
            });
    }
}