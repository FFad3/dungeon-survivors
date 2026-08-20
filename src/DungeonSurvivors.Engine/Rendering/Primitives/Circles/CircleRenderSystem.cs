using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal sealed class CircleRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<CircleRenderer>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var circleRenderer = ref entity.Get<CircleRenderer>();

            var circle = new Circle2D(transform.Position, circleRenderer.Radius);

            commands.Enqueue(new DrawCircleCommand(circle, circleRenderer.Color), circleRenderer.Layer);
        }
    }
}