using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Systems;

public interface IRenderSystem
{
    void BuildRenderFrame(World world, IFrame frame);
}