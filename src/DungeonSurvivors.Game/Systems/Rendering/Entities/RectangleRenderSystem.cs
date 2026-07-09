using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Rendering.Entities;

public sealed class RectangleRenderSystem : IRenderSystem
{
    public void BuildRenderFrame(World world, IFrame frame)
    {
        world.ForEach<Transform2D, Rectangle2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var rectangle = ref world.Get<Rectangle2D>(entity);

            frame.Add(
                new RectangleFilledRenderItem
                (
                    transform.Position,
                    rectangle.Size,
                    rectangle.Color
                ),
                RenderLayer.Entities,
                // Y-sort within the Entities layer: lower on screen draws on top.
                depth: transform.Position.Y
            );
        });
    }
}