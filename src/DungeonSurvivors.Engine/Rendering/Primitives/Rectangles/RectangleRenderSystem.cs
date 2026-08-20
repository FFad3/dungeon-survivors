using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal sealed class RectangleRenderSystem : IRenderSystem
{
    public void Execute(World world, RenderContext context)
    {
        foreach (var view in world.Query().With<Transform2D>().With<RectangleRenderer>())
        {
            ref readonly var transform = ref view.Get<Transform2D>();
            ref readonly var rectangleRenderer = ref view.Get<RectangleRenderer>();

            var topLeft = transform.Position - rectangleRenderer.Size * 0.5f;

            var rectangle = new Rectangle2D(topLeft, rectangleRenderer.Size);

            context.DrawRectangle(rectangle, rectangleRenderer.Color, rectangleRenderer.Layer);
        }
    }
}