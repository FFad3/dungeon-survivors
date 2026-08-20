using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

internal sealed class LineRenderSystem : IRenderSystem
{
    public void Execute(World world, RenderContext context)
    {
        foreach (var view in world.Query().With<Transform2D>().With<LineRenderer>())
        {
            ref readonly var transform = ref view.Get<Transform2D>();
            ref readonly var lineRenderer = ref view.Get<LineRenderer>();

            var line = new Line2D(
                transform.Position + lineRenderer.Start,
                transform.Position + lineRenderer.End);

            context.DrawLine(line, lineRenderer.Thickness, lineRenderer.Color, lineRenderer.Layer);
        }
    }
}