using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

internal sealed class LineRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<LineRenderer>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var lineRenderer = ref entity.Get<LineRenderer>();

            var line = new Line2D(
                transform.Position + lineRenderer.Start,
                transform.Position + lineRenderer.End);

            commands.Enqueue(
                new DrawLineCommand(line, lineRenderer.Thickness, lineRenderer.Color),
                lineRenderer.Layer);
        }
    }
}