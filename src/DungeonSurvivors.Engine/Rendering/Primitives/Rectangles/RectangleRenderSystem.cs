using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal sealed class RectangleRenderSystem : IRenderSystem
{
    public void Collect(IRenderQueue renderQueue, IWorldContext worldContext)
    {
        foreach (var entity in worldContext.Ecs.Queries.With<Transform2D, RectangleRenderer>())
        {
            ref readonly var transform = ref worldContext.Ecs.Components.Get<Transform2D>(entity);
            ref readonly var rectangleRenderer = ref worldContext.Ecs.Components.Get<RectangleRenderer>(entity);

            var topLeft = transform.Position - rectangleRenderer.Size * 0.5f;
            
            var rectangle = new Rectangle2D(topLeft, rectangleRenderer.Size);

            renderQueue.DrawRectangle(rectangle, rectangleRenderer.Color, rectangleRenderer.DrawOrder);
        }
    }
}