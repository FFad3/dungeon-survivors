using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal sealed class CircleRenderSystem : IRenderSystem
{
    public void Execute(IWorldContext worldContext, RenderContext context)
    {
        foreach (var entity in worldContext.Ecs.Queries.With<Transform2D, CircleRenderer>())
        {
            ref readonly var transform = ref worldContext.Ecs.Components.Get<Transform2D>(entity);
            ref readonly var circleRenderer = ref worldContext.Ecs.Components.Get<CircleRenderer>(entity);

            var circle = new Circle2D(transform.Position, circleRenderer.Radius);

            context.DrawCircle(circle, circleRenderer.Color, circleRenderer.Layer);
        }
    }
}
