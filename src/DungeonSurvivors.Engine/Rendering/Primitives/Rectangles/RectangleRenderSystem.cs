using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal sealed class RectangleRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<RectangleRenderer>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var rectangleRenderer = ref entity.Get<RectangleRenderer>();

            var topLeft = transform.Position - rectangleRenderer.Size * 0.5f;

            var rectangle = new Rectangle2D(topLeft, rectangleRenderer.Size);

            commands.Enqueue(
                new DrawRectangleCommand(rectangle, rectangleRenderer.Color),
                rectangleRenderer.Layer);
        }
    }
}
