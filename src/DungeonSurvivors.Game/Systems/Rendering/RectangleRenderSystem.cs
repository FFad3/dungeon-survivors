using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Rendering;

public sealed class RectangleRenderSystem : IRenderSystem
{
    public void BuildRenderFrame(World world, IFrame frame)
    {
        
        world.ForEach<Transform2D, Rectangle2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var rectangle = ref world.Get<Rectangle2D>(entity);
            
            frame.Add(RenderItems.Rectangle(
                position: transform.Position,
                size: rectangle.Size,
                color: rectangle.Color,
                layer: rectangle.Layer
            ));
            
        });
    }
}