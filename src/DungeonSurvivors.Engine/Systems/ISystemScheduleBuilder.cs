namespace DungeonSurvivors.Engine.Systems;

public interface ISystemScheduleBuilder
{
    void Add(IEngineSystem system, UpdateStage stage, int order = 0);
}
