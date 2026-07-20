using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

public interface ISystemScheduleBuilder
{
    void Add(IGameSystem system, UpdateStage stage, int order = 0);
}
