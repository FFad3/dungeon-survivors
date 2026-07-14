using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Systems;

public interface IGameSystemPipeline
{
    void Update(IWorld world, float deltaTime);
}