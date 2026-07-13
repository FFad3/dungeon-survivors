using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;

namespace DungeonSurvivors.Engine.Systems;

public interface IRenderSystem
{
    void BuildRenderFrame(World world, IFrame frame);
}

public interface IFrame
{
    void Add<T>(T rectangleFilledRenderItem, int entities);
}