using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderSystem
{
    void Collect(IRenderQueue renderQueue, IWorldContext worldContext);
}