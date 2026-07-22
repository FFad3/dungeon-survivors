using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal sealed class CircleRenderSystem : IRenderSystem
{
    public void Execute(IWorld world, RenderContext context)
    {
        foreach (var view in world.Actors.Query<Transform2D, CircleRenderer>())
        {
            ref readonly var transform = ref view.Get<Transform2D>();
            ref readonly var circleRenderer = ref view.Get<CircleRenderer>();

            var circle = new Circle2D(transform.Position, circleRenderer.Radius);

            context.DrawCircle(circle, circleRenderer.Color, circleRenderer.Layer);
        }
    }
}