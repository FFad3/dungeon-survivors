namespace DungeonSurvivors.Engine.Systems;

public interface ISystemScheduleBuilder
{
    void Add(ISystem system, UpdateStage stage, int order = 0);
}
