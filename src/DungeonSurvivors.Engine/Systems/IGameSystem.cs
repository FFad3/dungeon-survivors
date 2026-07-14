using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Systems;

public interface IGameSystem
{
    void Update(IWorld world, float deltaTime);
}