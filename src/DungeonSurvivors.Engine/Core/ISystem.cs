using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

public interface ISystem
{
    void Update(float deltaTime, IWorldContext worldContext);
}