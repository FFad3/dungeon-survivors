using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

public interface IGameBuilder
{
    void RegisterSystem(IGameSystem system);
}