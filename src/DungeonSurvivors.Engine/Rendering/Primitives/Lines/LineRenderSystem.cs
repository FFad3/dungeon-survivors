using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

internal sealed class LineRenderSystem : IRenderSystem
{

    public void Execute(IWorldContext worldContext, RenderContext context)
    {
        foreach (var entity in worldContext.Ecs.Queries.With<Transform2D, LineRenderer>())
        {
            ref readonly var transform = ref worldContext.Ecs.Components.Get<Transform2D>(entity);
            ref readonly var lineRenderer = ref worldContext.Ecs.Components.Get<LineRenderer>(entity);

            var line = new Line2D(
                transform.Position + lineRenderer.Start,
                transform.Position + lineRenderer.End);

            context.DrawLine(line, lineRenderer.Thickness, lineRenderer.Color, lineRenderer.Layer);
        }
    }
}
