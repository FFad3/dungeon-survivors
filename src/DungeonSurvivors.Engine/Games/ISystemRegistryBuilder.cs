using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

public interface ISystemRegistryBuilder
{
    void Add<TSystem>(UpdateStage stage, int order = 0) where TSystem : class, IGameSystem;
}