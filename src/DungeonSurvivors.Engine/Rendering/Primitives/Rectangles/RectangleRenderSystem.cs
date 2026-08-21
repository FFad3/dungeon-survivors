using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal sealed class RectangleRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        var writer = commands.GetWriter<DrawRectangleCommand>();
        world.Query()
            .With<Transform2D>()
            .With<RectangleRenderer>()
            .ForEach((ref Transform2D transform, ref RectangleRenderer rectangleRenderer) =>
            {
                var topLeft = transform.Position - rectangleRenderer.Size * 0.5f;

                var rectangle = new Rectangle2D(topLeft, rectangleRenderer.Size);

                writer.Write(
                    new DrawRectangleCommand(rectangle, rectangleRenderer.Color),
                    rectangleRenderer.Layer);
            });
    }
}