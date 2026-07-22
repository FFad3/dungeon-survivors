namespace DungeonSurvivors.Engine.Systems;

public interface ISystemScheduleBuilder
{
    void Add(IGameSystem system, UpdateStage stage, int order = 0);
}
